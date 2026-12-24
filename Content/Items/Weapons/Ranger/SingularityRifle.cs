using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-Moon Lord. A huge piercing bolt. Its signature, SINGULARITY: every fifth shot opens a
    // well where it strikes, that pulls the foes round it for a second and strikes them for a
    // tenth of the shot every quarter second (SingularityWell).
    public class SingularityRifle : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(19f, 21f);

        public override Vector2 HeldMuzzle => new Vector2(76f, 15f);

        public override float HeldRecoil => 0.2f;

        public override float HeldKickback => 5.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 6.7f;

        private int shots;

        protected override int SignatureFor(Player player, float heatPercent) =>
            EnergySignatureRules.EveryNth(++shots, EnergySignatureRules.WellEvery) ? EnergySignatureRules.WellOpener : EnergySignatureRules.None;

        protected override int Pierce => 8;
        protected override float ProjScale => 1.8f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<SingularityRound>();

        public override void SetDefaults()
        {
            SetEnergyDefaults(362, 20, ItemRarityID.Red, shootSpeed: 20f, knockBack: 6f);
            Item.width = 76;
            Item.height = 32;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 14)
                .AddIngredient(ItemID.FragmentVortex, 18)
                .AddIngredient<AncientBattery>(10)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
