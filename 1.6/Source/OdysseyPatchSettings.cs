using RimWorld;
using UnityEngine;
using Verse;

namespace OdysseyPatch
{
    public class OdysseyPatchSettings : ModSettings
    {
        public static bool OutfitStandGroupsInBills;
        public static bool OutfitStandBodyType;
        public static bool FishingZoneCopy;
        public static bool AllowRemovingItemsFromOutfitStand;
        public static bool WorldSearchEmptyTiles;
        public static bool SubstructureOverlayOptions;
        public static bool FloorsBlockedByHulls = true;
        public static bool FishingInterruptions;
        public static bool SilhouettesHiddenByGravshipLanding = true;
        public static bool AllowRemovingItemsFromOutfitStandAfterEquipping;
        public static bool ShuttleFood;
        public static bool GravshipCutsceneOptions;
        public static bool FlickSwitchesAfterLanding = true;
        public static bool DeathrestingPawnsTuckedInAfterLanding = true;
        public static bool BiomeDangerWarningSuppressed;
        public static bool OutfitStandsIgnoreStoredThingsBeauty;
        public static bool FishingMishapsLessIntrusive;
        public static bool ShuttleSavingError = true;
        public static bool ShuttleBlockedByLess;
        public static bool StatuesDontHaveHeadgear;
        public static bool StatueConsistency = true;
        public static bool FilthMultiplierFixForSubstructure = true;
        public static bool ShowRemainingSubstructureCapacity;
        public static bool GravshipShieldGeneratorRadiusDisplay;
        public static bool VacuumIntensityRoomStat;
        public static bool GravshipBuildRadiusSeparate;
        
        // The old format omitted true values. Keep the previous defaults for
        // those files, but record an explicit schema for new opt-in settings.
        private int settingsVersion = 1;
        private static Vector2 scrollPosition;
        private static float y;
        
