using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.GunMoves
{
    // THE CHATTERBOX BITES (D-077, 2026-12-24): a foe that comes to its very mouth meets its teeth. What it bites off it
    // chews into a shell: the next Both Barrels is ready at once.
    //
    // It rides at the gun's jaws; its velocity only says where they point.
    public class JawBite : GunSpell
    {
        private const int Snap = 6;
        private static readonly Color Bone = new Color(250, 240, 208);
        private static readonly Color Gum = new Color(206, 56, 74);
        private static readonly Color Hide = new Color(126, 84, 150);
        private static readonly Color Shade = new Color(78, 48, 104);
        private static readonly Color Dark = new Color(30, 16, 34);

        protected override int Lasts => 18;

        protected override int Size => 44;

        protected override int MostFoes => 1;

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Age >= Snap && Age <= Snap + 2 ? null : false;

        private Vector2 Way => Projectile.velocity.SafeNormalize(Vector2.UnitX);

        protected override void Lives()
        {
            Projectile.Center = Shoulder + Way * 58f;

            if (Age == Snap)
            {
                SoundEngine.PlaySound(SoundID.NPCHit2 with { Volume = 0.8f, Pitch = -0.4f }, Projectile.Center);
                ShotFx.Punch(Projectile.Center, 1.6f, 6);
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Mine && Owner.HeldItem.ModItem is Chatterbox gun)
            {
                gun.Fed();
            }

            SoundEngine.PlaySound(SoundID.Item2 with { Volume = 0.8f, Pitch = -0.2f }, target.Center);
            ShotFx.Shards(Projectile.Center, Gum, 10, 3.6f, 0.24f, 30, glowing: false);
            ParticleBursts.Sparks(Projectile.Center, Bone, 6, 4f, 14);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // open wide, then shut, then gone: two jaws hinged at the back
            float t = Age / (float)Snap;
            float open = Age < Snap ? 0.35f + 0.65f * (float)Math.Sin(t * MathHelper.PiOver2) : Math.Max(0f, 0.5f - (Age - Snap) * 0.5f);
            float fade = Math.Min(1f, Projectile.timeLeft / 8f);
            Vector2 way = Way, hinge = Projectile.Center - way * 24f;
            float turn = way.ToRotation();
            ArtCells.Begin();

            for (int jaw = -1; jaw <= 1; jaw += 2)
            {
                float angle = turn + jaw * open * 0.85f;
                Vector2 along = angle.ToRotationVector2();
                int side = jaw;
                ArtCells.Strip(hinge, along, 50f, 16f, (s, b) =>
                {
                    // b grows away from the bite; the teeth hang into it
                    float d = b * side;
                    float back = 10f * (1f - (float)Math.Pow(Math.Max(0f, s - 6f) / 46f, 2)) + 3f;

                    if (d >= 0f && d < back)
                    {
                        return d < 2.4f ? Gum : d > back - 4f ? Shade : (int)(s / 6f) % 3 == 0 && d > 5f ? Shade : Hide;
                    }

                    float tooth = 1f - Math.Abs((s % 9f) - 4.5f) / 4.5f;
                    return s > 10f && d < 0f && d > -(s > 38f ? 11f : 7f) * tooth ? Bone : Color.Transparent;
                });
            }

            ArtCells.End(LitAt(Projectile.Center, 0.35f), Dark, fade);
            return false;
        }
    }
}
