using System;
using UnityEngine;
using Verse;
using RimWorld;

namespace LFO
{
    /// <summary>
    /// Comprehensive mod settings for Lasting First Out (LFO) with scroll view support
    /// </summary>
    public class LFOModSettings : ModSettings
    {
        // Global Settings
        public static bool enableLFO = true;
        public static bool debugMode = false;
        public static bool showDebugMessages = false;

        // Production Bills Settings
        public static bool enableForProductionBills = true;
        public static bool enableForCookingBills = true;
        public static bool enableForDrugBills = true;
        public static bool enableForCraftingBills = true;
        public static bool enableForSmithingBills = true;
        public static bool enableForTailoringBills = true;
        public static bool enableForSculptingBills = true;
        public static bool enableForMedicineBills = true;

        // Smelting & Destruction Settings
        public static bool enableForSmelting = true;
        public static bool enableForDestruction = true;
        public static bool enableForRecycling = true;

        // Butchering Settings
        public static bool enableForButchering = true;
        public static bool enableForCorpseHandling = true;

        // Hauling Settings  
        public static bool enableForHauling = true;
        public static bool enableForStorageHauling = true;
        public static bool enableForStockpileHauling = true;

        // Priority Weight Settings
        public static float rotProgressWeight = 3.0f;
        public static float hitPointsWeight = 2.0f;
        public static float marketValueWeight = 1.0f;
        public static float distanceWeight = 0.5f;
        public static float stackSizeWeight = 0.25f;

        // Advanced Settings
        public static bool respectBillFilters = true;
        public static bool respectForbiddenItems = true;
        public static bool respectReservations = true;
        public static bool enableSmartStackHandling = true;
        public static bool prioritizeSmallStacks = true;
        public static bool enablePreferredStorage = false;

        // Performance Settings
        public static int maxItemsToSort = 1000;
        public static float sortingCacheTime = 2.0f;
        public static bool enablePerformanceOptimizations = true;
        public static bool enableAsyncSorting = false;

        // Compatibility Settings
        public static bool enableModCompatibilityMode = true;
        public static bool fallbackToVanillaSorting = true;
        public static bool disableForModdedWorkbenches = false;

        // UI Settings
        public static bool showIngredientTooltips = true;
        public static bool highlightLFOItems = false;
        public static bool showLFOScoreInTooltips = false;

        private static Vector2 scrollPosition = Vector2.zero;
        private const float ScrollViewHeight = 600f;
        private const float SettingHeight = 30f;
        private const float CategorySpacing = 20f;
        private const float SubSettingIndent = 20f;

