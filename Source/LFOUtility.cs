using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using RimWorld;

namespace LFO
{
    /// <summary>
    /// Core utility class for Lasting First Out (LFO) prioritization logic
    /// </summary>
    public static class LFOUtility
    {
        private static readonly Dictionary<Thing, float> _scoreCache = new Dictionary<Thing, float>();
        private static int _lastCacheUpdateTick = -1;

        /// <summary>
        /// Calculate the LFO priority score for a thing. Higher score = higher priority for selection.
        /// </summary>
        /// <param name="thing">The thing to score</param>
        /// <param name="centerPosition">Position to calculate distance from (optional)</param>
        /// <returns>LFO priority score (higher = more priority)</returns>
        public static float GetLFOScore(Thing thing, IntVec3? centerPosition = null)
        {
            if (thing == null) return 0f;

            // Check cache validity
            if (LFOModSettings.enablePerformanceOptimizations && _lastCacheUpdateTick > 0)
            {
                int ticksSinceUpdate = Find.TickManager.TicksGame - _lastCacheUpdateTick;
                float cacheTimeInTicks = LFOModSettings.sortingCacheTime * 60f; // Convert seconds to ticks

                if (ticksSinceUpdate < cacheTimeInTicks && _scoreCache.TryGetValue(thing, out float cachedScore))
                {
                    return cachedScore;
                }
            }

            float score = CalculateLFOScore(thing, centerPosition);

            // Update cache
            if (LFOModSettings.enablePerformanceOptimizations)
            {
                _scoreCache[thing] = score;
                _lastCacheUpdateTick = Find.TickManager.TicksGame;
            }

            return score;
        }

        /// <summary>
        /// Calculate the raw LFO score without caching
        /// </summary>
        private static float CalculateLFOScore(Thing thing, IntVec3? centerPosition = null)
        {
            float totalScore = 0f;

            // 1. Rot Progress Score (highest priority - things about to rot)
            float rotScore = GetRotProgressScore(thing);
            totalScore += rotScore * LFOModSettings.rotProgressWeight;

            // 2. Hit Points Score (damaged items prioritized)
            float hpScore = GetHitPointsScore(thing);
            totalScore += hpScore * LFOModSettings.hitPointsWeight;

            // 3. Market Value Score (lower value items prioritized)
            float valueScore = GetMarketValueScore(thing);
            totalScore += valueScore * LFOModSettings.marketValueWeight;

            // 4. Distance Score (closer items prioritized, but only if center provided)
            if (centerPosition.HasValue)
            {
                float distanceScore = GetDistanceScore(thing, centerPosition.Value);
                totalScore += distanceScore * LFOModSettings.distanceWeight;
            }

            // 5. Stack Size Score (smaller stacks prioritized to reduce clutter)
            if (LFOModSettings.prioritizeSmallStacks)
            {
                float stackScore = GetStackSizeScore(thing);
                totalScore += stackScore * LFOModSettings.stackSizeWeight;
            }

            if (LFOModSettings.debugMode && LFOModSettings.showDebugMessages)
            {
                Log.Message($"[LFO] Score for {thing.LabelShort}: Total={totalScore:F2} (Rot={rotScore:F2}, HP={hpScore:F2}, Value={valueScore:F2})");
            }

            return totalScore;
        }

        /// <summary>
        /// Get rot progress score. Higher score for items closer to rotting.
        /// </summary>
        private static float GetRotProgressScore(Thing thing)
        {
            var comp = thing.TryGetComp<CompRottable>();
            if (comp == null) return 0f;

            // Use RotProgressPct which is 0.0 (fresh) to 1.0 (about to rot)
            // We want higher scores for items closer to rotting
            return comp.RotProgressPct;
        }

        /// <summary>
        /// Get hit points score. Higher score for more damaged items.
        /// </summary>
        private static float GetHitPointsScore(Thing thing)
        {
            if (thing.MaxHitPoints <= 0) return 0f;

            // Calculate damage percentage (0.0 = undamaged, 1.0 = completely destroyed)
            float damagePercent = 1f - (thing.HitPoints / (float)thing.MaxHitPoints);
            return damagePercent;
        }

