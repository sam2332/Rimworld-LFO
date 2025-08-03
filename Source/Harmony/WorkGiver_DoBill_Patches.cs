using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;
using Verse;
using RimWorld;

namespace LFO.Harmony
{
    /// <summary>
    /// Harmony patches for WorkGiver_DoBill to implement LFO ingredient selection
    /// </summary>
    [HarmonyPatch]
    public static class WorkGiver_DoBill_Patches
    {
        /// <summary>
        /// Simple test patch to verify our patches are working
        /// </summary>
        [HarmonyPatch(typeof(WorkGiver_DoBill), "JobOnThing")]
        [HarmonyPrefix]
        public static void JobOnThing_Prefix(Pawn pawn, Thing thing, bool forced)
        {
            try
            {
                if (LFOModSettings.debugMode)
                {
                    Log.Message($"[LFO] @@@ NEWEST PATCH VERSION @@@ JobOnThing called for pawn {pawn?.LabelShort} on {thing.LabelShort} @@@");
                }
            }
            catch (Exception ex)
            {
                Log.Error($"[LFO] Error in JobOnThing prefix: {ex}");
            }
        }

        /// <summary>
        /// Patch the StartOrResumeBillJob method where ingredient selection happens
        /// </summary>
        [HarmonyPatch(typeof(WorkGiver_DoBill), "StartOrResumeBillJob")]
        [HarmonyPrefix]
        public static void StartOrResumeBillJob_Prefix(Pawn pawn, IBillGiver giver, bool forced = false)
        {
            try
            {
                if (LFOModSettings.debugMode)
                {
                    Log.Message($"[LFO] StartOrResumeBillJob called for pawn {pawn?.LabelShort} at {(giver as Thing)?.LabelShort}");
                }
            }
            catch (Exception ex)
            {
                Log.Error($"[LFO] Error in StartOrResumeBillJob prefix: {ex}");
            }
        }

        /// <summary>
        /// Patch TryFindBestBillIngredients where the actual ingredient search happens
        /// This is a private static method so we need to target it carefully
        /// </summary>
        [HarmonyPatch]
        public static class TryFindBestBillIngredients_Patch
        {
            static MethodBase TargetMethod()
            {
                // Find the private static method TryFindBestBillIngredients
                return typeof(WorkGiver_DoBill).GetMethod("TryFindBestBillIngredients", 
                    BindingFlags.NonPublic | BindingFlags.Static);
            }

            [HarmonyPrefix]
            public static void Prefix(Bill bill, Pawn pawn, Thing billGiver, List<ThingCount> chosen, List<IngredientCount> missingIngredients)
            {
                try
                {
                    if (LFOModSettings.debugMode)
                    {
                        Log.Message($"[LFO] TryFindBestBillIngredients called for bill: {bill?.LabelCap}");
                    }

                    // Check if we should apply LFO
                    if (!ShouldApplyLFO(bill))
                    {
                        if (LFOModSettings.debugMode)
                        {
                            Log.Message($"[LFO] LFO not applied for bill: {bill?.LabelCap}");
                        }
                        return;
                    }

                    if (LFOModSettings.debugMode)
                    {
                        Log.Message($"[LFO] LFO will be applied for bill: {bill?.LabelCap}");
                    }
                }
                catch (Exception ex)
                {
                    Log.Error($"[LFO] Error in TryFindBestBillIngredients prefix: {ex}");
                }
            }

