using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;

using Eternia.Content.NPCs;

namespace Eternia.Content.Projectiles.Summoner
{
    // Post-Plantera Beast Tamer whip. Long reach, heavy tag, deep wounds.
    public class SavageWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 24;

        protected override float RangeMultiplier => 1.25f;

        protected override Color WhipColor => Color.DarkOrange;

        protected override int TagDamage => 20;

        protected override string RequiredSubclass => "Beast Tamer";

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            // A real wound (BleedGlobalNPC.OpenBeastWound, 6 a second): until 2026-12-06 this was
            // vanilla's Bleeding, a PLAYER debuff -- on a foe the icon showed and nothing bled.
            if (Projectile.owner == Main.myPlayer)
            {
                BleedGlobalNPC.OpenBeastWound(Mod, target, Projectile.owner, 420);
            }
            target.AddBuff(BuffID.Poisoned, 300);
        }
    }
}
