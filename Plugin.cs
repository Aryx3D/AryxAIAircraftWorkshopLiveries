using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using NuclearOption.Networking;
using NuclearOption.SavedMission;
using System.Collections.Generic;
using UnityEngine;

namespace AryxBotWorkshopLiveries
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        internal static new ManualLogSource Logger;

        private void Awake()
        {
            // Plugin startup logic
            Logger = base.Logger;
            Logger.LogInfo($"Loaded Aryx Bot Workshop Liveries V{MyPluginInfo.PLUGIN_VERSION}. Starting patch process.");

            Harmony harmony = new Harmony("com.aryx.aiworkshopliveries");
            harmony.PatchAll();
        }
    }

    [HarmonyPatch(typeof(Airbase))]
    internal static class AryxAiWorkshopLiveryPatch
    {
        private static readonly List<(LiveryKey key, string label)> Options = new();

        [HarmonyPrefix]
        [HarmonyPatch(nameof(Airbase.TrySpawnAircraft), new[]{typeof(Player),typeof(AircraftDefinition),typeof(LiveryKey),typeof(Loadout),typeof(float)})]
        private static void TrySpawnAircraftPrefix(Airbase __instance, Player player, AircraftDefinition definition, ref LiveryKey livery, Loadout loadout, float fuelLevel)
        {
            //factionhq ai spawn passes null player.
            if (player != null)
                return;

            if (__instance == null || definition == null)
                return;

            if (livery.Type != LiveryKey.KeyType.Builtin)
                return;

            string factionName = __instance.CurrentHQ?.faction?.factionName;

            if (TryPickNewLivery(definition, factionName, out LiveryKey picked))
                livery = picked;
        }

        private static bool TryPickNewLivery(AircraftDefinition definition, string factionName, out LiveryKey picked)
        {
            picked = default;

            Options.Clear();

            LoadoutSelector.GetLiveryOptions(Options, definition, factionName, allowFactionLivery: true);

            if (Options.Count > 0)
            {
                int selectedIndex = Random.Range(0, Options.Count);
                picked = Options[selectedIndex].key;
                return true;
            }

            return false;
        }
    }
}
