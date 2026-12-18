using System.Runtime.CompilerServices;
using RimWorld;
using Verse;
using VNPE;

namespace WallNutrientPaste
{

    [StaticConstructorOnStartup]
    public static class WallDripperLinks
    {
        static WallDripperLinks()
        {
            // Run after VPE
            RuntimeHelpers.RunClassConstructor(typeof(VNPE.Init).TypeHandle);

            foreach (var def in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                var linkables = def.GetCompProperties<CompProperties_AffectedByFacilities>()?.linkableFacilities;
                if (linkables != null && linkables.Contains(VThingDefOf.VNPE_NutrientPasteDripper))
                    linkables.AddDistinct(WallNutrientPasteDefOf.WNP_WallNutrientPasteDripper);
            }

            // Facility cache like VNPE
            WallNutrientPasteDefOf.WNP_WallNutrientPasteDripper.GetCompProperties<CompProperties_Facility>().ResolveReferences(WallNutrientPasteDefOf.WNP_WallNutrientPasteDripper);
        }
    }

}