using System.Collections.Generic;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Globals;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Base for every Archer bow. These are real bows -- they fire the player's arrows, so the
    // Concentration mechanic (ArcherPlayer) and the distance/Perfect-Shot global apply to them.
    // Each bow's identity lives in the virtuals below, dispatched by ArcherBowGlobalProjectile:
    //   OnArrowSpawn   -- tweak the arrow as it is fired (pierce, armor pen, spawn extras)
    //   ModifyArrowHit -- scale the hit (distance, poison, pierce-ramp bonuses)
    //   OnArrowHit     -- react to a hit (debuffs, lifesteal, explosions, star rain)
    //   UpdateArrow    -- per-tick behaviour (acceleration, homing)
    // "perfect" is true when the shot was a Perfect or Legendary Shot -- since 2026-10-02 that is
    // every arrow loosed inside the Hawk's Eye, not one arrow a full bar, so a signature that fires
    // on a Perfect Shot fires dozens of times an eye: the star rain and the Constellation Arrow
    // count their Perfect Shots now (CelestialHorizon, EternalHorizon).
    //
    // BALANCE (2026-10-02, the Archer pass; tests/BowDpsSourceSmokeTest.ps1): every bow's damage per
    // second -- its damage plus the arrow's, what its signature adds on one foe -- sits between
    // 0.85x and 1x the vanilla bow of its stage, the Tsunami's five arrows and the Phantasm's four
    // counted. They ran from 0.5x (Temple Judgement) to 2.4x (the Falcon Bow).
    public abstract class ArcherBow : ModItem, IOwnRound, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): drawn in the hand by Projectiles.Held.HeldWeapon, upright,
        // turned toward the cursor, rocking back a little as it looses; no flash (a bow is no gun). Its own
        // attack is its SIGNATURE. Each bow says where its grip and its arrow rest are, in texture pixels of
        // its frame (tools/weapons/ArcherBows.js draws it; Item.width/height are the frame's).
        public virtual Vector2 HeldGrip => new Vector2(Item.width / 2f, Item.height / 2f);
        public virtual Vector2 HeldMuzzle => new Vector2(Item.width * 0.75f, Item.height / 2f);
        public virtual float HeldKickback => 3f;
        public virtual bool HeldFlash => false;

        // The frame it shows in the hand is how far its string is pulled (D-078): just loosed, the first; about
        // to loose again, the last. A bow that is held drawn says how far itself (BowDraw.Frame).
        public virtual int HeldFrame(Player player) => PulledFrame(player, Type);

        public static int PulledFrame(Player player, int type)
        {
            int frames = Main.itemAnimations[type]?.FrameCount ?? 1;
            float pulled = player.itemAnimation <= 0 ? 0f : 1f - player.itemAnimation / (float)System.Math.Max(1, player.itemAnimationMax);
            return System.Math.Clamp((int)(pulled * frames), 0, frames - 1);
        }

        // ITS OWN WAY TO FIGHT (D-077, 2026-12-24): true when the bow has shot this its own way -- a falcon, a string
        // held drawn, an arrow to the sky -- in place of the plain arrow (what it sends is in
        // Projectiles/Ranger/BowMoves). On the archer's client; the arrow is already paid.
        protected virtual bool Gesture(in StaffCast cast, int arrow) => false;

        // THE RIGHT BUTTON: can it be pressed now, how much of a use it takes, and does it loose an arrow (and
        // spend one)? The ones that do not only call back what the arrows before it left in the world.
        protected virtual bool SecondUse(Player player) => false;

        protected virtual float SecondUsePace => 1f;

        public virtual bool SecondShoots => false;

        public sealed override bool AltFunctionUse(Player player) => SecondUse(player);

        public override float UseSpeedMultiplier(Player player) => player.altFunctionUse == 2 ? 1f / SecondUsePace : 1f;

        public override bool CanConsumeAmmo(Item ammo, Player player) => player.altFunctionUse != 2 || SecondShoots;

        public override void SetStaticDefaults() => ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;

        // What it does, with the numbers the code uses (BowSignatures).
        public override void ModifyTooltips(List<TooltipLine> tooltips) => BowSignatures.AddLines(Mod, tooltips, Name);

        // D-065: every bow fires its own arrow (Content/Projectiles/Ranger/Bows). A bow whose
        // signature IS its arrow (fire, frost, a stinger, ichor, blood, the dragon, the eclipse, the
        // sun, the stars) converts any arrow into it: the ammo adds its damage, knockback and speed.
        // A bow whose signature is how it shoots (speed, distance, rhythm, the aim, armour, the wind)
        // keeps the arrow's effect, and the arrow wears the bow's look (GunRoundLook). Either way it is
        // still an arrow, so the Archer's mechanics read it; a Perfect Shot's arrow is drawn bigger.
        public abstract int Round { get; }

        public virtual bool ConvertsAmmo => false;

        protected void SetBowDefaults(
            int damage, int useTime, int rare, float shootSpeed = 11f, float knockBack = 2f)
        {
            Item.width = 14;
            Item.height = 40;
            Item.damage = damage;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = useTime;
            Item.useAnimation = useTime;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = knockBack;
            Item.rare = rare;
            Item.value = Item.sellPrice(silver: damage);
            Item.UseSound = SoundID.Item5;
            Item.autoReuse = true;
            Item.useAmmo = AmmoID.Arrow;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = shootSpeed;
        }

        protected static bool IsPerfect(Player player)
        {
            var a = player.GetModPlayer<ArcherPlayer>();

            return a.ShotIsPerfect || a.ShotIsLegendary;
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
            if (ConvertsAmmo)
            {
                type = Round;
            }

            var cast = new StaffCast(player, source, position, velocity, damage, knockback);

            if (!Gesture(cast, type) && player.altFunctionUse != 2)
            {
                Loose(cast, type, position, velocity);
            }

            return false;
        }

        // One arrow, a share of the blow: the bow's own, shaped by it. On the archer's client.
        protected Projectile Loose(in StaffCast cast, int type, Vector2 position, Vector2 velocity, float share = 1f)
        {
            Player player = cast.Player;
            bool perfect = IsPerfect(player);
            int p = Projectile.NewProjectile(
                cast.Source, position, velocity, type, System.Math.Max(1, (int)(cast.Damage * share + 0.5f)), cast.Knockback, player.whoAmI);

            // The arrow already knows its bow and its Perfect Shot (ArcherBowGlobalProjectile.OnSpawn,
            // from this source); the bow shapes it here, where it was loosed.
            OnArrowSpawn(Main.projectile[p], player, perfect);

            if (perfect)
            {
                GunRoundLook.MarkHeavy(Main.projectile[p]);
            }

            return Main.projectile[p];
        }

        public virtual void OnArrowSpawn(Projectile arrow, Player player, bool perfect) { }

        public virtual void ModifyArrowHit(
            Projectile arrow, NPC target, Player player, ref NPC.HitModifiers modifiers) { }

        public virtual void OnArrowHit(
            Projectile arrow, NPC target, Player player,
            bool perfect, NPC.HitInfo hit, int damageDone) { }

        public virtual void UpdateArrow(Projectile arrow, Player player) { }

        // The arrow met a wall or the ground, going this way (on the archer's client).
        public virtual void OnArrowGround(Projectile arrow, Player player, Vector2 velocity) { }
    }
}
