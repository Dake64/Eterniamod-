using System.Collections.Generic;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Globals;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Base for every Gunslinger firearm (the class was the Gunner until 2026-10-07). Any bullet gun
    // reads the WEAK POINTS (WeakPointGlobalProjectile); these say their FAMILY -- how they read
    // them -- instead of being classified by their speed like vanilla's. Guns differ by fire rate,
    // bullets-per-shot and spread; a few carry an on-hit signature via OnBulletHit (dispatched by
    // GunnerGunGlobalProjectile).
    public abstract class GunnerGun : ModItem, IOwnRound, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): drawn level in the hand, kicking on each shot and
        // flashing at its muzzle. Each gun names its own grip and muzzle (texture pixels on frame 0, from
        // its design in tools/weapons) and its own kick; these are only the fallback.
        public virtual Vector2 HeldGrip => new Vector2(Item.width * 0.3f, Item.height * 0.7f);

        public virtual Vector2 HeldMuzzle => new Vector2(Item.width, Item.height * 0.35f);

        public virtual float HeldRecoil => 0.15f;

        public virtual float HeldKickback => 4f;

        public virtual bool HeldTwoHanded => false;

        // D-065: every gun fires its own round (Content/Projectiles/Ranger/Guns). A gun whose
        // signature IS its round (fire, frost, venom, thunder, a phantom, a vortex) converts its ammo
        // into it: the ammo adds its damage, knockback and speed. A gun whose signature is how it
        // shoots (its rhythm, its pellets, its sight, the weak points) keeps the ammo's effect, and
        // the ammo's bullet wears the round's look (GunRoundLook).
        public abstract int Round { get; }

        public virtual bool ConvertsAmmo => false;

        protected virtual int BulletsPerShot => 1;
        protected virtual float SpreadDegrees => 0f;

        // Pistol, rifle, shotgun or suppression: by default what its speed and pellets make it.
        public virtual GunFamily Family => BulletsPerShot >= 3
            ? GunFamily.Shotgun
            : WeakPointRules.Classify(Item.useTime, false);

        protected void SetGunDefaults(
            int damage, int useTime, int rare, float shootSpeed = 14f, float knockBack = 2f)
        {
            Item.width = 40;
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
            Item.useAmmo = AmmoID.Bullet;
            Item.shoot = ProjectileID.PurificationPowder; // replaced by the ammo's projectile
            Item.shootSpeed = shootSpeed;
        }

        // --- THE SIGNATURES (2026-10-07, the Gunslinger pass): every gun has one of its own -----
        // The shots this gun has fired (the signatures that count shots read it).
        protected int shotCount;

        // The pellets of this shot (the Autoloader's every third blast carries two more).
        protected virtual int PelletsFor(int shot) => BulletsPerShot;

        // This shot's damage multiplier.
        protected virtual float DamageFor(int shot) => 1f;

        // Does this shot carry the gun's special round? Its bullets are tagged, and the hit hooks read the tag.
        protected virtual bool SpecialFor(int shot) => false;

        // A bullet as it leaves the barrel (the Twin Vortex's pierce, the Spectral Shredder's phase).
        protected virtual void ModifyBullet(Projectile bullet) { }

        // Before a bullet's hit lands (the Chatterbox's point blank).
        public virtual void ModifyBulletHit(Projectile bullet, NPC target, Player player, ref NPC.HitModifiers modifiers) { }

        // A Gunslinger's bullet of this gun did a weak point's verb (the owner's client).
        public virtual void OnWeakPoint(Player player, NPC target, WeakVerb verb) { }

        // The weak points look this much bigger to this gun's bullets (the Mythril Ripper's sight).
        public virtual float SpotRadiusBonus => 0f;

        // --- ITS OWN WAY TO FIGHT (D-077, 2026-12-24) -------------------------------------------------
        // True when the gun has done this its own way in place of firing (what it sends is in
        // Projectiles/Ranger/GunMoves). On the shooter's client; the bullet is already paid.
        protected virtual bool Gesture(in StaffCast cast, int type) => false;

        // THE RIGHT BUTTON: can it be pressed now, how much of a use it takes, and does it fire (and spend
        // a bullet)? One that does not is quiet: no shot is heard, and no flash is seen.
        protected virtual bool SecondUse(Player player) => false;

        protected virtual float SecondUsePace => 1f;

        public virtual bool SecondShoots => false;

        // Is it in the hand, and loaded? (A cylinder being filled is not, nor a gun just thrown.)
        public virtual bool Ready(Player player) => true;

        protected virtual SoundStyle FireSound => SoundID.Item11;

        private bool Quiet(Player player) => player.altFunctionUse == 2 && !SecondShoots;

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

        public override bool CanConsumeAmmo(Item ammo, Player player) => !Quiet(player);

        public override void SetStaticDefaults() => ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;

        public virtual bool HeldQuiet(Player player) => Quiet(player);

        // The frame it shows in the hand (D-078): what it holds -- rounds, a coal, a cloud. -1: its animation's.
        public virtual int HeldFrame(Player player) => -1;

        // What it does, with the numbers the code uses (GunSignatures).
        public override void ModifyTooltips(List<TooltipLine> tooltips) => GunSignatures.AddLines(Mod, tooltips, Name);

        public override bool Shoot(
            Player player,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int type,
            int damage,
            float knockback)
        {
            // Its own round (D-065), or the ammo's bullet wearing it.
            if (ConvertsAmmo)
            {
                type = Round;
            }

            var cast = new StaffCast(player, source, position, velocity, damage, knockback);

            if (!Gesture(cast, type) && !Quiet(player))
            {
                Volley(cast, type);
            }

            return false;
        }

        // One shot, with all its pellets.
        protected void Volley(in StaffCast cast, int type)
        {
            shotCount++;

            int pellets = PelletsFor(shotCount);

            for (int i = 0; i < pellets; i++)
            {
                Vector2 v = SpreadDegrees > 0f || pellets > 1
                    ? cast.Velocity.RotatedByRandom(MathHelper.ToRadians(SpreadDegrees))
                    : cast.Velocity;

                Fire(cast, type, v, DamageFor(shotCount), SpecialFor(shotCount));
            }
        }

        // One bullet, a share of the blow. The heavy round (the special one, or one that hits harder) is
        // drawn bigger -- on the round itself (ai[2]) or on the ammo's bullet wearing it. On the shooter's client.
        protected Projectile Fire(in StaffCast cast, int type, Vector2 velocity, float share = 1f, bool special = false, Vector2? from = null)
        {
            bool heavy = special || share > 1f;
            int p = Projectile.NewProjectile(
                cast.Source, from ?? cast.From, velocity, type, System.Math.Max(1, (int)System.Math.Round(cast.Damage * share)), cast.Knockback, cast.Player.whoAmI,
                0f, 0f, heavy && ConvertsAmmo ? 1f : 0f);

            if (p < 0 || p >= Main.maxProjectiles)
            {
                return null;
            }

            var tag = Main.projectile[p].GetGlobalProjectile<GunnerGunGlobalProjectile>();
            tag.gunType = Type;
            tag.Special = special;

            // (Dead Eye's called shot is a blow of its own: what the gun adds does not go on top)
            if (share > 1f && Main.projectile[p].GetGlobalProjectile<WeakPointGlobalProjectile>().Called)
            {
                Main.projectile[p].damage = cast.Damage;
            }

            if (heavy && !ConvertsAmmo)
            {
                GunRoundLook.MarkHeavy(Main.projectile[p]);
            }

            ModifyBullet(Main.projectile[p]);
            return Main.projectile[p];
        }

        public virtual void OnBulletHit(
            Projectile bullet, NPC target, Player player, NPC.HitInfo hit, int damageDone) { }

        // Is this bullet one of this gun's special rounds?
        protected static bool IsSpecial(Projectile bullet) =>
            bullet.GetGlobalProjectile<GunnerGunGlobalProjectile>().Special;
    }
}
