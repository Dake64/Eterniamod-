using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;

using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Infinity;

namespace Eternia.Content.Items.Weapons.Magic
{
    // THE INFINITY ARSENAL, 2/8 -- after the first boss. Fallen stars and sapphires on a wand.
    // CONSTELLATION (D-077, 2026-12-24): each star flies to the cursor and stays there, in the sky; a line of light
    // runs from each to the next, and cuts. The fifth closes the figure, and it flares. STAR TITHE, as ever:
    // every kill hands back 16 mana -- and, to an Infinity Mage, 4 Overflow.
    public class StarlitWand : InfinityWeapon
    {
        public override string Texture => "ETERNIA/Content/Items/Weapons/Magic/StarlitWand";

        public override string SignatureName => "Constellation";
        public override string SignatureText => $"each star hangs where you point, joined to the last by a line that cuts; the {MostStars}th closes the figure, and it flares. Every kill hands back {ManaBolt.StarTitheMana} mana (Infinity Mage: and {ManaBolt.StarTitheOverflow} Overflow)";

        protected override int Signature => ManaBolt.Star;

        // Shares of the hit: a line's cut, and the flare of the whole figure.
        public const int MostStars = 5;
        public const int StarTicks = 300;
        public const float Reach = 520f;
        public const float LineReach = 340f;        // from one star to the next
        public const float LineLeast = 40f;         // closer than this they make no figure
        public const float LineShare = 0.2f;
        public const int LineEvery = 30;
        public const float FlareShare = 2.6f;

        // (its own five stars go out one by one, and stand in the sky)
        public override int HeldFrame(Player player) => System.Math.Min(MostStars - 1, HungStar.Of(player).Count);

        protected override bool Gesture(in StaffCast cast)
        {
            var sky = HungStar.Of(cast.Player);
            Vector2 from = cast.Head(), to = cast.Cursor(Reach) - from;

            // ai: its number in the figure, the ticks it flies, and the star before it (its identity, plus one)
            int number = sky.Count == 0 ? 0 : (int)sky[^1].ai[0] + 1;
            cast.Cast<HungStar>(from, to.SafeNormalize(cast.Aim) * Item.shootSpeed, 1f, number, System.Math.Max(1f, to.Length() / Item.shootSpeed), sky.Count == 0 ? 0f : sky[^1].identity + 1f);
            return true;
        }

        public override void SetDefaults()
        {
            Item.damage = 16;
            SetInfinityDefaults(useTime: 22, mana: 8, rare: ItemRarityID.Blue, shootSpeed: 17f, staff: true);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 48;
            Item.height = 48;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ManaSpark>(1)
                .AddRecipeGroup("EterniaGemStaff", 1)
                .AddIngredient(ItemID.FallenStar, 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