        public static void DoSettingsWindowContents(Rect inRect)
        {
            Rect viewRect = new Rect(0f, 0f, inRect.width - 20f, y);
            Widgets.BeginScrollView(inRect, ref scrollPosition, viewRect);
            Listing_Standard listing = new Listing_Standard() { maxOneColumn = true };
            listing.Begin(viewRect);

            listing.Label("OdysseyPatch_OptionsHelp".Translate());
            if (listing.ButtonText("OdysseyPatch_FixesOnly".Translate()))
            {
                DisableExtras();
            }
            listing.Gap();
            DoHeader(listing, "OdysseyPatch_Fixes");
            DoSetting(listing, "OdysseyPatch_FloorsBlockedByHulls", ref FloorsBlockedByHulls, bugFix: true);
            DoSetting(listing, "OdysseyPatch_SilhouettesHiddenByGravshipLanding", ref SilhouettesHiddenByGravshipLanding, bugFix: true);
            DoSetting(listing, "OdysseyPatch_DeathrestingPawnsTuckedInAfterLanding", ref DeathrestingPawnsTuckedInAfterLanding, bugFix: true, dependsOn: ModsConfig.BiotechActive);
            DoSetting(listing, "OdysseyPatch_FlickSwitchesAfterLanding", ref FlickSwitchesAfterLanding, bugFix: true);
#if !NET10_0_OR_GREATER
            DoSetting(listing, "OdysseyPatch_ShuttleSavingError", ref ShuttleSavingError, bugFix: true);
#endif
            DoSetting(listing, "OdysseyPatch_FilthMultiplierFixForSubstructure", ref FilthMultiplierFixForSubstructure, bugFix: true);
            DoSetting(listing, "OdysseyPatch_StatueConsistency", ref StatueConsistency, bugFix: true, dependsOn: ModsConfig.BiotechActive);
            listing.Gap();
            DoHeader(listing, "OdysseyPatch_SpaceTravel");
            DoSetting(listing, "OdysseyPatch_GravshipCutsceneOptions", ref GravshipCutsceneOptions);
            DoSetting(listing, "OdysseyPatch_SubstructureOverlayOptions", ref SubstructureOverlayOptions);
            DoSetting(listing, "OdysseyPatch_GravshipBuildRadiusSeparate", ref GravshipBuildRadiusSeparate);
            DoSetting(listing, "OdysseyPatch_ShowRemainingSubstructureCapacity", ref ShowRemainingSubstructureCapacity);
            DoSetting(listing, "OdysseyPatch_GravshipShieldGeneratorRadiusDisplay", ref GravshipShieldGeneratorRadiusDisplay);
            DoSetting(listing, "OdysseyPatch_ShuttleFood", ref ShuttleFood, restartRequired: true);
            DoSetting(listing, "OdysseyPatch_ShuttleBlockedByLess", ref ShuttleBlockedByLess);
            DoSetting(listing, "OdysseyPatch_VacuumIntensityRoomStat", ref VacuumIntensityRoomStat);
            
            listing.Gap();

            DoHeader(listing, "OdysseyPatch_Fishing");
            DoSetting(listing, "OdysseyPatch_FishingZoneCopy", ref FishingZoneCopy);
            DoSetting(listing, "OdysseyPatch_FishingInterruptions", ref FishingInterruptions);
            DoSetting(listing, "OdysseyPatch_FishingMishapsLessIntrusive", ref FishingMishapsLessIntrusive);

            listing.Gap();

            DoHeader(listing, "OdysseyPatch_OutfitStands");
            DoSetting(listing, "OdysseyPatch_OutfitStandBodyType", ref OutfitStandBodyType);
            DoSetting(listing, "OdysseyPatch_OutfitStandGroupsInBills", ref OutfitStandGroupsInBills, restartRequired: true);
            DoSetting(listing, "OdysseyPatch_AllowRemovingItemsFromOutfitStand", ref AllowRemovingItemsFromOutfitStand);
            DoSetting(listing, "OdysseyPatch_AllowRemovingItemsFromOutfitStandAfterEquipping", ref AllowRemovingItemsFromOutfitStandAfterEquipping);
            DoSetting(listing, "OdysseyPatch_OutfitStandsIgnoreStoredThingsBeauty", ref OutfitStandsIgnoreStoredThingsBeauty);
            DoSetting(listing, "OdysseyPatch_StatuesDontHaveHeadgear", ref StatuesDontHaveHeadgear);

            listing.Gap();

            DoHeader(listing, "OdysseyPatch_Misc");
            DoSetting(listing, "OdysseyPatch_WorldSearchEmptyTiles", ref WorldSearchEmptyTiles, restartRequired: true);
            DoSetting(listing, "OdysseyPatch_BiomeDangerWarningSuppressed", ref BiomeDangerWarningSuppressed);

            y = listing.CurHeight;
            listing.End();

            Widgets.EndScrollView();
        }

        private static void DoHeader(Listing_Standard listing, string key)
        {
            using (new TextBlock(GameFont.Medium))
            {
                listing.Label(key.Translate());
            }
            listing.GapLine();
        }

        private static void DoSetting(Listing_Standard listing, string key, ref bool setting, bool restartRequired = false, bool bugFix = false, bool dependsOn = true, int indentLevel = 0)
        {
            if (dependsOn)
            {
                string indent = new string(' ', indentLevel * 2);
                listing.CheckboxLabeled(indent + (bugFix ? "OdysseyPatch_BugFix".Translate() + ": " : TaggedString.Empty) + key.Translate() + (restartRequired ? " " + "OdysseyPatch_RestartRequired".Translate() : TaggedString.Empty), ref setting);
            }
        }

