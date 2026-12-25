using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner.WhipMoves
{
    // THE FANGS COME OUT (Bloodfang Whip; D-077, 2026-12-25; the twin snakes): what the lash bit on its way out it tears
    // on its way back. Two rows of blood across the foe, toward the hand. ai[0]: the foe plus one. ai[1]: the way it
    // is pulled, in radians.
    public class FangTear : WhipSpell
    {
        private static readonly Color Blood = new Color(214, 26, 50);
        private static readonly Color Deep = new Color(116, 8, 28);
        private static readonly Color Bright = new Color(255, 126, 132);

        protected override int Lasts => 14;
        protected override int MostFoes => 1;

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[0] - 1 ? base.CanHitNPC(target) : false;

        public override bool? CanDamage() => Age <= 3 ? base.CanDamage() : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => true;

        protected override void Begins()
        {
            NPC foe = FoeOf(Projectile.ai[0]);

            if (foe != null)
            {
                Projectile.Center = foe.Center;
            }

            if (Main.dedServ)
            {
                return;
            }

            Vector2 way = State.ToRotationVector2();
            SoundEngine.PlaySound(SoundID.NPCHit18 with { Pitch = -0.2f, Volume = 0.6f, MaxInstances = 3 }, Projectile.Center);
            ShotFx.Cone(Projectile.Center, way, Blood, 8, 5.5f, 0.5f, 20);
            ShotFx.Shards(Projectile.Center, Blood, 5, 2.4f, 0.25f, 26, glowing: false);
        }

        protected override void Lives() { }

        // Out by the hand that pulls it.
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = Math.Cos(State) < 0.0 ? -1 : 1;
            modifiers.Knockback *= 0.6f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float t = Age / 14f;
            Vector2 along = State.ToRotationVector2(), side = new Vector2(-along.Y, along.X);
            NPC foe = FoeOf(Projectile.ai[0]);
            float size = foe == null ? 22f : MathHelper.Clamp((foe.width + foe.height) * 0.35f, 18f, 46f);
            ArtCells.Begin();

            for (int row = -1; row <= 1; row += 2)
            {
                for (int k = 0; k < 2; k++)
                {
                    Vector2 middle = Projectile.Center + side * row * (4f + k * 7f);
                    Color tone = k == 0 ? Bright : Blood;
                    float gone = Math.Max(0f, t * 1.6f - 0.6f), length = size * 2f * Math.Min(1f, t * 3f) * (1f - gone);
                    ArtCells.Strip(middle - along * size + along * size * 2f * gone, along, length, 4f,
                        (u, v) => Math.Abs(v) > 0.8f + 3.2f * (float)Math.Sin(MathHelper.Pi * u / Math.Max(1f, length)) ? Color.Transparent : Math.Abs(v) < 1.4f ? tone : Deep);
                }
            }

            ArtCells.End(Color.White, Color.Transparent, 1f - t * 0.4f);
            return false;
        }
    }
}
