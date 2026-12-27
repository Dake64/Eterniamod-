using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // SHOTGUN, the evil biomes (gold and Illegal Gun Parts). A sawn-off scattergun that barks: four
    // pellets, and within six tiles every pellet hits 20% harder. 0.95x the Boomstick, the bonus
    // counted in full -- a scattergun is fired up close (GunDps).
    //
    // HELD BY ITS OWN LOOK (D-069, 2026-12-16): its muzzle is a beast's head; it kicks up and back in
    // both hands on every shot and its jaws flash. RIGHT CLICK, BOTH BARRELS: eight pellets in a
    // tighter cone, half as often -- the same damage a second as the left click (8 pellets each 2
    // use times = 4 each 1), heavier knockback, and the blast throws its owner back.
    //
    // IT BITES (D-077, 2026-12-24): a foe at its very mouth is bitten as it fires (GunMoves.JawBite), and what it
    // chewed is a shell: the next Both Barrels takes half the time. 1.3x the Boomstick for who dares.
    public class Chatterbox : GunnerGun, IHeldWeapon
    {
        // Its own round (D-065); it keeps the ammo's effect: the ammo's bullet wears it.
        public override int Round => ModContent.ProjectileType<ChatterPellet>();

        public const float CloseRange = 96f;
        public const float CloseBonus = 0.20f;

        // Both Barrels: twice the pellets, half as often (the same damage a second).
        public const int BothBarrelsPellets = 8;
        public const float BothBarrelsSpeed = 0.5f;

        // The bite: how near, its share of a pellet, and the ticks before it is hungry again.
        public const float BiteReach = 58f;
        public const float BiteShare = 2f;
        public const int BiteRest = 150;

        private bool bothBarrels;
        private bool fed;
        private uint hungry;

        // It bit something: there is a shell in the chamber. On the shooter's client.
        public void Fed() => fed = true;

        // Its frames are its mouth (D-078): shut, baring its teeth, open when it is hungry and somebody is near, chewing.
        public override int HeldFrame(Player player) => fed ? 3 : player.itemAnimation > player.itemAnimationMax * 2 / 3 ? 2 : Main.GameUpdateCount >= hungry ? 1 : 0;

        protected override int BulletsPerShot => 4;
        protected override float SpreadDegrees => bothBarrels ? 8f : 12f;
        protected override int PelletsFor(int shot) => bothBarrels ? BothBarrelsPellets : BulletsPerShot;

        public override GunFamily Family => GunFamily.Shotgun;

        // the hand on the wrist of the stock, the shots from the beast's jaws (texture pixels)
        public override Vector2 HeldGrip => new Vector2(11f, 23f);
        public override Vector2 HeldMuzzle => new Vector2(58f, 15f);
        public override float HeldRecoil => 0.35f;
        public override float HeldKickback => 6f;
        public override bool HeldTwoHanded => true;

        public override void SetDefaults()
        {
            SetGunDefaults(9, 45, ItemRarityID.Green, shootSpeed: 10f, knockBack: 3.5f);
            Item.width = 60;
            Item.height = 38;
        }

        protected override SoundStyle FireSound => SoundID.Item36 with { Volume = 0.8f, PitchVariance = 0.12f };

        protected override bool SecondUse(Player player) => true;

        public override bool SecondShoots => true;

        public override float UseSpeedMultiplier(Player player) => player.altFunctionUse == 2 && !fed ? BothBarrelsSpeed : 1f;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            Vector2 mouth = cast.Player.MountedCenter + cast.Aim * 40f;

            if (Main.GameUpdateCount >= hungry && StaffSpell.NearestTo(mouth, BiteReach - 24f) != null)
            {
                hungry = Main.GameUpdateCount + BiteRest;
                cast.Cast<JawBite>(mouth, cast.Aim, BiteShare);
            }

            return false;
        }

        // The shots leave the jaws, not the chest (unless the barrel is in a wall).
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            Vector2 muzzle = velocity.SafeNormalize(Vector2.UnitX) * 28f;

            if (Collision.CanHit(position, 0, 0, position + muzzle, 0, 0))
            {
                position += muzzle;
            }
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            bothBarrels = player.altFunctionUse == 2;
            fed &= !bothBarrels;

            if (bothBarrels)
            {
                knockback *= 1.5f;

                // the blast throws its owner back (its own client moves its own player)
                Vector2 push = -velocity.SafeNormalize(Vector2.UnitX) * 4.5f;
                player.velocity += new Vector2(push.X, push.Y * 0.8f);

                if (push.Y < 0f)
                {
                    player.velocity.Y = System.Math.Max(player.velocity.Y, -7f);
                    player.fallStart = (int)(player.position.Y / 16f);
                }

                HeldWeapon.MarkBig(player, Item);
            }

            bool shot = base.Shoot(player, source, position, velocity, type, damage, knockback);
            bothBarrels = false;
            return shot;
        }

        // Both Barrels, seen on every client: a bigger flash, smoke rolling out of the jaws, a ring
        // of blast, a hard boom and a kick of the camera.
        public void HeldBigUse(Player player, Vector2 muzzle, Vector2 aim)
        {
            Color fire = new Color(255, 190, 90);
            ShotFx.Cone(muzzle, aim, fire, 10, 6f, 0.5f, 14);
            ParticleBursts.Ring(muzzle + aim * 6f, fire, 4f, 26f, 14, 2);
            ParticleBursts.Puff(muzzle + aim * 10f, new Color(90, 84, 80), 7, 40);
            ShotFx.Punch(muzzle, 3.5f, 10);
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.45f, Pitch = -0.2f }, muzzle);
        }

        public override void ModifyBulletHit(Projectile bullet, NPC target, Player player, ref NPC.HitModifiers modifiers)
        {
            if (Vector2.Distance(player.Center, target.Center) <= CloseRange + target.width * 0.5f)
            {
                modifiers.SourceDamage *= 1f + CloseBonus;
            }
        }

        // A point-blank pellet or a crit bites: a spark where it lands (the owner's hit).
        public override void OnBulletHit(Projectile bullet, NPC target, Player player, NPC.HitInfo hit, int damageDone)
        {
            bool close = Vector2.Distance(player.Center, target.Center) <= CloseRange + target.width * 0.5f;

            if (!Main.dedServ && (close || hit.Crit))
            {
                ParticleBursts.Sparks(bullet.Center, new Color(255, 200, 110), hit.Crit ? 5 : 3, 3f, 14);
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Boomstick, 1)
                .AddRecipeGroup("EterniaGold", 8)
                .AddIngredient(ItemID.IllegalGunParts, 1)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
