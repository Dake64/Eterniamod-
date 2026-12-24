using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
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
            Item.UseSound = SoundID.Item91; // energy zap
            Item.autoReuse = true;
            Item.useAmmo = AmmoID.None; // reactor-powered, no ammo
            Item.shoot = ModContent.ProjectileType<EnergyBolt>();
            Item.shootSpeed = shootSpeed;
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
            int projType = EnergyProjectile;

            // The heat this shot was fired at (EnergyShooterPlayer has already added the shot's own).
            float heat = player.GetModPlayer<EnergyShooterPlayer>().HeatPercent;
            int signature = SignatureFor(player, heat);
            int jumps = JumpsFor(heat);

            for (int i = 0; i < ShotCount; i++)
            {
                Vector2 v = SpreadDegrees > 0f || ShotCount > 1
                    ? velocity.RotatedByRandom(MathHelper.ToRadians(SpreadDegrees))
                    : velocity;

                int p = Projectile.NewProjectile(
                    source, position, v, projType, damage, knockback, player.whoAmI, jumps, signature, heat);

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
            }

            return false;
        }
    }
}
