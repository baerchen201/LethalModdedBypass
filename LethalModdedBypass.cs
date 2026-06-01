using BepInEx;
using HarmonyLib;

[BepInPlugin(nameof(A), nameof(A), "0.0")]
public class A : BaseUnityPlugin
{
    private void Awake()
    {
        new Harmony(nameof(A)).PatchAll();
    }
}

[HarmonyPatch(typeof(ModdedCheck), nameof(ModdedCheck.GetModdedState))]
internal class B
{
    private static bool Prefix(ref ModdedState __result)
    {
        __result = ModdedState.Vanilla;
        return false;
    }
}
