using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Energy;
using Eternia.Content.Projectiles.Ranger.EnergyMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-mechs. A five-bolt plasma blast; each pellet detonates on impact. Its signature,
    // POINT-BLANK: within six tiles the pellets burst on the target too, +25%.
    public class PlasmaShotgun : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(17f, 27f);

        public override Vector2 HeldMuzzle => new Vector2(68f, 17f);

        public override float HeldRecoil => 0.35f;

        public override float HeldKickback => 7.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 8.7f;

        protected override int SignatureFor(Player player, float heatPercent) => EnergySignatureRules.PointBlank;

        protected override int ShotCount => 5;
        protected override float SpreadDegrees => 14f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<PlasmaPellet>();

        // THE FLASH (D-077): it erases the foes' shots in front of it, and each one is a pellet more in the next blast.
        public const float EatReach = 130f;
        public const int EatMost = 3;

        private int loaded;

        // Its frames are what it has eaten (D-078).
        public override int HeldFrame(Player player) => loaded;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            int ate = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                ate += PlasmaFlash.Eats(cast.From, cast.Aim, Main.projectile[i]) ? 1 : 0;
            }

            cast.Cast<PlasmaFlash>(cast.From, cast.Aim, 0f, ate);
            Volley(cast, loaded);
            loaded = System.Math.Min(EatMost, ate);
            return true;
        }

        public override void SetDefaults()
        {
            SetEnergyDefaults(21, 26, ItemRarityID.LightPurple, shootSpeed: 12f, knockBack: 4f);
            Item.width = 68;
            Item.height = 36;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ExperimentalPlasmaShotgun>(1)
                .AddIngredient(ItemID.OnyxBlaster, 1)
                .AddRecipeGroup("EterniaAdamantite", 5)
                .AddIngredient<PlasmaCore>(4)
                .AddIngredient(ItemID.SoulofMight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
