using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Nullsteel Lash's own whip (D-065, 2026-12-13): a cord of void-steel plates with a violet
    // blade; its tip leaves violet motes and the crack collapses into itself. It swung the
    // TrainingWhipProjectile until then; it keeps that whip's numbers exactly (its segments, its
    // reach, its tag) and only looks its own. Sheet from tools/gen_whips.ps1.
    public class NullsteelLashProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 14;

        protected override float RangeMultiplier => 0.82f;

        protected override Color WhipColor => new Color(150, 90, 230);

        protected override int TagDamage => 1;

        // THE TIP GOES THROUGH A RIFT (D-077, 2026-12-25; portals): halfway along, the cord dives into a hole in the air
        // and comes out of another, behind the foe nearest your cursor, pointing back at you: what the far piece
        // strikes it strikes from behind, harder, and over any wall. ai[1], ai[2]: where it comes out (its owner
        // says; it travels to every client).
        private const float EntryAt = 0.55f;
        private float struckFrom;

        public override void OnSpawn(IEntitySource source)
        {
            base.OnSpawn(source);

            if (!Mine)
            {
                return;
            }

            Vector2 hand = Owner.MountedCenter, to = Main.MouseWorld - hand;
            Vector2 at = hand + (to.Length() > NullsteelLash.RiftReach ? Vector2.Normalize(to) * NullsteelLash.RiftReach : to);
            NPC foe = StaffSpell.NearestTo(at, 110f, npc => Vector2.Distance(npc.Center, hand) < NullsteelLash.RiftReach + 90f);
            Vector2 aim = ((foe?.Center ?? at) - hand).SafeNormalize(Vector2.UnitX * Owner.direction);
            Vector2 exit = foe != null ? foe.Center + aim * (MathHelper.Clamp(Math.Abs(aim.X) * foe.width + Math.Abs(aim.Y) * foe.height, 16f, 220f) * 0.5f + 52f) : at + aim * 30f;
            Projectile.ai[1] = exit.X;
            Projectile.ai[2] = exit.Y;
            Projectile.netUpdate = true;
        }

        private Vector2 Exit => new Vector2(Projectile.ai[1], Projectile.ai[2]);

        private bool Open => Projectile.ai[1] != 0f;

        private int entry = -1;

        protected override int BrokenAt => Open ? entry : -1;

        protected override void Bend(List<Vector2> points)
        {
            entry = -1;

            if (!Open || points.Count < 6)
            {
                return;
            }

            entry = (int)((points.Count - 1) * EntryAt);
            Vector2 door = points[entry], back = (points[0] - Exit).SafeNormalize(Vector2.UnitX * -Owner.direction);
            Vector2 side = new Vector2(-back.Y, back.X);
            Vector2 on = (Exit - points[0]).SafeNormalize(Vector2.UnitX * Owner.direction), onSide = new Vector2(-on.Y, on.X);

            // what goes in there comes out here, turned to face the hand
            for (int i = entry + 1; i < points.Count; i++)
            {
                Vector2 past = points[i] - door;
                points[i] = Exit + back * Math.Abs(Vector2.Dot(past, on)) * 1.15f + side * Vector2.Dot(past, onSide);
            }
        }

        // The near piece needs a clear way from the hand; the far one was never in the way.
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.ownerHitCheck = false;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            List<Vector2> lash = Lash();

            for (int i = 0; i < lash.Count; i++)
            {
                if (!new Rectangle((int)lash[i].X - projHitbox.Width / 2, (int)lash[i].Y - projHitbox.Height / 2, projHitbox.Width, projHitbox.Height).Intersects(targetHitbox))
                {
                    continue;
                }

                bool far = entry >= 0 && i > entry;

                if (far || Collision.CanHit(Owner.position, Owner.width, Owner.height, targetHitbox.TopLeft(), targetHitbox.Width, targetHitbox.Height))
                {
                    struckFrom = far ? 1f : 0f;
                    return true;
                }
            }

            return false;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            if (struckFrom > 0f)
            {
                modifiers.SourceDamage *= NullsteelLash.BehindShare;
                modifiers.HitDirectionOverride = target.Center.X < Exit.X ? -1 : 1;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            if (struckFrom > 0f && !Main.dedServ)
            {
                ParticleBursts.Ring(target.Center, new Color(176, 96, 255), 24f, 4f, 12, 2);
                ShotFx.Shards(target.Center, new Color(206, 150, 255), 5, 3f, 0f, 18);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            base.PreDraw(ref lightColor);

            if (entry < 0)
            {
                return false;
            }

            List<Vector2> lash = Lash();
            float open = MathHelper.Clamp(Math.Min(Swing * 6f, (1f - Swing) * 5f), 0f, 1f);
            Rift(lash[entry], (lash[entry] - lash[Math.Max(0, entry - 2)]).ToRotation(), open);
            Rift(Exit, (lash[0] - Exit).ToRotation(), open);
            return false;
        }

        // A lens of nothing standing across the cord, its rim alight.
        private static void Rift(Vector2 at, float turn, float open)
        {
            Vector2 along = (turn + MathHelper.PiOver2).ToRotationVector2();
            float tall = 24f * open;

            if (tall < 3f)
            {
                return;
            }

            ArtCells.Begin();
            ArtCells.Strip(at - along * tall, along, tall * 2f, 9f, (u, v) =>
            {
                float wide = 8f * (float)Math.Sin(MathHelper.Pi * MathHelper.Clamp(u / (tall * 2f), 0f, 1f)) + 0.8f + (float)Math.Sin(u * 0.55f + Main.GlobalTimeWrappedHourly * 14f) * 1.1f;
                float a = Math.Abs(v);
                return a > wide ? Color.Transparent : a > wide - 2f ? new Color(214, 160, 255) : a > wide - 4f ? new Color(112, 48, 190) : new Color(10, 4, 22);
            });
            ArtCells.End(Color.White, Color.Transparent);
            Lighting.AddLight(at, 0.35f * open, 0.15f * open, 0.55f * open);
        }

        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ParticleSystem.Spawn(new PixelParticle(tip, motion * 0.05f, new Color(176, 96, 255), 16));
        }

        protected override void Crack(Vector2 tip)
        {
            ParticleBursts.Ring(tip, new Color(176, 96, 255), 20f, 2f, 12, 1);
            ParticleBursts.Puff(tip, new Color(58, 42, 88), 2, 22);
        }
    }
}
