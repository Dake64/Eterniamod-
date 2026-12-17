using System;

using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

using static Eternia.Content.Systems.ArmorSetLook;

namespace Eternia.Content.Systems
{
    // Plays one set's full-set look (ArmorSetLook) on a player, once a tick: its light, now and
    // then one effect from its spot, and for the top of a ladder the aura ring every 2.5 s. Only
    // visual and only on clients (ParticleSystem refuses a server): each client draws it for every
    // player it sees, nothing goes over the net.
    public static class ArmorSetFx
    {
        // The aura of a ladder's top: one ring every this many ticks.
        public const int AuraEvery = 150;

        public static void Play(Player player, ArmorSetLook look)
        {
            if (look.LightPower > 0f)
            {
                Lighting.AddLight(player.Center, look.Light.ToVector3() * look.LightPower);
            }

            if (look.Top && (Main.GameUpdateCount + (uint)(player.whoAmI * 37)) % AuraEvery == 0)
            {
                ParticleSystem.Spawn(new RingParticle(player.Center, look.Light, 10f, 34f, 34));
            }

            if (look.Effect == Fx.Orbit)
            {
                Orbit(player, look);
                return;
            }

            if (look.Every > 1 && !Main.rand.NextBool(look.Every))
            {
                return;
            }

            Vector2 at = SpotOf(player, look.Where);
            Color color = look.AnyColor();
            int dir = player.direction;

            switch (look.Effect)
            {
                case Fx.Motes:
                    ParticleSystem.Spawn(new PixelParticle(at, new Vector2(Main.rand.NextFloat(-0.15f, 0.15f), -Main.rand.NextFloat(0.3f, 0.7f)), color, Main.rand.Next(40, 60)) { Drag = 0.985f });
                    break;

                case Fx.Embers:
                    ParticleSystem.Spawn(new PixelParticle(at, new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), -Main.rand.NextFloat(1f, 1.8f)), color, Main.rand.Next(26, 38)) { Drag = 0.96f });
                    break;

                case Fx.Drips:
                    ParticleSystem.Spawn(new PixelParticle(at, new Vector2(0f, 0.4f), color, 34) { Gravity = 0.14f, Drag = 1f, Glowing = false });
                    break;

                case Fx.Smoke:
                    ParticleSystem.Spawn(new SmokeParticle(at, new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -0.3f), color, 50));
                    break;

                case Fx.Glint:
                    ParticleSystem.Spawn(new FlareParticle(at, color, Main.rand.Next(2, 4), 16));
                    break;

                case Fx.Leaves:
                    ParticleSystem.Spawn(new PixelParticle(at, new Vector2(-dir * 0.35f + Main.rand.NextFloat(-0.2f, 0.2f), 0.25f), color, 70) { Gravity = 0.01f, Drag = 0.99f, Glowing = false });
                    break;

                case Fx.Spores:
                    ParticleSystem.Spawn(new PixelParticle(at, Main.rand.NextVector2Circular(0.35f, 0.35f) - new Vector2(0f, 0.1f), color, 80) { Drag = 0.985f });
                    break;

                case Fx.Sparks:
                    for (int i = 0; i < 2; i++)
                    {
                        ParticleSystem.Spawn(new SparkParticle(at, new Vector2(Main.rand.NextFloat(-2.4f, 2.4f), Main.rand.NextFloat(-1.2f, 1.8f)), look.AnyColor(), 14));
                    }

                    break;

                case Fx.Arc:
                    ParticleSystem.Spawn(new ArcParticle(at, SpotOf(player, Spot.Body), color, 8, 4f));
                    break;

                case Fx.Snow:
                    ParticleSystem.Spawn(new PixelParticle(player.Top + new Vector2(Main.rand.NextFloat(-14f, 14f), -6f), new Vector2(Main.rand.NextFloat(-0.15f, 0.15f), 0.45f), color, 60) { Drag = 1f });
                    break;

