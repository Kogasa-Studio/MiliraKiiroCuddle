using Verse;
using UnityEngine;

namespace MiliraKiiroCuddle
{
    public class KiiroCuddleModSetting : ModSettings
    {
        public static int maxCuddleDistance = 50;
        //public static int moodGainKiiro = 5;
        //public static int moodGainMilira = 8;
        public static int maxJoyGain = 10;
        public static float cuddlingChance = 2.5f;
        public static bool disableRaceLimit = true;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref maxCuddleDistance, "maxCuddleDistance", defaultValue: 50, forceSave: true);
            //Scribe_Values.Look(ref moodGainKiiro, "moodGainKiiro", defaultValue: 5, forceSave: true);
            //Scribe_Values.Look(ref moodGainMilira, "moodGainMilira", defaultValue: 8, forceSave: true);
            Scribe_Values.Look(ref maxJoyGain, "maxJoyGain", defaultValue: 10, forceSave: true);
            Scribe_Values.Look(ref cuddlingChance, "cuddlingChance", defaultValue: 2.5f, forceSave: true);
            Scribe_Values.Look(ref disableRaceLimit, "disableRaceLimit", defaultValue: true, forceSave: true);
        }

        public void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listingStandard = new Listing_Standard();
            listingStandard.Begin(inRect);
            DrawSettingsWindow(listingStandard);
            listingStandard.End();
        }

        public void DrawSettingsWindow(Listing_Standard listing)
        {
            Text.Font = GameFont.Medium;
            listing.Label("MiliraKiiroCuddle.Mod".Translate());
            Text.Font = GameFont.Small;
            listing.Gap();
            listing.Label("MiliraKiiroCuddle.Settings.MaxCuddleDistance".Translate() + maxCuddleDistance.ToString(), -1, "MiliraKiiroCuddle.Settings.MaxCuddleDistance.Tooltip".Translate());
            maxCuddleDistance = (int)listing.Slider(maxCuddleDistance, 1f, 250f);
            //listing.Label("MiliraKiiroCuddle.Settings.MoodGainKiiro".Translate() + moodGainKiiro.ToString(), -1, "MiliraKiiroCuddle.Settings.MoodGainKiiro.Tooltip".Translate());
            //moodGainKiiro = (int)listing.Slider(moodGainKiiro, 1f, 100f);
            //listing.Label("MiliraKiiroCuddle.Settings.MoodGainMilira".Translate() + moodGainMilira.ToString(), -1, "MiliraKiiroCuddle.Settings.MoodGainMilira.Tooltip".Translate());
            //moodGainMilira = (int)listing.Slider(moodGainMilira, 1f, 100f);
            listing.Label("MiliraKiiroCuddle.Settings.MaxJoyGain".Translate() + maxJoyGain.ToString(), -1, "MiliraKiiroCuddle.Settings.MaxJoyGain.Tooltip".Translate());
            maxJoyGain = (int)listing.Slider(maxJoyGain, 1f, 100f);
            listing.Label("MiliraKiiroCuddle.Settings.CuddlingChance".Translate() + cuddlingChance.ToString(), -1, "MiliraKiiroCuddle.Settings.CuddlingChance.Tooltip".Translate());
            cuddlingChance = (int)listing.Slider(cuddlingChance, 0.5f, 100f);
            listing.CheckboxLabeled("MiliraKiiroCuddle.Settings.DisableRaceLimit".Translate(), ref disableRaceLimit);
        }

        public void ApplyDefInjections()
        {
            MiliraKiiroCuddleDefOf.JoyGiver_MiliraKiiroCuddle.baseChance = cuddlingChance;
        }
    }
}
