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
    // THE PHOTON BLASTER, KEPT DOWN (D-077, 2026-12-25): the first shot leaves at once, as always. Keep the button and the light
    // stays in the barrel, in three steps you can see and hear -- amber, green, blue -- until you let go.
    public class BusterCharge : HeldEnergy
    {
        public static readonly Color[] Steps = { new Color(255, 240, 170), new Color(255, 190, 70), new Color(110, 246, 150), new Color(112, 200, 255) };

        private int said;

        protected override int Lasts => 900;

        // (a tap is a shot, no quicker than its use time)
        protected override int AtLeast => Math.Max(4, Beat - 3);

        protected override bool Holds(Item item) => item.ModItem is PhotonBlaster;

        // (once whole it only waits)
        protected override bool Costs => Uses <= PhotonBlaster.ThirdUses;

        public override bool? CanDamage() => false;

        public int Level => PhotonBlaster.LevelOf(Uses);

        protected override void Goes()
        {
            if (!Held)
            {
                return;
            }

            int level = Level;
            Color tone = Steps[level];
            Lighting.AddLight(Muzzle, tone.ToVector3() * (0.25f + 0.25f * level));

            if (level > said)
            {
                said = level;
                SoundEngine.PlaySound(SoundID.MaxMana with { Volume = 0.55f + 0.1f * level, Pitch = -0.5f + 0.4f * level }, Muzzle);
                ParticleBursts.Ring(Owner.Center, tone, 40f, 8f, 14, 2);
                ShotFx.Twinkle(Muzzle, Color.White, 3 + 2 * level, 12);
            }

            if (Uses > 1f && HeldTicks % 14 == 0)
            {
                SoundEngine.PlaySound(SoundID.Item15 with { Volume = 0.25f + 0.08f * level, Pitch = -0.2f + 0.3f * level }, Muzzle);
            }

            // light runs in from all round
            if (!Main.dedServ && Uses > 0.8f && HeldTicks % (level > 1 ? 2 : 3) == 0)
            {
                Vector2 off = Main.rand.NextVector2CircularEdge(30f + 8f * level, 30f + 8f * level);
                ParticleSystem.Spawn(new PixelParticle(Owner.Center + off, -off / 12f + Owner.velocity, tone, 12, 2));
            }
        }

        protected override void LetGo()
        {
            Projectile.timeLeft = Math.Min(Projectile.timeLeft, 2);
            int level = Level;

            if (level > 0 && !Owner.dead)
            {
                SoundEngine.PlaySound(SoundID.Item91 with { Volume = 0.7f + 0.1f * level, Pitch = 0.1f - 0.25f * level }, Muzzle);
                ParticleBursts.Flash(Muzzle, Steps[level], 1, 1 + level, 8);
                ShotFx.Cone(Muzzle, Aim, Steps[level], 4 * level, 6f, 0.6f, 16);

                if (Mine)
                {
                    Send<BusterShot>(Head(20f), Aim * PhotonBlaster.BusterSpeed, PhotonBlaster.ShareOf(level), level);
                    ShotFx.Punch(Muzzle, 0.8f * level, 8);
                    Owner.velocity -= Aim * 0.7f * level;
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Held || Uses < 0.8f)
            {
                return false;
            }

            int level = Level;
            Color tone = Steps[level];
            float r = 3.5f + 2.6f * level + (HeldTicks % 4 < 2 ? 0.8f : 0f), spin = HeldTicks * 0.22f;
            ShotFx.Halo(Muzzle, tone, 1 + level / 2, 0.4f);
            ArtCells.Begin();
            SpellArt.Cells(Muzzle, r + 2f, r + 2f, (dx, dy) =>
            {
                float d = (float)Math.Sqrt(dx * dx + dy * dy);
                return d > r ? Color.Transparent : d < r * 0.5f ? Color.White : tone;
            });

            // one ring for each step it has taken, each on its own way round
            for (int i = 1; i <= level; i++)
            {
                float at = spin * (i % 2 == 0 ? -1f : 1f) + i * 2f;
                ArtCells.Band(Muzzle, r + 3f * i, r + 3f * i + 2f, at, at + 3.6f, (s, b) => s < 0.2f ? Color.White : Steps[i]);
            }

            ArtCells.End(Color.White, Color.Transparent);
            return false;
        }
    }
}
