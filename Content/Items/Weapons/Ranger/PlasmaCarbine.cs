using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Energy;
using Eternia.Content.Projectiles.Ranger.EnergyMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Start of Hardmode. A light, quick spray. Its signature, HOT ROUNDS: fired at 40% heat or
    // more, its bolts set foes on fire for 2 s.
    public class PlasmaCarbine : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(19f, 27f);

        public override Vector2 HeldMuzzle => new Vector2(64f, 19f);

        public override float HeldRecoil => 0.15f;

        public override float HeldKickback => 4.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 2.3f;

        protected override int SignatureFor(Player player, float heatPercent) =>
            heatPercent >= EnergySignatureRules.HotRoundFrom ? EnergySignatureRules.HotRound : EnergySignatureRules.None;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<PlasmaGlob>();

        // THE DROPS (D-077): they stay on the foe, and the tenth makes them all go.
        public const int Drops = 10;
        public const int DropTicks = 300;
        public const float PopShare = 2.5f;
        public const float PopReach = 96f;

        public override void OnBoltHit(Projectile bolt, NPC target, Player player, int damageDone)
        {
            if (target.active)
            {
                PlasmaDrops.Splash(bolt, target);
            }
        }

        // Its frames are the drops on the foe that has the most (D-078).
        public override int HeldFrame(Player player)
        {
            int type = ModContent.ProjectileType<PlasmaDrops>();
            float most = 0f;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.type == type)
                {
                    most = System.Math.Max(most, p.ai[1]);
                }
            }

            return System.Math.Min(3, (int)most * 4 / Drops);
        }

        public override void SetDefaults()
        {
            SetEnergyDefaults(30, 7, ItemRarityID.LightRed, shootSpeed: 13f, knockBack: 1.5f);
            Item.width = 64;
            Item.height = 36;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<SparkCarbine>(1)
                .AddRecipeGroup("EterniaMythril", 8)
                .AddIngredient<EnergyCrystal>(8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
