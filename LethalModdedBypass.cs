using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace LethalModdedBypass;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class LethalModdedBypass : BaseUnityPlugin
{
    public static LethalModdedBypass Instance { get; private set; } = null!;
    internal static new ManualLogSource Logger { get; private set; } = null!;
    internal static Harmony? Harmony { get; set; }

    private ConfigEntry<ModdedState> moddedState = null!;
    public ModdedState ModdedState => moddedState.Value;

    private void Awake()
    {
        Logger = base.Logger;
        Instance = this;

        moddedState = Config.Bind(
            "General",
            nameof(ModdedState),
            ModdedState.Vanilla,
            "The modded state for your lobbies"
        );
        moddedState.SettingChanged += ModdedState_SettingChanged;

        Patch();

        Logger.LogInfo($"{MyPluginInfo.PLUGIN_GUID} v{MyPluginInfo.PLUGIN_VERSION} has loaded!");
        return;

        void Patch()
        {
            Harmony ??= new Harmony(MyPluginInfo.PLUGIN_GUID);
            Logger.LogDebug("Patching...");
            Harmony.PatchAll();
            Logger.LogDebug("Finished patching!");
        }
    }

    private void ModdedState_SettingChanged(object sender, EventArgs args)
    {
        try
        {
            var lobby = GameNetworkManager.Instance?.currentLobby;
            if (lobby?.Owner.IsMe is not true)
                return;
            switch (ModdedState)
            {
                case ModdedState.Modded:
                    lobby.Value.SetData("dmods", "t");
                    break;
                case ModdedState.Unknown:
                    lobby.Value.SetData("dmods", "u");
                    break;
                default:
                    lobby.Value.SetData("dmods", "f");
                    break;
            }
        }
        catch (Exception e)
        {
            Logger.LogError($"Couldn't apply new {nameof(ModdedState)} value: {e}");
        }
    }
}

[HarmonyPatch(typeof(ModdedCheck), nameof(ModdedCheck.GetModdedState))]
internal static class ModdedCheck_GetModdedState
{
    private static bool Prefix(ref ModdedState __result)
    {
        __result = LethalModdedBypass.Instance.ModdedState;
        return false;
    }
}
