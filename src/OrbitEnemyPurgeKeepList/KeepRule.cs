using System.Collections.Generic;

namespace OrbitEnemyPurgeKeepList
{
    /// <summary>What a sweep decided for one found object. No Unity types.</summary>
    public enum SweepDecision
    {
        KeptByList,
        KeptOwnerLives,
        Purged,
        LeftForHost,
        GoesWithOwner,
        Protected,
    }

    /// <summary>Keep decision by own name, enemy name and parent names. No Unity types.</summary>
    public static class KeepRule
    {
        /// <summary>
        /// Returns the first name that is on the keep list, or null.
        /// Order: own name, enemy name, then parent names.
        /// </summary>
        public static string FindMatch(KeepList keep, string objectName, string enemyName, IEnumerable<string> parentNames)
        {
            if (keep == null || keep.IsEmpty)
            {
                return null;
            }

            if (keep.Contains(objectName))
            {
                return objectName;
            }

            if (keep.Contains(enemyName))
            {
                return enemyName;
            }

            if (parentNames != null)
            {
                foreach (var parent in parentNames)
                {
                    if (keep.Contains(parent))
                    {
                        return parent;
                    }
                }
            }

            return null;
        }

        public static bool IsKept(KeepList keep, string objectName, string enemyName, IEnumerable<string> parentNames)
        {
            return FindMatch(keep, objectName, enemyName, parentNames) != null;
        }
    }
}
