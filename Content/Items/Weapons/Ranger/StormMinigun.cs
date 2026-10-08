using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Ranger
{    // SUPPRESSION, dropped by the Martian Saucer. A true minigun: relentless volume, and every eighth
    // bullet is a THUNDER ROUND that hits twice as hard. 0.95x the Chain Gun, the thunder counted
    // (GunDps).
    public class StormMinigun : GunnerGun
    {
        public const int ThunderEvery = 8;
        public const float ThunderRound = 2f;

        protected override float SpreadDegrees => 5f;

        public override GunFamily Family => GunFamily.Suppression;

        public override void SetDefaults() =>
            SetGunDefaults(24, 4, ItemRarityID.Yellow, shootSpeed: 13f, knockBack: 1f);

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