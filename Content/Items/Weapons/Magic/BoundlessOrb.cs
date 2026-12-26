using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;

using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Infinity;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // THE INFINITY ARSENAL, 7/8 -- after Golem. An orb with no bottom. SINGULARITY (D-077, 2026-12-24): held, the hole
    // leaves the staff and opens where you point; it drags foes in, swallows small shots and grows; let go,
    // it falls in on itself and bursts (Projectiles.Infinity.OpenHollow). In an Infinity Mage's Arcane Overload it
    // grows twice as fast.
    public class BoundlessOrb : InfinityWeapon
    {
        public override string Texture => "ETERNIA/Content/Items/Weapons/Magic/BoundlessOrb";

        public override string SignatureName => "Singularity";
        public override string SignatureText => $"hold to open a hole where you point: it drags lesser foes in, swallows small shots and grows for {(int)FullUses} casts; let go and it bursts for all it held (in the Overload: grows twice as fast)";

        protected override int Signature => ManaBolt.Orb;

        // Shares of the hit: its grinding at each beat, its fall by how long it was fed, each shot swallowed.
        public const float FullUses = 6f;
        public const float HoldShare = 0.6f;
        public const float EatenShare = 0.4f;
        public const float MostEaten = 5f;
        public const float Reach = 460f;
        public const float Drift = 2.4f;
        public const float Pull = 260f;

        public static float FallShare(float uses) => uses * (0.8f + 0.1f * uses);

        // (its crescent is empty while the hole is out)
        public override int HeldFrame(Player player) => StaffSpell.Find<OpenHollow>(player) != null ? 4 : (int)(Main.GameUpdateCount / 8 % 4);

        protected override bool Gesture(in StaffCast cast)
        {
            cast.Cast<OpenHollow>(cast.Cursor(Reach), Vector2.Zero);
            return true;
        }

        public override void SetDefaults()
        {
            Item.damage = 81;
            SetInfinityDefaults(useTime: 26, mana: 28, rare: ItemRarityID.Yellow, shootSpeed: 13f, staff: false);
            Item.channel = true;
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 56;
            Item.height = 56;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ArcaneSiphon>(1)
                .AddIngredient(ItemID.SpectreBar, 10)
                .AddIngredient<Eternia.Content.Items.Materials.NullsteelBar>(8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
