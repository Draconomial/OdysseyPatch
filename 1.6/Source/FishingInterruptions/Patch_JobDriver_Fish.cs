using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using Verse;
using Verse.AI;

namespace OdysseyPatch.FishingInterruptions
{
    [HarmonyPatch(typeof(JobDriver_Fish))]
    [HarmonyPatch("MakeNewToils")]
    public static class Patch_JobDriver_Fish
    {
        private const int JobOverrideCheckInterval = 60;

        public static void Postfix(ref IEnumerable<Toil> __result)
        {
            if (OdysseyPatchSettings.FishingInterruptions)
            {
                List<Toil> list = __result.ToList();
                Toil toil = list[1];
                toil.tickAction = (Action)Delegate.Combine(toil.tickAction, (Action)(() =>
                {
                    Pawn pawn = toil.GetActor();
                    // Job selection can repeat indefinitely while no food or bed is reachable.
                    // Stagger checks so hungry or exhausted fishers do not all search on the same tick.
                    if (pawn.IsHashIntervalTick(JobOverrideCheckInterval)
                        && (pawn.needs.food?.CurLevelPercentage <= 0.02f || pawn.needs.rest?.CurLevelPercentage <= 0.02f))
                    {
                        pawn.jobs.CheckForJobOverride(8f);
                    }
                }));
                __result = list;
            }
        }
    }
}
