using RimWorld;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace OdysseyPatch.OutfitStandGroupsInBills
{
    public class SlotGroupParent_OutfitStand : Building_OutfitStand, ISlotGroupParent
    {
        private SlotGroup slotGroup;
        private List<IntVec3> cachedOccupiedCells;


        public SlotGroupParent_OutfitStand()
        {
            slotGroup = new SlotGroup(this);
        }

        public bool IgnoreStoredThingsBeauty => def.building.ignoreStoredThingsBeauty;

        public string GroupingLabel => def.building.groupingLabel;

        public int GroupingOrder => def.building.groupingOrder;

        public virtual IEnumerable<IntVec3> AllSlotCells()
        {
            if (!Spawned)
            {
                yield break;
            }

            foreach (IntVec3 item in GenAdj.CellsOccupiedBy(this))
            {
                yield return item;
            }
        }

        public List<IntVec3> AllSlotCellsList()
        {
            if (cachedOccupiedCells == null)
            {
                cachedOccupiedCells = AllSlotCells().ToList();
            }
            return cachedOccupiedCells;
        }

        public SlotGroup GetSlotGroup() => slotGroup;
        
        public void Notify_LostThing(Thing newItem)
        {
            
        }

        public void Notify_ReceivedThing(Thing newItem)
        {
            // A delivery can reach this cell after another pawn fills the slot.
            // Leave rejected items on the map rather than orphaning them.
            if (!newItem.Spawned || !((IHaulDestination)this).Accepts(newItem))
                return;

            newItem.DeSpawn();
            if (newItem is Apparel apparel)
            {
                AddApparel(apparel);
            }
            else
            {
                TryAddHeldWeapon(newItem);
            }

            if (!newItem.Destroyed && !newItem.Spawned && newItem.ParentHolder == null)
                DropRejectedItem(newItem, this);
        }

        internal static void DropRejectedItem(Thing item, Building_OutfitStand stand)
        {
            // Avoid re-entering Notify_ReceivedThing on the same storage cell.
            if (!GenPlace.TryPlaceThing(item, stand.Position, stand.Map, ThingPlaceMode.Near,
                    null, cell => !stand.OccupiedRect().Contains(cell)))
                GenSpawn.Spawn(item, stand.Position, stand.Map);
        }

        public string SlotYielderLabel() => LabelCap;

        public override void DeSpawn(DestroyMode mode = DestroyMode.Vanish)
        {
            base.DeSpawn(mode);
            cachedOccupiedCells = null;
        }
    }
}