        public override void ExposeData()
        {
            // Global Settings
            Scribe_Values.Look(ref enableLFO, "enableLFO", true);
            Scribe_Values.Look(ref debugMode, "debugMode", false);
            Scribe_Values.Look(ref showDebugMessages, "showDebugMessages", false);

            // Production Bills Settings
            Scribe_Values.Look(ref enableForProductionBills, "enableForProductionBills", true);
            Scribe_Values.Look(ref enableForCookingBills, "enableForCookingBills", true);
            Scribe_Values.Look(ref enableForDrugBills, "enableForDrugBills", true);
            Scribe_Values.Look(ref enableForCraftingBills, "enableForCraftingBills", true);
            Scribe_Values.Look(ref enableForSmithingBills, "enableForSmithingBills", true);
            Scribe_Values.Look(ref enableForTailoringBills, "enableForTailoringBills", true);
            Scribe_Values.Look(ref enableForSculptingBills, "enableForSculptingBills", true);
            Scribe_Values.Look(ref enableForMedicineBills, "enableForMedicineBills", true);

            // Smelting & Destruction Settings
            Scribe_Values.Look(ref enableForSmelting, "enableForSmelting", true);
            Scribe_Values.Look(ref enableForDestruction, "enableForDestruction", true);
            Scribe_Values.Look(ref enableForRecycling, "enableForRecycling", true);

            // Butchering Settings
            Scribe_Values.Look(ref enableForButchering, "enableForButchering", true);
            Scribe_Values.Look(ref enableForCorpseHandling, "enableForCorpseHandling", true);

            // Hauling Settings
            Scribe_Values.Look(ref enableForHauling, "enableForHauling", true);
            Scribe_Values.Look(ref enableForStorageHauling, "enableForStorageHauling", true);
            Scribe_Values.Look(ref enableForStockpileHauling, "enableForStockpileHauling", true);

            // Priority Weight Settings
            Scribe_Values.Look(ref rotProgressWeight, "rotProgressWeight", 3.0f);
            Scribe_Values.Look(ref hitPointsWeight, "hitPointsWeight", 2.0f);
            Scribe_Values.Look(ref marketValueWeight, "marketValueWeight", 1.0f);
            Scribe_Values.Look(ref distanceWeight, "distanceWeight", 0.5f);
            Scribe_Values.Look(ref stackSizeWeight, "stackSizeWeight", 0.25f);

            // Advanced Settings
            Scribe_Values.Look(ref respectBillFilters, "respectBillFilters", true);
            Scribe_Values.Look(ref respectForbiddenItems, "respectForbiddenItems", true);
            Scribe_Values.Look(ref respectReservations, "respectReservations", true);
            Scribe_Values.Look(ref enableSmartStackHandling, "enableSmartStackHandling", true);
            Scribe_Values.Look(ref prioritizeSmallStacks, "prioritizeSmallStacks", true);
            Scribe_Values.Look(ref enablePreferredStorage, "enablePreferredStorage", false);

            // Performance Settings
            Scribe_Values.Look(ref maxItemsToSort, "maxItemsToSort", 1000);
            Scribe_Values.Look(ref sortingCacheTime, "sortingCacheTime", 2.0f);
            Scribe_Values.Look(ref enablePerformanceOptimizations, "enablePerformanceOptimizations", true);
            Scribe_Values.Look(ref enableAsyncSorting, "enableAsyncSorting", false);

            // Compatibility Settings
            Scribe_Values.Look(ref enableModCompatibilityMode, "enableModCompatibilityMode", true);
            Scribe_Values.Look(ref fallbackToVanillaSorting, "fallbackToVanillaSorting", true);
            Scribe_Values.Look(ref disableForModdedWorkbenches, "disableForModdedWorkbenches", false);

            // UI Settings
            Scribe_Values.Look(ref showIngredientTooltips, "showIngredientTooltips", true);
            Scribe_Values.Look(ref highlightLFOItems, "highlightLFOItems", false);
            Scribe_Values.Look(ref showLFOScoreInTooltips, "showLFOScoreInTooltips", false);

            base.ExposeData();
        }

