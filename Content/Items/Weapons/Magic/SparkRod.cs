using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;

using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Fire, a spark. Obtention: King Slime drop -- not craftable. CRACKERS: they bounce and roll with the fuse
    // lit, and one sets off the next (Mage.Firecracker). Very fast. It was the Lightning tier until Lightning
    // went (2026-10-01): a spark is Fire's. It did 29 damage until 2026-09-25 -- 1.8x the Diamond Staff, off
    // the first boss (the owner's report; the rule is tests/MagicDpsSourceSmokeTest.ps1).
    public class SparkRod : ElementalStaff
    {
        public override int Element => 0;

        // Awakened (the Elementalist's infusion): every blast half as wide again.
        public override int Signature => ElementalSignature.Flashpoint;

        // THE CRACKERS (D-077, 2026-12-24): thrown at the cursor, they bounce and roll with the fuse lit; one that
        // goes off sets off those beside it, each link of the chain harder than the last (Mage.Firecracker).
        public const int FuseTicks = 110;
        public const float Gravity = 0.24f;
        public const float BlastRadius = 46f;
        public const float ChainReach = 88f;
        public const float LinkBonus = 0.2f;
        public const int MostLinks = 3;
        public const float AwakenedReach = 1.5f;

        protected override bool Gesture(in StaffCast cast)
        {
            Vector2 from = cast.Head(), to = cast.Cursor(620f);
            float ticks = MathHelper.Clamp(Vector2.Distance(from, to) / 11f, 12f, 52f);
            cast.Send<Firecracker>(from, StaffCast.Lob(from, to, ticks, Gravity));
            return true;
        }

        public override void SetDefaults()
        {
            SetElementalDefaults(14, 18, 7, ItemRarityID.Blue, 15f);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 48;
            Item.height = 48;
        }

        // No recipe: dropped by King Slime.
    }
}
