using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // The strongest pre-Hardmode magic weapon. Obtention: Skeletron drop -- not craftable.
    //
    // REACTIONS (D-077, 2026-12-24): each cast throws a ball of an element, and it stays on the foe it strikes; the
    // next element to strike that foe meets it, and the two react -- six pairs, six reactions (Mage.SageOrb,
    // Mage.ReactionBurst). It casts the four in turn; a promoted Elementalist, their own and then each of the
    // others, so theirs is always one of the two.
    //
    // HELD BY ITS OWN LOOK (D-069, 2026-12-16): a bone staff crowned with a ring of the four gems; it thrusts as
    // it casts and opens a rune circle at its head in the colour of the spell. RIGHT CLICK, CONVERGENCE:
    // the four elements at once, each from its own point of the circle, crossing where you aim -- two
    // reactions on whoever stands there -- each at half a ball, 2.2 times as slow and three times the mana.
    //
    // 31 damage since D-077 (38 before): a reaction every second strike is worth the rest.
    public class ElementalSageScepter : ElementalStaff, IHeldWeapon
    {
        public override int Element => -1;

        // Awakened (the Elementalist's infusion): two elements a cast, yours and the next.
        public override int Signature => ElementalSignature.Lore;

        // A reaction: this much of the hit, to five foes, this far; and how long an element waits for another.
        public const float ReactionShare = 0.45f;
        public const float ReactionRadius = 84f;
        public const int MarkTicks = 300;

        public const float ConvergenceShare = 0.5f;
        public const float ConvergenceTime = 2.2f;
        public const float ConvergenceMana = 3f;

        // From the shoulder to the staff's head, where its bolts leave it.
        private const float HeadReach = 44f;

        // the hand on the bone shaft, the spell from the ring's core (texture pixels)
        // (its circle takes the colour of the spell just cast: ElementalStaff.HeldCircle)
        public override Vector2 HeldGrip => new Vector2(10f, 49f);
        public override Vector2 HeldMuzzle => new Vector2(43f, 17f);

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }

        public override void SetDefaults()
        {
            SetElementalDefaults(31, 24, 10, ItemRarityID.LightRed);
            Item.width = 60;
            Item.height = 60;
            Item.UseSound = SoundID.Item43 with { PitchVariance = 0.15f };
        }

        // No recipe: dropped by Skeletron.

        protected override string ElementLine => "FOUR ELEMENTS - each in turn; for an Elementalist, their own every second cast";

        protected override int CastType => ModContent.ProjectileType<SageOrb>();

        // The Elementalist's casts: their own element, another, their own, the next...
        private int turn = -1;

        protected override int ResolveElement(Player player)
        {
            var elementalist = player.GetModPlayer<ElementalistPlayer>();

            if (!elementalist.IsActiveElementalist())
            {
                return base.ResolveElement(player);
            }

            turn = (turn + 1) % (2 * (ElementalAttunement.Count - 1));
            return turn % 2 == 0 ? elementalist.Element : (elementalist.Element + 1 + turn / 2) % ElementalAttunement.Count;
        }

        // Awakened: the next element too, in the same cast.
        protected override bool Gesture(in StaffCast cast)
        {
            if (!cast.Awakened)
            {
                cast.Send<SageOrb>(cast.From, cast.Velocity);
                return true;
            }

            foreach (int side in new[] { -1, 1 })
            {
                var one = new StaffCast(cast.Player, cast.Source, cast.From, cast.Velocity, cast.Damage, cast.Knockback, side < 0 ? cast.Element : (cast.Element + 1) % ElementalAttunement.Count, true);
                one.Send<SageOrb>(cast.From, cast.Velocity.RotatedBy(MathHelper.ToRadians(4f * side)), ElementalSignature.AwakenedDualShare);
            }

            return true;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override float UseSpeedMultiplier(Player player) => player.altFunctionUse == 2 ? 1f / ConvergenceTime : 1f;

        public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
        {
            if (player.altFunctionUse == 2)
            {
                mult *= ConvergenceMana;
            }
        }

        // The spell leaves the staff's head, not the chest (unless the head is in a wall).
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            Vector2 head = velocity.SafeNormalize(Vector2.UnitX) * HeadReach;

            if (Collision.CanHit(position, 0, 0, position + head, 0, 0))
            {
                position += head;
            }
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse != 2)
            {
                return base.Shoot(player, source, position, velocity, type, damage, knockback);
            }

            // CONVERGENCE: one bolt of each element from four points across the circle, all aimed at
            // the same point (its owner's client: Shoot runs only there).
            HeldWeapon.MarkBig(player, Item);

            var ele = player.GetModPlayer<ElementalistPlayer>();
            bool awakened = ele.IsActiveElementalist() && ele.Infused;

            Vector2 dir = velocity.SafeNormalize(Vector2.UnitX);
            Vector2 side = dir.RotatedBy(MathHelper.PiOver2);
            float reach = System.Math.Max(160f, Vector2.Distance(position, Main.MouseWorld));
            Vector2 target = position + dir * reach;

            for (int e = 0; e < ElementalAttunement.Count; e++)
            {
                Vector2 from = position + side * ((e - 1.5f) * 16f);

                if (!Collision.CanHitLine(position, 1, 1, from, 1, 1))
                {
                    from = position;
                }

                Vector2 v = (target - from).SafeNormalize(dir) * velocity.Length();
                new StaffCast(player, source, from, v, damage, knockback, e, awakened).Send<SageOrb>(from, v, ConvergenceShare);
            }

            return false;
        }

        // Convergence, seen on every client: each element lights its point of the circle, a ring of
        // gold opens and the staff rings low.
        public override void HeldBigUse(Player player, Vector2 muzzle, Vector2 aim)
        {
            Vector2 side = aim.RotatedBy(MathHelper.PiOver2);

            for (int e = 0; e < ElementalAttunement.Count; e++)
            {
                Color color = ElementalAttunement.ColorOf(e);
                Vector2 at = muzzle + side * ((e - 1.5f) * 16f);
                ParticleBursts.Flash(at, color, 1, 2, 10);
                ParticleBursts.Sparks(at, color, 3, 2.5f, 16);
            }

            ParticleBursts.Ring(muzzle, new Color(255, 230, 160), 6f, 34f, 18, 2);
            SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.3f, Volume = 0.8f }, muzzle);
        }
    }
}
