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
    // WHAT THE HOLE GIVES BACK (D-077, 2026-12-25): a lump of light, stretched by how fast it is thrown.
    public class SpatMatter : EnergyMove
    {
        private static readonly Color White = new Color(255, 250, 240);
        private static readonly Color Gold = new Color(255, 206, 128);
        private static readonly Color Amber = new Color(238, 122, 60);
        private static readonly Color Violet = new Color(100, 44, 150);

        protected override int Lasts => 80;

        protected override int Size => 14;

        protected override int MostFoes => 1;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, 0.6f, 0.4f, 0.2f);

            // (it leans to whoever is nearest)
            if (Age > 5 && Nearest(Projectile.Center, 260f) is NPC foe)
            {
                Vector2 to = (foe.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * Projectile.velocity.Length();
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, to, 0.07f);
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone) => Projectile.Kill();

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Sparks(Projectile.Center, Gold, 7, 5f, 18);
            ParticleBursts.Ring(Projectile.Center, Amber, 4f, 24f, 11, 2);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 along = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            ShotFx.Halo(Projectile.Center, Amber, 1, 0.45f);
            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center - along * 34f, along, 42f, 7f, (s, b) =>
            {
                float half = s > 33f ? 6f * (float)Math.Sqrt(Math.Max(0f, 1f - (s - 33f) * (s - 33f) / 81f)) : 6f * s / 33f, a = Math.Abs(b);
                return a > half ? Color.Transparent : s > 26f && a < half * 0.55f ? White : s > 17f ? Gold : s > 8f ? Amber : Violet;
            });
            ArtCells.End(Color.White, Violet);
            return false;
        }
    }
}
