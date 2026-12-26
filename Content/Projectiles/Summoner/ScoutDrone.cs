using System;

using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner
{
    // Your first build. A light scout: modest fire rate, reliable.
    // THE SPOTTER (D-077, 2026-12-25; the scan of every shooter's drone): it flies up to the foe and holds it in a cone of
    // light. Every other drone's shot bends to what is in the light (DroneLaser.Bend).
    public class ScoutDrone : DroneMinion
    {
        private Vector2 spot;
        private float lit;

        public override SuitKind Suit => SuitKind.Scout;
        public override int ShotCooldown => 48;
        protected override Vector2 Bulk => new Vector2(42f, 38f);
        public override float Range => 560f;

        protected override void Flies(Player player, NPC target)
        {
            // over it, the first on your side, the next on the other
            int side = (player.Center.X < target.Center.X ? -1 : 1) * (Rank % 2 == 0 ? 1 : -1);
            float bob = 7f * (float)Math.Sin(Main.GameUpdateCount * 0.06f + Rank);
            Glide(target.Center + new Vector2(side * (92f + 26f * (Rank / 2)), -96f - target.height / 2f - 18f * (Rank / 2) + bob), MoveSpeed * 1.5f);

            if (Vector2.DistanceSquared(Projectile.Center, target.Center) < 260f * 260f)
            {
                Fleet.Light(target);
                spot = target.Center;
                lit = Math.Min(1f, lit + 0.1f);
                Lighting.AddLight(target.Center, 0.9f, 1f, 1.1f);
            }
        }

        // The cone, and a ring where it falls: seen through, so the foe stays seen.
        protected override void Behind()
        {
            if (Fleet.Lit == null)
            {
                lit = 0f;
                return;
            }

            Color tone = AssembleRules.SuitColor(Suit);
            Vector2 lens = Projectile.Center + new Vector2(Projectile.spriteDirection * 7f, 3f), way = spot - lens;
            float far = way.Length();
            way /= Math.Max(1f, far);
            ArtCells.Begin();
            ArtCells.Strip(lens, way, far + 14f, 30f, (s, b) =>
            {
                float wide = 2f + 24f * s / Math.Max(1f, far);

                if (Math.Abs(b) > wide)
                {
                    return Color.Transparent;
                }

                // rows of a scan running down it
                bool line = (int)(s - Main.GameUpdateCount * 1.2f + 4000f) % 22 < 2;
                return tone with { A = 0 } * ((Math.Abs(b) > wide - 2.5f ? 0.4f : line ? 0.32f : 0.13f) * lit);
            });
            ArtCells.End(Color.White, Color.Transparent);

            // four corners round what it has found
            float half = 20f + 3f * (float)Math.Sin(Main.GameUpdateCount * 0.12f);
            ArtCells.Begin();

            for (int i = 0; i < 4; i++)
            {
                Vector2 corner = new Vector2(i % 2 == 0 ? -1f : 1f, i < 2 ? -1f : 1f);
                Vector2 at = spot + corner * half;
                ArtCells.Line(at, at - new Vector2(corner.X * 8f, 0f), Color.White with { A = 0 } * lit);
                ArtCells.Line(at, at - new Vector2(0f, corner.Y * 8f), Color.White with { A = 0 } * lit);
            }

            ArtCells.End(Color.White, Color.Transparent);
        }
    }
}
