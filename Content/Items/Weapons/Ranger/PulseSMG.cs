using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Start of Hardmode. The fastest early energy gun. Its signature, COLD BURST: after a second
    // of fire without a pause, every shot heats half -- hold the trigger and it stores a big
    // Discharge before the red.
    public class PulseSMG : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(13f, 19f);

        public override Vector2 HeldMuzzle => new Vector2(50f, 11f);

        public override float HeldRecoil => 0.1f;

        public override float HeldKickback => 2.0f;

        public override float HeatPerShot => 2f;

        public override float HeatThisShot(Player player) =>
            EnergySignatureRules.PulseHeat(HeatPerShot, player.GetModPlayer<EnergyShooterPlayer>().FiringTicks);

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<PulseRing>();

        public override void SetDefaults()
        {
            SetEnergyDefaults(26, 6, ItemRarityID.LightRed, shootSpeed: 14f, knockBack: 1.5f);
            Item.width = 50;
            Item.height = 28;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaMythril", 8)
                .AddIngredient<EnergyCrystal>(14)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
