using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // PISTOL, early hardmode (mythril and Souls of Light). A heavy mythril revolver with a keen sight:
    // the weak points look 30% bigger to its bullets. 0.93x the Uzi (GunDps; the sight is the
    // Gunslinger's, not damage).
    //
    // SIX ROUNDS (D-077, 2026-12-24), counted over your head (GunMoves.GunCylinder). The right button fans them all at
    // once, wild and lighter. While it fills there is a bright moment: the right button in it shuts the
    // cylinder at once, with a golden round at the front. 1.25x for a steady hand, 1.4x for a quick one.
    public class MythrilRipper : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(13f, 25f);

        public override Vector2 HeldMuzzle => new Vector2(62f, 11f);

        public override float HeldRecoil => 0.18f;

        public override float HeldKickback => 5.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065); it keeps the ammo's effect: the ammo's bullet wears it.
        public override int Round => ModContent.ProjectileType<MythrilNeedle>();

        public const float SightBonus = 0.30f;

        public const int Rounds = 6;
        public const int FillTicks = 36;
        public const int FumbleTicks = 12;

        // The bright stretch of the filling, as shares of it; the golden round; a fanned one.
        public const float GlintFrom = 0.5f;
        public const float GlintTo = 0.72f;
        public const float GoldenShare = 2f;
        public const float FanShare = 0.55f;
        public const float FanPace = 1f / 3f;

        private int filled;
        private bool wasDown;

        public int Left { get; private set; } = Rounds;

        public bool Golden { get; private set; }

        public bool Fumbled { get; private set; }

        // How far it is filled (0: it is not being filled).
        public float Filling => Left > 0 ? 0f : MathHelper.Clamp((filled + 1f) / FillTicks, 0.001f, 1f);

        private bool Glints => Filling >= GlintFrom && Filling <= GlintTo && !Fumbled;

        public override bool Ready(Player player) => Left > 0;

        protected override bool SecondUse(Player player) => true;

        public override bool SecondShoots => true;

        protected override float SecondUsePace => FanPace;

        // Its frames are its cylinder (D-078): shut, turned to the next, swung open, and the glint.
        public override int HeldFrame(Player player) => Left > 0 ? Left % 2 : Glints ? 3 : 2;

        protected override float DamageFor(int shot) => (Golden ? GoldenShare : 1f) * (fanning ? FanShare : 1f);

        protected override float SpreadDegrees => fanning ? 13f : 0f;

        private bool fanning;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            fanning = cast.Right;
            return false;
        }

        protected override void ModifyBullet(Projectile bullet)
        {
            Golden = false;

            if (--Left <= 0)
            {
                filled = 0;
                Fumbled = false;
            }
        }

        public override void HoldItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
            {
                return;
            }

            if (StaffSpell.Find<GunCylinder>(player) == null)
            {
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Top, Vector2.Zero, ModContent.ProjectileType<GunCylinder>(), 0, 0f, player.whoAmI);
            }

            bool pressed = player.controlUseTile && !wasDown;
            wasDown = player.controlUseTile;

            if (Left > 0 || player.itemAnimation > 2)
            {
                return;
            }

            // (it stays in the hands while they fill it)
            player.itemAnimation = player.itemTime = 2;

            if (pressed && Glints)
            {
                Shut(player, golden: true);
                return;
            }

            if (pressed && !Fumbled)
            {
                Fumbled = true;
                filled = System.Math.Max(0, filled - FumbleTicks);
                SoundEngine.PlaySound(SoundID.Item149 with { Volume = 0.4f, Pitch = -0.6f }, player.Center);
            }

            if (filled++ % 6 == 2)
            {
                SoundEngine.PlaySound(SoundID.MenuTick with { Volume = 0.5f, Pitch = -0.2f + filled * 0.02f }, player.Center);
            }

            if (filled >= FillTicks)
            {
                Shut(player, golden: false);
            }
        }

        private void Shut(Player player, bool golden)
        {
            Left = Rounds;
            Golden = golden;
            filled = 0;
            SoundEngine.PlaySound(golden ? SoundID.Item37 with { Volume = 0.8f, Pitch = 0.6f } : SoundID.Item149 with { Volume = 0.6f, Pitch = 0.1f }, player.Center);

            if (golden)
            {
                ShotFx.Twinkle(player.Top - new Vector2(0f, 30f), new Color(255, 232, 130), 9, 16);
            }
        }

        public override GunFamily Family => GunFamily.Pistol;

        public override float SpotRadiusBonus => SightBonus;

        public override void SetDefaults()
        {
            SetGunDefaults(66, 12, ItemRarityID.LightPurple, shootSpeed: 14f, knockBack: 2.5f);
            Item.width = 62;
            Item.height = 38;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<TwinDerringer>(1)
                .AddIngredient(ItemID.PhoenixBlaster, 1)
                .AddRecipeGroup("EterniaMythril", 6)
                .AddIngredient(ItemID.SoulofLight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