        private static void DisableExtras()
        {
            OutfitStandGroupsInBills = false;
            OutfitStandBodyType = false;
            FishingZoneCopy = false;
            AllowRemovingItemsFromOutfitStand = false;
            WorldSearchEmptyTiles = false;
            SubstructureOverlayOptions = false;
            FishingInterruptions = false;
            AllowRemovingItemsFromOutfitStandAfterEquipping = false;
            ShuttleFood = false;
            GravshipCutsceneOptions = false;
            BiomeDangerWarningSuppressed = false;
            OutfitStandsIgnoreStoredThingsBeauty = false;
            FishingMishapsLessIntrusive = false;
            ShuttleBlockedByLess = false;
            StatuesDontHaveHeadgear = false;
            ShowRemainingSubstructureCapacity = false;
            GravshipShieldGeneratorRadiusDisplay = false;
            VacuumIntensityRoomStat = false;
            GravshipBuildRadiusSeparate = false;
        }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref settingsVersion, "settingsVersion", 0);
            bool legacy = settingsVersion == 0;
            settingsVersion = 1;
            Scribe_Values.Look(ref OutfitStandGroupsInBills, nameof(OutfitStandGroupsInBills), legacy);
            Scribe_Values.Look(ref OutfitStandBodyType, nameof(OutfitStandBodyType), legacy);
            Scribe_Values.Look(ref FishingZoneCopy, nameof(FishingZoneCopy), legacy);
            Scribe_Values.Look(ref AllowRemovingItemsFromOutfitStand, nameof(AllowRemovingItemsFromOutfitStand), legacy);
            Scribe_Values.Look(ref WorldSearchEmptyTiles, nameof(WorldSearchEmptyTiles), legacy);
            Scribe_Values.Look(ref SubstructureOverlayOptions, nameof(SubstructureOverlayOptions), legacy);
            Scribe_Values.Look(ref FloorsBlockedByHulls, nameof(FloorsBlockedByHulls), true);
            Scribe_Values.Look(ref FishingInterruptions, nameof(FishingInterruptions), legacy);
            Scribe_Values.Look(ref SilhouettesHiddenByGravshipLanding, nameof(SilhouettesHiddenByGravshipLanding), true);
            Scribe_Values.Look(ref AllowRemovingItemsFromOutfitStandAfterEquipping, nameof(AllowRemovingItemsFromOutfitStandAfterEquipping), legacy);
            Scribe_Values.Look(ref ShuttleFood, nameof(ShuttleFood), legacy);
            Scribe_Values.Look(ref GravshipCutsceneOptions, nameof(GravshipCutsceneOptions), legacy);
            Scribe_Values.Look(ref FlickSwitchesAfterLanding, nameof(FlickSwitchesAfterLanding), true);
            Scribe_Values.Look(ref DeathrestingPawnsTuckedInAfterLanding, nameof(DeathrestingPawnsTuckedInAfterLanding), true);
            Scribe_Values.Look(ref BiomeDangerWarningSuppressed, nameof(BiomeDangerWarningSuppressed), legacy);
            Scribe_Values.Look(ref OutfitStandsIgnoreStoredThingsBeauty, nameof(OutfitStandsIgnoreStoredThingsBeauty), legacy);
            Scribe_Values.Look(ref FishingMishapsLessIntrusive, nameof(FishingMishapsLessIntrusive), legacy);
            Scribe_Values.Look(ref ShuttleSavingError, nameof(ShuttleSavingError), true);
            Scribe_Values.Look(ref ShuttleBlockedByLess, nameof(ShuttleBlockedByLess), legacy);
            Scribe_Values.Look(ref StatuesDontHaveHeadgear, nameof(StatuesDontHaveHeadgear), legacy);
            Scribe_Values.Look(ref StatueConsistency, nameof(StatueConsistency), true);
            Scribe_Values.Look(ref FilthMultiplierFixForSubstructure, nameof(FilthMultiplierFixForSubstructure), true);
            Scribe_Values.Look(ref ShowRemainingSubstructureCapacity, nameof(ShowRemainingSubstructureCapacity), legacy);
            Scribe_Values.Look(ref GravshipShieldGeneratorRadiusDisplay, nameof(GravshipShieldGeneratorRadiusDisplay), legacy);
            Scribe_Values.Look(ref VacuumIntensityRoomStat, nameof(VacuumIntensityRoomStat), legacy);
            Scribe_Values.Look(ref GravshipBuildRadiusSeparate, nameof(GravshipBuildRadiusSeparate), legacy);
        }
    }
}
