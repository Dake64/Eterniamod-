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
    // THE OTHER HALF (D-077, 2026-12-25): the antimatter cannon's right button sends matter, twice as quick as its opposite. Whichever of
    // them reaches the other, neither is left: what is, is HollowSphere.
    public class MatterOrb : EnergyMove
    {
        private static readonly Color White = new Color(248, 254, 255);
        private static readonly Color Sky = new Color(136, 214, 255);
        private static readonly Color Blue = new Color(52, 116, 236);
        private static readonly Color Deep = new Color(18, 34, 104);

        protected override int Lasts => 90;

        protected override int Size => 16;

        protected override int MostFoes => 1;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
            Projectile.extraUpdates = 1;
        }

        protected override void Lives()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Lighting.AddLight(Projectile.Center, 0.3f, 0.6f, 1.1f);

            if (Mine)
            {
                int other = ModContent.ProjectileType<Energy.AntimatterOrb>();

                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile p = Main.projectile[i];

                    if (p.active && p.owner == Projectile.owner && p.type == other && Vector2.DistanceSquared(p.Center, Projectile.Center) < 40f * 40f)
                    {
                        Vector2 way = (p.velocity.SafeNormalize(Vector2.Zero) + Projectile.velocity.SafeNormalize(Vector2.Zero)).SafeNormalize(Vector2.UnitX);
                        Vector2 at = (p.Center + Projectile.Center) / 2f;
                        p.Kill();
                        Projectile.Kill();
                        Send<HollowSphere>(at, way * AntimatterCannon.HollowSpeed, AntimatterCannon.HollowShare);
                        return;
                    }
                }
            }

            if (!Main.dedServ && Age % 3 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2Circular(5f, 5f), -Projectile.velocity * 0.12f, Sky, 16, 2));
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone) => Projectile.Kill();

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Sparks(Projectile.Center, Sky, 9, 5f, 18);
            ParticleBursts.Ring(Projectile.Center, White, 4f, 26f, 12, 2);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 along = Projectile.velocity.SafeNormalize(Vector2.UnitX), across = new Vector2(-along.Y, along.X);
            ShotFx.Halo(Projectile.Center, Blue, 2, 0.4f);
            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center - along * 40f, along, 40f, 7f, (s, b) =>
            {
                float half = 6f * s / 40f * (0.75f + 0.25f * (float)Math.Sin(s * 0.4f - Age * 0.9f));
                return Math.Abs(b) > half ? Color.Transparent : Math.Abs(b) < half * 0.4f ? Sky : Glow(Blue, 0.8f);
            });

            // a clean, bright ball: a light in the middle of a shell
            SpellArt.Cells(Projectile.Center, 9f, 9f, (dx, dy) =>
            {
                float d = (float)Math.Sqrt(dx * dx + dy * dy) / 8.6f, s = Vector2.Dot(new Vector2(dx, dy), across);
                return d > 1f ? Color.Transparent : d < 0.42f ? White : Math.Abs(s) < 1.6f ? Sky : d > 0.76f ? Sky : Blue;
            });
            ArtCells.End(Color.White, Deep);
            return false;
        }
    }
}
