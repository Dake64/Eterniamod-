using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Summoner.WhipMoves
{
    // A WHIP THAT STAYS OUT WHILE ITS BUTTON IS DOWN (D-077, 2026-12-25): wound round a foe, drawing a road in the air.
    // A HeldSpell that costs no mana and strikes as the whip does.
    public abstract class HeldWhip : HeldSpell
    {
        protected override bool HasElement => false;

        protected override bool Costs => false;

        protected virtual string Subclass => null;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.SummonMeleeSpeed;
        }

        public override bool? CanDamage() => BaseEterniaWhipProjectile.CanUse(Projectile.owner, Subclass) ? null : false;

        // It channels nothing: the button itself is asked.
        protected override bool Down(Player owner) => owner.controlUseItem;

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone) => Owner.MinionAttackTargetNPC = target.whoAmI;

        protected void Reach(Vector2 to) =>
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (to - Owner.MountedCenter).ToRotation() - MathHelper.PiOver2);
    }
}
