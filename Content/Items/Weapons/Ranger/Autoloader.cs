using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // SHOTGUN, early hardmode (adamantite and Souls of Light). An auto-loading shotgun: five pellets,
    // and every third blast loads two more. 0.94x the vanilla Shotgun, the extra pellets counted
    // (GunDps).
    //
    // THE BLAST JUMP (D-077, 2026-12-24): the right button fires and throws you the other way, twice before you must
    // land; and in the air every blast carries the two extra pellets. 1.17x for who stays up.
    public class Autoloader : GunnerGun, IHeldWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(19f, 23f);

        public override Vector2 HeldMuzzle => new Vector2(66f, 11f);

        public override float HeldRecoil => 0.35f;

        public override float HeldKickback => 7.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065); it keeps the ammo's effect: the ammo's bullet wears it.
        public override int Round => ModContent.ProjectileType<AutoloaderSlug>();

        public const int ExtraEvery = 3;
        public const int ExtraPellets = 2;

        public const int Jumps = 2;
        public const float JumpSpeed = 11.5f;

        private int jumped;
        private bool aloft;

        private static bool Aloft(Player player) => player.velocity.Y != 0f;

        protected override int BulletsPerShot => 5;
        protected override float SpreadDegrees => 12f;

        public override GunFamily Family => GunFamily.Shotgun;

        public override void SetDefaults()
        {
            SetGunDefaults(12, 40, ItemRarityID.LightPurple, shootSpeed: 11f, knockBack: 3f);
            Item.width = 66;
            Item.height = 38;
        }

        protected override int PelletsFor(int shot) => BulletsPerShot + (aloft || shot % ExtraEvery == 0 ? ExtraPellets : 0);

        protected override bool SecondUse(Player player) => jumped < Jumps || !Aloft(player);

        public override bool SecondShoots => true;

        // Its frames are its drum (D-078): a shell nearer the chamber each blast; the last glows, and in the air it stays.
        public override int HeldFrame(Player player) => Aloft(player) ? 3 : shotCount % ExtraEvery;

        public override void HoldItem(Player player)
        {
            if (!Aloft(player))
            {
                jumped = 0;
            }
        }

        protected override bool Gesture(in StaffCast cast, int type)
        {
            Player player = cast.Player;
            aloft = Aloft(player);

            if (!cast.Right)
            {
                return false;
            }

            // the other way, whatever it was doing before (its own client moves its own player)
            jumped++;
            aloft = true;
            player.velocity = -cast.Aim * JumpSpeed;
            player.fallStart = (int)(player.position.Y / 16f);
            HeldWeapon.MarkBig(player, Item);
            return false;
        }

        // The jump, seen on every client: the blast under them.
        public void HeldBigUse(Player player, Vector2 muzzle, Vector2 aim)
        {
            Color fire = new Color(255, 196, 92);
            ShotFx.Cone(muzzle, aim, fire, 14, 8f, 0.6f, 16);
            ParticleBursts.Ring(muzzle + aim * 10f, fire, 6f, 44f, 14, 2);
            ParticleBursts.Puff(muzzle + aim * 16f, new Color(104, 92, 92), 9, 40);
            ShotFx.Punch(muzzle, 3f, 9);
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f, Pitch = 0.1f }, muzzle);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Chatterbox>(1)
                .AddIngredient(ItemID.Shotgun, 1)
                .AddRecipeGroup("EterniaAdamantite", 6)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
