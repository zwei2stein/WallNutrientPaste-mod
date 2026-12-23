using Verse;

namespace WallNutrientPaste
{

    // VNPE Reimagined Progression compat
    public class WallDripperTierExtension : DefModExtension
    {
        public ThingDef customMeal = null!;
        public float storageCost = 1f;

        public override IEnumerable<string> ConfigErrors()
        {
            foreach (var error in base.ConfigErrors())
                yield return error;
            
            if (customMeal == null)
                yield return "customMeal is null";
            
            if (storageCost <= 0f)
                yield return "storageCost must be positive, cheater!";
        }
    }

}
