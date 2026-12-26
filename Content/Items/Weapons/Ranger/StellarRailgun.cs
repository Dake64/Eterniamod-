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
    // Post-Moon Lord. The slowest, heaviest slug, piercing ten. Its signature, STELLAR TRAIL:
    // every foe it strikes is struck again, for half.
    public class StellarRailgun : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(27f, 27f);

        public override Vector2 HeldMuzzle => new Vector2(88f, 15f);

        public override float HeldRecoil => 0.3f;

        public override float HeldKickback => 8.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 11.3f;

        protected override int SignatureFor(Player player, float heatPercent) => EnergySignatureRules.StellarTrail;

        protected override int Pierce => 10;
        protected override float ProjScale => 2f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<StellarComet>();

        // THE SILENCE (D-077): the right button; four shots' time and heat, gathered in the dark, for one blow across the world.
        public const int QuietShots = 4;
        public const int QuietTicks = 92;
        public const float BlowShare = 7.6f;
        public const float BlowWide = 46f;
        public const float BlowReach = 2400f;

        private static StellarSilence Blow(Player player) => StaffSpell.Find<StellarSilence>(player)?.ModProjectile as StellarSilence;

        protected override bool SecondUse(Player player) => Blow(player) == null;

        protected override float SecondUsePace => QuietShots;

        public override int SecondShots => QuietShots;

        public override bool Ready(Player player) => Blow(player) == null;

        public override bool HeldQuiet(Player player) => Blow(player) is StellarSilence || base.HeldQuiet(player);

        // Its frames are its rails (D-078): cold, a third, two thirds, white.
        public override int HeldFrame(Player player) => (int)((Blow(player)?.Gathered ?? 0f) * 3f);

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (cast.Right)
            {
                cast.Cast<StellarSilence>(cast.Player.Center, Vector2.Zero, BlowShare, cast.Aim.ToRotation());
            }

            return cast.Right;
        }

        public override void SetDefaults()
        {
            SetEnergyDefaults(443, 34, ItemRarityID.Purple, shootSpeed: 22f, knockBack: 7f);
            Item.width = 88;
            Item.height = 36;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<RailgunMkII>(1)
                .AddIngredient(ItemID.LunarBar, 14)
                .AddIngredient(ItemID.FragmentSolar, 16)
                .AddIngredient<AncientBattery>(12)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
