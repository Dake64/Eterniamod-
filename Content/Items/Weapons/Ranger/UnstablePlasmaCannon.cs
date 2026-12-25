using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.Guns;
using Eternia.Content.Projectiles.Ranger.LabMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // A bulky cannon in hazard paint with a cracked window into its plasma. 0.87x the Phoenix Blaster (LabDps).
    //
    // TOO LONG (D-077, 2026-12-24): hold it, and the plasma gathers at its mouth (LabMoves.MeltCore). Whole, it is worth four; a
    // moment later it is CRITICAL, and worth more; and a moment after that it goes off in your hands.
    public class UnstablePlasmaCannon : PrototypeGun, IHeldWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/LabGuns.js.
        public override Vector2 HeldGrip => new Vector2(25f, 33f);

        public override Vector2 HeldMuzzle => new Vector2(78f, 19f);

        public override float HeldRecoil => 0.35f;

        public override float HeldKickback => 8.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065).
        public override int Round => ModContent.ProjectileType<UnstableOrb>();

        public const float FullUses = 2.6f;
        public const float CriticalUses = 0.6f;
        public const float FullShare = 3.8f;
        public const float CriticalShare = 5f;
        public const float BurstShare = 0.5f;
        public const float MeltShare = 3f;
        public const float MeltReach = 150f;
        public const float MeltHurt = 0.2f;

        private static readonly Color Plasma = new Color(136, 255, 120);

        private static MeltCore Core(Player player) => StaffSpell.Find<MeltCore>(player)?.ModProjectile as MeltCore;

        // What a charge is worth: a tap is a shot, whole is FullShare, and in its last moment more.
        public static float ShareOf(float charge, bool critical) => critical ? CriticalShare : MathHelper.Lerp(1f, FullShare, charge);

        protected override SoundStyle FireSound => SoundID.Item15;

        // (while it gathers nothing leaves it: no kick, no flash)
        public override bool HeldQuiet(Player player) => Core(player) != null || base.HeldQuiet(player);

        // Its frames are its window (D-078): dim, half, full, and white with the plasma running out of it.
        public override int HeldFrame(Player player) => Core(player) is not MeltCore core ? 0 : core.Critical ? 3 : core.Charge > 0.5f ? 2 : core.Charge > 0f ? 1 : 0;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (Core(cast.Player) == null)
            {
                cast.Cast<MeltCore>(cast.From, Vector2.Zero);
            }

            return true;
        }

        // Let go: the orb. On the shooter's client.
        public void Loose(Player player, Projectile core, Vector2 aim, float charge, bool critical)
        {
            Vector2 from = player.RotatedRelativePoint(player.MountedCenter);
            var cast = new StaffCast(player, core.GetSource_FromThis(), from, aim * Item.shootSpeed, core.damage, core.knockBack);
            Projectile orb = Fire(cast, Round, cast.Velocity * (1f + 0.25f * charge), ShareOf(charge, critical), critical, cast.Head(50f));
            SoundEngine.PlaySound(SoundID.Item36 with { Pitch = -0.35f * charge }, from);

            if (orb != null)
            {
                orb.ai[1] = critical ? 1f : charge;
                orb.netUpdate = true;
            }

            HeldWeapon.MarkBig(player, Item);
        }

        // Held too long: it goes off where you stand. On the shooter's client.
        public void Melts(Player player, Projectile core)
        {
            Projectile.NewProjectile(core.GetSource_FromThis(), player.Center, Vector2.Zero, ModContent.ProjectileType<MeltBurst>(), (int)(core.damage * MeltShare), 8f, player.whoAmI, 1.4f);
            player.velocity -= (Main.MouseWorld - player.Center).SafeNormalize(Vector2.UnitX) * 9f;
            player.Hurt(PlayerDeathReason.ByCustomReason(NetworkText.FromLiteral($"{player.name} held it too long.")), (int)(player.statLifeMax2 * MeltHurt), 0);
        }

        // The orb's end: what it did not spend on a foe goes round it. On the shooter's client.
        public static void Bursts(Projectile orb, int struck)
        {
            float charge = orb.ai[1];

            if (charge > 0.05f)
            {
                Projectile.NewProjectile(orb.GetSource_FromThis(), orb.Center, Vector2.Zero, ModContent.ProjectileType<MeltBurst>(), Math.Max(1, (int)(orb.damage * BurstShare)), orb.knockBack, orb.owner, charge, struck);
            }
        }

        public override void OnBulletHit(Projectile bullet, NPC target, Player player, NPC.HitInfo hit, int damageDone)
        {
            if (bullet.ModProjectile is UnstableOrb orb)
            {
                orb.Struck = target.whoAmI + 1;
            }
        }

        // The orb leaves, on every client.
        public void HeldBigUse(Player player, Vector2 muzzle, Vector2 aim)
        {
            ShotFx.Cone(muzzle, aim, Plasma, 12, 7f, 0.7f, 16);
            ParticleBursts.Ring(muzzle, Plasma, 8f, 40f, 14, 2);
            ParticleBursts.Flash(muzzle, Plasma, 1, 4, 8);
            ShotFx.Punch(muzzle, 2.5f, 9);
        }

        public override void SetDefaults()
        {
            SetGunDefaults(68, 32, ItemRarityID.LightRed, shootSpeed: 12f, knockBack: 6f);
            Item.width = 78;
            Item.height = 42;
            Item.value = Item.sellPrice(silver: 95);
            Item.channel = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EnergyCrystal>(12)
                .AddIngredient<PlasmaCore>(6)
                .AddIngredient<DamagedCircuit>(10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
