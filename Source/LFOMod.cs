using System;
using UnityEngine;
using Verse;
using RimWorld;

namespace LFO
{
    /// <summary>
    /// Main mod class for Lasting First Out (LFO) - handles mod lifecycle and settings
    /// </summary>
    public class LFOMod : Mod
    {
        public static LFOModSettings Settings;

        public LFOMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<LFOModSettings>();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            LFOModSettings.DoSettingsWindowContents(inRect);
            base.DoSettingsWindowContents(inRect);
        }

        public override string SettingsCategory()
        {
            return "LFO_SettingsCategory".Translate();
        }
    }
}
