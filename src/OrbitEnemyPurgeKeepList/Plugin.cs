using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace OrbitEnemyPurgeKeepList
{
    [BepInDependency("Militus.HungToDry", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        private static Harmony harmony;

        internal static ManualLogSource Log { get; private set; }

        internal static PluginConfig Cfg { get; private set; }

        private void Awake()
        {
            Log = Logger;
            Cfg = new PluginConfig(Config);
            HungToDryBridge.Init(Logger);
            Logger.LogInfo($"{MyPluginInfo.PLUGIN_NAME} {MyPluginInfo.PLUGIN_VERSION} loaded");
            // Touching a real game type keeps the Assembly-CSharp reference in the built DLL.
            Logger.LogInfo($"Target game assembly: {typeof(StartOfRound).Assembly.GetName().Name}");

            harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
            harmony.PatchAll(typeof(Plugin).Assembly);
        }
    }
}
