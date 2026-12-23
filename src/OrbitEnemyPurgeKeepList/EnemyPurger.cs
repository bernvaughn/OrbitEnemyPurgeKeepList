using System;
using System.Collections.Generic;
using GameNetcodeStuff;
using Unity.Netcode;
using UnityEngine;
using Object = UnityEngine.Object;

namespace OrbitEnemyPurgeKeepList
{
    internal static class EnemyPurger
    {
        private static bool running;

        private sealed class Stats
        {
            public int Purged;
            public int LeftForHost;
            public int Strays;
            public int KeptParts;
            public int KeptNests;
        }

        internal static void Purge(string trigger)
        {
            if (running)
            {
                return;
            }

            running = true;
            try
            {
                PurgeInner(trigger);
            }
            catch (Exception e)
            {
                Plugin.Log?.LogError($"Purge ({trigger}) failed: {e}");
            }
            finally
            {
                running = false;
            }
        }

        private static void PurgeInner(string trigger)
        {
            var nm = NetworkManager.Singleton;
            var isHost = nm != null && nm.IsServer;
            var keep = Plugin.Cfg.Keep;
            var details = Plugin.Cfg.LogSweepDetails.Value;
            var verbose = Plugin.Cfg.LogPurgedEnemies.Value || details;
            var stats = new Stats();
            var keptEnemies = new List<EnemyAI>();
            var purgedEnemies = new HashSet<EnemyAI>();
            var seenTypes = new HashSet<EnemyType>();

            var enemies = Object.FindObjectsByType<EnemyAI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var enemy in enemies)
            {
                try
                {
                    if (enemy == null)
                    {
                        continue;
                    }

                    var typeName = enemy.enemyType != null ? enemy.enemyType.enemyName : null;
                    var objName = enemy.gameObject.name;
                    if (enemy.enemyType != null)
                    {
                        seenTypes.Add(enemy.enemyType);
                    }

                    var parents = ParentNames(enemy.transform);
                    var match = KeepRule.FindMatch(keep, objName, typeName, parents);
                    if (match != null)
                    {
                        keptEnemies.Add(enemy);
                        if (verbose)
                        {
                            Plugin.Log.LogInfo($"[{trigger}] kept enemy: enemyName='{typeName}' objectName='{objName}'");
                        }

                        LogDetail(details, trigger, enemy, objName, typeName, parents, enemy.thisNetworkObject, SweepDecision.KeptByList, match);
                        continue;
                    }

                    if (IsProtected(enemy.gameObject))
                    {
                        keptEnemies.Add(enemy);
                        LogDetail(details, trigger, enemy, objName, typeName, parents, enemy.thisNetworkObject, SweepDecision.Protected, null);
                        continue;
                    }

                    var enemyNo = enemy.thisNetworkObject != null ? enemy.thisNetworkObject : enemy.GetComponent<NetworkObject>();
                    var wasSpawned = enemyNo != null && enemyNo.IsSpawned;
                    if (isHost || !wasSpawned)
                    {
                        HeldPlayerReleaser.CancelEnemyHold(enemy, trigger);
                    }

                    DetachProtectedChildren(enemy.transform, trigger);
                    var action = Remove(enemy.gameObject, enemy.thisNetworkObject, isHost);
                    if (action == null)
                    {
                        // Spawned network object on a client: the host decides. Treat as kept for local state.
                        stats.LeftForHost++;
                        keptEnemies.Add(enemy);
                    }
                    else
                    {
                        stats.Purged++;
                        purgedEnemies.Add(enemy);
                    }

                    if (verbose)
                    {
                        Plugin.Log.LogInfo($"[{trigger}] {(action ?? "left for host")} enemy: enemyName='{typeName}' objectName='{objName}'");
                    }

                    LogDetailRaw(details, trigger, "EnemyAI", objName, typeName, parents, wasSpawned, true, action == null ? SweepDecision.LeftForHost : SweepDecision.Purged, null);
                }
                catch (Exception e)
                {
                    Plugin.Log.LogError($"[{trigger}] error on enemy: {e}");
                }
            }

            var keptTypes = new HashSet<EnemyType>();
            foreach (var k in keptEnemies)
            {
                if (k != null && k.enemyType != null)
                {
                    keptTypes.Add(k.enemyType);
                }
            }

            SweepColliders(trigger, isHost, keep, purgedEnemies, stats, verbose, details);
            SweepNests(trigger, isHost, keep, keptTypes, stats, verbose, details);
            RebuildRoundManager(keptEnemies, seenTypes);

            if (verbose)
            {
                Plugin.Log.LogInfo($"[{trigger}] sweep done ({(isHost ? "host" : "client")}): kept {keptEnemies.Count}, kept parts {stats.KeptParts}, kept nests {stats.KeptNests}, purged {stats.Purged}, left for host {stats.LeftForHost}, strays {stats.Strays}");
            }
        }

