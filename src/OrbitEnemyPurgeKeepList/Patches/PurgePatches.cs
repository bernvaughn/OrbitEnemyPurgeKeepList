using System;
using HarmonyLib;

namespace OrbitEnemyPurgeKeepList.Patches
{
    internal static class PurgePatches
    {
        internal static void Run(string trigger, bool preLanding)
        {
            try
            {
                var cfg = Plugin.Cfg;
                if (cfg == null)
                {
                    return;
                }

                HeldPlayerReleaser.ReleaseAll(trigger);
                var enabled = preLanding ? cfg.EnablePreLandingSweep.Value : cfg.EnablePurgeOnShipLeave.Value;
                if (enabled)
                {
                    EnemyPurger.Purge(trigger);
                }
            }
            catch (Exception e)
            {
                Plugin.Log?.LogError($"Purge ({trigger}) failed: {e}");
            }
        }
    }

    [HarmonyPatch(typeof(StartOfRound), nameof(StartOfRound.SwitchMapMonitorPurpose))]
    internal static class SwitchMapMonitorPurposePatch
    {
        [HarmonyPostfix]
        private static void Postfix(bool displayInfo)
        {
            if (displayInfo)
            {
                PurgePatches.Run(ReleaseRule.TriggerReport, false);
            }
        }
    }

    [HarmonyPatch(typeof(StartOfRound), nameof(StartOfRound.SetShipReadyToLand))]
    internal static class SetShipReadyToLandPatch
    {
        [HarmonyPostfix]
        private static void Postfix()
        {
            PurgePatches.Run(ReleaseRule.TriggerReadyToLand, false);
        }
    }

    [HarmonyPatch(typeof(StartOfRound), nameof(StartOfRound.StartGame))]
    internal static class StartGamePatch
    {
        [HarmonyPostfix]
        private static void Postfix()
        {
            PurgePatches.Run(ReleaseRule.TriggerPreLanding, true);
        }
    }
}