        /// <summary>
        /// Get market value score. Higher score for lower value items.
        /// </summary>
        private static float GetMarketValueScore(Thing thing)
        {
            float marketValue = thing.MarketValue;
            if (marketValue <= 0f) return 1f; // Handle items with no market value

            // Use inverse relationship - lower value items get higher scores
            // Adding 1 to avoid division by zero and normalize the scale
            return 1f / (marketValue + 1f);
        }

        /// <summary>
        /// Get distance score. Higher score for closer items.
        /// </summary>
        private static float GetDistanceScore(Thing thing, IntVec3 center)
        {
            float distance = thing.Position.DistanceTo(center);
            if (distance <= 0f) return 1f;

            // Use inverse relationship - closer items get higher scores
            // Normalize to a reasonable scale
            return 1f / (distance + 1f);
        }

        /// <summary>
        /// Get stack size score. Higher score for smaller stacks.
        /// </summary>
        private static float GetStackSizeScore(Thing thing)
        {
            int stackCount = thing.stackCount;
            if (stackCount <= 0) return 0f;

            // Use inverse relationship - smaller stacks get higher scores
            return 1f / (stackCount + 1f);
        }

        /// <summary>
        /// Sort a list of things using LFO prioritization
        /// </summary>
        /// <param name="things">List of things to sort</param>
        /// <param name="centerPosition">Position to calculate distances from (optional)</param>
        /// <returns>Sorted list with highest priority items first</returns>
        public static List<Thing> SortByLFO(IEnumerable<Thing> things, IntVec3? centerPosition = null)
        {
            if (things == null) return new List<Thing>();

            var thingsList = things.ToList();
            
            // Performance optimization - limit sorting if list is too large
            if (LFOModSettings.enablePerformanceOptimizations && thingsList.Count > LFOModSettings.maxItemsToSort)
            {
                if (LFOModSettings.debugMode)
                {
                    Log.Warning($"[LFO] Limiting sort to {LFOModSettings.maxItemsToSort} items (from {thingsList.Count})");
                }
                thingsList = thingsList.Take(LFOModSettings.maxItemsToSort).ToList();
            }

            return thingsList
                .OrderByDescending(thing => GetLFOScore(thing, centerPosition))
                .ToList();
        }

        /// <summary>
        /// Create a comparison function for sorting things by LFO priority
        /// </summary>
        /// <param name="centerPosition">Position to calculate distances from (optional)</param>
        /// <returns>Comparison function that can be used with List.Sort</returns>
        public static Comparison<Thing> GetLFOComparison(IntVec3? centerPosition = null)
        {
            return (thing1, thing2) =>
            {
                float score1 = GetLFOScore(thing1, centerPosition);
                float score2 = GetLFOScore(thing2, centerPosition);
                
                // Higher scores should come first (descending order)
                return score2.CompareTo(score1);
            };
        }

