using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;

using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Infinity;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // THE INFINITY ARSENAL, 4/8 -- the first souls of hardmode. A staff that drinks what it
    // strikes. SIPHON (D-077, 2026-12-24): held, it hooks up to three foes by the cursor on threads, and drinks from
    // each at every beat, deeper the longer it holds (Projectiles.Infinity.SiphonThreads). Every drink hands back 4
    // mana -- and, to an Infinity Mage, 1 Overflow.
    public class ArcaneSiphon : InfinityWeapon
    {
        public override string Texture => "ETERNIA/Content/Items/Weapons/Magic/ArcaneSiphon";

        public override string SignatureName => "Siphon";
        public override string SignatureText => $"hold to hook up to {MostThreads} foes by the cursor on threads that drink, deeper the longer they hold; each drink hands back {ManaBolt.SiphonMana} mana (Infinity Mage: and {ManaBolt.SiphonOverflow} Overflow). Lesser foes cannot leave their thread";

        protected override int Signature => ManaBolt.Siphon;

        // Shares of the hit: the first thread, deeper with each drink; the others less.
        public const int MostThreads = 3;
        public const int DeepAt = 5;
        public const float DrinkGrowth = 0.09f;
        public const float OtherThreads = 0.7f;
        public const float Reach = 500f;
        public const float HookNear = 130f;         // from the cursor
        public const float Leash = 380f;

        public static float DrinkShare(int drinks) => 1f + DrinkGrowth * drinks;

        // (a throat of its horn is lit for each thread out)
        public override int HeldFrame(Player player) => StaffSpell.Find<SiphonThreads>(player)?.ModProjectile is SiphonThreads threads ? threads.Threads : 0;

        protected override bool Gesture(in StaffCast cast)
        {
            cast.Cast<SiphonThreads>(cast.From, Vector2.Zero);
            return true;
        }

        public override void SetDefaults()
        {
            Item.damage = 49;
            SetInfinityDefaults(useTime: 20, mana: 16, rare: ItemRarityID.LightRed, shootSpeed: 12f, staff: true);
            Item.channel = true;
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 56;
            Item.height = 56;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<WellspringTome>(1)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddIngredient(ItemID.CrystalShard, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
