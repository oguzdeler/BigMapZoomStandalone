using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace BigMapZoomStandalone
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public sealed class BigMapZoomStandalonePlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "com.nuclearoption.bigmapzoom.standalone";
        public const string PluginName = "Big Map Zoom Control";
        public const string PluginVersion = "1.0.1";

        internal static ConfigEntry<float> ZoomMultiplier;
        internal static ManualLogSource PluginLog;
        private Harmony _harmony;

        private void Awake()
        {
            PluginLog = Logger;
            ZoomMultiplier = Config.Bind(
                "Big Map Zoom",
                "Wheel Zoom Multiplier",
                3.0f,
                new ConfigDescription(
                    "Overall wheel-zoom speed multiplier. 1.0 = vanilla speed; higher values make each wheel notch zoom farther. " +
                    "Useful for oversized custom maps. Applies only while the full-screen map is open.",
                    new AcceptableValueRange<float>(1.0f, 200.0f)));

            try
            {
                _harmony = new Harmony(PluginGuid);
                _harmony.PatchAll(typeof(BigMapZoomMapPatch));
                Logger.LogInfo($"{PluginName} v{PluginVersion} loaded. Wheel zoom multiplier: {ZoomMultiplier.Value:0.0}x");
            }
            catch (Exception ex)
            {
                Logger.LogError("Could not patch DynamicMap.MapControls: " + ex);
            }
        }
    }

    [HarmonyPatch(typeof(DynamicMap), "MapControls")]
    internal static class BigMapZoomMapPatch
    {
        private static void Prefix(DynamicMap __instance, out float __state)
        {
            __state = float.NaN;
            if (__instance == null || !DynamicMap.mapMaximized)
                return;

            var setting = BigMapZoomStandalonePlugin.ZoomMultiplier;
            if (setting == null || setting.Value <= 1.0001f)
                return;

            if (Mathf.Abs(Input.mouseScrollDelta.y) < 0.001f)
                return;

            __state = __instance.GetZoomLevel();
        }

        private static void Postfix(DynamicMap __instance, float __state)
        {
            if (float.IsNaN(__state) || __instance == null)
                return;

            var setting = BigMapZoomStandalonePlugin.ZoomMultiplier;
            float multiplier = setting != null ? setting.Value : 3.0f;
            if (multiplier <= 1.0001f)
                return;

            float after = __instance.GetZoomLevel();
            float change = after - __state;
            if (Mathf.Abs(change) < 0.0001f)
                return;

            float boosted = __state + (change * multiplier);
            if (float.IsNaN(boosted) || float.IsInfinity(boosted))
                return;

            // Same map zoom bounds used by the game's mouse-wheel handler.
            __instance.SetZoomLevel(Mathf.Clamp(boosted, 1.0f, 40.0f));
        }
    }
}
