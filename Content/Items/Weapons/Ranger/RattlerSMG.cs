using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{    // SUPPRESSION, before the first bosses (iron and gel). A sticky little hose: one bullet in five
    // poisons what it hits. 0.92x the Minishark (GunDps; the poison is a status, not counted).
    public class RattlerSMG : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(21f, 19f);

        public override Vector2 HeldMuzzle => new Vector2(50f, 11f);

        public override float HeldRecoil => 0.12f;

        public override float HeldKickback => 3.0f;

        // Its own round (D-065); it converts its ammo: its signature is its round.
        public override int Round => ModContent.ProjectileType<RattlerFang>();

        public override bool ConvertsAmmo => true;

        public const int PoisonOneIn = 5;
        public const int PoisonTicks = 180;

        protected override float SpreadDegrees => 5f;

        public override GunFamily Family => GunFamily.Suppression;

        public override void SetDefaults()
        {
            SetGunDefaults(5, 8, ItemRarityID.Blue, shootSpeed: 12f, knockBack: 1f);
            Item.width = 50;
            Item.height = 28;
        }

        public override void OnBulletHit(Projectile bullet, NPC target, Player player, NPC.HitInfo hit, int damageDone)
        {
            if (Main.rand.NextBool(PoisonOneIn))
            {
                target.AddBuff(BuffID.Poisoned, PoisonTicks);
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("IronBar", 14)
                .AddIngredient(ItemID.Gel, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}