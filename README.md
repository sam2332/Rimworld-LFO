# Lasting First Out (LFO) Mod

## Overview
The Lasting First Out (LFO) mod revolutionizes resource management in RimWorld by intelligently prioritizing perishable, damaged, or low-value items for consumption and processing. No more watching valuable items rot while fresh ones are used!

## Key Features

### 🧠 Smart Prioritization
- **Rotting items first** - Items closer to spoiling are selected before fresh ones
- **Damaged items prioritized** - Lower durability items used before pristine ones  
- **Value-conscious selection** - Cheaper items consumed before expensive ones
- **Distance optimization** - Closer items still get preference for efficiency
- **Stack management** - Small stacks prioritized to reduce clutter

### ⚙️ Production Bills (Current Implementation)
- All production bills now use LFO prioritization for ingredient selection
- Works with cooking, crafting, smithing, medicine production, and more
- Configurable per work type - enable/disable specific bill types
- Compatible with both mixed and non-mixed ingredient recipes

### 🛠️ Comprehensive Settings
- **Global Toggle** - Enable/disable LFO system entirely
- **Per-System Controls** - Fine-tune which work types use LFO
- **Weight Adjustment** - Customize how much each factor matters:
  - Rot Progress Weight (Default: 3.0)
  - Hit Points Weight (Default: 2.0) 
  - Market Value Weight (Default: 1.0)
  - Distance Weight (Default: 0.5)
  - Stack Size Weight (Default: 0.25)
- **Performance Settings** - Optimize for large colonies
- **Compatibility Options** - Play nice with other mods
- **Debug Tools** - Detailed logging and troubleshooting

### 🎯 How It Works
LFO calculates a priority score for each item using this formula:
```
Priority = (RotProgress × 3.0) + (DamagePercent × 2.0) + (1/MarketValue × 1.0) + (1/Distance × 0.5) + (1/StackSize × 0.25)
```

Higher scores mean higher priority for selection. You can adjust all the weights in the mod settings!

## Installation

1. Download the mod from the Steam Workshop or GitHub
2. Place in your RimWorld Mods folder
3. Enable in the mod list (load after core game)
4. Configure settings as desired

## Settings Access

Find the mod settings under:
**Options → Mod Settings → Lasting First Out (LFO)**

The settings panel includes a scroll view with organized sections for easy navigation.

## Current Status

**✅ IMPLEMENTED: Production Bills**
- All production workbenches use LFO ingredient selection
- Comprehensive settings system
- Performance optimizations
- Mod compatibility features

**🚧 COMING SOON:**
- Smelting & Destruction prioritization
- Butchering job prioritization  
- Hauling job prioritization

## Compatibility

- **RimWorld Version**: 1.6
- **Mod Compatibility**: High - designed to work alongside other mods
- **Performance**: Optimized with caching and configurable limits
- **Save Games**: Safe to add/remove from existing saves

## Troubleshooting

1. **Enable Debug Mode** in settings for detailed logging
2. **Check the log** for LFO messages if issues occur
3. **Fallback Mode** automatically uses vanilla sorting if errors occur
4. **Disable for Modded Workbenches** if compatibility issues arise

## Technical Details

- Uses Harmony patches to modify ingredient selection
- Non-destructive - doesn't break vanilla functionality
- Extensive error handling and fallback mechanisms
- Performance optimizations for large colonies

## Credits

- **Author**: ProgrammerLily
- **Framework**: Harmony for non-destructive patching
- **Inspiration**: Community requests for better resource management

## Support

- **Issues**: Report on GitHub or Steam Workshop
- **Suggestions**: Always welcome for future features
- **Debug**: Enable debug mode and include logs with reports

---

*Make every ingredient count - use the worst first!*
