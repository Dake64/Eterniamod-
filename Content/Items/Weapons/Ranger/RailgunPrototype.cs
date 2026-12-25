using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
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
    // Two rails held open on bare struts: slow, brutal shots at very high speed. 0.87x the Phoenix Blaster (LabDps).
    //
    // ON ITS LEGS (D-077, 2026-12-24): the right button plants it on a bipod (LabMoves.Bipod). You do not walk; two lines close on
    // what you aim at, and when they are one the shot goes through everything there is, and throws you back.
    public class RailgunPrototype : PrototypeGun, IHeldWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/LabGuns.js.
        public override Vector2 HeldGrip => new Vector2(25f, 25f);

        public override Vector2 HeldMuzzle => new Vector2(86f, 15f);

        public override float HeldRecoil => 0.3f;

        public override float HeldKickback => 8.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065).
        public override int Round => ModContent.ProjectileType<ProtoSlug>();

        public const float PlantPace = 0.4f;
        public const int FocusTicks = 66;
        public const float SteadyShare = 5f;
        public const float HalfShare = 1.2f;
        public const int SteadyPierce = 8;
        public const float SteadyKick = 6.5f;

        private bool whole;
        private float share = 1f;

        protected override SoundStyle FireSound => SoundID.Item41;

        private static Bipod Legs(Player player) => StaffSpell.Find<Bipod>(player)?.ModProjectile is Bipod { Planted: true } legs ? legs : null;

        protected override bool SecondUse(Player player) => player.velocity.Y == 0f && StaffSpell.Find<Bipod>(player) == null;

        protected override float SecondUsePace => PlantPace;

        // Its frames are its rails (D-078): cold, and the charge creeping down them until they are white.
        public override int HeldFrame(Player player)
        {
            float focus = Legs(player)?.Focus ?? 0f;
            return focus >= 1f ? 3 : focus > 0.55f ? 2 : focus > 0.12f ? 1 : 0;
        }

        protected override float DamageFor(int shot) => share;

        protected override bool SpecialFor(int shot) => whole;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            Player player = cast.Player;
            Bipod legs = Legs(player);

            if (cast.Right)
            {
                cast.Cast<Bipod>(player.Center, Vector2.Zero);
                return true;
            }

            float focus = legs?.Focus ?? 0f;
            whole = focus >= 1f;
            share = whole ? SteadyShare : 1f + HalfShare * focus;

            if (legs == null)
            {
                return false;
            }

            // (from its own muzzle, unless that is in a wall)
            Vector2 from = Collision.CanHit(cast.From, 0, 0, legs.Muzzle, 0, 0) ? legs.Muzzle : cast.From;
            Fire(cast, type, cast.Velocity * (whole ? 1.4f : 1f), share, whole, from);
            legs.Fired(whole);

            if (whole)
            {
                HeldWeapon.MarkBig(player, Item);
                player.velocity -= cast.Aim * SteadyKick;
                player.fallStart = (int)(player.position.Y / 16f);
            }

            return true;
        }

        // Through everything (its hits are its shooter's to count).
        protected override void ModifyBullet(Projectile bullet)
        {
            if (whole)
            {
                bullet.penetrate = SteadyPierce;
                bullet.usesLocalNPCImmunity = true;
                bullet.localNPCHitCooldown = -1;
            }
        }

        // The whole shot, on every client.
        public void HeldBigUse(Player player, Vector2 muzzle, Vector2 aim)
        {
            Color rail = new Color(255, 184, 96);
            ShotFx.Cone(muzzle, aim, rail, 16, 11f, 0.35f, 18);
            ParticleBursts.Ring(muzzle, rail, 8f, 58f, 16, 3);
            ParticleBursts.Flash(muzzle, rail, 2, 6, 10);
            ParticleBursts.Puff(player.Bottom, new Color(120, 110, 104), 8, 40);
            ShotFx.Punch(muzzle, 6f, 14);
            SoundEngine.PlaySound(SoundID.Item62 with { Volume = 0.7f, Pitch = -0.1f }, muzzle);
            SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.6f, Pitch = -0.4f }, muzzle);
        }

        public override void SetDefaults()
        {
            SetGunDefaults(78, 36, ItemRarityID.LightRed, shootSpeed: 20f, knockBack: 7f);
            Item.width = 86;
            Item.height = 36;
            Item.value = Item.sellPrice(gold: 1);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<PlasmaCore>(8)
                .AddIngredient<EnergyCrystal>(12)
                .AddIngredient<DamagedCircuit>(12)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
