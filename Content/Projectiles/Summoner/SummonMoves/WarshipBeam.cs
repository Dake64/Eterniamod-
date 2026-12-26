using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Buffs;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner.SummonMoves
{
    // THE GUN OF THE WARSHIP (OmegaWarship): one beam from its mouth to the first wall, through all on its way, once.
    // ai[0]: how far it goes. Its way is its velocity's.
    public class WarshipBeam : StaffSpell
    {
        public const float Reach = 1100f;
        private const float Half = 13f;

        private static readonly Color Violet = new Color(190, 120, 255);
        private static readonly Color Dark = new Color(84, 40, 150);

        protected override bool HasElement => false;
        protected override int Lasts => 16;

        private Vector2 Way => Projectile.velocity.SafeNormalize(Vector2.UnitX);
        private float Far => Projectile.ai[0];

        public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Summon;
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Age <= 4 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float at = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + Way * Far, Half * 2f, ref at);
        }

        protected override void Begins()
        {
            if (!Main.dedServ)
            {
                Vector2 end = Projectile.Center + Way * Far;
                ParticleBursts.Flash(end, Color.White, 2, 5, 10);
                ParticleBursts.Sparks(end, Violet, 12, 6f, 24);
                ShotFx.Punch(Projectile.Center, 3f, 8);
            }
        }

        protected override void Lives()
        {
            for (float s = 0f; s < Far; s += 60f)
            {
                Lighting.AddLight(Projectile.Center + Way * s, Violet.ToVector3() * 0.9f);
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Electrified>(), 180);

        public override bool PreDraw(ref Color lightColor)
        {
            float t = Age / (float)Lasts, wide = Half * (t < 0.15f ? 0.5f + t * 3.3f : 1f - (t - 0.15f) / 0.85f);

            if (wide <= 0.5f)
            {
                return false;
            }

            ShotFx.Halo(Projectile.Center, Violet, 3, 1f - t);
            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center, Way, Far, wide + 8f, (s, b) =>
            {
                float edge = wide * Math.Min(1f, 0.45f + s / 40f) + 2f * (float)Math.Sin(s * 0.07f - Age * 1.1f), d = Math.Abs(b) / Math.Max(1f, edge);
                return d < 0.4f ? Color.White : d < 0.75f ? new Color(232, 200, 255) : d < 1f ? Violet : d < 1.35f ? Dark with { A = 0 } : Color.Transparent;
            });
            ArtCells.End(Color.White, Color.Transparent, MathHelper.Clamp(1.4f - t, 0f, 1f));
            return false;
        }
    }
}
