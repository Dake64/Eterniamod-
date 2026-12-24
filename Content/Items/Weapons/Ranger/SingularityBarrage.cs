using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{    // SUPPRESSION, after the Moon Lord (luminite and vortex fragments). The endgame minigun: every
    // twentieth bullet is a COLLAPSE that bursts on what it hits and everything within five tiles, at
    // three times the bullet. 0.96x the S.D.M.G., the collapse on one foe counted (GunDps).
    public class SingularityBarrage : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(23f, 27f);

        public override Vector2 HeldMuzzle => new Vector2(78f, 17f);

        public override float HeldRecoil => 0.3f;

        public override float HeldKickback => 8.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065); it converts its ammo: its signature is its round.
        public override int Round => ModContent.ProjectileType<CollapseRound>();

        public override bool ConvertsAmmo => true;

        public const int CollapseEvery = 20;
        public const float CollapseShare = 3f;
        public const float CollapseRadius = 80f;

        protected override float SpreadDegrees => 4f;

        public override GunFamily Family => GunFamily.Suppression;

        public override void SetDefaults()
        {
            SetGunDefaults(50, 4, ItemRarityID.Red, shootSpeed: 13f, knockBack: 1.5f);
            Item.width = 78;
            Item.height = 36;
        }

        protected override bool SpecialFor(int shot) => shot % CollapseEvery == 0;

        public override void OnBulletHit(Projectile bullet, NPC target, Player player, NPC.HitInfo hit, int damageDone)
        {
            if (!IsSpecial(bullet) || bullet.owner != Main.myPlayer)
            {
                return;
            }

            Projectile.NewProjectile(
                player.GetSource_FromThis(), target.Center, Vector2.Zero,
                ModContent.ProjectileType<Projectiles.WeakPointBurst>(),
                (int)(hit.SourceDamage * CollapseShare), 0f, player.whoAmI, CollapseRadius, 0f, (float)WeakVerb.Rupture);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 18)
                .AddIngredient(ItemID.FragmentVortex, 14)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}