using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Guardian;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // THE JUNGLE STINGER'S HIVE (D-077, 2026-12-24): the arrow that strikes is a hive, and it takes. Every arrow
    // after it shakes it: it grows a comb and wasps come out. Its foe dead, it drops where they stood and
    // goes on by itself, letting wasps out at whoever comes near.
    //
    // ai[0] the foe (0: it fell), ai[1] its combs.
    public class StingerHive : StuckSpell
    {
        private static readonly Color[] Wax = { new Color(255, 236, 150), new Color(240, 184, 62), new Color(186, 118, 32), new Color(96, 54, 24) };

        private float fall;
        private bool dropped;
        private int shaken;

        protected override int Lasts => JungleStinger.HiveTicks;

        protected override int Size => 20;

        // Another arrow: a comb more, and its wasps. On the archer's client.
        public void Shake(int damage)
        {
            Feed(JungleStinger.Combs);
            Projectile.damage = damage;
            shaken = 10;

            for (int i = 0; i < (State >= JungleStinger.Combs ? 2 : 1); i++)
            {
                Release(State >= JungleStinger.Combs ? 0.5f : 1f);
            }
        }

        private void Release(float part) =>
            Spawn<HiveWasp>(Projectile.Center, Main.rand.NextVector2CircularEdge(3.4f, 3.4f) - new Vector2(0f, 1.5f), JungleStinger.WaspShare * part, 0f, false);

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item97 with { Volume = 0.35f, Pitch = 0.2f }, Projectile.Center);
            shaken = 10;
        }

        protected override void Rides(NPC foe) => Buzz();

        private void Buzz()
        {
            shaken = Math.Max(0, shaken - 1);

            if (!Main.dedServ && Age % 14 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2Circular(12f, 12f), Main.rand.NextVector2Circular(0.8f, 0.8f), Wax[0], 16));
            }
        }

        protected override void Lost()
        {
            if (!dropped)
            {
                dropped = true;
                Projectile.timeLeft = Math.Min(Projectile.timeLeft, JungleStinger.FallenTicks);
                Projectile.velocity = Vector2.Zero;
            }

            float? floor = ShieldGround.Floor(Projectile.Center.X, Projectile.Center.Y, 1, 3);
            float bottom = Projectile.Center.Y + 10f + State;

            if (floor is float ground && bottom + fall >= ground)
            {
                Projectile.Center = new Vector2(Projectile.Center.X, ground - 10f - State);
                fall = 0f;
            }
            else
            {
                fall = Math.Min(9f, fall + 0.35f);
                Projectile.position.Y += fall;
            }

            Buzz();

            if (Mine && Age % JungleStinger.FallenEvery == 0 && Nearest(Projectile.Center, 300f) != null)
            {
                shaken = 8;
                Release(1f);
            }
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.NPCHit18 with { Volume = 0.4f, Pitch = 0.3f }, Projectile.Center);
            ShotFx.Shards(Projectile.Center, Wax[1], 6 + (int)State, 3f, 0.2f, 28, glowing: false);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float size = 9f + State * 1.9f;
            float shake = shaken > 0 ? (float)Math.Sin(shaken * 2.1f) * 2f : 0f;
            Vector2 at = Projectile.Center + new Vector2(shake, 0f);
            Color light = LitAt(at, 0.25f);
            int combs = (int)State;

            // a paper lantern of wax: bands round it, a dark door, a cell alight for each comb
            SpellArt.Fill(at, size + 6f, size * 1.2f + 6f, (dx, dy) =>
            {
                float bulge = dx * dx / (size * size) + dy * dy / (size * size * 1.3f);

                if (bulge > 1f)
                {
                    return bulge < 1f + 5.4f / size ? light.MultiplyRGB(new Color(48, 24, 22)) : Color.Transparent;
                }

                float door = dx * dx / 12f + (dy - size * 0.4f) * (dy - size * 0.4f) / 8f;

                if (door < 1f)
                {
                    return light.MultiplyRGB(new Color(40, 18, 18));
                }

                float band = dy + dx * dx * 0.02f + 60f;
                int row = (int)(band / 5f);
                bool seam = band % 5f < 1.6f;
                int cell = (int)Math.Floor((dx + (row % 2) * 3f + 60f) / 6f);

                if (!seam && row * 7 % 5 < combs && (cell + row) % 3 == 0)
                {
                    return Wax[0];
                }

                Color tone = seam ? Wax[3] : dx + dy * 0.6f < -size * 0.35f ? Wax[0] : dx + dy * 0.6f < size * 0.35f ? Wax[1] : Wax[2];
                return light.MultiplyRGB(tone);
            }, Math.Min(1f, Projectile.timeLeft / 15f));
            return false;
        }
    }
}
