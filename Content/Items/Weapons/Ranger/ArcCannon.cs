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
    // Post-mechs. A heavy chain-lightning cannon. Its signature, ELECTRIFIED: its arcs take 8
    // defense off every foe they strike, for 4 s.
    public class ArcCannon : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(19f, 25f);

        public override Vector2 HeldMuzzle => new Vector2(70f, 19f);

        public override float HeldRecoil => 0.25f;

        public override float HeldKickback => 6.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 4.7f;

        protected override int SignatureFor(Player player, float heatPercent) => EnergySignatureRules.Electrify;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<ArcSpark>();

        public override void SetDefaults()
        {
            SetEnergyDefaults(69, 14, ItemRarityID.Lime, shootSpeed: 13f, knockBack: 3f);
            Item.width = 70;
            Item.height = 34;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 14)
                .AddIngredient<PlasmaCore>(8)
                .AddIngredient(ItemID.SoulofFright, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