        public static void DoSettingsWindowContents(Rect inRect)
        {
            var listing = new Listing_Standard();
            listing.Begin(inRect);

            // Title
            Text.Font = GameFont.Medium;
            listing.Label("LFO_SettingsTitle".Translate());
            Text.Font = GameFont.Small;
            listing.Gap();

            // Calculate content height for scroll view
            float contentHeight = CalculateContentHeight();
            
            // Create scroll view
            Rect scrollRect = new Rect(0f, listing.CurHeight, inRect.width, Math.Min(ScrollViewHeight, inRect.height - listing.CurHeight - 50f));
            Rect viewRect = new Rect(0f, 0f, scrollRect.width - 16f, contentHeight);
            
            Widgets.BeginScrollView(scrollRect, ref scrollPosition, viewRect);
            
            var scrollListing = new Listing_Standard();
            scrollListing.Begin(viewRect);

            // Global Settings
            DrawCategory(scrollListing, "LFO_GlobalSettings".Translate());
            DrawCheckbox(scrollListing, "LFO_EnableLFO".Translate(), ref enableLFO, "LFO_EnableLFO_Tooltip".Translate());
            DrawCheckbox(scrollListing, "LFO_DebugMode".Translate(), ref debugMode, "LFO_DebugMode_Tooltip".Translate());
            if (debugMode)
            {
                DrawSubCheckbox(scrollListing, "LFO_ShowDebugMessages".Translate(), ref showDebugMessages, "LFO_ShowDebugMessages_Tooltip".Translate());
            }

            // Production Bills Settings
            DrawCategory(scrollListing, "LFO_ProductionBillsSettings".Translate());
            DrawCheckbox(scrollListing, "LFO_EnableForProductionBills".Translate(), ref enableForProductionBills, "LFO_EnableForProductionBills_Tooltip".Translate());
            if (enableForProductionBills)
            {
                DrawSubCheckbox(scrollListing, "LFO_EnableForCookingBills".Translate(), ref enableForCookingBills);
                DrawSubCheckbox(scrollListing, "LFO_EnableForDrugBills".Translate(), ref enableForDrugBills);
                DrawSubCheckbox(scrollListing, "LFO_EnableForCraftingBills".Translate(), ref enableForCraftingBills);
                DrawSubCheckbox(scrollListing, "LFO_EnableForSmithingBills".Translate(), ref enableForSmithingBills);
                DrawSubCheckbox(scrollListing, "LFO_EnableForTailoringBills".Translate(), ref enableForTailoringBills);
                DrawSubCheckbox(scrollListing, "LFO_EnableForSculptingBills".Translate(), ref enableForSculptingBills);
                DrawSubCheckbox(scrollListing, "LFO_EnableForMedicineBills".Translate(), ref enableForMedicineBills);
            }

            // Smelting & Destruction Settings
            DrawCategory(scrollListing, "LFO_SmeltingSettings".Translate());
            DrawCheckbox(scrollListing, "LFO_EnableForSmelting".Translate(), ref enableForSmelting);
            DrawCheckbox(scrollListing, "LFO_EnableForDestruction".Translate(), ref enableForDestruction);
            DrawCheckbox(scrollListing, "LFO_EnableForRecycling".Translate(), ref enableForRecycling);

            // Butchering Settings
            DrawCategory(scrollListing, "LFO_ButcheringSettings".Translate());
            DrawCheckbox(scrollListing, "LFO_EnableForButchering".Translate(), ref enableForButchering);
            DrawCheckbox(scrollListing, "LFO_EnableForCorpseHandling".Translate(), ref enableForCorpseHandling);

            // Hauling Settings
            DrawCategory(scrollListing, "LFO_HaulingSettings".Translate());
            DrawCheckbox(scrollListing, "LFO_EnableForHauling".Translate(), ref enableForHauling);
            if (enableForHauling)
            {
                DrawSubCheckbox(scrollListing, "LFO_EnableForStorageHauling".Translate(), ref enableForStorageHauling);
                DrawSubCheckbox(scrollListing, "LFO_EnableForStockpileHauling".Translate(), ref enableForStockpileHauling);
            }

            // Priority Weight Settings
            DrawCategory(scrollListing, "LFO_PriorityWeightSettings".Translate());
            DrawSlider(scrollListing, "LFO_RotProgressWeight".Translate(), ref rotProgressWeight, 0f, 10f, "LFO_RotProgressWeight_Tooltip".Translate());
            DrawSlider(scrollListing, "LFO_HitPointsWeight".Translate(), ref hitPointsWeight, 0f, 10f, "LFO_HitPointsWeight_Tooltip".Translate());
            DrawSlider(scrollListing, "LFO_MarketValueWeight".Translate(), ref marketValueWeight, 0f, 5f, "LFO_MarketValueWeight_Tooltip".Translate());
            DrawSlider(scrollListing, "LFO_DistanceWeight".Translate(), ref distanceWeight, 0f, 5f, "LFO_DistanceWeight_Tooltip".Translate());
            DrawSlider(scrollListing, "LFO_StackSizeWeight".Translate(), ref stackSizeWeight, 0f, 2f, "LFO_StackSizeWeight_Tooltip".Translate());

            // Advanced Settings
            DrawCategory(scrollListing, "LFO_AdvancedSettings".Translate());
            DrawCheckbox(scrollListing, "LFO_RespectBillFilters".Translate(), ref respectBillFilters);
            DrawCheckbox(scrollListing, "LFO_RespectForbiddenItems".Translate(), ref respectForbiddenItems);
            DrawCheckbox(scrollListing, "LFO_RespectReservations".Translate(), ref respectReservations);
            DrawCheckbox(scrollListing, "LFO_EnableSmartStackHandling".Translate(), ref enableSmartStackHandling);
            DrawCheckbox(scrollListing, "LFO_PrioritizeSmallStacks".Translate(), ref prioritizeSmallStacks);
            DrawCheckbox(scrollListing, "LFO_EnablePreferredStorage".Translate(), ref enablePreferredStorage);

            // Performance Settings
            DrawCategory(scrollListing, "LFO_PerformanceSettings".Translate());
            DrawIntSlider(scrollListing, "LFO_MaxItemsToSort".Translate(), ref maxItemsToSort, 100, 5000);
            DrawSlider(scrollListing, "LFO_SortingCacheTime".Translate(), ref sortingCacheTime, 0.1f, 10f);
            DrawCheckbox(scrollListing, "LFO_EnablePerformanceOptimizations".Translate(), ref enablePerformanceOptimizations);
            DrawCheckbox(scrollListing, "LFO_EnableAsyncSorting".Translate(), ref enableAsyncSorting);

            // Compatibility Settings
            DrawCategory(scrollListing, "LFO_CompatibilitySettings".Translate());
            DrawCheckbox(scrollListing, "LFO_EnableModCompatibilityMode".Translate(), ref enableModCompatibilityMode);
            DrawCheckbox(scrollListing, "LFO_FallbackToVanillaSorting".Translate(), ref fallbackToVanillaSorting);
            DrawCheckbox(scrollListing, "LFO_DisableForModdedWorkbenches".Translate(), ref disableForModdedWorkbenches);

            // UI Settings
            DrawCategory(scrollListing, "LFO_UISettings".Translate());
            DrawCheckbox(scrollListing, "LFO_ShowIngredientTooltips".Translate(), ref showIngredientTooltips);
            DrawCheckbox(scrollListing, "LFO_HighlightLFOItems".Translate(), ref highlightLFOItems);
            DrawCheckbox(scrollListing, "LFO_ShowLFOScoreInTooltips".Translate(), ref showLFOScoreInTooltips);

            scrollListing.End();
            Widgets.EndScrollView();

            listing.End();

            // Reset to defaults button
            Rect resetRect = new Rect(inRect.x, inRect.yMax - 30f, 150f, 25f);
            if (Widgets.ButtonText(resetRect, "LFO_ResetToDefaults".Translate()))
            {
                ResetToDefaults();
            }
        }

