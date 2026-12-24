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
    // THE HUNTER'S WARBLADE IS A TRICK WEAPON (D-077): folded it is a cleaver -- short, quick; unfolded,
    // its blade rides the end of a bone pole -- long, slow, heavy. The right click changes it, and the
    // change is a blow: the pole snaps out through whatever stands there, or hauls it in as it folds.
    //
    // ai[0]: which cut (0 down, 1 up); +10 while it is long; +20 for the change into the form it names.
    public class TrickBlade : HeldMove
    {
        private static readonly Color Bone = new Color(222, 206, 166);
        private static readonly Color Shade = new Color(158, 138, 100);
        private static readonly Color Gold = new Color(212, 164, 70);

        private bool Rising => (int)Projectile.ai[0] % 10 == 1;
        private bool Changes => Projectile.ai[0] >= 20f;
        private bool Long => (int)Projectile.ai[0] / 10 % 2 == 1;

        private float pole;         // how far the blade is from the hand, now

        protected override bool Wields(Item item) => item.ModItem is HuntersWarblade;

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = Long ? -0.35f : 0.3f, PitchVariance = 0.08f, Volume = Long ? 1f : 0.75f }, Owner.Center);

            if (Changes)
            {
                SoundEngine.PlaySound(SoundID.Item37 with { Pitch = Long ? 0.35f : 0.1f, Volume = 0.55f }, Owner.Center);
            }
        }

        protected override void Move()
        {
            if (Changes)
            {
                float turn = EaseOut(Span(0.15f, 0.6f));
                Cut(Long ? -2.4f : 1.5f, Long ? 0.9f : -1.6f, 0.2f, 0.85f);
                pole = HuntersWarblade.PoleReach * (Long ? turn : 1f - turn);
            }
            else if (Long)
            {
                Cut(Rising ? 1.7f : -2.3f, Rising ? -2f : 1.5f, 0.3f, 0.9f, 4f);
                pole = HuntersWarblade.PoleReach;
            }
            else
            {
                Cut(Rising ? 1.1f : -1.5f, Rising ? -1.4f : 1.1f, 0.1f);
                pole = 0f;
            }

            pole *= Projectile.scale;
            Reach = SwordReach + pole;
        }

        protected override bool Cuts => T >= (Long ? 0.3f : 0.12f) && T <= 0.85f;

        protected override float Width => Long ? 26f : 20f;

        // Folding, the hook hauls the prey in.
        protected override Vector2? Throws(NPC target) =>
            Changes && !Long ? (Owner.Center - target.Center).SafeNormalize(Vector2.Zero) * 8f + new Vector2(0f, -2f) : null;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
            modifiers.Knockback *= Changes && !Long ? 0f : Long ? 1.5f : 0.6f;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            if (Changes)
            {
                HeldFinisher.Spawn<GutHook>(Owner, Projectile, target.Center, (int)(Projectile.damage / HuntersWarblade.ChangeDamage * HuntersWarblade.HookShare + 0.5f));
                ShotFx.Punch(target.Center, 2f, 7);
            }
        }

        protected override void Effects()
        {
            if (Changes && Reaches(0.55f))
            {
                // the catch locks
                Vector2 at = Hand + Angle.ToRotationVector2() * Math.Max(16f, pole);
                SoundEngine.PlaySound(SoundID.Item37 with { Pitch = 0.7f, Volume = 0.4f }, at);
                ParticleBursts.Sparks(at, Gold, 7, 3f, 14);
            }
        }

        protected override void DrawMove(Color light)
        {
            if (T > 0.15f && T < 0.95f)
            {
                DrawGhosts(Tint, Long ? 3 : 2, Long ? 0.2f : 0.13f, 0.22f);
            }

            if (pole > 4f)
            {
                Vector2 way = Angle.ToRotationVector2();
                ArtCells.Begin();
                ArtCells.Strip(Hand - way * 16f, way, pole + 24f, 3f, (s, b) => ((int)s / 12) % 3 == 0 ? Gold : b * Facing < 0f ? Bone : Shade);
                ArtCells.End(light, new Color(48, 36, 26));
                // the ghosts are the blade's own: it rides the pole's end
                DrawSword(light, slid: pole);
                return;
            }

            DrawSword(light);
        }
    }
}