                case Fx.Bubbles:
                    ParticleSystem.Spawn(new PixelParticle(at, new Vector2(0f, -0.55f), color, 46, Main.rand.NextBool(4) ? 2 : 1) { Drag = 1f });
                    break;

                case Fx.Implode:
                {
                    Vector2 way = Main.rand.NextFloat(MathHelper.TwoPi).ToRotationVector2();
                    ParticleSystem.Spawn(new PixelParticle(player.Center + way * 26f, -way * (26f / 18f), color, 18) { Drag = 1f });
                    break;
                }

                case Fx.Halo:
                    ParticleSystem.Spawn(new RingParticle(player.Top + new Vector2(-dir * 3f, 9f), color, 4f, 10f, 30));
                    break;

                case Fx.Rays:
                {
                    float angle = -MathHelper.PiOver2 + Main.rand.NextFloat(-0.9f, 0.9f);
                    ParticleSystem.Spawn(new PixelParticle(at, angle.ToRotationVector2() * 1.3f, color, 18) { Drag = 0.97f });
                    break;
                }

                case Fx.Exhaust:
                    ParticleSystem.Spawn(new SmokeParticle(at, new Vector2(-dir * 0.5f, -0.6f), color, 40));
                    break;

                case Fx.Kick:
                    // only while running on the ground
                    if (Math.Abs(player.velocity.X) > 1.5f && player.velocity.Y == 0f)
                    {
                        Vector2 heel = player.Bottom + new Vector2(-dir * Main.rand.NextFloat(2f, 8f), -2f);
                        ParticleSystem.Spawn(new PixelParticle(heel, new Vector2(-dir * Main.rand.NextFloat(0.3f, 0.9f), -Main.rand.NextFloat(0.4f, 1f)), color, 22) { Gravity = 0.1f, Glowing = false });
                    }

                    break;

                case Fx.Wisps:
                    ParticleSystem.Spawn(new GlowParticle(at, color * 0.7f, 40, 1, 2) { Velocity = new Vector2(Main.rand.NextFloat(-0.2f, 0.2f), -0.6f) });
                    break;
            }
        }

        // Its colours circling the head, one each, flattened like a ring seen from the side.
        private static void Orbit(Player player, ArmorSetLook look)
        {
            float t = (Main.GameUpdateCount + player.whoAmI * 13) * 0.06f;
            int n = look.Colors.Length;

            for (int i = 0; i < n; i++)
            {
                float angle = t + i * MathHelper.TwoPi / n;
                Vector2 at = player.Top + new Vector2(0f, 8f) + new Vector2((float)Math.Cos(angle) * 14f, (float)Math.Sin(angle) * 5f);
                ParticleSystem.Spawn(new PixelParticle(at, Vector2.Zero, look.Colors[i], 3) { Drag = 1f });
            }
        }

        // A random point of the body part the effect comes from.
        private static Vector2 SpotOf(Player player, Spot spot)
        {
            switch (spot)
            {
                case Spot.Head:
                    return player.Top + new Vector2(Main.rand.NextFloat(-7f, 7f), Main.rand.NextFloat(4f, 14f));
                case Spot.Crown:
                    return player.Top + new Vector2(Main.rand.NextFloat(-5f, 5f), Main.rand.NextFloat(-2f, 3f));
                case Spot.Chest:
                    return player.Center + new Vector2(Main.rand.NextFloat(-6f, 6f), Main.rand.NextFloat(-6f, 4f));
                case Spot.Feet:
                    return player.Bottom + new Vector2(Main.rand.NextFloat(-9f, 9f), Main.rand.NextFloat(-4f, 0f));
                case Spot.Back:
                    return player.Center + new Vector2(-player.direction * Main.rand.NextFloat(6f, 11f), Main.rand.NextFloat(-16f, -10f));
                case Spot.Around:
                    return player.Center + Main.rand.NextVector2Circular(20f, 26f);
                default:
                    return player.position + new Vector2(Main.rand.NextFloat(player.width), Main.rand.NextFloat(player.height));
            }
        }
    }
}
