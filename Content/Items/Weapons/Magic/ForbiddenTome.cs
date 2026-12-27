using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Curses;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Area attack. Rewards catching multiple enemies by returning extra Cursed Energy
    // per foe in the bite. FORBIDDEN (D-077, 2026-12-24): a maw opens in the ground under where you point; hold to keep it
    // open -- wider, drawing foes in -- and let go to shut it (Projectiles.Curses.GluttonMaw).
    public class ForbiddenTome : CurseWeapon
    {
        public override int EnergyCost => 8;
        protected override int RefundOnHit => 2;
        public override int Signature => CurseSignatures.Forbidden;
        protected override bool HeldAsStaff => false; // a tome, held as drawn (D-060)

        // The uses it is held to be as wide as it goes; its bite, by how long it was open, and its chewing (twice),
        // in shares of the hit.
        public const float FullUses = 3f;
        public const float ChewShare = 0.3f;
        public static float BiteShare(float uses) => 0.65f * uses * uses;
        private const float Reach = 640f;
        private const int GroundTiles = 14;

        // (the book opens as the maw does)
        public override int HeldFrame(Player player) => StaffSpell.Find<GluttonMaw>(player) != null ? 4 : (int)(Main.GameUpdateCount / 8 % 4);

        protected override bool Gesture(in StaffCast cast)
        {
            Vector2 at = cast.Cursor(Reach);

            // down to the ground, if there is any near
            for (int i = 0; i < GroundTiles; i++)
            {
                Point tile = (at + new Vector2(0f, i * 16f)).ToTileCoordinates();

                if (WorldGen.InWorld(tile.X, tile.Y, 5) && WorldGen.SolidOrSlopedTile(tile.X, tile.Y))
                {
                    at.Y = tile.Y * 16f;
                    break;
                }
            }

            Curse<GluttonMaw>(cast, at, Vector2.Zero);
            return true;
        }

        public override void SetDefaults()
        {
            SetCurseDefaults(16, 28, ItemRarityID.Green);
            Item.channel = true;
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 52;
            Item.height = 44;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<InitiatesGrimoire>(1)
                .AddRecipeGroup("EterniaEvilStaff", 1)
                .AddRecipeGroup("EterniaEvilScale", 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
