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
    // Post-mechs. Chain-lightning cannon: each bolt arcs to two nearby foes. Its signature,
    // EXTRA ARC: fired at 70% heat or more, it leaps to one more.
    public class TeslaCannon : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(19f, 31f);

        public override Vector2 HeldMuzzle => new Vector2(68f, 19f);

        public override float HeldRecoil => 0.25f;

        public override float HeldKickback => 6.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 3f;

        protected override int JumpsFor(float heatPercent) => EnergySignatureRules.TeslaJumpsAt(heatPercent);

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<TeslaOrb>();

        // THE GREAT BALL (D-077): the right button, slow, one at a time; it costs the time and the heat of four shots.
        public const int BallShots = 4;
        public const int BallTicks = 200;
        public const float BallSpeed = 3.2f;
        public const int ZapEvery = 15;
        public const int ZapFoes = 4;
        public const float ZapReach = 190f;
        public const float ZapShare = 0.6f;
        public const int LastFoes = 6;
        public const float LastReach = 300f;
        public const float LastShare = 1.5f;

        protected override bool SecondUse(Player player) => StaffSpell.Find<ThunderBall>(player) == null;

        protected override float SecondUsePace => BallShots;

        public override int SecondShots => BallShots;

        // Its frames are its prongs (D-078): charged, spent by a shot, and empty while the ball is out.
        public override int HeldFrame(Player player)
        {
            if (StaffSpell.Find<ThunderBall>(player) != null)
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
                cast.Cast<ThunderBall>(cast.Head(44f), cast.Aim * BallSpeed);
            }

            return cast.Right;
        }

        public override void SetDefaults()
        {
            SetEnergyDefaults(44, 9, ItemRarityID.LightPurple, shootSpeed: 13f, knockBack: 2f);
            Item.width = 70;
            Item.height = 40;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<TeslaRepeater>(1)
                .AddIngredient(ItemID.HallowedBar, 10)
                .AddIngredient<EnergyCrystal>(10)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
