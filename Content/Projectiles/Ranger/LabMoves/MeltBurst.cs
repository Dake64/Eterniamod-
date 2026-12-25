using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Projectiles.Ranger.LabMoves
{
    // PLASMA, LET OUT (D-077, 2026-12-24): where a charged orb of the Unstable Plasma Cannon ends -- or where its shooter
    // stands, when they held it too long.
    //
    // ai[0] how charged it was, 0 to 1; above 1, the cannon itself went. ai[1] the foe the orb struck (index plus
    // one): it had its share.
    public class MeltBurst : GunSpell
    {
        private static readonly Color[] Tones = { new Color(248, 255, 236), new Color(150, 255, 126), new Color(150, 70, 224), new Color(28, 40, 78) };

        protected override int Lasts => 28;

        protected override int MostFoes => 6;

        private bool Melted => Projectile.ai[0] > 1f;

        private float Reach => Melted ? UnstablePlasmaCannon.MeltReach : 46f + 54f * Projectile.ai[0];

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Age <= 3 ? null : false;

        public override bool? CanHitNPC(NPC target) => target.whoAmI + 1 == (int)State ? false : base.CanHitNPC(target);

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Reach);

        protected override void Begins()
        {
            float strong = Math.Min(1.4f, Projectile.ai[0]);
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.45f + 0.35f * strong, Pitch = 0.1f - 0.4f * strong }, Projectile.Center);
            ParticleBursts.Ring(Projectile.Center, Tones[1], 8f, Reach * 1.2f, 20, 3);
            ParticleBursts.Sparks(Projectile.Center, Tones[1], 8 + (int)(10f * strong), 8f, 24);
            ShotFx.Shards(Projectile.Center, Tones[2], 6 + (int)(8f * strong), 4.6f, 0.2f, 34);
            ShotFx.Punch(Projectile.Center, 2f + 4f * strong, 12);
        }

        protected override void Lives()
        {
            float fade = Projectile.timeLeft / (float)Lasts;
            Lighting.AddLight(Projectile.Center, 0.5f * fade, 0.9f * fade, 0.5f * fade);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            SpellArt.Blast(Projectile.Center, Reach * 1.1f, Age / (float)Lasts, Projectile.identity * 11, Tones);
            return false;
        }
    }
}
