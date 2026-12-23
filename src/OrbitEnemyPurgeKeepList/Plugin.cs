using BepInEx;
using HarmonyLib;

namespace OrbitEnemyPurgeKeepList
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        private static Harmony harmony;

        private void Awake()
        {
            Logger.LogInfo($"{MyPluginInfo.PLUGIN_NAME} {MyPluginInfo.PLUGIN_VERSION} loaded");
            // Touching a real game type keeps the Assembly-CSharp reference in the built DLL.
            Logger.LogInfo($"Target game assembly: {typeof(StartOfRound).Assembly.GetName().Name}");

            harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
            harmony.PatchAll(typeof(Plugin).Assembly);
        }
    }
}
