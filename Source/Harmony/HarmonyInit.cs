using System;
using System.Collections.Generic;
using HarmonyLib;
using Verse;

namespace LFO.Harmony
{
    /// <summary>
    /// Main Harmony initialization class for the LFO mod
    /// </summary>
    [StaticConstructorOnStartup]
    public static class HarmonyInit
    {
        static HarmonyInit()
        {
            try
            {
                var harmony = new HarmonyLib.Harmony("LFO.ProgrammerLily.com");
                
                Log.Message("[LFO] Starting Harmony patch process...");
                
                // Get all patch methods before applying
                var assembly = System.Reflection.Assembly.GetExecutingAssembly();
                var types = assembly.GetTypes();
                var patchClasses = new List<Type>();
                
                foreach (var type in types)
                {
                    if (type.GetCustomAttributes(typeof(HarmonyPatch), false).Length > 0)
                    {
                        patchClasses.Add(type);
                        Log.Message($"[LFO] Found patch class: {type.Name}");
                    }
                    
                    // Also check for methods with HarmonyPatch
                    var methods = type.GetMethods(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
                    foreach (var method in methods)
                    {
                        if (method.GetCustomAttributes(typeof(HarmonyPatch), false).Length > 0)
                        {
                            Log.Message($"[LFO] Found patch method: {type.Name}.{method.Name}");
                        }
                    }
                }
                
                Log.Message($"[LFO] Found {patchClasses.Count} patch classes total");
                
                harmony.PatchAll();
                
                Log.Message("[LFO] Harmony patches applied successfully.");
                
                if (LFOModSettings.debugMode)
                {
                    Log.Message("[LFO] Debug mode is enabled.");
                }
            }
            catch (Exception ex)
            {
                Log.Error($"[LFO] Failed to apply Harmony patches: {ex}");
            }
        }
    }
}
