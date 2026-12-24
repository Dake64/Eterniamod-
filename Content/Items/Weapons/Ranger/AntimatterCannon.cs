using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-Moon Lord. An antimatter cannon: a plasma blast round every hit. Its signature,
    // ANNIHILATION: the blast grows with the heat, to twice as wide at full.
    public class AntimatterCannon : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(19f, 25f);

        public override Vector2 HeldMuzzle => new Vector2(70f, 17f);

        public override float HeldRecoil => 0.3f;

        public override float HeldKickback => 8.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 4.3f;

        protected override int SignatureFor(Player player, float heatPercent) => EnergySignatureRules.Annihilation;

        protected override float ProjScale => 1.4f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<AntimatterOrb>();

        public override void SetDefaults()
        {
            SetEnergyDefaults(254, 13, ItemRarityID.Red, shootSpeed: 16f, knockBack: 4f);
            Item.width = 70;
            Item.height = 34;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 12)
                .AddIngredient(ItemID.FragmentVortex, 15)
                .AddIngredient<AncientBattery>(8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
