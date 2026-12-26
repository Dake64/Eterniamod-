using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // Swarm: tiny, cheap undead -- reserve very little life so you can field a horde,
    // but each one is weak.
    public class SwarmGrimoire : SpecializedGrimoire
    {
        protected override Color HeldCircleColor => new Color(255, 64, 96);

        public override float ReserveMult => 0.5f;
        public override float SizeMult => 0.8f;
        public override float SummonDamageMult => 0.8f;
        protected override string StyleLine => "Swarm: -50% reserved life, smaller weaker undead";

        public override void SetDefaults()
        {
            SetGrimoireDefaults(46, ItemRarityID.LightRed);
            Item.width = 34;
            Item.height = 36;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<SacrificeGrimoire>(1)
                .AddRecipeGroup("EterniaMythril", 8)
                .AddIngredient(ItemID.SoulofLight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
