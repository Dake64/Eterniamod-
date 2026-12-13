using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // First Hardmode Archer bow. On a Perfect Shot the arrow punches straight through armor.
    public class MythrilPrecisionBow : ArcherBow
    {
        // Its own arrow (D-065); it keeps the arrow's effect: the ammo's arrow wears it.
        public override int Round => ModContent.ProjectileType<MythrilArrow>();

        public override void SetDefaults() =>
            SetBowDefaults(25, 16, ItemRarityID.LightPurple, shootSpeed: 13f);

        public override void OnArrowSpawn(Projectile arrow, Player player, bool perfect)
        {
            if (perfect)
            {
                arrow.ArmorPenetration += 20;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaMythril", 12)
                .AddIngredient(ItemID.SoulofLight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