        /// <summary>
        /// Check if LFO should be applied for a specific bill type
        /// </summary>
        public static bool ShouldApplyLFOForBill(Bill bill)
        {
            if (!LFOModSettings.enableLFO || !LFOModSettings.enableForProductionBills)
            {
                if (LFOModSettings.debugMode)
                {
                    Log.Message($"[LFO] ShouldApplyLFOForBill: Global settings check failed - enableLFO: {LFOModSettings.enableLFO}, enableForProductionBills: {LFOModSettings.enableForProductionBills}");
                }
                return false;
            }

            if (bill?.recipe == null)
            {
                if (LFOModSettings.debugMode)
                {
                    Log.Message($"[LFO] ShouldApplyLFOForBill: No recipe for bill: {bill?.LabelCap ?? "Unknown"}");
                }
                return false;
            }

            // First check if this is a cooking recipe (which often doesn't have requiredGiverWorkType)
            if (IsCookingRecipe(bill.recipe))
            {
                if (LFOModSettings.debugMode)
                {
                    Log.Message($"[LFO] ShouldApplyLFOForBill: Detected cooking recipe for bill: {bill.LabelCap}");
                }
                return LFOModSettings.enableForCookingBills;
            }

            // Check for drug-related recipes
            if (IsDrugRecipe(bill.recipe))
            {
                if (LFOModSettings.debugMode)
                {
                    Log.Message($"[LFO] ShouldApplyLFOForBill: Detected drug recipe for bill: {bill.LabelCap}");
                }
                return LFOModSettings.enableForDrugBills;
            }

            // Check requiredGiverWorkType for other work types
            var workType = bill.recipe.requiredGiverWorkType;
            if (workType != null)
            {
                if (LFOModSettings.debugMode)
                {
                    Log.Message($"[LFO] ShouldApplyLFOForBill: Found requiredGiverWorkType '{workType.defName}' for bill: {bill.LabelCap}");
                }

                // Check specific work type settings
                if (workType == WorkTypeDefOf.Crafting && !LFOModSettings.enableForCraftingBills)
                {
                    if (LFOModSettings.debugMode)
                    {
                        Log.Message($"[LFO] ShouldApplyLFOForBill: Crafting disabled in settings");
                    }
                    return false;
                }

                if (workType == WorkTypeDefOf.Smithing && !LFOModSettings.enableForSmithingBills)
                {
                    if (LFOModSettings.debugMode)
                    {
                        Log.Message($"[LFO] ShouldApplyLFOForBill: Smithing disabled in settings");
                    }
                    return false;
                }

                if (workType == WorkTypeDefOf.Doctor && !LFOModSettings.enableForMedicineBills)
                {
                    if (LFOModSettings.debugMode)
                    {
                        Log.Message($"[LFO] ShouldApplyLFOForBill: Medicine disabled in settings");
                    }
                    return false;
                }

                if (LFOModSettings.debugMode)
                {
                    Log.Message($"[LFO] ShouldApplyLFOForBill: Allowing LFO for worktype '{workType.defName}'");
                }
                return true;
            }

            // If we get here, it's a recipe without requiredGiverWorkType that's not cooking or drugs
            // This could be a valid production recipe, so let's be permissive
            if (LFOModSettings.debugMode)
            {
                Log.Message($"[LFO] ShouldApplyLFOForBill: No requiredGiverWorkType found, but allowing LFO for bill: {bill.LabelCap}");
            }
            return true;
        }

        /// <summary>
        /// Check if a recipe is cooking-related
        /// </summary>
        private static bool IsCookingRecipe(RecipeDef recipe)
        {
            if (recipe?.workSkill == SkillDefOf.Cooking) return true;
            
            // Check if recipe produces food
            if (recipe?.products != null)
            {
                foreach (var product in recipe.products)
                {
                    if (product.thingDef?.ingestible != null)
                        return true;
                }
            }
            
            return false;
        }

        /// <summary>
        /// Check if a recipe is drug-related
        /// </summary>
        private static bool IsDrugRecipe(RecipeDef recipe)
        {
            if (recipe?.products == null) return false;

            foreach (var product in recipe.products)
            {
                if (product.thingDef?.IsDrug == true)
                    return true;
                    
                if (product.thingDef?.thingCategories?.Any(cat => 
                    cat.defName.ToLower().Contains("drug") || 
                    cat.defName.ToLower().Contains("medicine")) == true)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Clear the LFO score cache (useful for performance or when settings change)
        /// </summary>
        public static void ClearCache()
        {
            _scoreCache.Clear();
            _lastCacheUpdateTick = -1;
        }

        /// <summary>
        /// Check if LFO is compatible with the current mod environment
        /// </summary>
        public static bool IsCompatibilityModeEnabled()
        {
            return LFOModSettings.enableModCompatibilityMode;
        }

        /// <summary>
        /// Get debug information about an item's LFO score
        /// </summary>
        public static string GetDebugInfo(Thing thing, IntVec3? centerPosition = null)
        {
            if (thing == null) return "No thing provided";

            var rotComp = thing.TryGetComp<CompRottable>();
            float rotProgress = rotComp?.RotProgress ?? 0f;
            float hpPercent = thing.MaxHitPoints > 0 ? (thing.HitPoints / (float)thing.MaxHitPoints) : 1f;
            float marketValue = thing.MarketValue;
            float distance = centerPosition?.DistanceTo(thing.Position) ?? 0f;
            
            float totalScore = GetLFOScore(thing, centerPosition);

            return $"LFO Debug: {thing.LabelShort}\n" +
                   $"  Total Score: {totalScore:F3}\n" +
                   $"  Rot Progress: {rotProgress:F3} ({(rotProgress * 100):F1}%)\n" +
                   $"  HP: {thing.HitPoints}/{thing.MaxHitPoints} ({(hpPercent * 100):F1}%)\n" +
                   $"  Market Value: {marketValue:F2}\n" +
                   $"  Distance: {distance:F1}\n" +
                   $"  Stack Count: {thing.stackCount}";
        }
    }
}
