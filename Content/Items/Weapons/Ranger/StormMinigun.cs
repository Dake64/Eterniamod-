using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{    // SUPPRESSION, dropped by the Martian Saucer. A true minigun: relentless volume, and every eighth
    // bullet is a THUNDER ROUND that hits twice as hard. 0.95x the Chain Gun, the thunder counted
    // (GunDps).
    public class StormMinigun : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(19f, 25f);

        public override Vector2 HeldMuzzle => new Vector2(72f, 13f);

        public override float HeldRecoil => 0.06f;

        public override float HeldKickback => 2.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065); it converts its ammo: its signature is its round.
        public override int Round => ModContent.ProjectileType<StormRound>();

        public override bool ConvertsAmmo => true;

        public const int ThunderEvery = 8;
        public const float ThunderRound = 2f;

        protected override float SpreadDegrees => 5f;

        public override GunFamily Family => GunFamily.Suppression;

        public override void SetDefaults()
        {
            SetGunDefaults(24, 4, ItemRarityID.Yellow, shootSpeed: 13f, knockBack: 1f);
            Item.width = 72;
            Item.height = 34;
        }

        protected override bool SpecialFor(int shot) => shot % ThunderEvery == 0;

        public override void ModifyBulletHit(Projectile bullet, NPC target, Player player, ref NPC.HitModifiers modifiers)
        {
            if (IsSpecial(bullet))
            {
                modifiers.SourceDamage *= ThunderRound;
            }
        }

        public override void OnBulletHit(Projectile bullet, NPC target, Player player, NPC.HitInfo hit, int damageDone)
        {
            if (IsSpecial(bullet))
            {
                Particles.ParticleBursts.Sparks(target.Center, new Color(160, 220, 255), 8, 6f, 14);
            }
        }
    }
}