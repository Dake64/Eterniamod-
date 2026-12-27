using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Wind, early Hardmode (Lightning's until it went, 2026-10-01: a storm is Wind's). Craftable.
    // THUNDERHEAD: a cloud that follows the cursor, throws lightning down and is charged by it
    // (Mage.StormCloud, Mage.StormBolt).
    public class StormOrb : ElementalStaff
    {
        public override int Element => 2;

        public override int Signature => ElementalSignature.Ricochet;

        // THE CLOUD (D-077, 2026-12-24): the first cast brings a cloud over the cursor; every cast it throws
        // lightning on the foe under it, and each bolt that strikes charges it. The right button spends the
        // charge in one great bolt that leaps (Mage.StormCloud, Mage.StormBolt).
        public const int CloudTicks = 360;
        public const float CloudReach = 620f;
        public const float CloudHeight = 150f;
        public const int MostCharge = 8;
        public const float ChargeShare = 0.35f;     // of the hit, for each charge spent
        public const int GreatLeaps = 3;
        public const float LeapShare = 0.4f;
        public const float LeapReach = 260f;
        public const float Seeks = 120f;            // it falls on the foe this near the cursor

        // Its orb darkens with the cloud (ElementalStaff's frames as a state).
        public static int ChargeOf(Player player) => (int)(StaffSpell.Find<StormCloud>(player)?.ai[1] ?? 0f);

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }

        // (the weather in the glass is the cloud's: white, grey, the first spark, black)
        public override int HeldFrame(Player player) => (ChargeOf(player) + 1) / 3;

        public override bool AltFunctionUse(Player player) => ChargeOf(player) > 0;

        protected override string ElementLine => "its lightning falls on the foe nearest your cursor";

        protected override bool Gesture(in StaffCast cast)
        {
            Projectile found = StaffSpell.Find<StormCloud>(cast.Player) ?? cast.Send<StormCloud>(StormCloud.Over(cast.Player), Vector2.Zero);

            if (found?.ModProjectile is not StormCloud cloud)
            {
                return true;
            }

            cloud.Stay();
            float charge = cast.Right ? found.ai[1] : 0f;
            Vector2 to = Under(cloud.Belly, cast.Cursor(CloudReach));
            cast.Send<StormBolt>(cloud.Belly, to - cloud.Belly, 1f, charge);

            if (cast.Right)
            {
                cloud.Charged(0f);
            }

            return true;
        }

        // The foe by the cursor, if there is one; or the ground under it.
        private static Vector2 Under(Vector2 belly, Vector2 cursor)
        {
            NPC best = null;
            float near = Seeks;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (npc.CanBeChasedBy())
                {
                    float away = Vector2.Distance(Vector2.Clamp(cursor, npc.TopLeft, npc.BottomRight), cursor);

                    if (away < near && Collision.CanHitLine(belly, 1, 1, npc.position, npc.width, npc.height))
                    {
                        near = away;
                        best = npc;
                    }
                }
            }

            if (best != null)
            {
                return best.Center;
            }

            Vector2 at = belly;

            for (int i = 0; i < 60 && !Collision.SolidCollision(at - new Vector2(2f), 4, 4); i++)
            {
                at.Y += 8f;
                at.X = MathHelper.Lerp(at.X, cursor.X, 0.2f);
            }

            return at;
        }

        public override void SetDefaults()
        {
            SetElementalDefaults(58, 16, 11, ItemRarityID.Lime, 16f);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 56;
            Item.height = 56;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<GaleScepter>(1)
                .AddRecipeGroup("EterniaStormStaff", 1)
                .AddRecipeGroup("EterniaAdamantite", 6)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
