# LFO Mod Development Memory

## Key Findings from Game Source Analysis

### WorkGiver_DoBill Ingredient Selection
- **Primary patch target**: `TryFindBestIngredientsInSet_NoMixHelper` in `WorkGiver_DoBill.cs`
- **Vanilla sorting**: Only sorts by distance to work station
  ```csharp
  Comparison<Thing> comparison = delegate(Thing t1, Thing t2)
  {
      float num7 = (t1.PositionHeld - rootCell).LengthHorizontalSquared;
      float value = (t2.PositionHeld - rootCell).LengthHorizontalSquared;
      return num7.CompareTo(value);
  };
  ```
- **Secondary target**: `TryFindBestBillIngredientsInSet_AllowMix` for mixed ingredient recipes
- **Helper method**: `TryFindBestIngredientsHelper` for additional hooks

### RecipeDef API Corrections
- ❌ `recipe.workType` does not exist
- ✅ `recipe.requiredGiverWorkType` is the correct property
- ✅ `recipe.workSkill` can identify cooking recipes (`SkillDefOf.Cooking`)
- ✅ `recipe.products[].thingDef.IsDrug` for drug identification

### WorkTypeDefOf Available Types
From `Game Source\RimWorld\WorkTypeDefOf.cs`:
- ✅ `WorkTypeDefOf.Mining`
- ✅ `WorkTypeDefOf.Growing` 
- ✅ `WorkTypeDefOf.Construction`
- ✅ `WorkTypeDefOf.Warden`
- ✅ `WorkTypeDefOf.Doctor`
- ✅ `WorkTypeDefOf.Firefighter`
- ✅ `WorkTypeDefOf.Hunting`
- ✅ `WorkTypeDefOf.Handling`
- ✅ `WorkTypeDefOf.Crafting`
- ✅ `WorkTypeDefOf.Hauling`
- ✅ `WorkTypeDefOf.Cleaning`
- ✅ `WorkTypeDefOf.Research`
- ✅ `WorkTypeDefOf.PlantCutting`
- ✅ `WorkTypeDefOf.Smithing`
- ✅ `WorkTypeDefOf.Childcare` (Biotech)
- ✅ `WorkTypeDefOf.DarkStudy` (Anomaly)

Missing from WorkTypeDefOf (need alternative detection):
- ❌ `Cooking` - Use `recipe.workSkill == SkillDefOf.Cooking` instead
- ❌ `Tailoring` - Detect via recipe analysis
- ❌ `Art` - Detect via recipe analysis  
- ❌ `Medicine` - Use `WorkTypeDefOf.Doctor` instead

### Harmony Usage
- ✅ Use `new HarmonyLib.Harmony()` not `new Harmony()`
- ✅ Prefix patches allow modification before vanilla logic
- ✅ Return `true` to continue with original method
- ✅ Return `false` to skip original method

### Unity References Required
- ✅ `UnityEngine.TextRenderingModule.dll` for `TextAnchor` in settings UI
- ✅ `UnityEngine.IMGUIModule.dll` for IMGUI widgets
- ✅ `UnityEngine.CoreModule.dll` for core Unity types

### LFO Scoring Components
1. **Rot Progress**: `CompRottable.RotProgress` (0.0 to 1.0)
2. **Hit Points**: `thing.HitPoints / thing.MaxHitPoints` (damage calculation)
3. **Market Value**: `thing.MarketValue` (economic priority)
4. **Distance**: `thing.Position.DistanceTo(center)` (convenience factor)
5. **Stack Size**: `thing.stackCount` (clutter reduction)

### Performance Considerations
- Large ingredient lists can impact performance
- Cache scores to avoid recalculation
- Limit maximum items sorted per operation
- Clear cache periodically to prevent memory buildup

### Compatibility Strategy
- Always provide fallback to vanilla sorting
- Graceful error handling with logging
- Optional compatibility mode for modded content
- Respect existing game filters and reservations

## Recent Changes & Fixes

### Build Issues Resolved
1. **Harmony namespace conflict** - Used `HarmonyLib.Harmony` instead of `Harmony`
2. **Missing WorkTypeDef entries** - Switched to `requiredGiverWorkType` and alternative detection
3. **Missing Unity references** - Added `UnityEngine.TextRenderingModule` to project
4. **Recipe API corrections** - Updated to use correct RimWorld 1.6 API

### Settings Implementation
- Comprehensive settings system with scroll view
- All major configuration options included
- Weight-based priority system
- Performance and compatibility toggles

### Code Structure
- Clean separation of concerns
- Modular patch system
- Extensive error handling
- Debug/logging infrastructure
