using RimWorld;
using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace OdysseyPatch.ShuttleFood
{
    public class JobDriver_TakeFromShuttle : JobDriver
    {
        private Building_PassengerShuttle Shuttle => job.targetB.Thing as Building_PassengerShuttle;

        private bool Available()
        {
            var shuttle = Shuttle;
            return OdysseyPatchSettings.ShuttleFood && shuttle != null && shuttle.Spawned &&
                shuttle.Map == pawn.Map && !shuttle.IsForbidden(pawn) &&
                shuttle.GetGrabbableSupplies()?.enabled == true &&
                job.targetA.Thing?.ParentHolder == shuttle.TransporterComp;
        }

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            // The stack is unspawned. Reserve the parked shuttle instead and use
            // the same check in the search so another pawn can choose food elsewhere.
            return Available() && pawn.Reserve(Shuttle, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            // Loading a save rebuilds toils before fail conditions run. Never
            // cast the stack's current holder here. It may already be in another
            // pawn's inventory. Keep both original toil indices for old saves.
            this.FailOn(() => !Available());
            yield return Toils_Goto.GotoThing(TargetIndex.B, PathEndMode.InteractionCell);
            var transfer = ToilMaker.MakeToil("TakeFromShuttle");
            transfer.initAction = () =>
            {
                if (!Available())
                {
                    EndJobWith(JobCondition.Incompletable);
                    return;
                }

                Thing item = job.targetA.Thing;
                int count = System.Math.Min(job.count, item.stackCount);
                if (count <= 0 || Shuttle.TransporterComp.innerContainer.TryTransferToContainer(
                        item, pawn.inventory.innerContainer, count) == 0)
                    EndJobWith(JobCondition.Incompletable);
            };
            transfer.defaultCompleteMode = ToilCompleteMode.Instant;
            yield return transfer;
        }
    }
}
