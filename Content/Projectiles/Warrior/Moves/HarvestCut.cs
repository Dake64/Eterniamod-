using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Warrior;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Projectiles.Warrior.Moves
{
    // THE DREAD REAVER REAPS TOWARD YOU (D-077): a scythe of dark light hooks out from its edge, and every
    // stroke goes from far to near, dragging what it catches in. The third is the HARVEST, all the way
    // round (Finishers.Reap): what has little life left does not survive it.
    //
    // ai[0]: the stroke (0 over the top, 1 from below, 2 the harvest).
    public class HarvestCut : HeldMove
    {
        private static readonly Color Dark = new Color(58, 14, 26);
        private static readonly Color Red = new Color(214, 34, 52);
        private static readonly Color Edge = new Color(255, 150, 140);

        private int Stroke => (int)Projectile.ai[0];
        private bool Harvest => Stroke == 2;

        protected override bool Wields(Item item) => item.ModItem is DreadReaver;

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item71 with { Pitch = Harvest ? -0.45f : -0.2f + 0.1f * Stroke, Volume = Harvest ? 0.9f : 0.6f }, Owner.Center);
        }

        protected override void Move()
        {
            if (Harvest)
            {
                // once round the reaper
                float turned = T < 0.22f ? -0.12f * Span(0f, 0.22f) : MathHelper.Lerp(-0.12f, 1f, EaseOut(Span(0.22f, 0.95f)));
                Angle = Aim + Facing * (-1.2f + turned * MathHelper.TwoPi);
                Hand = Shoulder + Angle.ToRotationVector2() * 10f;
                Reach = SwordReach + 14f;
                return;
            }

            // far out first, then in: the arm draws back as the blade comes down (or up)
            bool under = Stroke == 1;
            Cut(under ? 1.5f : -1.6f, under ? -0.5f : 0.6f, 0.2f, 0.75f);
            float drawn = EaseOut(Span(0.3f, 0.9f));
            Hand = Shoulder + Angle.ToRotationVector2() * MathHelper.Lerp(24f, 2f, drawn);
        }

        protected override bool Cuts => T >= 0.2f && T <= (Harvest ? 0.9f : 0.82f);

        protected override float Width => 30f;

        // Everything it hooks comes to the reaper.
        protected override Vector2? Throws(NPC target)
        {
            Vector2 home = Owner.Center - target.Center;
            return Harvest || home.Length() < 44f ? null : home.SafeNormalize(Vector2.Zero) * Math.Min(7f, (home.Length() - 34f) / 9f) + new Vector2(0f, -1.5f);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            if (!Harvest)
            {
                modifiers.Knockback *= 0f;
            }
            else if (Ripe(target))
            {
                modifiers.SourceDamage *= DreadReaver.RipeDamage;
            }
        }

        // Little life left, and no boss: the harvest takes it.
        private static bool Ripe(NPC target) => !target.boss && target.life < target.lifeMax * DreadReaver.RipeLife;

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            if (target.life > 0)
            {
                return;
            }

            // what is reaped goes to the reaper
            Vector2 home = Owner.Center - target.Center;

            for (int i = 0; i < 9; i++)
            {
                ParticleSystem.Spawn(new PixelParticle(target.Center + Main.rand.NextVector2Circular(14f, 14f), home / 26f, i % 3 == 0 ? Edge : Red, 26) { Drag = 1f, Size = 2 });
            }

            SoundEngine.PlaySound(SoundID.NPCDeath6 with { Pitch = -0.3f, Volume = 0.35f }, target.Center);
        }

        protected override void Effects()
        {
            Lighting.AddLight(Point, Red.ToVector3() * 0.35f);

            if (Harvest && Reaches(0.4f) && Projectile.owner == Main.myPlayer)
            {
                HeldFinisher.Spawn<Reap>(Owner, Projectile, Owner.MountedCenter, (int)(Projectile.damage / DreadReaver.HarvestDamage * DreadReaver.ReapShare + 0.5f));
            }
        }

        // The scythe's head: a hook of dark light off the katana's point, curving back toward the reaper.
        private void DrawHook()
        {
            float grown = Span(0.08f, 0.3f) * (1f - Span(0.85f, 1f));

            if (grown <= 0f)
            {
                return;
            }

            // a crescent whose horn starts at the point and bends the way the stroke pulls
            float bend = Facing * (Stroke == 1 ? -1f : 1f);
            Vector2 way = Angle.ToRotationVector2();
            float r = 34f * Projectile.scale;
            Vector2 tip = Hand + way * (SwordReach - 6f);       // the blade's own point, however far it reaches
            Vector2 centre = tip - way * r * 0.55f + way.RotatedBy(bend * MathHelper.PiOver2) * r * 0.75f;
            float from = (tip - centre).ToRotation() - bend * 0.5f;
            ArtCells.Begin();
            ArtCells.Band(centre, r - 12f, r + 6f, from, from + bend * 2.5f * grown, (f, b) =>
            {
                float half = 0.5f * (1f - f * f);       // it thins to its tip
                float off = Math.Abs(b - 0.62f);
                return off > half ? Color.Transparent : b > 0.62f + half - 0.16f ? Edge : off < half * 0.45f ? Red : Dark;
            });
            ArtCells.End(Color.White, new Color(18, 6, 14), 0.92f);
        }

        protected override void DrawMove(Color light)
        {
            if (Cuts)
            {
                DrawGhosts(Red, 3, Harvest ? 0.22f : 0.14f, 0.2f);
            }

            DrawHook();
            DrawSword(light);
        }
    }
}
