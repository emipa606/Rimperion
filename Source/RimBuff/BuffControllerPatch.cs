using HarmonyLib;
using Verse;

namespace RimBuff;

[HarmonyPatch(typeof(TickManager), nameof(TickManager.DoSingleTick))]
internal static class BuffControllerPatch
{
    public static bool Prefix()
    {
        BuffController.Tick();
        return true;
    }
}