        /// <summary>Names of all parents, scene root first. Excludes the object itself.</summary>
        private static List<string> ParentNames(Transform t)
        {
            var names = new List<string>();
            for (var p = t.parent; p != null; p = p.parent)
            {
                names.Add(p.gameObject.name);
            }

            names.Reverse();
            return names;
        }

        private static void LogDetail(bool details, string trigger, Component c, string objName, string enemyName, List<string> parents, NetworkObject known, SweepDecision decision, string match)
        {
            if (!details)
            {
                return;
            }

            var no = known != null ? known : c.GetComponent<NetworkObject>();
            LogDetailRaw(details, trigger, c.GetType().Name, objName, enemyName, parents, no != null && no.IsSpawned, c.gameObject.activeInHierarchy, decision, match);
        }

        private static void LogDetailRaw(bool details, string trigger, string type, string objName, string enemyName, List<string> parents, bool spawned, bool active, SweepDecision decision, string match)
        {
            if (!details)
            {
                return;
            }

            var matched = match != null ? $" (matched '{match}')" : string.Empty;
            Plugin.Log.LogInfo($"[{trigger}] found {type}: object='{objName}' enemy='{enemyName}' parents='{string.Join(" > ", parents)}' spawned={spawned} active={active} decision={decision}{matched}");
        }

        /// <summary>Players, dead bodies and items are never removed.</summary>
        private static bool IsProtected(GameObject go)
        {
            return go.GetComponent<PlayerControllerB>() != null
                || go.GetComponent<DeadBodyInfo>() != null
                || go.GetComponent<GrabbableObject>() != null;
        }

