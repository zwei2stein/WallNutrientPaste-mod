using RimWorld;
using Verse;

namespace WallNutrientPaste
{

    [DefOf]
    public static class WallNutrientPasteDefOf
    {
        public static ThingDef WNP_WallNutrientPasteDripper;

        static WallNutrientPasteDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(WallNutrientPasteDefOf));
        }
    }

}