using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using Verse;

namespace TowerAliveOres.HarmonyPatches
{
    [StaticConstructorOnStartup]
    public class FogGridPatch
    {
        [HarmonyPatch(typeof(FogGrid), "UnfogWorker")]
        static class UnfogWorker_PostFix
        {
            [HarmonyPostfix]
            static void Postfix(FogGrid __instance, IntVec3 c)
            {
                Map map = typeof(FogGrid).GetField("map", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(__instance) as Map;
                foreach (var x in new List<IntVec3>() { c + new IntVec3(1, 0, 0), c + new IntVec3(-1, 0, 0), c + new IntVec3(0, 0, 1), c + new IntVec3(0, 0, -1) })
                {
                    if (!x.InBounds(map) || !__instance.IsFogged(x))
                    {
                        continue;
                    }
                    foreach (var y in x.GetThingList(map))
                    {
                        if (y is AliveOre ore)
                        {
                            __instance.Unfog(x);
                        }
                    }
                }
            }
        }
    }
}