        private static void DetachProtectedChildren(Transform root, string trigger)
        {
            var children = new List<Transform>();
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t != root)
                {
                    children.Add(t);
                }
            }

            foreach (var t in children)
            {
                try
                {
                    if (t != null && IsProtected(t.gameObject))
                    {
                        t.SetParent(null, true);
                        Plugin.Log.LogInfo($"[{trigger}] detached '{t.gameObject.name}' from '{root.name}'");
                    }
                }
                catch (Exception e)
                {
                    Plugin.Log.LogError($"[{trigger}] detach failed: {e}");
                }
            }
        }

        /// <summary>Returns the action taken, or null when nothing was done (client, spawned).</summary>
        private static string Remove(GameObject go, NetworkObject known, bool isHost)
        {
            if (IsProtected(go))
            {
                return null;
            }

            var no = known != null ? known : go.GetComponent<NetworkObject>();
            if (no != null && no.IsSpawned)
            {
                if (!isHost)
                {
                    return null;
                }

                no.Despawn(true);
                return "despawned";
            }

            Object.Destroy(go);
            return "destroyed";
        }

        private static void SweepColliders(string trigger, bool isHost, KeepList keep, HashSet<EnemyAI> purged, Stats stats, bool verbose, bool details)
        {
            var parts = Object.FindObjectsByType<EnemyAICollisionDetect>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var part in parts)
            {
                try
                {
                    if (part == null)
                    {
                        continue;
                    }

                    var owner = part.mainScript;
                    var name = part.gameObject.name;
                    var enemyName = owner != null && owner.enemyType != null ? owner.enemyType.enemyName : null;
                    var parents = ParentNames(part.transform);
                    var no = part.GetComponent<NetworkObject>();

                    // Rule: never remove a part whose owner is a living enemy that this sweep did not purge
                    // (kept by list, left for host, or not matched). The part dies with its owner.
                    if (owner != null && !purged.Contains(owner))
                    {
                        LogDetail(details, trigger, part, name, enemyName, parents, no, SweepDecision.KeptOwnerLives, null);
                        continue;
                    }

                    // A part with no owner, or with a purged owner, is removed unless the keep list matches.
                    var match = KeepRule.FindMatch(keep, name, enemyName, parents);
                    if (match != null)
                    {
                        stats.KeptParts++;
                        LogDetail(details, trigger, part, name, enemyName, parents, no, SweepDecision.KeptByList, match);
                        continue;
                    }

                    if (owner != null && part.transform.IsChildOf(owner.transform))
                    {
                        LogDetail(details, trigger, part, name, enemyName, parents, no, SweepDecision.GoesWithOwner, null);
                        continue; // goes away with its owner
                    }

                    var wasSpawned = no != null && no.IsSpawned;
                    var action = Remove(part.gameObject, no, isHost);
                    if (action != null)
                    {
                        stats.Strays++;
                        if (verbose)
                        {
                            Plugin.Log.LogInfo($"[{trigger}] {action} stray collider: objectName='{name}'");
                        }
                    }

                    LogDetailRaw(details, trigger, nameof(EnemyAICollisionDetect), name, enemyName, parents, wasSpawned, true, RemoveDecision(part.gameObject, action), null);
                }
                catch (Exception e)
                {
                    Plugin.Log.LogError($"[{trigger}] error on enemy collider: {e}");
                }
            }
        }

        private static SweepDecision RemoveDecision(GameObject go, string action)
        {
            if (action != null)
            {
                return SweepDecision.Purged;
            }

            return IsProtected(go) ? SweepDecision.Protected : SweepDecision.LeftForHost;
        }

        private static void SweepNests(string trigger, bool isHost, KeepList keep, HashSet<EnemyType> keptTypes, Stats stats, bool verbose, bool details)
        {
            var nests = Object.FindObjectsByType<EnemyAINestSpawnObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var nest in nests)
            {
                try
                {
                    if (nest == null)
                    {
                        continue;
                    }

                    var type = nest.enemyType;
                    var typeName = type != null ? type.enemyName : null;
                    var name = nest.gameObject.name;
                    var parents = ParentNames(nest.transform);
                    var nestNo = nest.GetComponent<NetworkObject>();
                    var match = KeepRule.FindMatch(keep, name, typeName, parents);
                    if (match != null || (type != null && keptTypes.Contains(type)))
                    {
                        stats.KeptNests++;
                        LogDetail(details, trigger, nest, name, typeName, parents, nestNo, SweepDecision.KeptByList, match ?? typeName);
                        continue;
                    }

                    var wasSpawned = nestNo != null && nestNo.IsSpawned;
                    var action = Remove(nest.gameObject, nestNo, isHost);
                    if (action != null)
                    {
                        stats.Strays++;
                        if (verbose)
                        {
                            Plugin.Log.LogInfo($"[{trigger}] {action} nest: enemyName='{typeName}' objectName='{name}'");
                        }
                    }

                    LogDetailRaw(details, trigger, nameof(EnemyAINestSpawnObject), name, typeName, parents, wasSpawned, true, RemoveDecision(nest.gameObject, action), null);
                }
                catch (Exception e)
                {
                    Plugin.Log.LogError($"[{trigger}] error on nest object: {e}");
                }
            }
        }

        private static void RebuildRoundManager(List<EnemyAI> kept, HashSet<EnemyType> seenTypes)
        {
            var rm = RoundManager.Instance;
            if (rm == null)
            {
                return;
            }

            var keptSet = new HashSet<EnemyAI>();
            foreach (var k in kept)
            {
                if (k != null)
                {
                    keptSet.Add(k);
                }
            }

            // SpawnedEnemies: existing kept entries in order, then kept ones missing from it.
            var rebuilt = new List<EnemyAI>();
            var added = new HashSet<EnemyAI>();
            if (rm.SpawnedEnemies != null)
            {
                foreach (var e in rm.SpawnedEnemies)
                {
                    if (e != null && keptSet.Contains(e) && added.Add(e))
                    {
                        rebuilt.Add(e);
                    }
                }
            }

            foreach (var k in keptSet)
            {
                if (added.Add(k))
                {
                    rebuilt.Add(k);
                }
            }

            rm.SpawnedEnemies = rebuilt;

            if (rm.enemyNestSpawnObjects != null)
            {
                rm.enemyNestSpawnObjects.RemoveAll(n => n == null);
            }

            float inside = 0, insideAll = 0, outside = 0, outsideAll = 0, day = 0, dayAll = 0, weed = 0;
            var perType = new Dictionary<EnemyType, int>();
            foreach (var k in keptSet)
            {
                var t = k.enemyType;
                if (t == null)
                {
                    continue;
                }

                perType.TryGetValue(t, out var c);
                perType[t] = c + 1;
                var power = t.PowerLevel;
                var alive = !k.isEnemyDead;
                if (t.spawnFromWeeds)
                {
                    if (alive)
                    {
                        weed += power;
                    }
                }
                else if (t.isDaytimeEnemy)
                {
                    dayAll += power;
                    if (alive)
                    {
                        day += power;
                    }
                }
                else if (t.isOutsideEnemy)
                {
                    outsideAll += power;
                    if (alive)
                    {
                        outside += power;
                    }
                }
                else
                {
                    insideAll += power;
                    if (alive)
                    {
                        inside += power;
                    }
                }
            }

            rm.currentEnemyPower = inside;
            rm.currentEnemyPowerNoDeaths = insideAll;
            rm.currentOutsideEnemyPower = outside;
            rm.currentOutsideEnemyPowerNoDeaths = outsideAll;
            rm.currentDaytimeEnemyPower = day;
            rm.currentDaytimeEnemyPowerNoDeaths = dayAll;
            rm.currentWeedEnemyPower = weed;
            rm.numberOfEnemiesInScene = keptSet.Count;

            foreach (var t in seenTypes)
            {
                perType.TryGetValue(t, out var c);
                t.numberSpawned = c;
            }
        }
    }
}
