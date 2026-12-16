using System;
using RimWorld;
using Verse;
using Verse.AI;

namespace OdysseyPatch.ShuttleFood
{
    public static class Toils_Shuttle
    {
        private static ThingOwner GetSupplyContainer(Pawn pawn, Job job, TargetIndex itemIndex, TargetIndex shuttleIndex)
        {
            if (!(job.GetTarget(shuttleIndex).Thing is Building_PassengerShuttle shuttle) ||
                !shuttle.Spawned || shuttle.Map != pawn.Map || shuttle.IsForbidden(pawn) ||
                shuttle.GetGrabbableSupplies()?.enabled != true)
            {
                return null;
            }

            var transporter = shuttle.TransporterComp;
            var item = job.GetTarget(itemIndex).Thing;
            return item != null && !item.Destroyed && item.ParentHolder == transporter
                ? transporter?.GetDirectlyHeldThings()
                : null;
        }

        public static Toil GotoShuttle(TargetIndex shuttleIndex, TargetIndex itemIndex, Job job, Pawn pawn)
        {
            return Toils_Goto.GotoThing(shuttleIndex, PathEndMode.InteractionCell)
                .FailOn(() => GetSupplyContainer(pawn, job, itemIndex, shuttleIndex) == null);
        }

        public static Toil TakeSupply(TargetIndex itemIndex, TargetIndex shuttleIndex, Func<int> getCount)
        {
            var toil = ToilMaker.MakeToil("TakeShuttleSupply");
            toil.initAction = () =>
            {
                var pawn = toil.actor;
                var job = pawn.CurJob;
                // Save loading rebuilds the toil list even if the stack has already
                // moved. Resolve the holder at execution, never at construction.
                var holder = GetSupplyContainer(pawn, job, itemIndex, shuttleIndex);
                var item = job.GetTarget(itemIndex).Thing;
                int count = holder == null ? 0 : Math.Min(getCount(), item.stackCount);
                if (count <= 0 || holder.TryTransferToContainer(item, pawn.inventory.innerContainer,
                        count, out Thing transferred) <= 0)
                {
                    pawn.jobs.EndCurrentJob(JobCondition.Incompletable);
                    return;
                }

                // The transferred item can be a split stack or merge into inventory.
                job.SetTarget(itemIndex, transferred);
            };
            toil.defaultCompleteMode = ToilCompleteMode.Instant;
            return toil;
        }

        public static Toil CheckItemInShuttle(TargetIndex itemIndex, TargetIndex shuttleIndex, Toil jumpIfIn)
        {
            var toil = ToilMaker.MakeToil("CheckItemInShuttle");
            toil.initAction = () =>
            {
                var job = toil.actor.CurJob;
                var item = job.GetTarget(itemIndex).Thing;
                if ((item?.ParentHolder as CompTransporter)?.parent is Building_PassengerShuttle shuttle)
                {
                    job.SetTarget(shuttleIndex, shuttle);
                    toil.actor.jobs.curDriver.JumpToToil(jumpIfIn);
                }
            };
            toil.defaultCompleteMode = ToilCompleteMode.Instant;
            toil.atomicWithPrevious = true;
            return toil;
        }
    }
}
