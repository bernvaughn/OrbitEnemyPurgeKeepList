using System;

namespace OrbitEnemyPurgeKeepList
{
    [Flags]
    public enum HeldState
    {
        None = 0,
        Wrapped = 1,
        Hung = 2,
        Buried = 4,
        Dormant = 8,
    }

    /// <summary>Decides when a held player is released. No Unity or game types.</summary>
    public static class ReleaseRule
    {
        public const string TriggerReport = "SwitchMapMonitorPurpose";
        public const string TriggerReadyToLand = "SetShipReadyToLand";
        public const string TriggerPreLanding = "StartGame";

        public static bool IsOrbitTrigger(string trigger)
        {
            return trigger == TriggerReport || trigger == TriggerReadyToLand || trigger == TriggerPreLanding;
        }

        /// <summary>True only for an orbit trigger, in orbit, with the config on, and a held player.</summary>
        public static bool ShouldRelease(string trigger, bool inOrbit, bool configOn, HeldState state)
        {
            return configOn && inOrbit && IsOrbitTrigger(trigger) && state != HeldState.None;
        }

        /// <summary>True when a purged enemy must let go of its player first.</summary>
        public static bool ShouldCancelEnemyHold(string trigger, bool inOrbit, bool configOn)
        {
            return configOn && inOrbit && IsOrbitTrigger(trigger);
        }
    }
}
