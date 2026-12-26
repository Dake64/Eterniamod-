using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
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
    // Post-mechs. Seeking ion bolts. Its signature, ION CHARGE: every hit charges the foe, and
    // your energy bolts strike it 3% harder a charge (five at most, 4 s after the last).
    public class IonRifle : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(21f, 31f);

        public override Vector2 HeldMuzzle => new Vector2(74f, 23f);

        public override float HeldRecoil => 0.15f;

        public override float HeldKickback => 4.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 4f;

        protected override int SignatureFor(Player player, float heatPercent) => EnergySignatureRules.IonCharge;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<IonSeeker>();

        // THE EYE IN THE SKY (D-077): its hits charge it, and the right button calls the ray down at the cursor.
        public const int RayHits = 8;
        public const int LockTicks = 40;
        public const int RayTicks = 56;
        public const int RayEvery = 8;
        public const float RayShare = 0.75f;
        public const float RayWide = 46f;
        public const float RaySpeed = 4f;
        public const float RayRange = 900f;

        private int charge;

        public override void OnBoltHit(Projectile bolt, NPC target, Player player, int damageDone)
        {
            if (++charge == RayHits)
            {
                SoundEngine.PlaySound(SoundID.MaxMana with { Volume = 0.7f, Pitch = 0.2f }, player.Center);
            }
        }

        protected override bool SecondUse(Player player) => charge >= RayHits;

        // Its frames are its lamps (D-078): the third lit, it can be called.
        public override int HeldFrame(Player player) => System.Math.Min(3, charge * 3 / RayHits);

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (cast.Right)
            {
                charge = 0;
                cast.Cast<OrbitalRay>(cast.Cursor(RayRange), Vector2.Zero, RayShare);
            }

            return cast.Right;
        }

        public override void SetDefaults()
        {
            SetEnergyDefaults(55, 12, ItemRarityID.LightPurple, shootSpeed: 12f);
            Item.width = 74;
            Item.height = 40;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ElectromagneticRifle>(1)
                .AddIngredient(ItemID.HallowedBar, 10)
                .AddIngredient<PlasmaCore>(5)
                .AddIngredient(ItemID.SoulofSight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
