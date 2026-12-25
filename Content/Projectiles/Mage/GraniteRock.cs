using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Guardian;

namespace Eternia.Content.Projectiles.Mage
{
    // THE GRANITE CORE'S STONES (D-077, 2026-12-24): each cast calls one out of the ground to circle you, five
    // at most. They grind the foes that come near, and break in the way of a small shot. The right button
    // throws them all, one after another; with five about you, a cast throws the oldest.
    //
    // ai[1]: 0 circling; over it, the ticks until it is thrown, plus one; under zero, thrown.
    public class GraniteRock : StaffSpell
    {
        private static readonly Color Lit = new Color(146, 160, 196);
        private static readonly Color Stone = new Color(92, 102, 142);
        private static readonly Color Dark = new Color(54, 58, 94);
        private static readonly Color Rim = new Color(22, 22, 44);
        private static readonly Color Vein = new Color(126, 226, 255);

        protected override int Lasts => 60 * 40;

        protected override int Every => Thrown ? -1 : GraniteCore.GrindEvery;

        protected override int Size => 20;

        private bool Thrown => State < 0f;

        public override bool Steered => !Thrown;

        protected override void Begins()
        {
            // out of the ground at your feet
            SoundEngine.PlaySound(SoundID.Item69 with { Volume = 0.35f, Pitch = 0.3f }, Projectile.Center);
            Projectile.Center = Owner.Bottom + new Vector2(Owner.direction * 22f, -6f);
            ShotFx.Shards(Projectile.Center, Stone, 8, 3f, 0.25f, 26, false, 2);
        }

        // Its place in the ring: by how many circle before it.
        private Vector2 Place()
        {
            int before = 0, all = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == Projectile.owner && p.type == Type && p.ai[1] >= 0f)
                {
                    all++;
                    before += p.identity < Projectile.identity ? 1 : 0;
                }
            }

            float turn = Main.GameUpdateCount * 0.045f + MathHelper.TwoPi * before / Math.Max(1, all);
            front = Math.Sin(turn) > 0f;
            return Owner.MountedCenter + new Vector2(0f, -4f) + turn.ToRotationVector2() * new Vector2(GraniteCore.Orbit, GraniteCore.Orbit * 0.32f);
        }

        // A ring seen from the side: they pass before you, and behind.
        private bool front;

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            (front && !Thrown ? overPlayers : behindProjectiles).Add(index);
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.hide = true;     // (DrawBehind says where)
        }

        public void Throw(int after)
        {
            State = 1f + after;
            Projectile.netUpdate = true;
        }

        protected override void Lives()
        {
            Projectile.rotation += Thrown ? 0.24f * Projectile.direction : 0.03f;

            if (Thrown)
            {
                Projectile.velocity.Y += 0.16f;
                Projectile.timeLeft = Math.Min(Projectile.timeLeft, 200);

                // (thrown from within a wall, it leaves it first)
                if (!Projectile.tileCollide && !Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
                {
                    Projectile.tileCollide = true;
                }

                if (!Main.dedServ && Age % 2 == 0)
                {
                    ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f), Projectile.velocity * 0.12f, Main.rand.NextBool(4) ? Vein : Stone, 22) { Gravity = 0.1f });
                }

                return;
            }

            Projectile.localNPCHitCooldown = Every;

            if (!Owner.active || Owner.dead || Owner.HeldItem.ModItem is not GraniteCore && Age % 300 == 299)
            {
                Projectile.Kill();
                return;
            }

            Vector2 to = Place() - Projectile.Center;
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, to * 0.3f, 0.5f);

            if (to.Length() > 900f)
            {
                Projectile.Center = Owner.Center;
            }

            if (Mine && State > 0f && --State <= 0.5f)
            {
                Flies();
                return;
            }

            // a shot in its way breaks on it, and breaks it: the side the shot is on takes it away
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile shot = Main.projectile[i];

                if (shot.active && shot.hostile && shot.Hitbox.Intersects(Projectile.Hitbox) && ShotWard.Stops(shot))
                {
                    ShotWard.Break(shot, Vein);

                    if (Mine)
                    {
                        Projectile.Kill();
                    }

                    return;
                }
            }
        }

        // Its caster's client throws it.
        private void Flies()
        {
            State = -1f;
            Vector2 to = Main.MouseWorld - Projectile.Center;
            float ticks = MathHelper.Clamp(to.Length() / GraniteCore.ThrowSpeed, 6f, 60f);
            Projectile.velocity = StaffCast.Lob(Projectile.Center, Main.MouseWorld, ticks, 0.16f);
            Projectile.penetrate = Awakened ? 5 : 2;
            Projectile.localNPCHitCooldown = -1;
            Projectile.netUpdate = true;
            Anew();
            SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.8f, Pitch = -0.5f }, Projectile.Center);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= Thrown ? GraniteCore.ThrowShare : GraniteCore.GrindShare;
            modifiers.HitDirectionOverride = Thrown ? null : target.Center.X < Owner.Center.X ? -1 : 1;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.6f, Pitch = -0.4f }, Projectile.Center);
            ShotFx.Shards(Projectile.Center, Stone, 5, 2.6f, 0.25f, 24, false);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.8f, Pitch = -0.2f }, Projectile.Center);
            ShotFx.Shards(Projectile.Center, Stone, 10, 4f, 0.28f, 32, false, 2);
            ShotFx.Shards(Projectile.Center, Vein, 4, 3f, 0.2f, 22);
            ParticleBursts.Puff(Projectile.Center, new Color(120, 124, 150), 3, 26);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float big = (Awakened ? 1.35f : 1f) * MathHelper.Clamp(Age / 10f, 0.4f, 1f);
            int seed = Projectile.identity;
            float cos = (float)Math.Cos(Projectile.rotation), sin = (float)Math.Sin(Projectile.rotation);
            ArtCells.Begin();
            SpellArt.Cells(Projectile.Center, 15f * big, 15f * big, (dx, dy) =>
            {
                float x = (dx * cos + dy * sin) / big, y = (dy * cos - dx * sin) / big;
                float angle = (float)Math.Atan2(y, x);

                // seven flat sides, no two the same
                float side = MathHelper.TwoPi / 7f, k = (float)Math.Floor(angle / side);
                float edge = (9.4f + 2.6f * Hash(seed + (int)k + 9)) / (float)Math.Cos(angle - (k + 0.5f) * side);
                float away = (float)Math.Sqrt(x * x + y * y);

                if (away > Math.Min(edge, 13f))
                {
                    return Color.Transparent;
                }

                if (Math.Abs(y - 2.6f * Math.Sin(x * 0.45f + seed)) < 1f && x > -7f && x < 6f)
                {
                    return Vein;
                }

                // each side catches the light its own way
                float facet = (k + 0.5f) * side + Projectile.rotation;
                float light = -(float)Math.Cos(facet) * 0.6f - (float)Math.Sin(facet) * 0.8f;
                light = away < 4.4f ? 0.1f : light;
                return light > 0.35f ? Lit : light > -0.35f ? Stone : Dark;
            });
            ArtCells.End((LitAt(Projectile.Center, 0.35f) * (front || Thrown ? 1f : 0.8f)) with { A = 255 }, Rim);
            return false;
        }
    }
}
