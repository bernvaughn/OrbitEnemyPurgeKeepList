using System;
using System.Collections.Generic;

namespace OrbitEnemyPurgeKeepList
{
    /// <summary>Parsed keep list. Pure C#, no Unity types.</summary>
    public sealed class KeepList
    {
        /// <summary>
        /// Default keep list: the Hung to Dry jumping spider, the bunker spider, the loot bug and the Business Goo from Goo'd for Business.
        /// Each creature has its enemy name and its object name.
        /// </summary>
        public const string DefaultCsv = "Jumping Spider, HungToDryJumpingSpider, Bunker Spider, SandSpider, Hoarding bug, HoarderBug, Business Goo, GoodForBusiness_Goo";

        private const string CloneSuffix = "(Clone)";

        private readonly HashSet<string> names;

        private KeepList(HashSet<string> names)
        {
            this.names = names;
        }

        public bool IsEmpty => names.Count == 0;

        public int Count => names.Count;

        /// <summary>Trim, drop one trailing "(Clone)", trim again. Null gives "".</summary>
        public static string Normalize(string value)
        {
            if (value == null)
            {
                return string.Empty;
            }

            var s = value.Trim();
            if (s.EndsWith(CloneSuffix, StringComparison.OrdinalIgnoreCase))
            {
                s = s.Substring(0, s.Length - CloneSuffix.Length).Trim();
            }

            return s;
        }

        public static KeepList Parse(string csv)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (!string.IsNullOrWhiteSpace(csv))
            {
                foreach (var part in csv.Split(','))
                {
                    var n = Normalize(part);
                    if (n.Length > 0)
                    {
                        set.Add(n);
                    }
                }
            }

            return new KeepList(set);
        }

        public bool Contains(string name)
        {
            var n = Normalize(name);
            return n.Length > 0 && names.Contains(n);
        }

        /// <summary>True when either name is on the list.</summary>
        public bool Matches(string enemyName, string objectName)
        {
            return Contains(enemyName) || Contains(objectName);
        }
    }
}
