using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Energy;
using Eternia.Content.Projectiles.Ranger.EnergyMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-Moon Lord (also a rare Moon Lord drop). Twin plasma bolts. Its signature, TWIN
    // REACTOR: a Discharge fired while holding it fires two rays, fanned either side of the aim,
    // each half the Discharge: on one foe the whole of it, on a crowd twice the ground.
    public class EterniaReactorCannon : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(21f, 39f);

        public override Vector2 HeldMuzzle => new Vector2(86f, 25f);

        public override float HeldRecoil => 0.3f;

        public override float HeldKickback => 8.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 4f;

        public override int DischargeRays => EnergySignatureRules.ReactorRays;

        protected override int ShotCount => 2;
        protected override float SpreadDegrees => 5f;
        protected override float ProjScale => 1.3f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<ReactorCore>();

        // THE OTHER TWO (D-077): keep it firing, and two more cannons fold out behind the shoulders, each at its own foe.
        public const int OpenShots = 5;
        public const int KeepTicks = 40;
        public const float WingShare = 0.38f;
        public const float WingReach = 760f;

        private int kept;
        private uint last;

        private static ReactorWings Wings(Player player) => StaffSpell.Find<ReactorWings>(player)?.ModProjectile as ReactorWings;

        // Its frames are its core (D-078): shut, opening, open, and open with the two of them out.
        public override int HeldFrame(Player player) => Main.GameUpdateCount - last > KeepTicks ? 0 : Wings(player)?.Open == true ? 3 : System.Math.Min(2, kept * 3 / OpenShots);

        protected override bool Gesture(in StaffCast cast, int type)
        {
            kept = last != 0 && Main.GameUpdateCount - last <= KeepTicks ? kept + 1 : 0;
            last = Main.GameUpdateCount;
            ReactorWings wings = Wings(cast.Player) ?? cast.Cast<ReactorWings>(cast.Player.MountedCenter, Vector2.Zero, 0f)?.ModProjectile as ReactorWings;
            wings?.Keep(kept >= OpenShots ? 1f : 0f);

            if (wings?.Open == true)
            {
                wings.Shoot(cast);
            }

            return false;
        }

        public override void SetDefaults()
        {
            SetEnergyDefaults(117, 12, ItemRarityID.Purple, shootSpeed: 17f, knockBack: 5f);
            Item.width = 86;
            Item.height = 48;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<FusionRifle>(1)
                .AddIngredient(ItemID.LunarBar, 14)
                .AddIngredient(ItemID.FragmentStardust, 16)
                .AddIngredient<AncientBattery>(12)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
