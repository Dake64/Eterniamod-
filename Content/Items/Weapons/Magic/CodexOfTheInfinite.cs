using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;

using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Infinity;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // THE INFINITY ARSENAL, 8/8 -- after the Moon Lord, the last page. THE NINE GATES (D-077, 2026-12-24): held, golden
    // gates open behind you, and in each a weapon of the arsenal; let go, they rain on the cursor
    // (Projectiles.Infinity.InfiniteGates). PERPETUAL, as ever: in an Infinity Mage's Arcane Overload its
    // drops' bolts carry the spell's WHOLE damage instead of a third.
    public class CodexOfTheInfinite : InfinityWeapon
    {
        public override string Texture => "ETERNIA/Content/Items/Weapons/Magic/CodexOfTheInfinite";

        public override string SignatureName => "The Nine Gates";
        public override string SignatureText => $"hold to open gates behind you, {MostGates} at most, each with a weapon of pure mana in it; let go and they rain on the cursor, and all {MostGates} strike {(int)((AllShare - 1f) * 100f + 0.5f)}% harder. In the Arcane Overload its drops' bolts carry the whole spell";

        protected override int Signature => ManaBolt.Infinite;

        // A gate opens every half use; what each throws, in shares of the hit.
        public const int MostGates = 9;
        public const float GateUses = 0.5f;
        public const float GateShare = 1.5f;
        public const int HeldThrows = 3;            // with all of them open and the button still held: a use, at the plain hit
        public const float AllShare = 1.4f;
        public const int RainGap = 3;
        public const float ArmSpeed = 25f;

        public static float RainShare(int gates) => GateShare * (gates >= MostGates ? AllShare : 1f);

        // (the book opens wider with every three gates)
        public override int HeldFrame(Player player) => StaffSpell.Find<InfiniteGates>(player)?.ModProjectile is InfiniteGates gates ? System.Math.Min(3, gates.Gates / 3) : 0;

        protected override bool Gesture(in StaffCast cast)
        {
            cast.Cast<InfiniteGates>(cast.From, Vector2.Zero);
            return true;
        }

        public override void SetDefaults()
        {
            Item.damage = 71;
            SetInfinityDefaults(useTime: 22, mana: 32, rare: ItemRarityID.Red, shootSpeed: 14f, staff: false);
            Item.channel = true;
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 52;
            Item.height = 42;
        }

        // PERPETUAL: the echo is the whole spell.
        public override float EchoFractionFor(Player player, float fraction) => 1f;

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Loopstaff>(1)
                .AddIngredient<BoundlessOrb>(1)
                .AddIngredient(ItemID.LunarBar, 10)
                .AddIngredient(ItemID.FragmentNebula, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
