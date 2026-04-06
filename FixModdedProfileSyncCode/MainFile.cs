using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Saves;

namespace FixModdedProfileSync.FixModdedProfileSyncCode
{

    [HarmonyPatch(typeof(NGame))]
    public class FixModdedSync
    {
        [HarmonyReversePatch]
        [HarmonyPatch("LaunchMainMenu")]
        public static async Task OriginalLaunch(object original, bool skipLogo)
        {
        }

        public static async Task NewLaunch(object original, bool skipLogo)
        {
            await SaveManager.Instance.SyncCloudToLocal();
            SaveManager.Instance.InitProfileId();
            SaveManager.Instance.InitProgressData();
            SaveManager.Instance.InitPrefsData();
            await OriginalLaunch(original, skipLogo);
        }

        [HarmonyPrefix]
        [HarmonyPatch("LaunchMainMenu")]
        public static bool RedoSync(ref Task __result, bool skipLogo, NGame __instance)
        {
            if (UserDataPathProvider.IsRunningModded)
            {
                __result = NewLaunch(__instance, skipLogo);
                return false;
            }
            return true;
        }
    }


    //You're recommended but not required to keep all your code in this package and all your assets in the FixModdedProfileSync folder.
    [ModInitializer(nameof(Initialize))]
    public partial class MainFile : Node
    {
        public const string ModId = "FixModdedProfileSync"; //At the moment, this is used only for the Logger and harmony names.

        public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } = new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

        public static void Initialize()
        {
            Harmony harmony = new(ModId);

            harmony.PatchAll();
        }
    }
}
