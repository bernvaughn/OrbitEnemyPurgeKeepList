using System;
using GameNetcodeStuff;
using Unity.Netcode;

namespace OrbitEnemyPurgeKeepList
{
    internal static class HeldPlayerReleaser
    {
        private static bool InOrbit()
        {
            var sor = StartOfRound.Instance;
            return sor != null && !sor.shipHasLanded;
        }

        private static bool IsHost()
        {
            var nm = NetworkManager.Singleton;
            return nm != null && nm.IsServer;
        }

        /// <summary>Frees held players through Hung to Dry's API. Host only, orbit triggers only.</summary>
        internal static void ReleaseAll(string trigger)
        {
            try
            {
                var cfg = Plugin.Cfg;
                if (cfg == null || !HungToDryBridge.Ready || !IsHost())
                {
                    return;
                }

                var inOrbit = InOrbit();
                var on = cfg.ReleaseHeldPlayers.Value;
                var players = StartOfRound.Instance.allPlayerScripts;
                if (players == null)
                {
                    return;
                }

                foreach (var player in players)
                {
                    try
                    {
                        if (player == null)
                        {
                            continue;
                        }

                        var state = HungToDryBridge.GetState(player);
                        if (!ReleaseRule.ShouldRelease(trigger, inOrbit, on, state))
                        {
                            continue;
                        }

                        if (HungToDryBridge.CutDown(player))
                        {
                            Plugin.Log.LogInfo($"[{trigger}] released held player '{player.playerUsername}' (state={state})");
                        }
                        else
                        {
                            Plugin.Log.LogWarning($"[{trigger}] could not release held player '{player.playerUsername}' (state={state})");
                        }
                    }
                    catch (Exception e)
                    {
                        Plugin.Log.LogError($"[{trigger}] release failed for one player: {e}");
                    }
                }
            }
            catch (Exception e)
            {
                Plugin.Log?.LogError($"[{trigger}] release failed: {e}");
            }
        }

        /// <summary>Makes a purged enemy let go of a player it holds in a special animation.</summary>
        internal static void CancelEnemyHold(EnemyAI enemy, string trigger)
        {
            try
            {
                var cfg = Plugin.Cfg;
                if (cfg == null || enemy == null || !IsHost())
                {
                    return;
                }

                if (!ReleaseRule.ShouldCancelEnemyHold(trigger, InOrbit(), cfg.ReleaseHeldPlayers.Value))
                {
                    return;
                }

                PlayerControllerB held = enemy.inSpecialAnimationWithPlayer;
                if (held == null)
                {
                    return;
                }

                enemy.CancelSpecialAnimationWithPlayer();
                Plugin.Log.LogInfo($"[{trigger}] enemy '{enemy.gameObject.name}' let go of player '{held.playerUsername}'");
            }
            catch (Exception e)
            {
                Plugin.Log?.LogError($"[{trigger}] cancel hold failed: {e}");
            }
        }
    }
}
