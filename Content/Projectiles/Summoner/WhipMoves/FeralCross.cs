using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner.WhipMoves
{
    // WHERE THE TWO WHIPS CROSS (Feral Lash; D-077, 2026-12-25; God of War): an X burnt across the foe both of them struck.
    // ai[0]: the foe plus one.
    public class FeralCross : WhipSpell
    {
        private static readonly Color Pale = new Color(255, 244, 206);
        private static readonly Color Flame = new Color(255, 156, 52);
        private static readonly Color Ember = new Color(176, 54, 16);

        protected override string Subclass => "Beast Tamer";
        protected override int Lasts => 13;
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

            SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 0.2f, Volume = 0.55f, MaxInstances = 3 }, Projectile.Center);
            ParticleBursts.Flash(Projectile.Center, Flame, 1, 3, 7);
            ParticleBursts.Sparks(Projectile.Center, Flame, 6, 4.5f, 18);
        }

        protected override void Lives() => Lighting.AddLight(Projectile.Center, 0.6f, 0.35f, 0.1f);

        public override bool PreDraw(ref Color lightColor)
        {
            float t = Age / 13f, gone = Math.Max(0f, t * 1.7f - 0.7f);
            ArtCells.Begin();

            for (int way = -1; way <= 1; way += 2)
            {
                Vector2 along = new Vector2(Owner.direction, way * 0.8f);
                along.Normalize();
                float length = 84f * Math.Min(1f, t * 4f) * (1f - gone);
                ArtCells.Strip(Projectile.Center - along * 42f + along * 84f * gone, along, length, 6f, (u, v) =>
                {
                    float wide = 1f + 4.6f * (float)Math.Sin(MathHelper.Pi * u / Math.Max(1f, length)) * (1f - t * 0.4f), a = Math.Abs(v);
                    return a > wide ? Color.Transparent : a < wide * 0.4f ? Pale : a < wide * 0.75f ? Flame : Ember;
                });
            }

            ArtCells.End(Color.White, Color.Transparent);
            return false;
        }
    }
}
