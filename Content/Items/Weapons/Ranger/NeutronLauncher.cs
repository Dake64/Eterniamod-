using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Energy;
using Eternia.Content.Projectiles.Ranger.EnergyMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-Plantera. A heavy seeking orb. Its signature, GRAVITY: as it flies, it pulls the foes
    // within ten tiles of it a little (never a boss).
    public class NeutronLauncher : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(17f, 35f);

        public override Vector2 HeldMuzzle => new Vector2(68f, 21f);

        public override float HeldRecoil => 0.3f;

        public override float HeldKickback => 7.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 6f;

        protected override int SignatureFor(Player player, float heatPercent) => EnergySignatureRules.Gravity;

        protected override float ProjScale => 1.4f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<NeutronStar>();

        // THE HEAVY STAR (D-077): the right button; it costs the time and the heat of three shots. It holds the light foes round
        // it, swallows the launcher's own stars, and falls in on itself.
        public const int StarShots = 3;
        public const int StarTicks = 140;
        public const float StarSpeed = 15f;
        public const int MostStars = 6;
        public const float BlastShare = 3.2f;
        public const float SharePerStar = 1.25f;
        public const float BlastReach = 104f;
        public const float ReachPerStar = 12f;

        private static Projectile Star(Player player) => StaffSpell.Find<HeavyStar>(player);

        protected override bool SecondUse(Player player) => Star(player) == null;

        protected override float SecondUsePace => StarShots;

        public override int SecondShots => StarShots;

        // Its frames are its chamber (D-078): empty while the star is out, and then filling again.
        public override int HeldFrame(Player player)
        {
            if (Star(player) != null)
            {
                return 3;
            }

            float left = player.itemAnimation / (float)System.Math.Max(1, player.itemAnimationMax);
            return left > 0.66f ? 2 : left > 0.3f ? 1 : 0;
        }

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (cast.Right)
            {
                cast.Cast<HeavyStar>(cast.Head(40f), cast.Aim * StarSpeed);
            }

            return cast.Right;
        }

        public override void SetDefaults()
        {
            SetEnergyDefaults(121, 18, ItemRarityID.Cyan, shootSpeed: 12f, knockBack: 4f);
            Item.width = 72;
            Item.height = 44;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<PulseLauncher>(1)
                .AddIngredient(ItemID.SpectreBar, 10)
                .AddIngredient<AncientBattery>(8)
                .AddIngredient<PlasmaCore>(8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