        private static void DrawCategory(Listing_Standard listing, string label)
        {
            listing.Gap(CategorySpacing);
            Text.Font = GameFont.Medium;
            listing.Label(label);
            Text.Font = GameFont.Small;
            listing.Gap();
        }

        private static void DrawCheckbox(Listing_Standard listing, string label, ref bool value, string tooltip = null)
        {
            Rect rect = listing.GetRect(SettingHeight);
            bool originalValue = value;
            Widgets.CheckboxLabeled(rect, label, ref value);
            
            if (!string.IsNullOrEmpty(tooltip))
            {
                if (Mouse.IsOver(rect))
                {
                    TooltipHandler.TipRegion(rect, tooltip);
                }
            }
        }

        private static void DrawSubCheckbox(Listing_Standard listing, string label, ref bool value, string tooltip = null)
        {
            Rect rect = listing.GetRect(SettingHeight);
            rect.x += SubSettingIndent;
            rect.width -= SubSettingIndent;
            bool originalValue = value;
            Widgets.CheckboxLabeled(rect, label, ref value);
            
            if (!string.IsNullOrEmpty(tooltip))
            {
                if (Mouse.IsOver(rect))
                {
                    TooltipHandler.TipRegion(rect, tooltip);
                }
            }
        }

        private static void DrawSlider(Listing_Standard listing, string label, ref float value, float min, float max, string tooltip = null)
        {
            Rect rect = listing.GetRect(SettingHeight);
            Rect labelRect = new Rect(rect.x, rect.y, rect.width * 0.6f, rect.height);
            Rect sliderRect = new Rect(rect.x + rect.width * 0.65f, rect.y, rect.width * 0.3f, rect.height);
            Rect valueRect = new Rect(rect.x + rect.width * 0.96f, rect.y, rect.width * 0.04f, rect.height);

            Widgets.Label(labelRect, $"{label}: {value:F1}");
            value = Widgets.HorizontalSlider(sliderRect, value, min, max, true);
            
            if (!string.IsNullOrEmpty(tooltip))
            {
                if (Mouse.IsOver(rect))
                {
                    TooltipHandler.TipRegion(rect, tooltip);
                }
            }
        }

