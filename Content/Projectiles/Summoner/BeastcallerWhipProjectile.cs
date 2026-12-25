using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Summoner.WhipMoves;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Beastcaller Whip's own whip (D-065, 2026-12-13): a leather lash with a bone grip and a
    // claw, green with the call; the crack rings out like a call to the pack. It swung the
    // BeastWhipProjectile until then; it keeps that whip's numbers exactly (its segments, its
    // reach, its tag, its subclass) and only looks its own. Sheet from tools/gen_whips.ps1.
    public class BeastcallerWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 18;

        protected override float RangeMultiplier => 0.95f;

        protected override Color WhipColor => new Color(150, 200, 90);

        protected override int TagDamage => 12;

        protected override string RequiredSubclass => "Beast Tamer";

        // ORDERS (D-077, 2026-12-25; Pokemon): the way you crack it is the order your creatures take. Up, they jump and
        // fall on the foe; ahead, they charge through it; down, they come back and stand round you.
        private static readonly List<Projectile> Pack = new List<Projectile>();

        protected override void AtTheCrack(Vector2 tip, Vector2 along)
        {
            Vector2 aim = Projectile.velocity.SafeNormalize(Vector2.UnitX * Owner.direction);

            if (aim.Y > 0.7f)
            {
                if (StaffSpell.Find<PackGuard>(Owner) is Projectile guard)
                {
                    guard.Kill();
                }

                Send<PackGuard>(Owner.Center, Vector2.Zero, BeastcallerWhip.GuardShare);
                SoundEngine.PlaySound(SoundID.Item129 with { Pitch = -0.2f, Volume = 0.6f }, Owner.Center);
                return;
            }

            if (WhipPack.Quarry(Owner, tip, BeastcallerWhip.OrderReach * 0.6f) is not NPC foe)
            {
                return;
            }

            // an order ends the one before it
            StaffSpell.Find<PackGuard>(Owner)?.Kill();

            bool up = aim.Y < -0.6f;
            WhipPack.Near(Projectile.owner, foe.Center, BeastcallerWhip.OrderReach, BeastcallerWhip.MostCreatures, Pack);

            for (int i = 0; i < Pack.Count; i++)
            {
                Send<CreatureLeap>(Pack[i].Center, Vector2.Zero, up ? BeastcallerWhip.DiveShare : BeastcallerWhip.ChargeShare,
                    foe.whoAmI + 1, Pack[i].identity, (up ? CreatureLeap.Dive : CreatureLeap.Charge) + 10 * (i * 3));
            }

            if (Pack.Count > 0)
            {
                SoundEngine.PlaySound(SoundID.Item129 with { Pitch = up ? 0.4f : 0.1f, Volume = 0.6f }, tip);
            }
        }

        // No trail: only the crack.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
        }

        protected override void Crack(Vector2 tip)
        {
            ParticleBursts.Ring(tip, WhipColor, 3f, 22f, 14, 1);
            ParticleBursts.Motes(tip, new Color(200, 240, 150), 4, 8f, 24);
        }
    }
}
