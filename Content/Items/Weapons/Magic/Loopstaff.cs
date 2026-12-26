using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;

using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Infinity;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // THE INFINITY ARSENAL, 6/8 -- after Plantera. A staff whose spell comes home. LOOP (D-077, 2026-12-24): the ring
    // flies out and back through the foes, and comes down a step from you, where the ground is marked; be there
    // to catch it (Projectiles.Infinity.LoopRing). A ring caught hands back half its mana and leaves the staff
    // hotter: three in a row, and it burns gold. One missed, and it is cold again.
    public class Loopstaff : InfinityWeapon
    {
        public override string Texture => "ETERNIA/Content/Items/Weapons/Magic/Loopstaff";

        public override string SignatureName => "Loop";
        public override string SignatureText => $"the ring strikes going out and coming back, and lands on a mark beside you: stand there and catch it for half its mana, and the next strikes {(int)(HeatShare * 100f + 0.5f)}% harder, {MostHeat} times over. Miss one and the heat is lost";

        protected override int Signature => ManaBolt.Loop;

        public const int MostHeat = 3;
        public const float HeatShare = 0.15f;
        public const int HeatTicks = 300;
        public const float RingSpeed = 15f;
        public const float CatchReach = 44f;
        public const float MarkStep = 62f;          // standing; walking, where you will be
        public const float MarkFar = 150f;

        // On the caster's client: the rings caught in a row, and how long ago the last was.
        private int heat;
        private int cooling;
        private int side = -1;

        // (the caster knows; the others see it in the last ring thrown)
        public override int HeldFrame(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                return heat;
            }

            Projectile ring = StaffSpell.Find<LoopRing>(player);
            return ring == null ? 0 : System.Math.Clamp((int)ring.ai[0], 0, MostHeat);
        }

        public void Caught()
        {
            heat = System.Math.Min(MostHeat, heat + 1);
            cooling = HeatTicks;
        }

        public void Missed() => heat = 0;

        // Standing, the marks fall to one side and then the other: back and forth, not into the foe.
        public int NextSide() => side = -side;

        public override void HoldItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer && heat > 0 && --cooling <= 0)
            {
                heat = 0;
            }
        }

        protected override bool Gesture(in StaffCast cast)
        {
            Vector2 from = cast.Head(30f);
            float speed = RingSpeed * (1f + 0.12f * heat), ticks = MathHelper.Clamp(Vector2.Distance(from, Main.MouseWorld) / speed + 3f, 9f, 28f);
            cast.Cast<LoopRing>(from, cast.Aim * speed, 1f, heat, ticks, cast.Player.GetManaCost(Item) / 2);
            return true;
        }

        public override void SetDefaults()
        {
            Item.damage = 64;
            SetInfinityDefaults(useTime: 24, mana: 24, rare: ItemRarityID.Lime, shootSpeed: 13f, staff: true);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 56;
            Item.height = 56;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<RecursionScepter>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 10)
                .AddIngredient(ItemID.Ectoplasm, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
