using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Energy;
using Eternia.Content.Projectiles.Ranger.EnergyMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Start of Hardmode. The fastest early energy gun. Its signature, COLD BURST: after a second
    // of fire without a pause, every shot heats half -- hold the trigger and it stores a big
    // Discharge before the red.
    public class PulseSMG : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(15f, 25f);

        public override Vector2 HeldMuzzle => new Vector2(56f, 17f);

        public override float HeldRecoil => 0.1f;

        public override float HeldKickback => 2.0f;

        public override float HeatPerShot => 2f;

        public override float HeatThisShot(Player player) =>
            EnergySignatureRules.PulseHeat(HeatPerShot, player.GetModPlayer<EnergyShooterPlayer>().FiringTicks);

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<PulseRing>();

        // THE STEAM (D-077): every shot leaves some pressure in the chamber; the right button lets it all out.
        public const int SteamFull = 24;
        public const int SteamLeast = 6;
        public const float SteamShare = 7f;
        public const float SteamPace = 2f;
        public const float SteamVent = 20f;
        public const float SteamPush = 4.5f;

        private int pressure;

        private float Full => pressure / (float)SteamFull;

        protected override bool SecondUse(Player player) => pressure >= SteamLeast;

        protected override float SecondUsePace => SteamPace;

        // Its frames are its gauge (D-078).
        public override int HeldFrame(Player player) => System.Math.Min(3, pressure * 4 / SteamFull);

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (!cast.Right)
            {
                pressure = System.Math.Min(SteamFull, pressure + 1);
                return false;
            }

            Projectile jet = cast.Cast<SteamJet>(cast.Head(37f), cast.Aim, SteamShare * Full, Full);

            if (jet != null)
            {
                jet.knockBack = 6f + 6f * Full;
            }

            cast.Player.velocity -= cast.Aim * SteamPush * Full;
            cast.Player.GetModPlayer<EnergyShooterPlayer>().Vent(SteamVent * Full);
            pressure = 0;
            return true;
        }

        public override void SetDefaults()
        {
            SetEnergyDefaults(26, 6, ItemRarityID.LightRed, shootSpeed: 14f, knockBack: 1.5f);
            Item.width = 56;
            Item.height = 36;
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