            [HarmonyPostfix]
            public static void Postfix(ref bool __result, Bill bill, Pawn pawn, Thing billGiver, List<ThingCount> chosen, List<IngredientCount> missingIngredients)
            {
                try
                {
                    // Only apply LFO if the method succeeded and we should apply LFO
                    if (!__result || !ShouldApplyLFO(bill))
                    {
                        return;
                    }

                    if (LFOModSettings.debugMode)
                    {
                        Log.Message($"[LFO] POSTFIX: Applying LFO sorting to {chosen.Count} chosen ingredients for bill: {bill?.LabelCap}");
                        
                        // Log ingredients before sorting
                        for (int i = 0; i < chosen.Count; i++)
                        {
                            var thing = chosen[i].Thing;
                            float lfoScore = LFOUtility.GetLFOScore(thing);
                            var rotStage = thing.GetRotStage();
                            Log.Message($"[LFO] BEFORE SORT [{i}]: {thing.LabelShort} (LFO Score: {lfoScore:F2}, HP: {thing.HitPoints}/{thing.MaxHitPoints}, Rot: {rotStage})");
                        }
                    }

                    // Apply LFO sorting to the chosen ingredients
                    // Sort by LFO score descending (higher score = higher priority = use first)
                    chosen.Sort((a, b) => LFOUtility.GetLFOScore(b.Thing).CompareTo(LFOUtility.GetLFOScore(a.Thing)));

                    if (LFOModSettings.debugMode)
                    {
                        Log.Message($"[LFO] AFTER LFO SORTING:");
                        
                        // Log ingredients after sorting
                        for (int i = 0; i < chosen.Count; i++)
                        {
                            var thing = chosen[i].Thing;
                            float lfoScore = LFOUtility.GetLFOScore(thing);
                            var rotStage = thing.GetRotStage();
                            Log.Message($"[LFO] AFTER SORT [{i}]: {thing.LabelShort} (LFO Score: {lfoScore:F2}, HP: {thing.HitPoints}/{thing.MaxHitPoints}, Rot: {rotStage})");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error($"[LFO] Error in TryFindBestBillIngredients postfix: {ex}");
                }
            }
        }

        /// <summary>
        /// Patch the RegionProcessorClosestThingReachable.ProcessThing method
        /// This is called for each potential ingredient during the search
        /// </summary>
        [HarmonyPatch(typeof(RegionProcessorClosestThingReachable), "ProcessThing")]
        [HarmonyPrefix]
        public static void ProcessThing_Prefix(Region reg, Thing t)
        {
            try
            {
                if (t != null && IsInBillContext() && LFOModSettings.debugMode)
                {
                    float lfoScore = LFOUtility.GetLFOScore(t);
                    Log.Message($"[LFO] Processing ingredient: {t.LabelShort} (LFO Score: {lfoScore:F2})");
                }
            }
            catch (Exception ex)
            {
                Log.Error($"[LFO] Error in ProcessThing prefix: {ex}");
            }
        }

        /// <summary>
        /// Check if we're currently processing ingredients for a bill
        /// </summary>
        private static bool IsInBillContext()
        {
            var stackTrace = new System.Diagnostics.StackTrace();
            var frames = stackTrace.GetFrames();
            
            if (frames != null)
            {
                foreach (var frame in frames)
                {
                    var method = frame.GetMethod();
                    if (method?.DeclaringType?.Name == "WorkGiver_DoBill" && 
                        (method.Name.Contains("Ingredient") || method.Name.Contains("Bill")))
                    {
                        return true;
                    }
                }
            }
            
            return false;
        }

        /// <summary>
        /// Check if LFO should be applied for the given bill
        /// </summary>
        private static bool ShouldApplyLFO(Bill bill)
        {
            // Global LFO check
            if (!LFOModSettings.enableLFO || !LFOModSettings.enableForProductionBills)
            {
                if (LFOModSettings.debugMode)
                {
                    Log.Message($"[LFO] ShouldApplyLFO: Global settings disabled - enableLFO: {LFOModSettings.enableLFO}, enableForProductionBills: {LFOModSettings.enableForProductionBills}");
                }
                return false;
            }

            // Respect filter settings
            if (bill != null && !LFOUtility.ShouldApplyLFOForBill(bill))
            {
                if (LFOModSettings.debugMode)
                {
                    Log.Message($"[LFO] ShouldApplyLFO: LFOUtility.ShouldApplyLFOForBill returned false for bill: {bill.LabelCap}");
                }
                return false;
            }

            // Compatibility mode check
            if (LFOModSettings.enableModCompatibilityMode)
            {
                // Check if this is from a modded workbench and user wants to disable for those
                if (LFOModSettings.disableForModdedWorkbenches && IsModdedWorkbench(bill))
                {
                    if (LFOModSettings.debugMode)
                    {
                        Log.Message($"[LFO] ShouldApplyLFO: Skipping modded workbench: {bill?.billStack?.billGiver}");
                    }
                    return false;
                }
            }

            if (LFOModSettings.debugMode)
            {
                Log.Message($"[LFO] ShouldApplyLFO: Returning true for bill: {bill?.LabelCap ?? "Unknown"}");
            }
            return true;
        }

        /// <summary>
        /// Check if a bill comes from a modded workbench
        /// </summary>
        private static bool IsModdedWorkbench(Bill bill)
        {
            if (bill?.billStack?.billGiver == null) return false;
            
            var thing = bill.billStack.billGiver as Thing;
            if (thing?.def == null) return false;

            // Check if the def comes from a mod (not core game)
            return thing.def.modContentPack != null && 
                   !thing.def.modContentPack.IsCoreMod && 
                   !thing.def.modContentPack.IsOfficialMod;
        }

        /// <summary>
        /// Patch TryFindBestIngredientsInSet_NoMixHelper where the actual ingredient sorting happens
        /// This is where RimWorld sorts ingredients by distance - we'll replace it with LFO sorting
        /// </summary>
        [HarmonyPatch]
        public static class TryFindBestIngredientsInSet_NoMixHelper_Patch
        {
            static MethodBase TargetMethod()
            {
                // Find the private static method TryFindBestIngredientsInSet_NoMixHelper
                return typeof(WorkGiver_DoBill).GetMethod("TryFindBestIngredientsInSet_NoMixHelper", 
                    BindingFlags.NonPublic | BindingFlags.Static);
            }

            [HarmonyPrefix]
            public static void Prefix(List<Thing> availableThings, List<IngredientCount> ingredients, List<ThingCount> chosen, IntVec3 rootCell, ref bool alreadySorted, List<IngredientCount> missingIngredients, Bill bill = null)
            {
                try
                {
                    if (LFOModSettings.debugMode)
                    {
                        Log.Message($"[LFO] *** TryFindBestIngredientsInSet_NoMixHelper CALLED *** - availableThings: {availableThings.Count}, bill: {bill?.LabelCap}");
                    }

                    // Check if we should apply LFO for this bill
                    if (!ShouldApplyLFO(bill))
                    {
                        if (LFOModSettings.debugMode)
                        {
                            Log.Message($"[LFO] TryFindBestIngredientsInSet_NoMixHelper: LFO not applied for bill: {bill?.LabelCap}");
                        }
                        return;
                    }

                    if (LFOModSettings.debugMode)
                    {
                        Log.Message($"[LFO] TryFindBestIngredientsInSet_NoMixHelper: Applying LFO sorting to {availableThings.Count} available ingredients for bill: {bill?.LabelCap}");
                        
                        // Log ingredients before LFO sorting
                        for (int i = 0; i < Math.Min(5, availableThings.Count); i++) // Only log first 5 to avoid spam
                        {
                            var thing = availableThings[i];
                            float lfoScore = LFOUtility.GetLFOScore(thing, rootCell);
                            var rotComp = thing.TryGetComp<CompRottable>();
                            var rotPct = rotComp?.RotProgressPct ?? 0f;
                            Log.Message($"[LFO] BEFORE LFO SORT [{i}]: {thing.LabelShort} (LFO Score: {lfoScore:F2}, RotPct: {rotPct:F3}, HP: {thing.HitPoints}/{thing.MaxHitPoints})");
                        }
                    }

                    // Apply LFO sorting - higher scores first (most damaged/rotted)
                    availableThings.Sort((a, b) => LFOUtility.GetLFOScore(b, rootCell).CompareTo(LFOUtility.GetLFOScore(a, rootCell)));
                    
                    // Mark as already sorted so the game doesn't resort by distance
                    alreadySorted = true;

                    if (LFOModSettings.debugMode)
                    {
                        Log.Message($"[LFO] AFTER LFO SORTING:");
                        
                        // Log ingredients after LFO sorting
                        for (int i = 0; i < Math.Min(5, availableThings.Count); i++) // Only log first 5
                        {
                            var thing = availableThings[i];
                            float lfoScore = LFOUtility.GetLFOScore(thing, rootCell);
                            var rotComp = thing.TryGetComp<CompRottable>();
                            var rotPct = rotComp?.RotProgressPct ?? 0f;
                            Log.Message($"[LFO] AFTER LFO SORT [{i}]: {thing.LabelShort} (LFO Score: {lfoScore:F2}, RotPct: {rotPct:F3}, HP: {thing.HitPoints}/{thing.MaxHitPoints})");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error($"[LFO] Error in TryFindBestIngredientsInSet_NoMixHelper prefix: {ex}");
                }
            }
        }

        /// <summary>
        /// Patch TryFindBestBillIngredientsInSet_AllowMix where cooking ingredient sorting happens
        /// This is used when bill.recipe.allowMixingIngredients = true (which cooking recipes use)
        /// We use a Transpiler to replace the game's sorting with our LFO sorting
        /// </summary>
        [HarmonyPatch]
        public static class TryFindBestBillIngredientsInSet_AllowMix_Patch
        {
            static MethodBase TargetMethod()
            {
                // Find the private static method TryFindBestBillIngredientsInSet_AllowMix
                return typeof(WorkGiver_DoBill).GetMethod("TryFindBestBillIngredientsInSet_AllowMix", 
                    BindingFlags.NonPublic | BindingFlags.Static);
            }

            [HarmonyTranspiler]
            public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator il)
            {
                var codes = new List<CodeInstruction>(instructions);
                
                try
                {
                    if (LFOModSettings.debugMode)
                    {
                        Log.Message("[LFO] TryFindBestBillIngredientsInSet_AllowMix Transpiler: Starting to replace sorting call...");
                    }

                    // Look for the SortBy call: availableThings.SortBy((Thing t) => bill.recipe.IngredientValueGetter.ValuePerUnitOf(t.def), (Thing t) => (t.Position - rootCell).LengthHorizontalSquared);
                    for (int i = 0; i < codes.Count - 2; i++)
                    {
                        // Look for call to SortBy
                        if (codes[i].opcode == OpCodes.Call && 
                            codes[i].operand is MethodInfo method &&
                            method.Name == "SortBy")
                        {
                            if (LFOModSettings.debugMode)
                            {
                                Log.Message($"[LFO] Transpiler: Found SortBy call at instruction {i}, replacing with LFO sort");
                            }

                            // Replace the SortBy call with our custom sort method
                            codes[i] = new CodeInstruction(OpCodes.Call, typeof(TryFindBestBillIngredientsInSet_AllowMix_Patch).GetMethod(nameof(SortByLFO), BindingFlags.Static | BindingFlags.Public));
                            
                            if (LFOModSettings.debugMode)
                            {
                                Log.Message("[LFO] Transpiler: Successfully replaced SortBy with SortByLFO");
                            }
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error($"[LFO] Error in TryFindBestBillIngredientsInSet_AllowMix Transpiler: {ex}");
                }

                return codes;
            }

            /// <summary>
            /// Custom sorting method that replaces the game's SortBy call
            /// </summary>
            public static void SortByLFO(List<Thing> availableThings, Func<Thing, float> keySelector1, Func<Thing, int> keySelector2)
            {
                try
                {
                    if (LFOModSettings.debugMode)
                    {
                        Log.Message($"[LFO] *** SortByLFO called with {availableThings.Count} items ***");
                    }

                    // Get the bill from the call stack to check if we should apply LFO
                    var stackTrace = new System.Diagnostics.StackTrace();
                    var frames = stackTrace.GetFrames();
                    Bill currentBill = null;

                    if (frames != null)
                    {
                        foreach (var frame in frames)
                        {
                            var method = frame.GetMethod();
                            if (method?.Name == "TryFindBestBillIngredientsInSet_AllowMix")
                            {
                                // Try to get the bill parameter from the method call
                                // This is a bit hacky but necessary since we're in a transpiler
                                break;
                            }
                        }
                    }

                    // For now, assume we should apply LFO for any cooking-related calls
                    // We can refine this later if needed
                    bool shouldApplyLFO = LFOModSettings.enableLFO && LFOModSettings.enableForProductionBills;

                    if (shouldApplyLFO)
                    {
                        if (LFOModSettings.debugMode)
                        {
                            Log.Message("[LFO] SortByLFO: Applying LFO sorting instead of distance sorting");
                        }

                        // Get rootCell from keySelector2 if we can
                        IntVec3 rootCell = IntVec3.Invalid;
                        try
                        {
                            if (availableThings.Count > 0)
                            {
                                // Try to determine rootCell from the original distance calculation
                                // This is approximate but should work
                                rootCell = IntVec3.Zero; // Fallback
                            }
                        }
                        catch
                        {
                            rootCell = IntVec3.Zero;
                        }

                        // Apply LFO sorting
                        availableThings.Sort((a, b) => LFOUtility.GetLFOScore(b, rootCell).CompareTo(LFOUtility.GetLFOScore(a, rootCell)));

                        if (LFOModSettings.debugMode)
                        {
                            Log.Message("[LFO] SortByLFO: LFO sorting applied");
                            for (int i = 0; i < Math.Min(3, availableThings.Count); i++)
                            {
                                var thing = availableThings[i];
                                var score = LFOUtility.GetLFOScore(thing, rootCell);
                                Log.Message($"[LFO] SortByLFO Result [{i}]: {thing.LabelShort} (Score: {score:F2})");
                            }
                        }
                    }
                    else
                    {
                        if (LFOModSettings.debugMode)
                        {
                            Log.Message("[LFO] SortByLFO: LFO disabled, using original sorting");
                        }

                        // Fall back to original sorting
                        availableThings.SortBy(keySelector1, keySelector2);
                    }
                }
                catch (Exception ex)
                {
                    Log.Error($"[LFO] Error in SortByLFO: {ex}");
                    // Fall back to original sorting if our LFO fails
                    try
                    {
                        availableThings.SortBy(keySelector1, keySelector2);
                    }
                    catch (Exception ex2)
                    {
                        Log.Error($"[LFO] Error in fallback sorting: {ex2}");
                    }
                }
            }
        }
    }
}
