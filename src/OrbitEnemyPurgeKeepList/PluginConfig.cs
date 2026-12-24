using BepInEx.Configuration;

namespace OrbitEnemyPurgeKeepList
{
    internal sealed class PluginConfig
    {
        private readonly ConfigEntry<string> keepList;
        private string lastRaw;
        private KeepList parsed = KeepList.Parse(string.Empty);

        public PluginConfig(ConfigFile file)
        {
            EnablePurgeOnShipLeave = file.Bind("General", "EnablePurgeOnShipLeave", true,
                "Purge leftover enemies when the end-of-round report shows and when the ship becomes ready to land.");
            EnablePreLandingSweep = file.Bind("General", "EnablePreLandingSweep", true,
                "Purge once more when the lever is pulled to land.");
            keepList = file.Bind("General", "KeepList", KeepList.DefaultCsv,
                "Comma-separated enemy names to keep. The default keeps the Hung to Dry jumping spider, the bunker spider, the loot bug and the Business Goo from Goo'd for Business. Leave it empty to purge every enemy. Matches enemyType.enemyName, the GameObject name, or the GameObject name of any parent, ignoring case, spaces and a trailing (Clone).");
            ReleaseHeldPlayers = file.Bind("General", "ReleaseHeldPlayers", true,
                "Before an orbit sweep, free players held by Hung to Dry (wrapped, hung, buried, dormant) and by a purged enemy's base-game hold. Host only. Never during a round.");
            LogPurgedEnemies = file.Bind("General", "LogPurgedEnemies", true,
                "Log each sweep with its trigger, and each enemy purged or kept, with both of its names.");
            LogSweepDetails = file.Bind("General", "LogSweepDetails", false,
                "Log every enemy, enemy part and nest each sweep finds, with its names, parent names, network state and the decision. Use it to find keep-list names.");
        }

        public ConfigEntry<bool> ReleaseHeldPlayers { get; }

        public ConfigEntry<bool> LogSweepDetails { get; }

        public ConfigEntry<bool> EnablePurgeOnShipLeave { get; }

        public ConfigEntry<bool> EnablePreLandingSweep { get; }

        public ConfigEntry<bool> LogPurgedEnemies { get; }

        /// <summary>Current keep list. Re-parsed when the config value changes.</summary>
        public KeepList Keep
        {
            get
            {
                var raw = keepList.Value;
                if (!ReferenceEquals(raw, lastRaw) && raw != lastRaw)
                {
                    lastRaw = raw;
                    parsed = KeepList.Parse(raw);
                }

                return parsed;
            }
        }
    }
}
