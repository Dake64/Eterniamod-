using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // The Corruption half of the evil-biome pair. Its arrows sap enemy defense (Ichor) --
    // the aggressor's choice.
    public class CorruptHunter : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(16f, 22f);
        public override Vector2 HeldMuzzle => new Vector2(22f, 22f);

        // Its own arrow (D-065); it converts its ammo: its signature is its arrow.
        public override int Round => ModContent.ProjectileType<BlightArrow>();

        public override bool ConvertsAmmo => true;

        public override void SetDefaults()
        {
            SetBowDefaults(15, 18, ItemRarityID.LightRed, shootSpeed: 12f);
            Item.width = 26;
            Item.height = 44;
        }

        public override void OnArrowHit(
            Projectile arrow, NPC target, Player player,
            bool perfect, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Ichor, 300);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.DemoniteBar, 12)
                .AddIngredient(ItemID.ShadowScale, 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