        private static void DrawIntSlider(Listing_Standard listing, string label, ref int value, int min, int max, string tooltip = null)
        {
            Rect rect = listing.GetRect(SettingHeight);
            Rect labelRect = new Rect(rect.x, rect.y, rect.width * 0.6f, rect.height);
            Rect sliderRect = new Rect(rect.x + rect.width * 0.65f, rect.y, rect.width * 0.3f, rect.height);

            Widgets.Label(labelRect, $"{label}: {value}");
            value = (int)Widgets.HorizontalSlider(sliderRect, value, min, max, true);
            
            if (!string.IsNullOrEmpty(tooltip))
            {
                if (Mouse.IsOver(rect))
                {
                    TooltipHandler.TipRegion(rect, tooltip);
                }
            }
        }

        private static float CalculateContentHeight()
        {
            float height = 0f;
            
            // Count categories and settings
            int categories = 9; // Global, Production, Smelting, Butchering, Hauling, Priority, Advanced, Performance, Compatibility, UI
            int mainSettings = 20; // Approximate count of main checkboxes/sliders
            int subSettings = 12; // Approximate count of sub-settings
            
            height += categories * (CategorySpacing + SettingHeight + 10f); // Categories with spacing
            height += mainSettings * SettingHeight;
            height += subSettings * SettingHeight;
            height += 100f; // Extra padding
            
            return height;
        }

        private static void ResetToDefaults()
        {
            // Global Settings
            enableLFO = true;
            debugMode = false;
            showDebugMessages = false;

            // Production Bills Settings
            enableForProductionBills = true;
            enableForCookingBills = true;
            enableForDrugBills = true;
            enableForCraftingBills = true;
            enableForSmithingBills = true;
            enableForTailoringBills = true;
            enableForSculptingBills = true;
            enableForMedicineBills = true;

            // Smelting & Destruction Settings
            enableForSmelting = true;
            enableForDestruction = true;
            enableForRecycling = true;

            // Butchering Settings
            enableForButchering = true;
            enableForCorpseHandling = true;

            // Hauling Settings
            enableForHauling = true;
            enableForStorageHauling = true;
            enableForStockpileHauling = true;

            // Priority Weight Settings
            rotProgressWeight = 3.0f;
            hitPointsWeight = 2.0f;
            marketValueWeight = 1.0f;
            distanceWeight = 0.5f;
            stackSizeWeight = 0.25f;

            // Advanced Settings
            respectBillFilters = true;
            respectForbiddenItems = true;
            respectReservations = true;
            enableSmartStackHandling = true;
            prioritizeSmallStacks = true;
            enablePreferredStorage = false;

            // Performance Settings
            maxItemsToSort = 1000;
            sortingCacheTime = 2.0f;
            enablePerformanceOptimizations = true;
            enableAsyncSorting = false;

            // Compatibility Settings
            enableModCompatibilityMode = true;
            fallbackToVanillaSorting = true;
            disableForModdedWorkbenches = false;

            // UI Settings
            showIngredientTooltips = true;
            highlightLFOItems = false;
            showLFOScoreInTooltips = false;
        }
    }
}
