using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace OdysseyPatch.ShuttleFood
{
    [HarmonyPatch(typeof(JobDriver_TendPatient))]
    [HarmonyPatch(nameof(JobDriver_TendPatient.CollectMedicineToils))]
    [HarmonyPatchSetting(nameof(OdysseyPatchSettings.ShuttleFood))]
    public static class Patch_JobDriver_TendPatient
    {
        public static void Postfix(Pawn doctor, Job job, Pawn patient, Toil gotoToil, List<Toil> __result)
        {
            if (OdysseyPatchSettings.ShuttleFood)
            {
                Toil goToShuttle = Toils_Shuttle.GotoShuttle(TargetIndex.C, TargetIndex.B, job, doctor);
                __result.InsertRange(7, new[]
                {
                    goToShuttle,
                    Toils_General.Wait(25).WithProgressBarToilDelay(TargetIndex.C),
                    Toils_Shuttle.TakeSupply(TargetIndex.B, TargetIndex.C, () => Medicine.GetMedicineCountToFullyHeal(patient)),
                    Toils_Jump.Jump(gotoToil)
                });
                __result.Insert(2, Toils_Shuttle.CheckItemInShuttle(TargetIndex.B, TargetIndex.C, goToShuttle));
            }
        }
    }
}
