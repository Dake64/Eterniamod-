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
    // THE FUSION RIFLE, GATHERING (D-077, 2026-12-25): seven cells light up one after another, each with its note a little higher, and
    // when the last one is lit all seven slugs leave at once. Let go before, and only what was paid for leaves.
    // Kept down, it starts over.
    public class FusionCharge : HeldEnergy
    {
        private static readonly Color White = new Color(255, 255, 255);
        private static readonly Color Gold = new Color(255, 222, 118);
        private static readonly Color Sky = new Color(120, 210, 255);
        private static readonly Color Dim = new Color(48, 62, 84);

        private float from;
        private int lit;

        protected override int Lasts => 900;

        // (a tap is a slug, no quicker than its use time)
        protected override int AtLeast => Math.Max(4, Beat - 3);

        protected override bool Holds(Item item) => item.ModItem is FusionRifle;

        public override bool? CanDamage() => false;

        public float Charge => MathHelper.Clamp((Uses - from) / FusionRifle.ChargeUses, 0f, 1f);

        protected override void Goes()
        {
            if (!Held)
            {
                return;
            }

            int now = Math.Min(FusionRifle.Slugs, (int)(Charge * FusionRifle.Slugs + 0.01f));
            Lighting.AddLight(Muzzle, 0.3f + 0.5f * Charge, 0.5f * Charge + 0.2f, 0.5f);

            if (now > lit)
            {
                lit = now;
                SoundEngine.PlaySound(SoundID.Item15 with { Volume = 0.45f, Pitch = -0.5f + 0.18f * lit }, Muzzle);
                ShotFx.Twinkle(Muzzle, Gold, 2, 8);
            }

            if (Charge >= 1f)
            {
                Loose(FusionRifle.Slugs, FusionRifle.SlugShare);
                from = Uses;
                lit = 0;
            }
        }

        protected override void LetGo()
        {
            Projectile.timeLeft = Math.Min(Projectile.timeLeft, 2);
            int paid = (int)(Uses - from + 0.5f);

            if (!Owner.dead && Charge < 1f && paid > 0)
            {
                Loose(Math.Min(paid, (int)FusionRifle.ChargeUses), 1f);
            }
        }

        private void Loose(int slugs, float share)
        {
            bool all = slugs == FusionRifle.Slugs;
            SoundEngine.PlaySound(SoundID.Item91 with { Volume = all ? 0.9f : 0.6f, Pitch = all ? -0.35f : 0f }, Muzzle);
            ParticleBursts.Flash(Muzzle, Gold, 1, all ? 4 : 2, 8);
            ShotFx.Cone(Muzzle, Aim, Gold, all ? 14 : 4, 8f, 0.4f, 16);

            if (all)
            {
                SoundEngine.PlaySound(SoundID.Item38 with { Volume = 0.6f, Pitch = 0.1f }, Muzzle);
                ParticleBursts.Ring(Muzzle, Sky, 6f, 44f, 14, 2);
            }

            if (Mine && Owner.HeldItem.ModItem is FusionRifle gun)
            {
                gun.Loose(Owner, Projectile, Head(24f), Aim, slugs, share);
                Owner.velocity -= Aim * (all ? 1.6f : 0.4f);
                ShotFx.Punch(Muzzle, all ? 2.4f : 0.8f, 8);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Held)
            {
                return false;
            }

            // the seven cells, on a dial round the mouth
            Vector2 mouth = Muzzle;
            ShotFx.Halo(mouth, Color.Lerp(Sky, Gold, Charge), 1 + (int)(2f * Charge), 0.25f + 0.3f * Charge);
            ArtCells.Begin();

            for (int i = 0; i < FusionRifle.Slugs; i++)
            {
                float a = Aim.ToRotation() + MathHelper.TwoPi * (i + 0.5f) / FusionRifle.Slugs + MathHelper.Pi, reach = 17f - 6f * Charge;
                bool on = i < lit;
                Vector2 at = mouth + a.ToRotationVector2() * reach;
                ArtCells.Dot(at, on ? i == lit - 1 ? White : Gold : Dim, on ? 3 : 2);

                if (on)
                {
                    ArtCells.Line(at, Vector2.Lerp(at, mouth, 0.6f), Glow(Gold, 0.8f));
                }
            }

            ArtCells.Dot(mouth, White, 1 + (int)(3f * Charge));
            ArtCells.End(Color.White, new Color(14, 20, 34));
            return false;
        }
    }
}
