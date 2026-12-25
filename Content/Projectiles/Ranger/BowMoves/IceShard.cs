using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Eternia.Content.Globals;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // A PIECE OF THE BROKEN BLOCK (D-077, 2026-12-24): out from whoever was inside -- it does not touch them -- and
    // through two of those round them. ai[1] who was inside (index plus one).
    public class IceShard : BowSpell
    {
        protected override int Lasts => 26;

        protected override int Size => 14;

        protected override int MostFoes => 2;

        public override bool? CanHitNPC(NPC target) => target.whoAmI + 1 == (int)State ? false : base.CanHitNPC(target);

        protected override void Lives()
        {
            Projectile.velocity *= 0.95f;
            Projectile.rotation = Projectile.velocity.ToRotation();
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Frostburn, 180);
            ElementalStatusGlobalNPC.Chill(target, deep: false, 120);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 way = Projectile.rotation.ToRotationVector2();
            float fade = Math.Min(1f, Projectile.timeLeft / 8f);
            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center + way * 14f, -way, 30f, 6f, (s, b) =>
            {
                float half = s < 9f ? s * 0.6f : 5.4f * (1f - (s - 9f) / 21f);
                return Math.Abs(b) > half ? Color.Transparent : b < -half * 0.2f ? new Color(236, 250, 255) : b < half * 0.4f ? new Color(150, 212, 246) : new Color(70, 132, 206);
            });
            ArtCells.End(LitAt(Projectile.Center, 0.6f), new Color(26, 54, 108), fade);
            return false;
        }
    }
}
