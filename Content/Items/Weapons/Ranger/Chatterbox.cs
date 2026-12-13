using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{    // SHOTGUN, the evil biomes (gold and Illegal Gun Parts). A sawn-off scattergun that barks: four
    // pellets, and within six tiles every pellet hits 20% harder. 0.95x the Boomstick, the bonus
    // counted in full -- a scattergun is fired up close (GunDps).
    public class Chatterbox : GunnerGun
    {
        // Its own round (D-065); it keeps the ammo's effect: the ammo's bullet wears it.
        public override int Round => ModContent.ProjectileType<ChatterPellet>();

        public const float CloseRange = 96f;
        public const float CloseBonus = 0.20f;

        protected override int BulletsPerShot => 4;
        protected override float SpreadDegrees => 12f;

        public override GunFamily Family => GunFamily.Shotgun;

        public override void SetDefaults() =>
            SetGunDefaults(9, 45, ItemRarityID.Green, shootSpeed: 10f, knockBack: 3.5f);

        public override void ModifyBulletHit(Projectile bullet, NPC target, Player player, ref NPC.HitModifiers modifiers)
        {
            if (Vector2.Distance(player.Center, target.Center) <= CloseRange + target.width * 0.5f)
            {
                modifiers.SourceDamage *= 1f + CloseBonus;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaGold", 12)
                .AddIngredient(ItemID.IllegalGunParts, 1)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}