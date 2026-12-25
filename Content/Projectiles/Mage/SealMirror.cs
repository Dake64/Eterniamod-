using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Mage
{
    // THERE AND BACK: a ring of the two elements opens round the reader and hurls back whoever stands near.
    // The strongest of the six on one foe, for it wants you beside it. ai[1]: the seals' code.
    public class SealMirror : StaffSpell
    {
        protected override int Lasts => 26;

        protected override int MostFoes => 10;

        private int Other => GrimoireSeals.At((int)State, 1);

        private float Radius => (Awakened ? 230f : 170f) * (1f - (float)Math.Pow(1f - Math.Min(1f, Age / 16f), 2.0));

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.6f, Pitch = -0.2f }, Projectile.Center);
            ShotFx.Punch(Projectile.Center, 4f, 12);
            ShotFx.Shards(Projectile.Center, SpellArt.Tones(Element)[1], 14, 8f, 0f, 26);
            ShotFx.Shards(Projectile.Center, SpellArt.Tones(Other)[1], 14, 8f, 0f, 26);
        }

        protected override void Lives()
        {
            Projectile.Center = Owner.MountedCenter;
            Lighting.AddLight(Projectile.Center, SpellArt.Tones(Element)[1].ToVector3());
        }

        public override bool? CanDamage() => Age <= 16 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Radius);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.Knockback *= 3f;
            modifiers.HitDirectionOverride = target.Center.X < Projectile.Center.X ? -1 : 1;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float radius = Radius, t = Age / (float)Lasts, thick = 26f * (1f - t) + 5f;
            Color[] one = SpellArt.Tones(Element), other = SpellArt.Tones(Other);
            SpellArt.Fill(Projectile.Center, radius + 4f, radius + 4f, (dx, dy) =>
            {
                float away = (float)Math.Sqrt(dx * dx + dy * dy);
                float back = radius - away;

                if (back < 0f || back > thick)
                {
                    return Color.Transparent;
                }

                // the two by turns, eight panes round, each the mirror of the one before
                float angle = (float)Math.Atan2(dy, dx) + 0.05f * Age;
                float pane = (angle / MathHelper.TwoPi + 2f) * 8f;
                Color[] tones = (int)pane % 2 == 0 ? one : other;
                float edge = Math.Abs(pane - (float)Math.Floor(pane) - 0.5f);
                float deep = back / thick + (edge > 0.44f ? 0.35f : 0f);
                return deep < 0.16f ? tones[0] : deep < 0.42f ? tones[1] : deep < 0.74f ? tones[2] : Veil(tones[3], 0.7f);
            }, Math.Min(1f, (1f - t) * 2.4f));
            return false;
        }
    }
}
