using RimWorld;
using Verse;

namespace MiliraKiiroCuddle
{
    [DefOf]
    public static class MiliraKiiroCuddleDefOf
    {
        public static JobDef Job_KiiroCuddle;

        public static JoyGiverDef JoyGiver_MiliraKiiroCuddle;

        public static JoyKindDef JoyKind_KiiroCuddle;

        public static InteractionDef Interaction_KiiroCuddle;

        public static InteractionDef Interaction_KiiroCuddle_Ratkin;

        public static InteractionDef Interaction_KiiroCuddle_MoeLotl;

        public static InteractionDef Interaction_KiiroCuddle_Kiiro;

        public static InteractionDef Interaction_KiiroCuddle_Cinder;

        public static InteractionDef Interaction_KiiroCuddle_Bunny;

        public static InteractionDef Interaction_KiiroCuddle_Common;

        public static SoundDef Sound_Kiiro_Random_Purr;

        static MiliraKiiroCuddleDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(MiliraKiiroCuddleDefOf));
        }
    }
}
