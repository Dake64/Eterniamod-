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

namespace Eternia.Content.Projectiles.Ranger.EnergyMoves
{
    // ONE RAY, IN SEVEN (D-077, 2026-12-25): each colour goes to one of the seven nearest foes, and with fewer foes than colours some
    // foe has more than one. One blow a foe, as many shares as colours on it.
    //
    // Its velocity is the way the ray came.
    public class PrismFan : EnergyMove
    {
        private readonly Vector2[] ends = new Vector2[7];
        private readonly int[] foes = new int[7];

        protected override int Lasts => 13;

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Age <= 2 ? null : false;

        public override bool? CanHitNPC(NPC target) => Array.IndexOf(foes, target.whoAmI + 1) >= 0 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => true;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            int on = 0;

            for (int i = 0; i < foes.Length; i++)
            {
                on += foes[i] == target.whoAmI + 1 ? 1 : 0;
            }

            modifiers.SourceDamage *= Math.Max(1, on);
        }

        protected override void Begins()
        {
            int found = 0;

            for (; found < foes.Length; found++)
            {
                NPC foe = Nearest(Projectile.Center, CelestialBeam.FanReach, npc => Array.IndexOf(foes, npc.whoAmI + 1) < 0 && Collision.CanHitLine(Projectile.Center, 1, 1, npc.position, npc.width, npc.height));

                if (foe == null)
                {
                    break;
                }

                foes[found] = foe.whoAmI + 1;
            }

            for (int i = 0; i < foes.Length; i++)
            {
                if (found > 0)
                {
                    foes[i] = foes[i % found];
                    NPC foe = Main.npc[foes[i] - 1];
                    ends[i] = foe.Center + new Vector2(0f, ((i / found) - (foes.Length / found - 1) / 2f) * Math.Min(8f, foe.height / 6f));
                }
                else
                {
                    Vector2 way = Projectile.velocity.RotatedBy((i - 3) * 0.16f);
                    ends[i] = Projectile.Center + way * Clear(Projectile.Center, way, CelestialBeam.FanReach * 0.7f);
                }
            }

            if (Projectile.identity % 2 == 0)
            {
                SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.3f, Pitch = 0.2f + 0.1f * (Projectile.identity % 5), MaxInstances = 4 }, Projectile.Center);
            }
        }

        protected override void Lives() => Lighting.AddLight(Projectile.Center, 0.8f, 0.8f, 0.8f);

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            int first = Math.Max(0, Array.IndexOf(foes, target.whoAmI + 1));
            ParticleBursts.Sparks(target.Center, CelestialPrism.Rainbow[first], 3, 5f, 14);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float fade = Projectile.timeLeft / (float)Lasts;
            ArtCells.Begin();

            for (int i = 0; i < ends.Length; i++)
            {
                // each leaves in its place in the fan and bends to its foe
                Vector2 from = Projectile.Center, to = ends[i], bend = from + Projectile.velocity.RotatedBy((i - 3) * 0.3f) * Vector2.Distance(from, to) * 0.45f;
                int steps = Math.Max(8, (int)(Vector2.Distance(from, to) / 2.4f));

                for (int k = 0; k <= steps; k++)
                {
                    float t = k / (float)steps;
                    Vector2 at = Vector2.Lerp(Vector2.Lerp(from, bend, t), Vector2.Lerp(bend, to, t), t);
                    ArtCells.Dot(at, CelestialPrism.Rainbow[i], fade > 0.55f ? 2 : 1);
                }

                ArtCells.Dot(to, Color.White, fade > 0.4f ? 3 : 2);
            }

            ArtCells.End(Color.White, Color.Transparent, Math.Min(1f, fade * 1.8f));
            return false;
        }
    }
}
