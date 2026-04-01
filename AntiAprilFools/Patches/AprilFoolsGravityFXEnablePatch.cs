using HarmonyLib;

namespace AntiAprilFools.Patches;

[HarmonyPatch(typeof(AprilFoolsGravityFX), nameof(AprilFoolsGravityFX.Start))]
public class AprilFoolsGravityFXEnablePatch
{
    private static bool Prefix() => false;
}