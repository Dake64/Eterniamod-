using System.Collections.Generic;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Base for every Hardmode energy weapon. These run on the integrated reactor -- no ammo.
    // Firing builds HEAT and stores the shot's damage in it (EnergyShooterPlayer, which reads
    // HeatPerShot and BoltsPerShot); the Energy Gunner spends it all with the DISCHARGE (D-051),
    // and overheats if it never does. Implementing IEnergyWeapon is what opts a weapon into the
    // mechanic, so the pre-Hardmode prototypes (plain guns) stay out.
    //
    // Subclasses tune behaviour through the knobs below instead of each rewriting Shoot:
    //   HeatPerShot     -- heat per shot: its use time over EnergyDischargeRules.FillSeconds (step 6:
    //                      every gun fills in 5 s of fire; a signature may run hot)
    //   EnergyProjectile-- which bolt to fire (straight / plasma / chain / homing)
    //   Pierce, ShotCount, SpreadDegrees, ProjScale -- shape the volley
    //   SignatureFor    -- the signature the shot's bolts carry (ai[1]; EnergySignatureRules)
    //   JumpsFor        -- a chain bolt's leaps (ai[0]; 0 lets the bolt pick its own)
    //   ModifyBolt      -- touch each bolt as it leaves, knowing the heat it was fired at
    // Every bolt carries the heat it was fired at, in percent, in ai[2].
    public abstract class EnergyWeapon : ModItem, IEnergyWeapon, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): drawn level in the hand, kicking on each shot and
        // flashing at its muzzle. Each gun names its own grip and muzzle (texture pixels on frame 0, from
        // its design in tools/weapons) and its own kick; these are only the fallback.
        public virtual Vector2 HeldGrip => new Vector2(Item.width * 0.3f, Item.height * 0.7f);

        public virtual Vector2 HeldMuzzle => new Vector2(Item.width, Item.height * 0.35f);

        public virtual float HeldRecoil => 0.15f;

        public virtual float HeldKickback => 4f;

        public virtual bool HeldTwoHanded => false;

        public virtual float HeatPerShot => 6f;

        public int BoltsPerShot => ShotCount;

        // IEnergyWeapon's signature knobs (EnergySignatureRules); the defaults bend nothing.
        public virtual float HeatThisShot(Player player) => HeatPerShot;

        public virtual float DischargeLengthMult => 1f;

        public virtual bool DischargeSweeps => false;

        public virtual int DischargeRays => 1;

        public virtual bool PingsWhenReady => false;

        protected virtual int Pierce => 1;
        protected virtual int ShotCount => 1;
        protected virtual float SpreadDegrees => 0f;
        protected virtual float ProjScale => 1f;

        protected virtual int EnergyProjectile =>
            ModContent.ProjectileType<EnergyBolt>();

        protected virtual int SignatureFor(Player player, float heatPercent) => 0;

        protected virtual int JumpsFor(float heatPercent) => 0;

        protected virtual void ModifyBolt(Projectile bolt, float heatPercent)
        {
        }

        protected void SetEnergyDefaults(
            int damage,
            int useTime,
            int rare,
            float shootSpeed = 12f,
            float knockBack = 3f)
        {
            Item.width = 46;
            Item.height = 22;
            Item.damage = damage;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = useTime;
            Item.useAnimation = useTime;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = knockBack;
            Item.rare = rare;
            Item.value = Item.sellPrice(silver: damage);
            Item.UseSound = FireSound;
            Item.autoReuse = true;
            Item.useAmmo = AmmoID.None; // reactor-powered, no ammo
            Item.shoot = ModContent.ProjectileType<EnergyBolt>();
            Item.shootSpeed = shootSpeed;
        }

        // --- ITS OWN WAY TO FIGHT (D-077, 2026-12-25) -------------------------------------------------
        // True when the weapon has done this its own way in place of firing (what it sends is in
        // Projectiles/Ranger/EnergyMoves). On the shooter's client; the heat is already paid.
        protected virtual bool Gesture(in StaffCast cast, int type) => false;

        // THE RIGHT BUTTON: can it be pressed now, how much of a use it takes, and how many shots' worth of
        // heat it costs? One that costs none fires nothing: no shot is heard, no flash is seen, and it
        // works on an overheated weapon too.
        protected virtual bool SecondUse(Player player) => false;

        protected virtual float SecondUsePace => 1f;

        public virtual int SecondShots => 0;

        public int HeatShots(Player player) => player.altFunctionUse == 2 ? SecondShots : 1;

        // Is it in the hand, and loaded?
        public virtual bool Ready(Player player) => true;

        protected virtual SoundStyle FireSound => SoundID.Item91; // energy zap

        protected bool Quiet(Player player) => player.altFunctionUse == 2 && SecondShots <= 0;

        public sealed override bool AltFunctionUse(Player player) => SecondUse(player);

        public sealed override bool CanUseItem(Player player)
        {
            if (!Ready(player))
            {
                return false;
            }

            Item.UseSound = Quiet(player) ? null : FireSound;
            return true;
        }

        public override float UseSpeedMultiplier(Player player) => player.altFunctionUse == 2 ? 1f / SecondUsePace : 1f;

        public override void SetStaticDefaults() => ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;

        public virtual bool HeldQuiet(Player player) => Quiet(player);

        // The frame it shows in the hand (D-078): what it holds. -1: its animation's.
        public virtual int HeldFrame(Player player) => -1;

        // What it does, with the numbers the code uses (EnergyGestures).
        public override void ModifyTooltips(List<TooltipLine> tooltips) =>
            GunSignatures.AddLines(Mod, tooltips, EnergyGestures.LeftOf(Name), EnergyGestures.RightOf(Name));

        // Where its muzzle is while it points this way (Projectiles.Held.HeldWeapon holds it six pixels out).
        public Vector2 MuzzleAt(Player player, Vector2 aim)
        {
            Vector2 out1 = HeldMuzzle - HeldGrip;
            float side = aim.X < 0f ? -1f : 1f;
            return player.RotatedRelativePoint(player.MountedCenter) + aim * (6f + out1.X) + aim.RotatedBy(MathHelper.PiOver2) * out1.Y * side;
        }

        // One of its own bolts struck, or ended there (EnergyBoltSignatures, EnergyGunnerGlobalProjectile). On the
        // shooter's client, while the weapon is still in the hand.
        public virtual void OnBoltHit(Projectile bolt, NPC target, Player player, int damageDone) { }

        public virtual void OnBoltEnd(Projectile bolt, Player player) { }

        // The weapon in its shooter's hand, if this bolt is its own.
        public static EnergyWeapon Of(Projectile bolt)
        {
            Player owner = Main.player[bolt.owner];
            return bolt.owner == Main.myPlayer && owner.HeldItem?.ModItem is EnergyWeapon gun && gun.EnergyProjectile == bolt.type ? gun : null;
        }

        public override bool Shoot(
            Player player,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int type,
            int damage,
            float knockback)
        {
            var cast = new StaffCast(player, source, position, velocity, damage, knockback);

            if (!Gesture(cast, EnergyProjectile) && !Quiet(player))
            {
                Volley(cast);
            }

            return false;
        }

        // One shot, with all its bolts.
        protected void Volley(in StaffCast cast, int more = 0)
        {
            for (int i = 0; i < ShotCount + more; i++)
            {
                Vector2 v = SpreadDegrees > 0f || ShotCount > 1
                    ? cast.Velocity.RotatedByRandom(MathHelper.ToRadians(SpreadDegrees))
                    : cast.Velocity;

                Fire(cast, v);
            }
        }

        // One bolt, a share of the blow. On the shooter's client.
        protected Projectile Fire(in StaffCast cast, Vector2 v, float share = 1f, Vector2? from = null)
        {
            Player player = cast.Player;
            IEntitySource source = cast.Source;
            Vector2 position = from ?? cast.From;
            int projType = EnergyProjectile, damage = System.Math.Max(1, (int)(cast.Damage * share + 0.5f));
            float knockback = cast.Knockback;

            // The heat this shot was fired at (EnergyShooterPlayer has already added the shot's own).
            float heat = player.GetModPlayer<EnergyShooterPlayer>().HeatPercent;
            int signature = SignatureFor(player, heat);
            int jumps = JumpsFor(heat);

            int p = Projectile.NewProjectile(
                source, position, v, projType, damage, knockback, player.whoAmI, jumps, signature, heat);

            if (p < 0 || p >= Main.maxProjectiles)
            {
                return null;
            }

            Projectile bolt = Main.projectile[p];

            if (Pierce != 1)
            {
                bolt.penetrate = Pierce;
            }

            if (ProjScale != 1f)
            {
                bolt.scale *= ProjScale;
            }

            ModifyBolt(bolt, heat);
            return bolt;
        }
    }
}
