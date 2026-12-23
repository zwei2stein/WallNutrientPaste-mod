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

            var wallDrippers = DefDatabase<ThingDef>.AllDefsListForReading
                .Where(def => def.thingClass != null && typeof(Building_WallDripper).IsAssignableFrom(def.thingClass))
                .ToList();

            foreach (var def in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                var linkables = def.GetCompProperties<CompProperties_AffectedByFacilities>()?.linkableFacilities;
                if (linkables == null || !linkables.Contains(VThingDefOf.VNPE_NutrientPasteDripper))
                    continue;
                foreach (var wallDripper in wallDrippers)
                    linkables.AddDistinct(wallDripper);
            }

            // Facility cache like VNPE
            foreach (var wallDripper in wallDrippers)
                wallDripper.GetCompProperties<CompProperties_Facility>()?.ResolveReferences(wallDripper);
        }
    }

}
