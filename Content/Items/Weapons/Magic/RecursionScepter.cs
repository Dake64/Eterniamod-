using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;

using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Infinity;

namespace Eternia.Content.Items.Weapons.Magic
{
    // THE INFINITY ARSENAL, 5/8 -- the mechanical bosses. A sceptre whose spells do not end.
    // RECURSION (D-077, 2026-12-24): a cast sends a crystal; the right button splits every one in the air in two,
    // and again, and again: one, two, four, eight, each smaller and seeking the nearest foe
    // (Projectiles.Infinity.RecursionCrystal). With an Infinity Mage's well brimming the pieces keep more.
    public class RecursionScepter : InfinityWeapon
    {
        public override string Texture => "ETERNIA/Content/Items/Weapons/Magic/RecursionScepter";

        public override string SignatureName => "Recursion";
        public override string SignatureText => $"right click splits every crystal in the air in two that seek, up to {MostDepth} times; each piece keeps {(int)(ChildShare * 100f + 0.5f)}% of the blow (Infinity Mage, brimming: {(int)(BrimShare * 100f + 0.5f)}%). The later you split, the less you miss";

        protected override int Signature => ManaBolt.Recursion;

        public const int MostDepth = 3;
        public const float ChildShare = 0.65f;
        public const float BrimShare = 0.7f;
        public const float Fork = 0.42f;            // radians, to each side

        // (a diamond of its crown goes out for each split made)
        public override int HeldFrame(Player player)
        {
            int deepest = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.ModProjectile is RecursionCrystal && p.ai[1] == 0f)
                {
                    deepest = System.Math.Max(deepest, (int)p.ai[0]);
                }
            }

            return deepest;
        }

        protected override bool SecondUse(Player player) => RecursionCrystal.Of(player).Count > 0;

        protected override float SecondUsePace => 0.35f;

        protected override bool Gesture(in StaffCast cast)
        {
            if (!cast.Right)
            {
                cast.Cast<RecursionCrystal>(cast.Head(40f), cast.Velocity);
                return true;
            }

            float share = Brimming(cast.Player) ? BrimShare : ChildShare;

            foreach (Projectile crystal in RecursionCrystal.Of(cast.Player).ToArray())
            {
                ((RecursionCrystal)crystal.ModProjectile).Split(share);
            }

            return true;
        }

        public override void SetDefaults()
        {
            Item.damage = 56;
            // (slow: there must be time to split it before it lands)
            SetInfinityDefaults(useTime: 22, mana: 20, rare: ItemRarityID.Pink, shootSpeed: 8.5f, staff: true);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 56;
            Item.height = 56;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<StarlitWand>(1)
                .AddIngredient(ItemID.HallowedBar, 10)
                .AddIngredient(ItemID.SoulofSight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
