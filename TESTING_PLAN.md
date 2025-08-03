# LFO Mod Testing Plan

## Overview
This testing plan covers comprehensive validation of the Lasting First Out (LFO) mod functionality, focusing on production bills and ingredient prioritization.

## Pre-Testing Setup

### 1. Test Environment
- **RimWorld Version**: 1.6
- **Save Type**: New colony or existing save (test both)
- **Difficulty**: Any (Randy Random recommended for variety)
- **Scenario**: Crashlanded or Rich Explorer for quick resource access

### 2. Mod Configuration
- Enable LFO mod in mod list
- Verify mod loads without errors in the log
- Access mod settings: **Options → Mod Settings → [PL] Lasting First Out (LFO)**

### 3. Initial Setup Validation
- [ ] Mod appears in mod settings
- [ ] All settings categories are visible and scrollable
- [ ] Settings save/load properly (change a setting, restart game, verify it persisted)
- [ ] No error messages in log during startup

## Core Functionality Tests

### Test 1: Basic Ingredient Prioritization
**Objective**: Verify LFO selects rotting/damaged items first

**Setup**:
1. Spawn items with varying conditions:
   ```
   ~c silverwisp 10 # Fresh meat
   ~c silverwisp 10 # Then manually damage some to 50% HP
   ```
2. Let some meat start rotting (wait a few days or use dev tools)
3. Create a simple meal cooking bill

**Test Steps**:
1. Enable LFO debug mode in settings
2. Set up a cooking bill (Simple Meal)
3. Have a colonist start cooking
4. Check debug log for LFO messages
5. Verify the most damaged/rotting meat is selected first

**Expected Results**:
- Debug messages show LFO scoring
- Rotting meat selected before fresh meat
- Damaged meat selected before undamaged meat
- Fresh, undamaged meat left until last

### Test 2: Settings Validation
**Objective**: Verify all settings work as intended

**Test Steps**:
1. **Global Toggle Test**:
   - Disable "Enable LFO" → should revert to vanilla behavior
   - Re-enable → should use LFO prioritization again

2. **Work Type Toggles**:
   - Disable "Enable for cooking bills" → cooking should use vanilla sorting
   - Disable "Enable for crafting bills" → crafting should use vanilla sorting
   - Test each work type toggle individually

3. **Weight Adjustments**:
   - Set rot progress weight to 0 → should ignore rot status
   - Set hit points weight to 10 → should heavily prioritize damaged items
   - Set market value weight to 5 → should prefer cheap items more aggressively

4. **Performance Settings**:
   - Set max items to sort to 5 → should limit processing with large ingredient lists
   - Enable detailed debug messages → should see more verbose logging

**Expected Results**:
- Each setting change produces observable behavior changes
- Settings persist across game restarts
- No errors when changing settings

### Test 3: Different Recipe Types
**Objective**: Test LFO with various recipe types

**Test Recipes**:
1. **Cooking Recipes**:
   - Simple meals (basic ingredients)
   - Fine meals (multiple ingredients)
   - Survival meals (packaged meals)

2. **Crafting Recipes**:
   - Cloth crafting (multiple textiles)
   - Weapon crafting (metals + components)
   - Art creation (various materials)

3. **Medicine Production**:
   - Herbal medicine
   - Regular medicine (if components available)

**Test Steps** (for each recipe type):
1. Prepare ingredients with varying conditions
2. Queue the bill
3. Monitor ingredient selection
4. Verify LFO prioritization occurs

**Expected Results**:
- All recipe types use LFO when enabled
- Mixed ingredient recipes work correctly
- No crashes or errors with any recipe type

### Test 4: Edge Cases
**Objective**: Test unusual scenarios

**Test Cases**:

1. **Empty Ingredient Lists**:
   - Create bill with no available ingredients
   - Should fail gracefully without errors

2. **Single Ingredient**:
   - Only one item available for recipe
   - Should select it normally

3. **Identical Priority Items**:
   - Multiple items with same rot/damage/value
   - Should fall back to distance sorting

4. **Extremely Large Ingredient Lists**:
   - Spawn 200+ items of same type
   - Should respect max items limit if set

5. **Forbidden/Reserved Items**:
   - Forbid some ingredients
   - Reserve some ingredients
   - Should respect restrictions

**Expected Results**:
- No crashes or errors in any scenario
- Graceful fallback behavior
- Appropriate debug logging

## Performance Testing

### Test 5: Performance Under Load
**Objective**: Verify performance with large colonies

**Setup**:
1. Large map (300x300)
2. Many colonists (10+)
3. Multiple production buildings
4. Thousands of items scattered

**Test Steps**:
1. Enable performance optimizations
2. Set reasonable max items limit (100-500)
3. Queue multiple bills simultaneously
4. Monitor:
   - Frame rate during bill processing
   - Log for performance warnings
   - Game responsiveness

