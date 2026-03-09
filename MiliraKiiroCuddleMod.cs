using RimWorld;
using UnityEngine;
using Verse;

namespace MiliraKiiroCuddle
{
    public class MiliraKiiroCuddleMod : Mod
    {
        public static KiiroCuddleModSetting Settings;

        public MiliraKiiroCuddleMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<KiiroCuddleModSetting>();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Settings.DoSettingsWindowContents(inRect);
        }

        public override string SettingsCategory()
        {
            return "MiliraKiiroCuddle.Mod".Translate();
        }

        public override void WriteSettings()
        {
            Settings.ApplyDefInjections();
            base.WriteSettings();
        }
    }
}
