namespace WallNutrientPaste
{
    
    public class Building_WallDripper : VNPE.Building_Dripper
    {

        public override void TickRare()
        {
            // MinifiedThing ticks NPE fix
            if (!Spawned)
                return;

            base.TickRare();
        }

    }

}