using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Curses
{
    // THE HOURGLASS (D-077, 2026-12-24): the Scepter of the End sets it over the foe it strikes. Every blow lets a grain
    // through; when the last has fallen, so does the sentence. The right click passes them all at once, each for
    // the grains that have run. A foe left alone long enough is let off.
    //
    // ai[1] the grains that have run; under zero, minus that many, once the sentence has been passed. ai[2]
    // the foe (index plus one).
    public class EndGlass : CurseSpell
    {
        private const int Falls = 10;               // the blade comes down
        private const int EndTicks = Falls + 18;

        private float run;
        private int turned;

        protected override int Lasts => ScepterOfTheEnd.GlassTicks;

        protected override int Size => 20;

        public bool Waits => State >= 0f;

        public int Grains => (int)Math.Abs(State);

        private int Fall => (int)Projectile.localAI[1];

        // A blow of the Scepter's on this foe: a grain through its glass, or a new glass. On the caster's client.
        public static void Turn(Projectile blade, NPC foe)
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == blade.owner && p.ModProjectile is EndGlass glass && (int)p.ai[2] == foe.whoAmI + 1)
                {
                    if (glass.Waits)
                    {
                        p.damage = Math.Max(p.damage, blade.damage);
                        p.ai[1]++;
                        p.timeLeft = glass.Lasts;
                        p.netUpdate = true;

                        if (glass.Grains >= ScepterOfTheEnd.FullGlass)
                        {
                            glass.Pass();
                        }

                        return;
                    }
                }
            }

            Projectile.NewProjectile(blade.GetSource_FromThis(), foe.Center, Vector2.Zero, ModContent.ProjectileType<EndGlass>(), blade.damage, 0f, blade.owner,
                0f, 1f, foe.whoAmI + 1f);
        }

        public void Pass()
        {
            if (!Waits || Grains == 0)
            {
                return;
            }

            State = -State;
            Projectile.timeLeft = EndTicks;
            Projectile.netUpdate = true;
        }

        public override bool ShouldUpdatePosition() => false;

        protected override void Lives()
        {
            NPC foe = FoeOf(Third);

            if (foe != null)
            {
                Projectile.Center = foe.Center;
            }
            else if (Waits)
            {
                Projectile.timeLeft = Math.Min(Projectile.timeLeft, 2);
                return;
            }

            if (Waits)
            {
                if (run < State - 0.98f)
                {
                    turned = 8;
                }

                run = MathHelper.Lerp(run, State, 0.2f);
                turned = Math.Max(0, turned - 1);
                Lighting.AddLight(Projectile.Center, 0.4f, 0.1f, 0.12f);
                return;
            }

            Projectile.localAI[1]++;

            if (Fall == 1)
            {
                SoundEngine.PlaySound(SoundID.Shatter with { Volume = 0.6f, Pitch = 0.2f }, Projectile.Center);
                ShotFx.Shards(Glass(foe), CurseArt.Blood[0], 10, 3.4f, 0.16f, 26);
            }

            if (Fall == Falls)
            {
                bool full = Grains >= ScepterOfTheEnd.FullGlass;
                SoundEngine.PlaySound(SoundID.Item71 with { Volume = 0.9f, Pitch = -0.6f }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.4f, Pitch = -0.2f }, Projectile.Center);
                ParticleBursts.Flash(Projectile.Center, CurseArt.Blood[1], 1, full ? 6 : 4, 10);
                ParticleBursts.Ring(Projectile.Center, CurseArt.Blood[1], 10f, full ? 110f : 60f, 18, 3);
                ParticleBursts.Sparks(Projectile.Center, CurseArt.Blood[0], full ? 26 : 12, 8f, 26);
                ShotFx.Punch(Projectile.Center, full ? 5f : 2.4f, 12);
            }
        }

        private Vector2 Glass(NPC foe) => Projectile.Center - new Vector2(0f, (foe?.height ?? 40) * 0.5f + 34f);

        public override bool? CanDamage() => !Waits && Fall >= Falls && Fall < Falls + 3 ? null : false;

        public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Third - 1 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => true;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= Grains * (Grains >= ScepterOfTheEnd.FullGlass ? ScepterOfTheEnd.FullShare : ScepterOfTheEnd.EarlyShare);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color[] b = CurseArt.Blood;
            NPC foe = FoeOf(Third);
            Vector2 at = Glass(foe);

            if (Waits)
            {
                float seen = Math.Min(MathHelper.Clamp(Age / 8f, 0f, 1f), MathHelper.Clamp(Projectile.timeLeft / 40f, 0f, 1f));
                float gone = MathHelper.Clamp(run / ScepterOfTheEnd.FullGlass, 0f, 1f);
                float shake = turned > 0 ? (float)Math.Sin(turned * 2.2f) * 2.5f : 0f;
                ArtCells.Begin();
                ArtCells.Strip(at - new Vector2(-shake, 24f), Vector2.UnitY, 48f, 17f, (s, o) =>
                {
                    float a = Math.Abs(o), half = Math.Abs(s - 24f);

                    // two plates of black iron, two bulbs with a waist between
                    if (half > 19f)
                    {
                        return a > 16f ? Color.Transparent : half > 21.5f ? new Color(120, 96, 116) : new Color(64, 44, 66);
                    }

                    if (a is > 12f and < 15f)
                    {
                        return new Color(64, 44, 66);
                    }

                    float wall = 2f + 9.5f * (float)Math.Sin(MathHelper.Clamp(half / 19f, 0f, 1f) * MathHelper.PiOver2);

                    if (a > wall)
                    {
                        return Color.Transparent;
                    }

                    if (a > wall - 1.8f)
                    {
                        return new Color(214, 190, 210);
                    }

                    // the sand left above, the sand that has run, the thread between
                    bool above = s < 24f;
                    bool sand = above ? s > 6f + 17f * gone : s > 43f - 17f * gone + a * 0.35f;

                    if (sand || a < 1.4f && !above && gone < 1f)
                    {
                        return o < -2f ? b[1] : b[2];
                    }

                    return new Color(44, 18, 40);
                });
                ArtCells.End(Color.White, new Color(20, 8, 22), seen);
                return false;
            }

            // the sentence: a blade as wide as the foe, out of the dark over it
            float t = MathHelper.Clamp(Fall / (float)Falls, 0f, 1f), fade = MathHelper.Clamp((EndTicks - Fall) / 12f, 0f, 1f);
            float wide = MathHelper.Clamp((foe?.width ?? 40) * 0.6f + 14f, 28f, 74f) * (Grains >= ScepterOfTheEnd.FullGlass ? 1.2f : 0.9f);
            float drop = MathHelper.Lerp(-190f, 14f, t * t * t);
            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center + new Vector2(0f, drop - 92f), Vector2.UnitY, 104f, wide + 4f, (s, o) =>
            {
                // slanted edge, two holes for the ropes
                float end = 92f - (o + wide) * 0.28f;

                if (Math.Abs(o) > wide || s > end || s < 30f)
                {
                    return Color.Transparent;
                }

                if (s < 38f)
                {
                    return new Color(58, 40, 60);
                }

                return end - s < 4f ? b[0] : end - s < 11f ? b[1] : Math.Abs(o + s * 0.4f - 20f) < 4f ? new Color(150, 40, 66) : o < 0f ? new Color(96, 18, 44) : new Color(66, 10, 34);
            });
            ArtCells.End(Color.White, new Color(18, 4, 14), fade);

            // the two ropes it hung from, let go
            if (t < 1f)
            {
                ArtCells.Begin();

                foreach (float side in new[] { -0.62f, 0.62f })
                {
                    ArtCells.Strip(Projectile.Center + new Vector2(wide * side, drop - 62f), -Vector2.UnitY, 150f, 3f, (s, o) =>
                        Math.Abs(o) > 1.4f || s > 40f + 110f * (1f - t) ? Color.Transparent : (int)(s / 6f) % 2 == 0 ? new Color(170, 140, 120) : new Color(112, 84, 80));
                }

                ArtCells.End(Color.White, new Color(18, 4, 14), 0.9f);
            }

            return false;
        }
    }
}
