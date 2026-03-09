using RimWorld;

[DefOf]
public static class ThoughtDefOf_MiliraKiiroCuddle
{
    public static ThoughtDef CuddledKiiro;
    public static ThoughtDef CuddledByMilira;

    public static ThoughtDef CuddledKiiro_Social;
    public static ThoughtDef CuddledByMilira_Social;
    public static ThoughtDef CuddledByOtherRace_Social;
    public static ThoughtDef CuddledByKiiro_Social;

    static ThoughtDefOf_MiliraKiiroCuddle()
    {
        DefOfHelper.EnsureInitializedInCtor(typeof(ThoughtDefOf_MiliraKiiroCuddle));
    }
}
