using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;

using Eternia.Content.NPCs;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Summoner.WhipMoves;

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

            // THE COIL (D-077, 2026-12-25; Kurama's rose whip): the button still down, the lash stays wound round the first
            // foe it struck, and tightens (WhipMoves.SavageCoil).
            if (Mine && Owner.controlUseItem && target.active && target.life > 0 && !target.friendly && StaffSpell.Find<SavageCoil>(Owner) == null)
            {
                Send<SavageCoil>(target.Center, Vector2.Zero, 1f, target.whoAmI + 1);
                Projectile.Kill();
            }
        }

        // Its own crack (D-065, 2026-12-13): plates of bone and a jaw: the crack scatters bone
        // chips.
        // No trail: only the crack.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
        }

        protected override void Crack(Vector2 tip)
        {
            ShotFx.Shards(tip, new Color(240, 230, 210), 5, 2.5f, 0.2f, 22, glowing: false);
            ParticleBursts.Flash(tip, new Color(255, 170, 80), 1, 2, 6);
        }
    }
}
