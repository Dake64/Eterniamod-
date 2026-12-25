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
    // THE HYPER BEAM, GATHERED (D-077, 2026-12-25): the right button. Feet planted, the light comes from the ground, from the air,
    // from everywhere, and packs itself at the mouth for as long as you hold it; let go, and it is KiWave.
    public class KiCharge : HeldEnergy
    {
        private static readonly Color White = new Color(255, 250, 255);
        private static readonly Color Pink = new Color(255, 168, 246);
        private static readonly Color Magenta = new Color(226, 74, 206);
        private static readonly Color Deep = new Color(82, 26, 104);

        private bool whole;

        protected override bool RightButton => true;

        protected override int Lasts => 900;

        protected override int AtLeast => Math.Max(4, Beat - 3);

        protected override bool Holds(Item item) => item.ModItem is HyperBeam;

        public override bool? CanDamage() => false;

        public float Charge => MathHelper.Clamp(Uses / HyperBeam.KiUses, 0f, 1f);

        // (whole, it asks for no more heat)
        protected override bool Costs => Uses <= HyperBeam.KiUses;

        private Vector2 Mouth => Muzzle + Aim * 10f;

        protected override void Goes()
        {
            if (!Held)
            {
                return;
            }

            // planted: nothing moves them, up, down or aside
            Owner.velocity.X = 0f;
            Owner.velocity.Y = Math.Max(Owner.velocity.Y, 0f) * 0.86f;
            Owner.fallStart = (int)(Owner.position.Y / 16f);
            float grown = Charge;
            Lighting.AddLight(Mouth, 1.1f * grown, 0.4f * grown, 1f * grown);

            if (HeldTicks % 12 == 1)
            {
                SoundEngine.PlaySound(SoundID.Item15 with { Volume = 0.3f + 0.35f * grown, Pitch = -0.6f + 0.9f * grown }, Mouth);
            }

            if (grown >= 1f && !whole)
            {
                whole = true;
                SoundEngine.PlaySound(SoundID.MaxMana with { Volume = 0.9f, Pitch = 0.4f }, Mouth);
                ParticleBursts.Ring(Mouth, White, 60f, 8f, 16, 3);
            }

            if (Main.dedServ)
            {
                return;
            }

            if (HeldTicks % 2 == 0)
            {
                Vector2 off = Main.rand.NextVector2CircularEdge(54f, 54f);
                ParticleSystem.Spawn(new PixelParticle(Mouth + off, -off / 15f, Main.rand.NextBool() ? Pink : Magenta, 15, 2));
            }

            // stones that lift off the floor round their feet
            if (HeldTicks % 5 == 0 && Owner.velocity.Y == 0f)
            {
                Vector2 foot = Owner.Bottom + new Vector2(Main.rand.NextFloat(-44f, 44f), -2f);
                ParticleSystem.Spawn(new PixelParticle(foot, new Vector2(0f, -1f - 1.4f * grown), new Color(150, 124, 128), 34, 2) { Glowing = false });
            }

            ShotFx.Punch(Mouth, 0.5f * grown, 3);
        }

        protected override void LetGo()
        {
            Projectile.timeLeft = Math.Min(Projectile.timeLeft, 2);

            if (Mine && !Owner.dead && Uses >= HyperBeam.KiLeast)
            {
                float uses = Math.Min(Uses, HyperBeam.KiUses);
                Send<KiWave>(Mouth, Vector2.Zero, uses * HyperBeam.KiPerUse / HyperBeam.KiHits, Aim.ToRotation(), Charge);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Held)
            {
                return false;
            }

            float grown = Charge, r = 4f + 13f * grown + (HeldTicks % 4 < 2 ? 1.2f : 0f), time = HeldTicks * 0.12f;
            Vector2 mouth = Mouth;
            ShotFx.Halo(mouth, Magenta, 1 + (int)(3f * grown), 0.4f);
            ArtCells.Begin();
            SpellArt.Cells(mouth, r * 1.2f, r * 1.2f, (dx, dy) =>
            {
                float d = (float)Math.Sqrt(dx * dx + dy * dy) / r, a = (float)Math.Atan2(dy, dx);

                if (d > 1f + 0.06f * (float)Math.Sin(a * 6f + time * 5f))
                {
                    return Color.Transparent;
                }

                return d < 0.5f ? White : (float)Math.Sin(a * 3f + d * 6f - time * 6f) > 0.2f || d < 0.68f ? Pink : Magenta;
            });

            // rays that come and go round it
            for (int i = 0; i < 6; i++)
            {
                float a = i * MathHelper.TwoPi / 6f + HeldTicks / 7 * 0.9f, from = r + 3f, long1 = (8f + 16f * grown) * Hash(i * 7 + HeldTicks / 7);
                Vector2 way = a.ToRotationVector2();
                ArtCells.Line(mouth + way * from, mouth + way * (from + long1), Glow(Pink, 0.9f));
            }

            ArtCells.End(Color.White, Deep);
            return false;
        }
    }
}
