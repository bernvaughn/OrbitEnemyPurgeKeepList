using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Bootstrap;
using BepInEx.Logging;
using GameNetcodeStuff;

namespace OrbitEnemyPurgeKeepList
{
    /// <summary>
    /// Calls the public HungToDryAPI by reflection. No compile reference, so the mod loads without Hung to Dry.
    /// </summary>
    internal static class HungToDryBridge
    {
        internal const string Guid = "Militus.HungToDry";
        private const string ApiTypeName = "HungToDry.HungToDryAPI";

        private static ManualLogSource log;
        private static MethodInfo isWrapped;
        private static MethodInfo isHung;
        private static MethodInfo isBuried;
        private static MethodInfo isDormant;
        private static MethodInfo cutDown;
        private static bool warnedMissing;

        internal static bool Ready { get; private set; }

        internal static void Init(ManualLogSource logger)
        {
            log = logger;
            try
            {
                if (!Chainloader.PluginInfos.TryGetValue(Guid, out var info))
                {
                    log.LogInfo("Hung to Dry not installed; held-player release for it is off.");
                    return;
                }

                Type api = null;
                if (info.Instance != null)
                {
                    api = info.Instance.GetType().Assembly.GetType(ApiTypeName);
                }

                if (api == null)
                {
                    foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        api = asm.GetType(ApiTypeName, false);
                        if (api != null)
                        {
                            break;
                        }
                    }
                }

                if (api == null)
                {
                    log.LogWarning($"Hung to Dry found but type {ApiTypeName} is missing; release skipped.");
                    return;
                }

                isWrapped = Find(api, "IsWrapped");
                isHung = Find(api, "IsHung");
                isBuried = Find(api, "IsBuried");
                isDormant = Find(api, "IsDormant");
                cutDown = Find(api, "CutDown");

                var missing = new List<string>();
                if (isWrapped == null) { missing.Add("IsWrapped"); }
                if (isHung == null) { missing.Add("IsHung"); }
                if (isBuried == null) { missing.Add("IsBuried"); }
                if (isDormant == null) { missing.Add("IsDormant"); }
                if (cutDown == null) { missing.Add("CutDown"); }

                if (cutDown == null || missing.Count == 4)
                {
                    log.LogWarning($"Hung to Dry found but its API lacks {string.Join(", ", missing)}; release skipped.");
                    return;
                }

                Ready = true;
                if (missing.Count > 0)
                {
                    log.LogWarning($"Hung to Dry API lacks {string.Join(", ", missing)}; those states are not checked.");
                }

                log.LogInfo($"Hung to Dry found, API version {ReadVersion(api)}, release ready.");
            }
            catch (Exception e)
            {
                Ready = false;
                log?.LogError($"Hung to Dry detection failed; release skipped: {Unwrap(e)}");
            }
        }

        internal static HeldState GetState(PlayerControllerB player)
        {
            var state = HeldState.None;
            if (!Ready || player == null)
            {
                return state;
            }

            if (Check(isWrapped, player)) { state |= HeldState.Wrapped; }
            if (Check(isHung, player)) { state |= HeldState.Hung; }
            if (Check(isBuried, player)) { state |= HeldState.Buried; }
            if (Check(isDormant, player)) { state |= HeldState.Dormant; }
            return state;
        }

        internal static bool CutDown(PlayerControllerB player)
        {
            if (!Ready || player == null)
            {
                return false;
            }

            if (cutDown == null)
            {
                WarnMissing("CutDown");
                return false;
            }

            try
            {
                return cutDown.Invoke(null, new object[] { player }) is bool b && b;
            }
            catch (Exception e)
            {
                log?.LogError($"Hung to Dry CutDown failed: {Unwrap(e)}");
                return false;
            }
        }

        private static bool Check(MethodInfo method, PlayerControllerB player)
        {
            if (method == null)
            {
                return false;
            }

            try
            {
                return method.Invoke(null, new object[] { player }) is bool b && b;
            }
            catch (Exception e)
            {
                log?.LogError($"Hung to Dry {method.Name} failed: {Unwrap(e)}");
                return false;
            }
        }

        private static MethodInfo Find(Type api, string name)
        {
            return api.GetMethod(name, BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(PlayerControllerB) }, null);
        }

        private static string ReadVersion(Type api)
        {
            try
            {
                var flags = BindingFlags.Public | BindingFlags.Static;
                var prop = api.GetProperty("ApiVersion", flags);
                if (prop != null)
                {
                    return Convert.ToString(prop.GetValue(null, null));
                }

                var field = api.GetField("ApiVersion", flags);
                if (field != null)
                {
                    return Convert.ToString(field.GetValue(null));
                }
            }
            catch (Exception e)
            {
                log?.LogWarning($"Could not read Hung to Dry ApiVersion: {Unwrap(e)}");
            }

            return "unknown";
        }

        private static void WarnMissing(string member)
        {
            if (warnedMissing)
            {
                return;
            }

            warnedMissing = true;
            log?.LogWarning($"Hung to Dry API member {member} is missing; release skipped.");
        }

        private static Exception Unwrap(Exception e)
        {
            return e is TargetInvocationException t && t.InnerException != null ? t.InnerException : e;
        }
    }
}
