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
    // TWO POLES, SHUT (D-077, 2026-12-24): red on one side, blue on the other, and whatever stood between. Of a snap, only
    // the foe it was in; of a crash, whoever is there.
    //
    // ai[0] the foe of a snap (index plus one; 0: a crash), ai[1] the darts in it, ai[2] the pole they were.
    public class PoleClash : GunSpell
    {
        protected override int Lasts => 22;

        protected override int MostFoes => 4;

        public override bool ShouldUpdatePosition() => false;

        private float Strong => Math.Min(1f, State / (2f * ElectromagneticRifle.PoleMost));

        private float Reach => Projectile.ai[0] > 0f ? 30f : 58f + 22f * Strong;

        public override bool? CanDamage() => Age <= 3 ? null : false;

        public override bool? CanHitNPC(NPC target) => Projectile.ai[0] > 0f && target.whoAmI + 1 != (int)Projectile.ai[0] ? false : base.CanHitNPC(target);

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => Projectile.ai[0] > 0f || CircleHits(targetHitbox, Projectile.Center, Reach);

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item62 with { Volume = 0.45f + 0.3f * Strong, Pitch = 0.4f - 0.4f * Strong }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.NPCHit4 with { Volume = 0.6f, Pitch = -0.3f }, Projectile.Center);
            ParticleBursts.Ring(Projectile.Center, Color.White, 6f, 40f + 40f * Strong, 14, 2);
            ParticleBursts.Sparks(Projectile.Center, PoleMark.Tone(1f), 5 + (int)(7f * Strong), 7f, 22);
            ParticleBursts.Sparks(Projectile.Center, PoleMark.Tone(-1f), 5 + (int)(7f * Strong), 7f, 22);
            ShotFx.Punch(Projectile.Center, 1.5f + 3f * Strong, 9);
        }

        protected override void Lives() => Lighting.AddLight(Projectile.Center, 0.6f, 0.4f, 0.7f);

        public override bool PreDraw(ref Color lightColor)
        {
            // two halves of one ring, torn apart by what they did
            float t = Age / (float)Lasts, r = 14f + (34f + 40f * Strong) * (float)Math.Sqrt(t), thick = 11f * (1f - t);
            ArtCells.Begin();

            for (int i = 0; i < 2; i++)
            {
                float pole = i == 0 ? 1f : -1f;
                Vector2 out_ = new Vector2(i == 0 ? -1f : 1f, 0f) * (4f + 14f * t);
                ArtCells.Band(Projectile.Center + out_, r - thick, r, MathHelper.PiOver2 + MathHelper.Pi * i + 0.2f, MathHelper.PiOver2 * 3f + MathHelper.Pi * i - 0.2f,
                    (s, b) => b > 0.7f ? Color.White : b > 0.3f ? PoleMark.Tone(pole) : PoleMark.Deep(pole));
            }

            if (Age < 7)
            {
                float h = 26f * (1f - Age / 7f) + 6f;
                ArtCells.Line(Projectile.Center - new Vector2(0f, h * 1.6f), Projectile.Center + new Vector2(0f, h * 1.6f), Color.White, 3);
                ArtCells.Line(Projectile.Center - new Vector2(h, 0f), Projectile.Center + new Vector2(h, 0f), Color.White, 3);
            }

            ArtCells.End(Color.White, new Color(50, 30, 90), Math.Min(1f, 2f * (1f - t)));
            return false;
        }
    }
}
