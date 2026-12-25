using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Guardian;

namespace Eternia.Content.Projectiles.Summoner.WhipMoves
{
    // THE CABLE STAYS IN THE FOE (Circuit Lash; D-077, 2026-12-25; Livewire): it hangs between your hand and the last foe
    // the lash struck, and twice a second a current goes from that foe to the nearest of your drones, through
    // everything on its way. Every drone it reaches makes the pulse stronger. ai[0]: the foe plus one. ai[1]: the
    // ticks it still holds (its owner winds it up again with every lash: Feed).
    public class PluggedCable : WhipSpell
    {
        private const int PulseTicks = 9;

        private static readonly Color Live = new Color(96, 255, 150);
        private static readonly Color Hot = new Color(224, 255, 232);

        private static readonly List<Vector2> Points = new List<Vector2>();
        private readonly List<Projectile> drones = new List<Projectile>();
        private int beat;

        protected override string Subclass => "Tech Summoner";
        protected override int Lasts => 60;
        protected override int MostFoes => 6;

        private NPC Foe => FoeOf(Projectile.ai[0]);
        private bool Pulsing => beat >= CircuitLash.PulseEvery && beat < CircuitLash.PulseEvery + PulseTicks;

        public override bool ShouldUpdatePosition() => false;

        // Plugged in again, there or into another one (its owner's client).
        public void Feed(NPC foe)
        {
            Projectile.ai[0] = foe.whoAmI + 1;
            State = CircuitLash.PlugTicks;
            Projectile.netUpdate = true;
        }

        public override bool? CanDamage() => beat >= CircuitLash.PulseEvery && beat <= CircuitLash.PulseEvery + 2 ? base.CanDamage() : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            NPC foe = Foe;

            if (foe == null)
            {
                return false;
            }

            if (targetHitbox == foe.Hitbox)
            {
                return true;
            }

            foreach (Projectile drone in drones)
            {
                float point = 0f;

                if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), foe.Center, drone.Center, 14f, ref point))
                {
                    return true;
                }
            }

            return false;
        }

        protected override void Lives()
        {
            NPC foe = Foe;

            if (foe == null || --State <= 0f || !Owner.active || Owner.dead || Owner.HeldItem.ModItem is not CircuitLash ||
                Vector2.Distance(foe.Center, Owner.Center) > CircuitLash.CableReach)
            {
                Projectile.Kill();
                return;
            }

            Projectile.timeLeft = 60;
            Projectile.Center = foe.Center;

            if (++beat >= CircuitLash.PulseEvery + PulseTicks)
            {
                beat = PulseTicks;
            }

            if (beat != CircuitLash.PulseEvery)
            {
                return;
            }

            Anew();
            WhipPack.Near(Projectile.owner, foe.Center, CircuitLash.CableReach, CircuitLash.MostDrones, drones);
            drones.RemoveAll(creature => creature.ModProjectile is not DroneMinion);

            if (Main.dedServ)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.Item93 with { Pitch = 0.5f, Volume = 0.3f, MaxInstances = 2 }, foe.Center);
            ShotFx.Crackle(foe.Center, Live, 3, 26f, 8);

            foreach (Projectile drone in drones)
            {
                ParticleBursts.Flash(drone.Center, Live, 1, 2, 7);
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= 1f + CircuitLash.DroneShare / CircuitLash.PulseShare * drones.Count;
            modifiers.Knockback *= 0f;
        }

        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
            {
                ShotFx.Crackle(Projectile.Center, Live, 4, 24f, 9);
                SoundEngine.PlaySound(SoundID.Item93 with { Pitch = -0.4f, Volume = 0.3f }, Projectile.Center);
            }
        }

        // It hangs, and where there is ground under it, it lies on it.
        private static void Lay(Vector2 hand, Vector2 plug)
        {
            for (int i = 1; i < Points.Count - 1; i++)
            {
                float taut = MathHelper.Lerp(hand.Y, plug.Y, i / (float)(Points.Count - 1));

                if (ShieldGround.Floor(Points[i].X, taut, 0, 4) is float floor && floor > taut && Points[i].Y > floor - 4f)
                {
                    Points[i] = new Vector2(Points[i].X, floor - 4f);
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            NPC foe = Foe;

            if (foe == null)
            {
                return false;
            }

            Vector2 hand = Shoulder + new Vector2(Owner.direction * 8f, 4f), plug = foe.Center + (hand - foe.Center).SafeNormalize(Vector2.UnitX) * Math.Min(foe.width, foe.height) * 0.3f;
            float far = Vector2.Distance(hand, plug);
            Hang(Points, hand, plug, MathHelper.Clamp((CircuitLash.CableReach - far) * 0.12f, 4f, 46f));
            Lay(hand, plug);
            BaseEterniaWhipProjectile.DrawWhip<CircuitLashProjectile>(Projectile, Points, 1f, Owner.direction);

            // three beads of current run along it, from the hand to the plug
            for (int i = 0; i < 3; i++)
            {
                float k = (Age * 0.022f + i / 3f) % 1f;
                Vector2 at = Points[Math.Min(Points.Count - 1, (int)(k * Points.Count))];
                ShotFx.Halo(at, Live, 1, 0.7f);
                Lighting.AddLight(at, 0.1f, 0.4f, 0.2f);
            }

            if (Pulsing)
            {
                float strength = 1f - (beat - CircuitLash.PulseEvery) / (float)PulseTicks;

                foreach (Projectile drone in drones)
                {
                    if (drone.active)
                    {
                        ShotFx.Arc(foe.Center, drone.Center, Live, 14f, beat / 3 + drone.identity * 7, strength, 2);
                        ShotFx.Arc(foe.Center, drone.Center, Hot, 9f, beat / 3 + drone.identity * 7, strength);
                    }
                }
            }

            return false;
        }
    }
}
