using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using Verse;

namespace OdysseyPatch.FlickSwitchesAfterLanding
{
    // Restore displaced orders once, after placement. Opening the inspect
    // pane should never change the requested state of unrelated buildings.
    [HarmonyPatch(typeof(GravshipPlacementUtility), nameof(GravshipPlacementUtility.PlaceGravshipInMap))]
    public static class Patch_CompFlickable
    {
        public static void Postfix(List<Thing> spawned, Map map)
        {
            if (!OdysseyPatchSettings.FlickSwitchesAfterLanding || spawned == null)
                return;

            foreach (Thing thing in spawned)
            {
                if (thing.Map == map && thing.Faction == Faction.OfPlayer &&
                    thing.TryGetComp<CompFlickable>()?.WantsFlick() == true &&
                    map.designationManager.DesignationOn(thing, DesignationDefOf.Flick) == null)
                    FlickUtility.UpdateFlickDesignation(thing);
            }
        }
    }
}
