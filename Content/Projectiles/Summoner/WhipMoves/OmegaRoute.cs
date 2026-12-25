using System;
using System.Collections.Generic;
using System.IO;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner.WhipMoves
{
    // THE ROUTE (Omega Lash, right button held; D-077, 2026-12-25; Code Geass). While the button is down the cursor draws a
    // road of light in the air; let go, and your drones fly it one behind another and fire on what is near. Its owner's
    // client draws it and every client flies its own drones along it: the road's corners travel with the projectile.
    public class OmegaRoute : HeldWhip
    {
        private const float Step = 24f;
        private const float Gap = 44f;          // from one drone to the next

        private static readonly Color Line = new Color(120, 230, 255);
        private static readonly Color Gold = new Color(255, 214, 110);

        private readonly List<Vector2> road = new List<Vector2>();
        private readonly List<Projectile> drones = new List<Projectile>();
        private float length;
        private int flown;
        private bool off;

        protected override string Subclass => "Tech Summoner";
        protected override int Lasts => 120;

        public override bool ShouldUpdatePosition() => false;

        // The road itself harms no one: what flies it does.
        public override bool? CanDamage() => false;

        protected override bool Holds(Item item) => item.ModItem is OmegaLash;

        protected override bool Down(Player owner) => owner.controlUseTile;

        protected override void Goes()
        {
            Projectile.Center = road.Count > 0 ? road[0] : Owner.Center;

            if (Held)
            {
                if (Mine)
                {
                    Draws(Main.MouseWorld);
                }

                if (road.Count > 0)
                {
                    Reach(road[road.Count - 1]);
                }

                return;
            }

            if (!off)
            {
                off = true;
                Measure();
                WhipPack.Near(Projectile.owner, Owner.Center, 2000f, OmegaLash.MostDrones, drones);
                drones.RemoveAll(creature => creature.ModProjectile is not DroneMinion);
                SoundEngine.PlaySound(SoundID.Item93 with { Pitch = 0.6f, Volume = 0.6f }, Owner.Center);
            }

            int fleet = Math.Max(1, drones.Count);

            if (road.Count < 2 || flown * OmegaLash.RoutePace > length + Gap * fleet)
            {
                Projectile.Kill();
                return;
            }

            Projectile.timeLeft = 60;
            flown++;
            Flies(fleet);
        }

        // A corner every so often, until the road is as long as it may be.
        private void Draws(Vector2 to)
        {
            if (road.Count == 0)
            {
                road.Add(to);
                Projectile.netUpdate = true;
                return;
            }

            Vector2 last = road[road.Count - 1];
            float far = Vector2.Distance(last, to);

            while (far >= Step && length < OmegaLash.RouteLength)
            {
                last += (to - last) / far * Step;
                road.Add(last);
                length += Step;
                far = Vector2.Distance(last, to);

                if (road.Count % 4 == 0)
                {
                    SoundEngine.PlaySound(SoundID.MenuTick with { Pitch = 0.3f + length / OmegaLash.RouteLength * 0.5f, Volume = 0.35f }, Owner.Center);
                }
            }

            if (HeldTicks % 12 == 0)
            {
                Projectile.netUpdate = true;
            }
        }

        private void Measure()
        {
            length = 0f;

            for (int i = 1; i < road.Count; i++)
            {
                length += Vector2.Distance(road[i - 1], road[i]);
            }
        }

        private Vector2 On(float far)
        {
            for (int i = 1; i < road.Count; i++)
            {
                float piece = Vector2.Distance(road[i - 1], road[i]);

                if (far <= piece || i == road.Count - 1)
                {
                    return Vector2.Lerp(road[i - 1], road[i], piece <= 0f ? 1f : MathHelper.Clamp(far / piece, 0f, 1f));
                }

                far -= piece;
            }

            return road[road.Count - 1];
        }

        private void Flies(int fleet)
        {
            for (int i = 0; i < fleet; i++)
            {
                float far = flown * OmegaLash.RoutePace - i * Gap;

                if (far < 0f || far > length)
                {
                    continue;
                }

                Vector2 at = On(far), before = On(Math.Max(0f, far - 8f));

                if (i < drones.Count)
                {
                    Projectile drone = drones[i];

                    if (!WhipPack.Able(drone, Projectile.owner))
                    {
                        continue;
                    }

                    Vector2 way = at - drone.Center;
                    drone.Center += way.Length() > 60f ? way * 0.45f : way;
                    drone.velocity = (at - before) * 0.2f;
                    at = drone.Center;
                }

                Lighting.AddLight(at, 0.15f, 0.4f, 0.5f);

                if (Mine && (flown + i * 3) % OmegaLash.VolleyEvery == 0)
                {
                    NPC foe = Nearest(at, OmegaLash.VolleyReach);

                    if (foe != null)
                    {
                        Send<RouteBolt>(at, (foe.Center - at).SafeNormalize(Vector2.UnitX) * 15f, OmegaLash.VolleyShare / fleet);
                    }
                }

                if (!Main.dedServ && flown % 3 == 0)
                {
                    ParticleSystem.Spawn(new PixelParticle(at, Vector2.Zero, Line, 18));
                }
            }
        }

        private Projectile Send<T>(Vector2 at, Vector2 velocity, float share) where T : WhipSpell
        {
            int made = Projectile.NewProjectile(Projectile.GetSource_FromThis(), at, velocity, Terraria.ModLoader.ModContent.ProjectileType<T>(),
                Math.Max(1, (int)(Projectile.damage * share + 0.5f)), 1f, Projectile.owner);
            return made >= 0 && made < Main.maxProjectiles ? Main.projectile[made] : null;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write((byte)Math.Min(road.Count, 250));

            for (int i = 0; i < Math.Min(road.Count, 250); i++)
            {
                writer.WriteVector2(road[i]);
            }
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            int corners = reader.ReadByte();
            road.Clear();

            for (int i = 0; i < corners; i++)
            {
                road.Add(reader.ReadVector2());
            }
        }

        // The road: arrows of light that run along it, a ring where it begins and a cross where it ends. What the drones
        // have already flown goes out behind them.
        public override bool PreDraw(ref Color lightColor)
        {
            if (road.Count < 2)
            {
                return false;
            }

            float gone = off ? Math.Max(0f, flown * OmegaLash.RoutePace - Gap * Math.Max(1, drones.Count)) : 0f;
            ArtCells.Begin();

            for (float far = gone; far < length; far += 8f)
            {
                Vector2 at = On(far);
                int place = (int)(far / 8f);
                bool arrow = (place - Age / 2 % 6 + 600) % 6 == 0;

                if (arrow)
                {
                    Vector2 along = (On(far + 6f) - at).SafeNormalize(Vector2.UnitX), side = new Vector2(-along.Y, along.X);
                    ArtCells.Line(at, at - along * 6f + side * 6f, Color.White, 1);
                    ArtCells.Line(at, at - along * 6f - side * 6f, Color.White, 1);
                }
                else
                {
                    ArtCells.Dot(at, Line, 2);
                }
            }

            Vector2 end = road[road.Count - 1];
            ArtCells.Line(end - new Vector2(7f, 7f), end + new Vector2(7f, 7f), Gold, 2);
            ArtCells.Line(end - new Vector2(7f, -7f), end + new Vector2(7f, -7f), Gold, 2);

            if (!off)
            {
                ArtCells.Band(road[0], 7f, 10f, 0f, MathHelper.TwoPi, (a, b) => Gold);
            }

            if (off && drones.Count == 0)
            {
                Light(On(Math.Min(length, flown * OmegaLash.RoutePace)));
            }

            ArtCells.End(Color.White, Color.Transparent, off ? 0.7f : 0.9f);
            return false;
        }

        // The drone of light that flies it when you have none.
        private void Light(Vector2 at)
        {
            float blade = Age % 4 < 2 ? 10f : 5f;
            ArtCells.Box(at - new Vector2(7f, 3f), 7, 4, Line);
            ArtCells.Box(at - new Vector2(3f, 1f), 3, 2, Color.White);
            ArtCells.Line(at + new Vector2(-9f - blade / 2f, -8f), at + new Vector2(-9f + blade / 2f, -8f), Color.White);
            ArtCells.Line(at + new Vector2(9f - blade / 2f, -8f), at + new Vector2(9f + blade / 2f, -8f), Color.White);
            ArtCells.Line(at + new Vector2(-9f, -7f), at + new Vector2(-6f, -2f), Line);
            ArtCells.Line(at + new Vector2(9f, -7f), at + new Vector2(6f, -2f), Line);
        }
    }
}
