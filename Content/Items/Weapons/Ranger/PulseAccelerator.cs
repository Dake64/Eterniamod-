using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.Energy;
using Eternia.Content.Projectiles.Ranger.EnergyMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-mechs. A pulse gun that ACCELERATES (its signature): +2% fire rate for every shot in
    // a row, +20% at most; a pause or a Discharge sets it back to 0.
    public class PulseAccelerator : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(25f, 25f);

        public override Vector2 HeldMuzzle => new Vector2(80f, 17f);

        public override float HeldRecoil => 0.12f;

        public override float HeldKickback => 3.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 2f;

        public override float UseSpeedMultiplier(Player player) =>
            1f + EnergySignatureRules.AccelBonus(player.GetModPlayer<EnergyShooterPlayer>().StreakShots);

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<AcceleratorChevron>();

        // THE GEARS (D-077): every shot brings the needle up. In the green the right button changes up, five gears in all,
        // each a good deal faster than the last; out of it, it grinds down one.
        public const int Gears = 5;
        public const int RevShots = 14;
        public const int RevShotsPerGear = 4; // (the higher, the longer the needle takes: the green lasts about the same in all five)
        public const float RevAfter = 0.12f;
        public const float GreenFrom = 0.58f;
        public const float GreenTo = 0.92f;
        public const float GearPace = 0.08f;
        public const int IdleTicks = 50;
        public const int TopPierce = 3;

        public int Gear { get; private set; }

        public float Revs { get; private set; }

        private uint lastShot;

        public bool Driving => lastShot != 0 && Main.GameUpdateCount - lastShot < IdleTicks;

        public bool InGreen => Revs >= GreenFrom && Revs <= GreenTo;

        protected override bool SecondUse(Player player) => Driving && Revs > 0.3f;

        // (each gear on top of what the streak gives)
        private float InGear(Player player) => player.altFunctionUse == 2 ? 1f : 1f / (1f + GearPace * Gear);

        public override float UseTimeMultiplier(Player player) => InGear(player);

        public override float UseAnimationMultiplier(Player player) => InGear(player);

        // Its frames are its gear (D-078).
        public override int HeldFrame(Player player) => System.Math.Min(3, Gear);

        protected override void ModifyBolt(Projectile bolt, float heatPercent)
        {
            if (Gear == Gears - 1)
            {
                bolt.penetrate = TopPierce;
                bolt.velocity *= 1.25f;
            }
        }

        public override void HoldItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer && !Driving)
            {
                Gear = 0;
                Revs = 0f;
            }
        }

        protected override bool Gesture(in StaffCast cast, int type)
        {
            Projectile dial = StaffSpell.Find<GearDial>(cast.Player) ?? cast.Cast<GearDial>(cast.Player.Top, Vector2.Zero, 0f);
            lastShot = Main.GameUpdateCount;

            if (!cast.Right)
            {
                Revs = System.Math.Min(1f, Revs + 1f / (RevShots + RevShotsPerGear * Gear));
                return false;
            }

            if (InGreen)
            {
                Gear = System.Math.Min(Gears - 1, Gear + 1);
                (dial?.ModProjectile as GearDial)?.Flash();
                SoundEngine.PlaySound(SoundID.Item149 with { Volume = 0.8f, Pitch = -0.3f + 0.15f * Gear }, cast.From);
                SoundEngine.PlaySound(SoundID.Item23 with { Volume = 0.5f, Pitch = 0.1f + 0.15f * Gear }, cast.From);
                ParticleBursts.Ring(MuzzleAt(cast.Player, cast.Aim), new Color(196, 255, 106), 6f, 30f + 6f * Gear, 14, 2);
            }
            else
            {
                Gear = System.Math.Max(0, Gear - 1);
                SoundEngine.PlaySound(SoundID.Item98 with { Volume = 0.6f, Pitch = -0.5f }, cast.From);
                ParticleBursts.Puff(cast.From, new Color(96, 100, 92), 5, 26);
            }

            Revs = RevAfter;
            return true;
        }

        public override void SetDefaults()
        {
            SetEnergyDefaults(25, 6, ItemRarityID.Lime, shootSpeed: 15f, knockBack: 2f);
            Item.width = 80;
            Item.height = 34;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<PulseSMG>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 10)
                .AddIngredient<EnergyCrystal>(10)
                .AddIngredient(ItemID.SoulofFright, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
