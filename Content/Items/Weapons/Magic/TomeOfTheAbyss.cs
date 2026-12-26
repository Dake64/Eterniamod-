using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Curses;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Excellent against groups. RIFT (D-077, 2026-12-24): three tentacles come out of the ground and the walls by the
    // cursor and wind round the foes there, one each or all round the same one; hold, and they squeeze harder
    // at each beat (Projectiles.Curses.AbyssGrasp).
    public class TomeOfTheAbyss : CurseWeapon
    {
        public override int EnergyCost => 10;
        public override int Signature => CurseSignatures.Rift;
        protected override bool HeldAsStaff => false; // a tome, held as drawn (D-060)

        // How far it reaches, how near the cursor a foe is taken, how far a wall may be; what each arm is worth, a
        // share of the hit at each beat, and how much harder they squeeze the longer they hold.
        public const float Reach = 640f;
        public const float GrabReach = 190f;
        public const float RootReach = 260f;
        public const float ArmShare = 0.3f;
        public static float Squeeze(float uses) => 1f + 0.12f * System.Math.Min(5f, System.Math.Max(0f, uses - 1f));

        // (its rift is wide open while they are out)
        public override int HeldFrame(Player player) => StaffSpell.Find<AbyssGrasp>(player) != null ? 4 : (int)(Main.GameUpdateCount / 8 % 4);

        protected override bool Gesture(in StaffCast cast)
        {
            Curse<AbyssGrasp>(cast, cast.Cursor(Reach), Vector2.Zero);
            return true;
        }

        public override void SetDefaults()
        {
            SetCurseDefaults(64, 26, ItemRarityID.Lime);
            Item.channel = true;
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 50;
            Item.height = 54;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<AbyssalCodex>(1)
                .AddRecipeGroup("EterniaAdamantite", 10)
                .AddIngredient(ItemID.SoulofNight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
