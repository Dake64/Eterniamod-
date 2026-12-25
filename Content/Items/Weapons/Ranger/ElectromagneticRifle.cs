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
    // A long rifle with magnets clamped on its barrel: slow, hard, and very fast darts. 0.96x the Minishark (LabDps).
    //
    // TWO POLES (D-077, 2026-12-24): its darts stay in a foe and make it north or south; the right button turns the magnets
    // round (LabMoves.PoleMark). A north and a south are dragged together and crash; and a dart of the other pole
    // shuts the field on the foe itself, a blow for every dart in it.
    public class ElectromagneticRifle : PrototypeGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/LabGuns.js.
        public override Vector2 HeldGrip => new Vector2(23f, 25f);

        public override Vector2 HeldMuzzle => new Vector2(76f, 19f);

        public override float HeldRecoil => 0.18f;

        public override float HeldKickback => 5.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065).
        public override int Round => ModContent.ProjectileType<FieldDart>();

        public const int PoleMost = 4;
        public const int PoleTicks = 420;
        public const float SnapShare = 0.9f;
        public const float CrashShare = 0.9f;
        public const float DrawReach = 380f;
        public const float DrawSpeed = 11f;
        public const float TurnPace = 0.45f;

        private bool south;

        private float Pole => south ? -1f : 1f;

        protected override SoundStyle FireSound => SoundID.Item41;

        protected override bool SecondUse(Player player) => true;

        protected override float SecondUsePace => TurnPace;

        // Its frames are its magnets (D-078): red or blue outward, and the field awake while it fires.
        public override int HeldFrame(Player player) => (south ? 2 : 0) + (player.itemAnimation > player.itemAnimationMax / 2 ? 1 : 0);

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (!cast.Right)
            {
                return false;
            }

            south = !south;
            Vector2 at = cast.Head(44f);
            SoundEngine.PlaySound(SoundID.Item149 with { Volume = 0.8f, Pitch = south ? -0.2f : 0.3f }, at);
            ParticleBursts.Ring(at, PoleMark.Tone(Pole), 24f, 6f, 12, 2);
            return true;
        }

        // The dart carries its pole.
        protected override void ModifyBullet(Projectile bullet)
        {
            bullet.ai[0] = Pole;
            bullet.netUpdate = true;
        }

        public override void OnBulletHit(Projectile bullet, NPC target, Player player, NPC.HitInfo hit, int damageDone)
        {
            float pole = bullet.ai[0] < 0f ? -1f : 1f;
            PoleMark mark = PoleMark.In(player, target);

            if (mark == null)
            {
                Projectile.NewProjectile(bullet.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<PoleMark>(), bullet.damage, bullet.knockBack, player.whoAmI, target.whoAmI + 1, pole);
            }
            else if (mark.Projectile.ai[1] * pole > 0f)
            {
                mark.Feed(pole, bullet.damage);
            }
            else
            {
                mark.Snap();
            }
        }

        public override void SetDefaults()
        {
            SetGunDefaults(38, 26, ItemRarityID.Green, shootSpeed: 16f, knockBack: 4.5f);
            Item.width = 76;
            Item.height = 38;
            Item.value = Item.sellPrice(silver: 60);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EnergeticFragment>(12)
                .AddIngredient<EnergyCrystal>(6)
                .AddIngredient<DamagedCircuit>(10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
