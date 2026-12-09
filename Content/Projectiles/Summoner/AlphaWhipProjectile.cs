using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.NPCs;
using Eternia.Content.Taming;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Beast Tamer's endgame whip: long reach, a heavy summon tag, and the deepest beast wound.
    public class AlphaWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 24;

        protected override float RangeMultiplier => 1.35f;

        protected override Color WhipColor => new Color(255, 140, 40);

        protected override int TagDamage => 26;

        protected override string RequiredSubclass => "Beast Tamer";

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            // A combat whip opens the beast wound (D-053 rule 8: the Bloodfang, the Feral, the Savage and
            // the Alpha's) -- the blood that fills Ferocity. Until 2026-12-09 this one, the last of them,
            // opened none (found writing the guide, step 10): the wound's longest, 8 s.
            if (Projectile.owner == Main.myPlayer)
            {
                BleedGlobalNPC.OpenBeastWound(Mod, target, Projectile.owner, PrimalFormRules.WoundMaxTicks);
            }
        }
    }
}
