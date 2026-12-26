using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.Energy;
using Eternia.Content.Projectiles.Ranger.EnergyMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-Plantera. A piercing fusion rifle. Its signature, RUNS HOT: it heats 30% more, but past
    // the red line its shots hit 25% harder.
    public class FusionRifle : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(21f, 27f);

        public override Vector2 HeldMuzzle => new Vector2(76f, 17f);

        public override float HeldRecoil => 0.18f;

        public override float HeldKickback => 5.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 3.7f * EnergySignatureRules.FusionHeat;

        public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
        {
            var energy = player.GetModPlayer<EnergyShooterPlayer>();

            if (energy.IsActiveEnergyGunner() && energy.AtRedLine)
            {
                damage *= 1f + EnergySignatureRules.FusionRedLineDamage;
            }
        }

        protected override int Pierce => 3;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<FusionSlug>();

        // THE SEVEN CELLS (D-077): held, they gather and leave together; let go before, only the shots paid for do.
        public const int Slugs = 7;
        public const float ChargeUses = 3f;
        public const float SlugShare = 0.55f;
        public const float SlugFan = 0.022f;

        private static FusionCharge Cells(Player player) => StaffSpell.Find<FusionCharge>(player)?.ModProjectile as FusionCharge;

        // What it lets go, from its charge. On the shooter's client.
        public void Loose(Player player, Projectile charge, Vector2 from, Vector2 aim, int slugs, float share)
        {
            var cast = new StaffCast(player, charge.GetSource_FromThis(), from, aim * Item.shootSpeed, charge.damage, charge.knockBack);

            for (int i = 0; i < slugs; i++)
            {
                Fire(cast, cast.Velocity.RotatedBy((i - (slugs - 1) / 2f) * SlugFan), share);
            }
        }

        public override bool HeldQuiet(Player player) => Cells(player) != null || base.HeldQuiet(player);

        // Its frames are its cells (D-078).
        public override int HeldFrame(Player player) => (int)((Cells(player)?.Charge ?? 0f) * 3.99f);

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (Cells(cast.Player) == null)
            {
                cast.Cast<FusionCharge>(cast.From, Vector2.Zero);
            }

            return true;
        }

        public override void SetDefaults()
        {
            SetEnergyDefaults(60, 11, ItemRarityID.Yellow, shootSpeed: 16f);
            Item.width = 76;
            Item.height = 36;
            Item.channel = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<BeamPistol>(1)
                .AddIngredient(ItemID.SpectreBar, 10)
                .AddIngredient<PlasmaCore>(8)
                .AddIngredient<AncientBattery>(5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