**Expected Results**:
- No significant FPS drops
- Reasonable processing times
- Cache system working (fewer repeated calculations)

## Compatibility Testing

### Test 6: Mod Compatibility
**Objective**: Test with common mods

**Test Mods** (if available):
- VGP (Vegetable Garden Project)
- Industrial Rollers
- Common Sense
- While You're Up
- Pick Up And Haul

**Test Steps**:
1. Load LFO with other mods
2. Test bill processing with modded workbenches
3. Test with modded ingredients
4. Check for conflicts or errors

**Expected Results**:
- No mod conflicts
- LFO works with modded content
- Compatibility mode settings function properly

### Test 7: Save Game Compatibility
**Objective**: Verify safe addition/removal

**Test Steps**:
1. **Adding to Existing Save**:
   - Load save without LFO
   - Save and exit
   - Add LFO mod
   - Load save
   - Verify functionality

2. **Removing from Save**:
   - Save with LFO active
   - Remove mod
   - Load save
   - Verify no errors

**Expected Results**:
- Safe to add to existing saves
- Safe to remove from saves
- No save corruption

## Error Handling Testing

### Test 8: Error Recovery
**Objective**: Test fallback mechanisms

**Test Scenarios**:
1. **Simulated Errors**:
   - Modify settings to extreme values
   - Test with corrupted ingredient lists (if possible)

2. **Resource Exhaustion**:
   - Very large ingredient lists
   - Memory pressure scenarios

**Test Steps**:
1. Enable fallback to vanilla sorting
2. Trigger error conditions
3. Verify fallback behavior
4. Check error logging

**Expected Results**:
- Graceful fallback to vanilla sorting
- Appropriate error messages
- No game crashes

## Debug & Logging Testing

### Test 9: Debug Features
**Objective**: Validate debug and logging systems

**Test Steps**:
1. Enable debug mode
2. Enable detailed debug messages
3. Process various bills
4. Review log output

**Expected Debug Info**:
- LFO score calculations
- Item selection reasoning
- Performance metrics
- Error conditions

**Expected Results**:
- Clear, useful debug information
- No spam or excessive logging
- Debug mode can be toggled on/off

## User Experience Testing

### Test 10: Settings UI/UX
**Objective**: Evaluate user interface

**Test Areas**:
1. **Settings Navigation**:
   - Scroll view functionality
   - Category organization
   - Setting descriptions

2. **Value Input**:
   - Slider responsiveness
   - Valid range enforcement
   - Reset to defaults function

3. **Visual Feedback**:
   - Tooltips display correctly
   - Settings changes take effect immediately

**Expected Results**:
- Intuitive settings layout
- Responsive controls
- Clear documentation in tooltips

## Acceptance Criteria

### Must Pass (Critical)
- [ ] LFO prioritizes rotting items over fresh items
- [ ] LFO prioritizes damaged items over undamaged items
- [ ] Settings save and load correctly
- [ ] No crashes during normal operation
- [ ] Compatible with vanilla saves

### Should Pass (Important)
- [ ] All recipe types work with LFO
- [ ] Performance acceptable on large maps
- [ ] Debug logging provides useful information
- [ ] Settings UI is user-friendly

### Could Pass (Nice-to-Have)
- [ ] Works with popular mods
- [ ] Advanced settings provide fine control
- [ ] Tooltips enhance user understanding

## Test Execution Checklist

### Before Testing
- [ ] Clean RimWorld installation
- [ ] Latest LFO mod version
- [ ] Test save games prepared
- [ ] Dev mode enabled for testing tools

### During Testing
- [ ] Document all issues found
- [ ] Record steps to reproduce problems
- [ ] Note performance observations
- [ ] Capture relevant log entries

### After Testing
- [ ] Summarize test results
- [ ] Prioritize any issues found
- [ ] Recommend improvements
- [ ] Update documentation

## Common Test Commands

### Dev Console Commands for Testing
```
# Spawn test items
~c meat_human 50

# Damage items (target first, then use)
~c weapon_knife
# Right-click → Debug → Damage to 50%

# Speed up time
~c silver 1000
# Research faster time acceleration

# Force rot
# Let time pass or use dev tools to advance rot

# Check item properties
# Mouse over items to see HP, rot status in dev mode
```

### Debug Log Monitoring
Look for these LFO log entries:
- `[LFO] Harmony patches applied successfully`
- `[LFO] Applying LFO sorting to X ingredients`
- `[LFO] Score for ItemName: Total=X.XX`
- `[LFO] Sorted X ingredients. Top 3: ...`

## Reporting Issues

When reporting bugs, include:
1. **Steps to reproduce**
2. **Expected vs actual behavior**
3. **Relevant log entries**
4. **Mod list and load order**
5. **Save file (if applicable)**
6. **Screenshots/videos**

---

*This testing plan ensures comprehensive validation of LFO functionality across all major use cases and edge conditions.*
