using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Summoner.WhipMoves
{
    // WHAT A WHIP DOES BESIDES ITS LASH (D-077, 2026-12-25): a loop that ropes a foe, a flower, a row of riders, the
    // leap of one of your creatures... A StaffSpell with no element, that strikes as the whip does. It marks what it
    // hits for your creatures, like the lash, and like the lash it is not one of them: it never fills the Command
    // bar (AdvancedSummonerPlayer.IsSummonHit). ai[0], ai[1] and ai[2] mean whatever each one says.
    public abstract class WhipSpell : StaffSpell
    {
        protected override bool HasElement => false;

        // The subclass of its whip, if it has one: it stops striking when its owner is no longer that.
        protected virtual string Subclass => null;

        protected virtual bool Marks => true;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.SummonMeleeSpeed;
        }

        public override bool? CanDamage() => BaseEterniaWhipProjectile.CanUse(Projectile.owner, Subclass) ? null : false;

        protected Vector2 Shoulder => Owner.RotatedRelativePoint(Owner.MountedCenter);

        protected WhipMovePlayer Moves => Owner.GetModPlayer<WhipMovePlayer>();

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Marks)
            {
                Owner.MinionAttackTargetNPC = target.whoAmI;
            }
        }

        // Another spell out of this one, a share of its blow, with its own three numbers. On its owner's client.
        protected Projectile Send<T>(Vector2 at, Vector2 velocity, float share, float first = 0f, float state = 0f, float third = 0f) where T : ModProjectile
        {
            int made = Projectile.NewProjectile(Projectile.GetSource_FromThis(), at, velocity, ModContent.ProjectileType<T>(),
                Math.Max(1, (int)(Projectile.damage * share + 0.5f)), Projectile.knockBack, Projectile.owner, first, state, third);
            return made >= 0 && made < Main.maxProjectiles ? Main.projectile[made] : null;
        }

        // A cord from one point to another, sagging this much in the middle, in as many points as a lash has.
        protected static void Hang(List<Vector2> points, Vector2 from, Vector2 to, float sag, int count = 0)
        {
            points.Clear();
            int n = count > 0 ? count : Math.Clamp((int)(Vector2.Distance(from, to) / 13f), 4, 60);

            for (int i = 0; i <= n; i++)
            {
                float k = i / (float)n;
                points.Add(Vector2.Lerp(from, to, k) + new Vector2(0f, sag * 4f * k * (1f - k)));
            }
        }
    }
}
