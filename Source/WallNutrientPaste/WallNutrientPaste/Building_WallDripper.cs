using PipeSystem;
using RimWorld;
using Verse;

namespace WallNutrientPaste
{

    public class Building_WallDripper : VNPE.Building_Dripper
    {
        private WallDripperTierExtension? tier;

        // Not saved: null after load, so the first rare tick refreshes the graphic once.
        private bool? wasInPrisonCell;

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            tier = def.GetModExtension<WallDripperTierExtension>();
        }

        public override void TickRare()
        {
            // MinifiedThing ticks NPE fix
            if (!Spawned)
                return;

            RefreshPrisonTint();

            //Pure VNPE:
            if (tier == null)
            {
                base.TickRare();
                return;
            }
            
            //VNPERP compat:

            FeedLinkedBeds(tier);

            var comps = AllComps;
            foreach (var comp in comps)
                comp.CompTickRare();
        }

        private void RefreshPrisonTint()
        {
            var inPrisonCell = Position.IsInPrisonCell(Map);
            if (wasInPrisonCell == inPrisonCell)
                return;

            wasInPrisonCell = inPrisonCell;
            Notify_ColorChanged();
        }

        //VNPERP compat
        private void FeedLinkedBeds(WallDripperTierExtension tier)
        {
            if (!powerComp.PowerOn)
                return;

            var net = resourceComp.PipeNet;
            if (net == null || net.Stored < tier.storageCost)
                return;

            var linked = facilityComp.LinkedBuildings;
            foreach (var building in linked)
            {
                if (building is not Building_Bed bed)
                    continue;

                foreach (var occupant in bed.CurOccupants.ToList())
                {
                    var food = occupant.needs?.food;
                    if (food == null || food.CurLevelPercentage > VNPE.NutrientPasteMod_Settings.nutrientPasteDripperThreshold)
                        continue;
                    if (net.Stored < tier.storageCost)
                        return;

                    var meal = MakeMeal(tier.customMeal, net);
                    net.DrawAmongStorage(tier.storageCost, net.storages);

                    var eaten = meal.Ingested(occupant, food.NutritionWanted);
                    food.CurLevel += eaten;
                    occupant.records.AddTo(RecordDefOf.NutritionEaten, eaten);
                }
            }
        }

        //VNPERP compat
        private static Thing MakeMeal(ThingDef mealDef, PipeNet net)
        {
            var meal = ThingMaker.MakeThing(mealDef);
            if (meal.TryGetComp<CompIngredients>() is not { } ingredients)
                return meal;

            foreach (var storage in net.storages)
            {
                if (storage.parent.TryGetComp<VNPE.CompRegisterIngredients>() is not { } registered)
                    continue;
                foreach (var ingerdient in registered.ingredients)
                    ingredients.RegisterIngredient(ingerdient);
            }

            return meal;
        }
    }

}
