using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // The Crimson half of the evil-biome pair. Its critical hits siphon a little life back --
    // the survivalist's choice.
    public class CrimsonHunter : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(14f, 22f);
        public override Vector2 HeldMuzzle => new Vector2(20f, 22f);

        // Its own arrow (D-065); it converts its ammo: its signature is its arrow.
        public override int Round => ModContent.ProjectileType<BloodArrow>();

        public override bool ConvertsAmmo => true;

        public override void SetDefaults()
        {
            SetBowDefaults(15, 18, ItemRarityID.LightRed, shootSpeed: 12f);
            Item.width = 28;
            Item.height = 44;
        }

        public override void OnArrowHit(
            Projectile arrow, NPC target, Player player,
            bool perfect, NPC.HitInfo hit, int damageDone)
        {
            if (hit.Crit && player.statLife < player.statLifeMax2)
            {
                player.statLife += 3;
                player.HealEffect(3);
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.CrimtaneBar, 12)
                .AddIngredient(ItemID.TissueSample, 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
