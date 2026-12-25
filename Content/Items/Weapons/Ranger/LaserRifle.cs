using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Energy;
using Eternia.Content.Projectiles.Ranger.EnergyMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Start of Hardmode. Your first energy weapon: steady straight bolts, low heat. Its
    // signature, STEADY LINE: its heat never changes from shot to shot, and a Discharge fired
    // while holding it lasts a third longer.
    public class LaserRifle : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(23f, 23f);

        public override Vector2 HeldMuzzle => new Vector2(78f, 17f);

        public override float HeldRecoil => 0.15f;

        public override float HeldKickback => 4.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 3.3f;

        public override float DischargeLengthMult => EnergySignatureRules.LaserRifleRayLength;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<LaserLance>();

        // THE LINE (D-077): every third shot draws one along the floor under the cursor, and it goes up a moment later.
        public const int LineEvery = 3;
        public const float LineShare = 1.6f;
        public const float LineLength = 240f;
        public const float LineRange = 560f;
        public const int LineDelay = 26;

        private int shots;

        // Its frames are its three lamps (D-078): with the second lit, the next shot draws the line.
        public override int HeldFrame(Player player) => player.itemAnimation > 0 && shots > 0 && shots % LineEvery == 0 ? 3 : shots % LineEvery;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (++shots % LineEvery != 0)
            {
                return false;
            }

            // (never under the shooter's own feet)
            Vector2 at = cast.Cursor(LineRange);
            float way = cast.Aim.X < 0f ? -1f : 1f, least = LineLength / 2f + 34f;
            at.X = cast.Player.Center.X + way * MathHelper.Max(least, MathHelper.Distance(at.X, cast.Player.Center.X));
            cast.Cast<ScorchLine>(at, Vector2.Zero, LineShare, way);
            return true;
        }

        public override void SetDefaults()
        {
            SetEnergyDefaults(43, 10, ItemRarityID.LightRed, shootSpeed: 13f);
            Item.width = 78;
            Item.height = 32;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaMythril", 8)
                .AddIngredient<EnergyCrystal>(10)
                .AddIngredient(ItemID.SoulofLight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
