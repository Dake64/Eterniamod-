using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Curses
{
    // A SIN COMMITTED (D-077, 2026-12-24): the Grimoire of Sin's right click, where you point. Gluttony eats and heals you,
    // Wrath strikes with a fist of fire, Sloth weighs on lesser foes for three seconds, Greed takes Energy, Envy
    // looks at three foes and strikes them, Lust draws them together, Pride crowns you: your next bolt is three
    // times the blow (GrimoireOfSin). ai[1] the sin.
    public class SinDeed : CurseSpell
    {
        private const float Radius = 84f;

        private readonly int[] looked = { -1, -1, -1 };

        private int Sin => Math.Clamp((int)State, 0, SinWheel.Sins - 1);

        protected override int Lasts => 200;

        protected override int Size => 30;

        protected override int MostFoes => Sin == SinWheel.Envy ? 3 : 6;

        private int Ends => Sin == SinWheel.Sloth ? 190 : Sin == SinWheel.Lust ? 44 : 34;

        // When it strikes, and for how many ticks.
        private int Strikes => Sin == SinWheel.Lust ? 26 : 11;

        public override bool ShouldUpdatePosition() => false;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item103 with { Volume = 0.6f, Pitch = 0.1f * Sin - 0.3f }, Projectile.Center);
            ParticleBursts.Ring(Projectile.Center, SinWheel.TintOf(Sin), 10f, Radius, 16, 2);

            if (!Mine)
            {
                return;
            }

            if (Sin == SinWheel.Gluttony)
            {
                Owner.Heal(GrimoireOfSin.GluttonHeal);
            }
            else if (Sin == SinWheel.Greed)
            {
                HandBack(Owner, GrimoireOfSin.GreedEnergy);
            }
            else if (Sin == SinWheel.Envy)
            {
                for (int i = 0; i < looked.Length; i++)
                {
                    looked[i] = Nearest(Projectile.Center, 380f, npc => Array.IndexOf(looked, npc.whoAmI) < 0)?.whoAmI ?? -1;
                }
            }
        }

        protected override void Lives()
        {
            Color tint = SinWheel.TintOf(Sin);
            Lighting.AddLight(Projectile.Center, tint.ToVector3() * 0.7f);

            if (Age >= Ends)
            {
                Projectile.Kill();
                return;
            }

            if (Sin is SinWheel.Sloth or SinWheel.Lust)
            {
                Moves();
            }

            if (Age == Strikes && Sin == SinWheel.Wrath)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.7f, Pitch = -0.2f }, Projectile.Center);
                ParticleBursts.Flash(Projectile.Center, tint, 1, 5, 10);
                ParticleBursts.Sparks(Projectile.Center, CurseArt.Blood[0], 18, 8f, 24);
                ShotFx.Punch(Projectile.Center, 4f, 11);
            }

            if (Age == Strikes && Sin == SinWheel.Envy)
            {
                SoundEngine.PlaySound(SoundID.Item33 with { Volume = 0.45f, Pitch = -0.3f }, Projectile.Center);
            }

            if (!Main.dedServ && Sin is SinWheel.Gluttony or SinWheel.Greed or SinWheel.Pride && Age % 2 == 0)
            {
                Vector2 to = Owner.MountedCenter - Projectile.Center;
                Vector2 off = Main.rand.NextVector2Circular(30f, 30f);
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + off, (to - off) / 20f, tint, 20));
            }
        }

        // Sloth and Lust move them: on the server.
        private void Moves()
        {
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                float far = Vector2.Distance(npc.Center, Projectile.Center);

                if (!Light(npc) || far > Radius * (Sin == SinWheel.Lust ? 2.6f : 1.7f))
                {
                    continue;
                }

                if (Sin == SinWheel.Sloth)
                {
                    npc.velocity.X *= 0.86f;
                    npc.velocity.Y *= npc.noGravity ? 0.86f : 1f;
                }
                else if (far > 12f)
                {
                    npc.velocity = Vector2.Lerp(npc.velocity, (Projectile.Center - npc.Center) / far * 9f, 0.2f);
                }

                npc.netUpdate |= Age % 10 == 0;
            }
        }

        public override bool? CanDamage() => Sin is SinWheel.Wrath or SinWheel.Envy or SinWheel.Lust or SinWheel.Gluttony && Age >= Strikes && Age < Strikes + 3 ? null : false;

        public override bool? CanHitNPC(NPC target) => Sin == SinWheel.Envy && Array.IndexOf(looked, target.whoAmI) < 0 ? false : base.CanHitNPC(target);

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            Sin == SinWheel.Envy || CircleHits(targetHitbox, Projectile.Center, Sin == SinWheel.Gluttony ? Radius * 0.6f : Radius);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= Sin switch
            {
                SinWheel.Wrath => GrimoireOfSin.WrathShare,
                SinWheel.Envy => GrimoireOfSin.EnvyShare,
                _ => GrimoireOfSin.LesserShare,
            };
            modifiers.Knockback *= Sin == SinWheel.Wrath ? 2f : 0f;
        }

        protected override void Curses(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ParticleBursts.Sparks(target.Center, SinWheel.TintOf(Sin), 6, 4f, 18);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color tint = SinWheel.TintOf(Sin);
            float t = Age / (float)Ends;
            float seen = Math.Min(MathHelper.Clamp(Age / 6f, 0f, 1f), MathHelper.Clamp((Ends - Age) / 10f, 0f, 1f));

            switch (Sin)
            {
                case SinWheel.Wrath:
                    Fist(tint);
                    return false;

                case SinWheel.Sloth:
                case SinWheel.Lust:
                {
                    // a slow whirl on the ground of the air: out for the one, in for the other
                    float r = Radius * (Sin == SinWheel.Lust ? 1.5f * (1f - 0.7f * t) : 1.5f), way = Sin == SinWheel.Lust ? 1f : -0.3f;
                    SpellArt.Fill(Projectile.Center, r, r * 0.62f, (dx, dy) =>
                    {
                        float x = dx / r, y = dy / (r * 0.62f), away = (float)Math.Sqrt(x * x + y * y);

                        if (away > 1f)
                        {
                            return Color.Transparent;
                        }

                        float arm = (float)Math.Sin(3f * (float)Math.Atan2(y, x) + away * 9f + Age * 0.16f * way);
                        return away > 0.94f || arm > 0.72f ? Veil(tint, 0.6f) : arm > 0.45f ? Veil(tint, 0.25f) : Veil(CurseArt.Blood[3], 0.2f);
                    }, seen);
                    break;
                }

                case SinWheel.Envy:
                    for (int i = 0; i < Main.maxNPCs; i++)
                    {
                        if (Array.IndexOf(looked, i) >= 0 && Main.npc[i].active && Age >= Strikes - 2 && Age < Strikes + 12)
                        {
                            SpellArt.Lightning(Projectile.Center, Main.npc[i].Center, 2f, Projectile.identity + Age / 3, 8f, 0f, CurseArt.Green, 1f - (Age - Strikes + 2) / 14f);
                        }
                    }

                    break;
            }

            // its sign, large
            ArtCells.Begin();
            float open = Sin == SinWheel.Gluttony && Age < Strikes ? 1f : 0f;
            SinWheel.Sign(Projectile.Center - new Vector2(0f, open * 4f), Sin, Sin == SinWheel.Sloth ? 3 : 4, tint);
            ArtCells.End(Color.White, new Color(40, 6, 24), seen);
            return false;
        }

        // Wrath: a fist that comes down in fire.
        private void Fist(Color tint)
        {
            float down = MathHelper.Clamp(Age / (float)Strikes, 0f, 1f);
            down *= down;

            if (Age >= Strikes)
            {
                SpellArt.Blast(Projectile.Center, Radius, (Age - Strikes) / (float)(Ends - Strikes), Projectile.identity, SpellArt.Fire, CurseArt.Blood);
            }

            if (Age > Strikes + 6)
            {
                return;
            }

            Color[] b = CurseArt.Blood;
            Vector2 at = Projectile.Center - new Vector2(0f, 130f * (1f - down));
            ArtCells.Begin();
            ArtCells.Strip(at - new Vector2(0f, 58f), Vector2.UnitY, 74f, 26f, (s, o) =>
            {
                float a = Math.Abs(o);

                // the arm, then four knuckles
                if (s < 34f)
                {
                    return a > 13f - s * 0.08f + (float)Math.Sin(s * 0.5f - Age) * 2f ? Color.Transparent : o < -4f ? b[1] : o < 6f ? b[2] : b[3];
                }

                float knuckle = 74f - 7f * (float)Math.Pow(Math.Abs((o + 52f) % 13f - 6.5f) / 6.5f, 2) - a * 0.1f;

                if (a > 24f || s > knuckle || s < 34f + (a - 13f))
                {
                    return Color.Transparent;
                }

                return s > 52f && Math.Abs((o + 52f) % 13f) < 2f ? b[3] : s > 66f || o < -14f ? b[0] : o < 4f ? b[1] : b[2];
            });
            ArtCells.End(Color.White, b[3]);
        }
    }
}
