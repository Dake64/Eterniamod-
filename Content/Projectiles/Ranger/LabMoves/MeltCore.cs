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
    // THE UNSTABLE PLASMA CANNON, HELD (D-077, 2026-12-24): the plasma gathers at its mouth for as long as you dare. Whole,
    // it is a sun; a moment later it is CRITICAL, and let go then it is the worst thing the lab ever made; and a
    // moment after that it goes off in your hands.
    public class MeltCore : HeldSpell
    {
        private static readonly Color Plasma = new Color(128, 255, 118);
        private static readonly Color Pale = new Color(232, 255, 214);
        private static readonly Color Vein = new Color(178, 92, 250);
        private static readonly Color Deep = new Color(24, 92, 66);

        private int said;

        protected override bool HasElement => false;

        protected override bool Costs => false;

        protected override int Lasts => 900;

        protected override int AtLeast => Math.Max(4, Beat - 3);

        protected override bool Holds(Item item) => item.ModItem is UnstablePlasmaCannon;

        public override bool? CanDamage() => false;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Ranged;
        }

        // 0 a tap, 1 the whole charge.
        public float Charge => MathHelper.Clamp((Uses - 1f) / (UnstablePlasmaCannon.FullUses - 1f), 0f, 1f);

        public bool Critical => Uses >= UnstablePlasmaCannon.FullUses;

        private bool Over => Uses >= UnstablePlasmaCannon.FullUses + UnstablePlasmaCannon.CriticalUses;

        private Vector2 Mouth => Head(63f) + Aim.RotatedBy(Aim.X < 0f ? MathHelper.PiOver2 : -MathHelper.PiOver2) * 8f;

        protected override void Goes()
        {
            if (!Held)
            {
                return;
            }

            float grown = Charge;
            Lighting.AddLight(Mouth, 0.3f + 0.4f * grown, 0.6f + 0.4f * grown, 0.3f);

            if (!Main.dedServ && HeldTicks % 3 == 0)
            {
                Vector2 off = Main.rand.NextVector2CircularEdge(34f, 34f);
                ParticleSystem.Spawn(new PixelParticle(Mouth + off, -off / 13f, Main.rand.NextBool(3) ? Vein : Plasma, 13, 2));
            }

            if (HeldTicks % 16 == 8)
            {
                SoundEngine.PlaySound(SoundID.Item15 with { Volume = 0.35f + 0.25f * grown, Pitch = -0.4f + grown }, Mouth);
            }

            int now = Critical ? 2 : grown > 0f ? 1 : 0;

            if (now > said)
            {
                said = now;

                if (now == 2)
                {
                    SoundEngine.PlaySound(SoundID.MaxMana with { Volume = 0.8f, Pitch = 0.7f }, Mouth);
                    ParticleBursts.Ring(Mouth, Color.White, 34f, 8f, 12, 2);
                }
            }

            if (Mine && Over)
            {
                (Owner.HeldItem.ModItem as UnstablePlasmaCannon)?.Melts(Owner, Projectile);
                Projectile.Kill();
            }
        }

        protected override void LetGo()
        {
            Projectile.timeLeft = Math.Min(Projectile.timeLeft, 2);

            if (Mine && !Owner.dead && Owner.HeldItem.ModItem is UnstablePlasmaCannon gun)
            {
                gun.Loose(Owner, Projectile, Aim, Charge, Critical);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Held)
            {
                return false;
            }

            // a ball that will not stay round
            float grown = Charge, shake = Critical ? 2.4f : 1.2f * grown;
            Vector2 at = Mouth + new Vector2(Hash(HeldTicks) - 0.5f, Hash(HeldTicks + 7) - 0.5f) * shake * 2f;
            float r = MathHelper.Lerp(5f, 19f, Math.Min(1f, Uses) * 0.35f + 0.65f * grown);
            float time = HeldTicks * 0.09f;
            bool white = Critical;
            ArtCells.Begin();
            SpellArt.Cells(at, r * 1.5f, r * 1.5f, (dx, dy) =>
            {
                float d = (float)Math.Sqrt(dx * dx + dy * dy), a = (float)Math.Atan2(dy, dx);
                float edge = r * (1f + (0.05f + 0.06f * grown) * (float)(Math.Sin(a * 4f + time * 3f) + 0.7 * Math.Sin(a * 7f - time * 4f)));

                if (d > edge)
                {
                    return Color.Transparent;
                }

                float vein = (float)Math.Sin(a * 2f + d * 0.4f - time * 5f) * (float)Math.Sin(d * 0.55f + time * 2f);
                return d < edge * 0.34f ? Color.White : vein > 0.55f ? Vein : d > edge * 0.84f ? Deep : white ? Pale : d < edge * 0.6f ? Pale : Plasma;
            });
            ArtCells.End(Color.White, white ? Vein : Deep);
            ShotFx.Halo(at, Plasma, 1 + (int)(2f * grown), 0.25f + 0.2f * grown);

            // the needle of it: a ring that shuts, and turns red-hot when it should be let go
            if (Mine)
            {
                float whole = Math.Min(1f, Uses / (UnstablePlasmaCannon.FullUses + UnstablePlasmaCannon.CriticalUses)), mark = UnstablePlasmaCannon.FullUses / (UnstablePlasmaCannon.FullUses + UnstablePlasmaCannon.CriticalUses);
                Vector2 dial = Owner.Top - new Vector2(0f, 30f * Owner.gravDir);
                const float Top = -MathHelper.PiOver2;
                ArtCells.Begin();
                ArtCells.Band(dial, 11f, 15.5f, Top, Top + MathHelper.TwoPi, (s, b) => s > mark ? (Critical ? Color.White : new Color(255, 92, 110)) : s < whole ? Plasma : Deep);
                Vector2 hand = (Top + MathHelper.TwoPi * whole).ToRotationVector2();
                ArtCells.Line(dial + hand * 4f, dial + hand * 18f, Color.White, 2);
                ArtCells.End(Color.White, new Color(14, 30, 34), 0.95f);
            }

            return false;
        }
    }
}
