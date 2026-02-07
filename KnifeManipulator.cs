using BepInEx;
using KaplowieMODS.KnifeDamageMod;
using KnifeDamageMod;
using SubnauticaModManager;
using BepInEx.Logging;
using HarmonyLib;

namespace KnifeDamageMod
    
{
    // this is connected to bepmang
    [BepInPlugin(BPM.GUID, BPM.MODNAME, BPM.VERSION)]

    public class KnifeManipulator : BaseUnityPlugin
    {
        private static readonly Harmony Harmony = new Harmony(BPM.GUID);

        public static ManualLogSource Log;

        private void Awake()
        {
            Harmony.PatchAll();
            Logger.LogInfo(BPM.MODNAME + " " + BPM.VERSION + " " + "SUCCESSFULLY LOADED KKM");
            Log = Logger;


        }

    }
}
