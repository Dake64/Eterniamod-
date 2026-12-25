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
    // THE REACTOR CANNON'S OTHER TWO (D-077, 2026-12-25): keep it firing and two more cannons fold out from behind the shoulders, each with
    // its own foe. Stop, and they fold back.
    //
    // ai[0] how open they are, 0 to 1; the weapon opens them.
    public class ReactorWings : EnergyMove
    {
        private static readonly Color White = new Color(250, 255, 255);
        private static readonly Color Pale = new Color(196, 236, 255);
        private static readonly Color Steel = new Color(110, 126, 172);
        private static readonly Color Plate = new Color(66, 72, 118);
        private static readonly Color Dark = new Color(22, 22, 52);
        private static readonly Color Core = new Color(92, 240, 255);

        private readonly float[] turns = new float[2];
        private readonly float[] kicks = new float[2];
        private float open;
        private bool out1;

        protected override int Lasts => 40;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        public bool Open => open > 0.9f;

        // Still being fired.
        public void Keep(float to)
        {
            Projectile.timeLeft = Lasts;

            if (Projectile.ai[0] != to)
            {
                Projectile.ai[0] = to;
                Projectile.netUpdate = true;
            }
        }

        private Vector2 Mount(int side) => Owner.MountedCenter + new Vector2(-Owner.direction * (12f + (side == 0 ? 22f : -6f) * open), (-8f - (side == 0 ? 16f : 42f) * open) * Owner.gravDir);

        // Each of them at a foe of its own if there are two, both at the one there is. On the shooter's client.
        public void Shoot(in Items.Weapons.Magic.StaffCast cast)
        {
            NPC first = Nearest(Owner.Center, EterniaReactorCannon.WingReach, npc => Collision.CanHit(Owner, npc));

            if (first == null)
            {
                return;
            }

            int one = first.whoAmI;
            NPC second = Nearest(Owner.Center, EterniaReactorCannon.WingReach, npc => npc.whoAmI != one && Collision.CanHit(Owner, npc)) ?? first;

            for (int side = 0; side < 2; side++)
            {
                NPC foe = side == 0 ? first : second;
                Vector2 from = Mount(side), way = (foe.Center - from).SafeNormalize(Vector2.UnitX);
                Vector2 mouth = from + way * 26f;
                cast.Cast<ReactorLance>(mouth, Vector2.Zero, EterniaReactorCannon.WingShare, foe.Center.X + way.X * 14f, foe.Center.Y + way.Y * 14f, side + 1f);
            }
        }

        // (the lance tells it which one shot, on every client)
        public void Kick(int side, Vector2 at)
        {
            kicks[side] = 1f;
            turns[side] = (at - Mount(side)).ToRotation();
        }

        protected override void Lives()
        {
            Projectile.Center = Owner.MountedCenter;
            float to = Projectile.timeLeft > 14 ? Projectile.ai[0] : 0f;
            open = MathHelper.Lerp(open, to, 0.16f);

            if (to > 0.9f && !out1)
            {
                out1 = true;
                SoundEngine.PlaySound(SoundID.Item149 with { Volume = 0.8f, Pitch = -0.4f }, Owner.Center);
                SoundEngine.PlaySound(SoundID.Item23 with { Volume = 0.5f, Pitch = -0.2f }, Owner.Center);
                ParticleBursts.Puff(Owner.Center - new Vector2(Owner.direction * 12f, 14f), new Color(150, 160, 190), 6, 26);
            }

            for (int side = 0; side < 2; side++)
            {
                kicks[side] *= 0.8f;
                float rest = Owner.direction > 0 ? -0.25f : MathHelper.Pi + 0.25f;

                if (kicks[side] < 0.05f)
                {
                    turns[side] = Utils.AngleLerp(turns[side], rest, 0.06f);
                }

                if (open > 0.3f)
                {
                    Lighting.AddLight(Mount(side), 0.1f, 0.35f, 0.4f);
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (open < 0.05f)
            {
                return false;
            }

            for (int side = 1; side >= 0; side--)
            {
                Vector2 mount = Mount(side), along = turns[side].ToRotationVector2(), across = new Vector2(-along.Y, along.X) * (along.X < 0f ? -1f : 1f);
                Vector2 at = mount - along * 7f * kicks[side];
                Vector2 back = Owner.MountedCenter + new Vector2(-Owner.direction * 9f, -4f * Owner.gravDir), elbow = Vector2.Lerp(back, mount, 0.55f) - new Vector2(Owner.direction * 8f * open, 0f);
                ArtCells.Begin();
                ArtCells.Line(back, elbow, Steel, 2);
                ArtCells.Line(elbow, mount, Plate, 2);
                ArtCells.Dot(elbow, Pale, 3);
                float long1 = 30f * open;
                bool hot = kicks[side] > 0.25f;
                ArtCells.Strip(at - along * 9f, along, long1 + 7f, 9f, (s, b) =>
                {
                    float up = b * (along.X < 0f ? -1f : 1f), k = s / (long1 + 7f);
                    float half = k < 0.45f ? 7f : k < 0.52f ? 5f : k > 0.9f ? 5f : 3.6f;

                    if (Math.Abs(b) > half)
                    {
                        return Color.Transparent;
                    }

                    if (k > 0.12f && k < 0.36f && Math.Abs(b) < 2.6f)
                    {
                        return hot ? White : Core;
                    }

                    return k > 0.94f ? hot ? White : Core : up < -half * 0.35f ? Pale : up < half * 0.35f ? Steel : Plate;
                });
                ArtCells.End(LitAt(at, 0.35f), Dark);
            }

            return false;
        }
    }
}
