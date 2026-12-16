using HarmonyLib;
using OdysseyPatch.OutfitStandBodyType;
using RimWorld;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace OdysseyPatch.OutfitStandGroupsInBills
{
    [HarmonyPatch(typeof(Building_OutfitStand))]
    [HarmonyPatch(nameof(Building_OutfitStand.SpawnSetup))]
    public static class Patch_Building_OutfitStand
    {
        public static void Postfix(Building_OutfitStand __instance, Map map)
        {
            // Only migrate the two exact pairs owned by our XML patch.
            var oldClass = __instance.GetType();
            var newClass = __instance.def.thingClass;
            if ((oldClass == typeof(Building_OutfitStand) && newClass == typeof(SlotGroupParent_OutfitStand)) ||
                (oldClass == typeof(SlotGroupParent_OutfitStand) && newClass == typeof(Building_OutfitStand)) ||
                (oldClass == typeof(Building_KidOutfitStand) && newClass == typeof(SlotGroupParent_KidOutfitStand)) ||
                (oldClass == typeof(SlotGroupParent_KidOutfitStand) && newClass == typeof(Building_KidOutfitStand)))
            {
                LongEventHandler.ExecuteWhenFinished(() =>
                {
                    if (!__instance.Spawned || __instance.Map != map)
                        return;

                    Building_OutfitStand outfitStand = ThingMaker.MakeThing(__instance.def, __instance.Stuff) as Building_OutfitStand;

                    var body = __instance.GetComp<Comp_OutfitStandBodyType>();
                    var replacementBody = outfitStand.GetComp<Comp_OutfitStandBodyType>();
                    if (body != null && replacementBody != null)
                        replacementBody.bodyType = body.bodyType;

                    outfitStand.StoreSettings.CopyFrom(__instance.StoreSettings);
                    bool allowHauling = (__instance as IHaulSource).HaulSourceEnabled;
                    typeof(Building_OutfitStand).Method("SetAllowHauling").Invoke(outfitStand, new object[] { allowHauling });
                    outfitStand.HitPoints = __instance.HitPoints;
                    outfitStand.SetFaction(__instance.Faction);
                    outfitStand.SetStorageGroup((__instance as IStorageGroupMember).Group);
                    __instance.SetStorageGroup(null);

                    IntVec3 position = __instance.Position;
                    Rot4 rotation = __instance.Rotation;
                    
                    List<Thing> items = __instance.HeldItems.ToList();
                    foreach (Thing item in items)
                    {
                        if (item is Apparel apparel)
                        {
                            __instance.RemoveApparel(apparel);
                        }
                        else
                        {
                            __instance.RemoveHeldWeapon(item);
                        }
                    }

                    __instance.DeSpawn();
                    GenSpawn.Spawn(outfitStand, position, map, rotation);
                    
                    foreach (Thing item in items)
                    {
                        if (item is Apparel apparel)
                        {
                            outfitStand.AddApparel(apparel);
                        }
                        else
                        {
                            outfitStand.TryAddHeldWeapon(item);
                        }
                        if (!item.Destroyed && !item.Spawned && item.ParentHolder == null)
                            SlotGroupParent_OutfitStand.DropRejectedItem(item, outfitStand);
                    }
                });
            }
        }
    }
}
