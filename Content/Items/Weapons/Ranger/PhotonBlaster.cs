using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.Energy;
using Eternia.Content.Projectiles.Ranger.EnergyMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-mechs. A hard-hitting photon gun. Its signature, PHOTON PUSH: its knockback grows
    // with the heat, to twice as hard at full.
    public class PhotonBlaster : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(13f, 27f);

        public override Vector2 HeldMuzzle => new Vector2(54f, 15f);

        public override float HeldRecoil => 0.25f;

        public override float HeldKickback => 4.0f;

        public override float HeatPerShot => 3.7f;

        protected override void ModifyBolt(Projectile bolt, float heatPercent) =>
            bolt.knockBack = EnergySignatureRules.GrowWithHeat(bolt.knockBack, heatPercent);

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<PhotonFlare>();

        // KEPT DOWN (D-077): the first shot leaves at once; hold on, and the light gathers in three steps (BusterCharge).
        public const float FirstUses = 2.5f;
        public const float SecondUses = 4.5f;
        public const float ThirdUses = 7.5f;
        public const float FirstShare = 2.6f;
        public const float SecondShare = 5.6f;
        public const float ThirdShare = 10.4f;
        public const float BusterSpeed = 16f;

        public static int LevelOf(float uses) => uses >= ThirdUses ? 3 : uses >= SecondUses ? 2 : uses >= FirstUses ? 1 : 0;

        public static float ShareOf(int level) => level switch { 1 => FirstShare, 2 => SecondShare, 3 => ThirdShare, _ => 0f };

        private static BusterCharge Kept(Player player) => StaffSpell.Find<BusterCharge>(player)?.ModProjectile as BusterCharge;

        // Its frames are its bell (D-078): dark, and one colour for each step.
        public override int HeldFrame(Player player) => Kept(player)?.Level ?? 0;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (Kept(cast.Player) != null)
            {
                return true;
            }

            cast.Cast<BusterCharge>(cast.From, Vector2.Zero);
            return false;
        }

        public override void SetDefaults()
        {
            SetEnergyDefaults(54, 11, ItemRarityID.Lime, shootSpeed: 15f, knockBack: 4f);
            Item.width = 54;
            Item.height = 36;
            Item.channel = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ExperimentalPhotonRifle>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 10)
                .AddIngredient<PlasmaCore>(6)
                .AddIngredient<AncientBattery>(5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
