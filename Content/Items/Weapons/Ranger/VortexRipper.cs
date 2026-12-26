using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Globals;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // RIFLE, the Celestial Pillars (vortex fragments). A vortex rifle whose bullets fly half again as
    // fast: the far point is never out of reach. 0.94x the Chain Gun (GunDps). Until 2026-10-07 it
    // took Luminite bars, so it came after the Moon Lord beside the Singularity Barrage; it is the
    // pillars' gun now.
    //
    // STASIS (D-077, 2026-12-23): the right click turns it on. Every round fired then stops in the air,
    // wherever it was aimed, and waits (VortexLance); the right click again sends them all at the
    // cursor at once and turns it off. Nine hang at most: the ninth sends the volley by itself, and
    // stasis stays on. It costs no ammo, no time -- it can be pressed with the trigger held -- and pays
    // LetGoBonus for the wait and the aim (GunDps counts it: still under the Chain Gun).
    public class VortexRipper : GunnerGun, IHeldWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(21f, 27f);

        public override Vector2 HeldMuzzle => new Vector2(78f, 19f);

        public override float HeldRecoil => 0.15f;

        public override float HeldKickback => 4.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065); it converts its ammo: its signature is its round.
        public override int Round => ModContent.ProjectileType<VortexLance>();

        public override bool ConvertsAmmo => true;

        // Its frames are its rings (D-078): turning a step a shot; stood wide in stasis; and full of light once
        // half the volley hangs. (A round in the air is seen by everybody, so the others see it wake too.)
        public override int HeldFrame(Player player)
        {
            int hanging = player.ownedProjectileCounts[Round] > 0 ? Hanging(player) : 0;

            return hanging > MostHanging / 2 ? 3 : stasis || hanging > 0 ? 2 : player.itemAnimation > player.itemAnimationMax / 2 ? 1 : 0;
        }

        public const float FastBullet = 1.5f;

        // The rounds that hang at once, and what a round let go hits for.
        public const int MostHanging = 9;
        public const float LetGoBonus = 1.05f;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(MostHanging);

        // On the shooter's client.
        private bool stasis;
        private bool rightWasDown;

        public override GunFamily Family => GunFamily.Rifle;

        public override void SetDefaults()
        {
            SetGunDefaults(180, 18, ItemRarityID.Cyan, shootSpeed: 15f, knockBack: 4f);
            Item.width = 78;
            Item.height = 42;
        }

        protected override void ModifyBullet(Projectile bullet)
        {
            // (a called shot never hangs: it flies to its point)
            if (!stasis || bullet.GetGlobalProjectile<WeakPointGlobalProjectile>().Homing)
            {
                bullet.velocity *= FastBullet;
                return;
            }

            VortexLance.Hang(bullet, Main.rand.NextFloat(70f, 170f));

            if (Hanging(Main.player[bullet.owner]) >= MostHanging)
            {
                LetGo(Main.player[bullet.owner]);
            }
        }

        public override void ModifyBulletHit(Projectile bullet, NPC target, Player player, ref NPC.HitModifiers modifiers)
        {
            if (bullet.type == Round && bullet.ai[0] == VortexLance.LetGo)
            {
                modifiers.SourceDamage *= LetGoBonus;
            }
        }

        // The right click is read here, not as a use of the gun: it works with the trigger held.
        public override void HoldItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
            {
                return;
            }

            bool down = player.controlUseTile && !player.tileInteractionHappened && !player.mouseInterface &&
                !Main.HoveringOverAnNPC && !player.noItems && !player.CCed;

            if (down && !rightWasDown)
            {
                stasis = !stasis;

                if (stasis)
                {
                    SoundEngine.PlaySound(SoundID.Item15 with { Pitch = 0.5f, Volume = 0.6f }, player.Center);
                }
                else if (Hanging(player) > 0)
                {
                    LetGo(player);
                }
                else
                {
                    SoundEngine.PlaySound(SoundID.Item15 with { Pitch = -0.3f, Volume = 0.4f }, player.Center);
                }
            }

            rightWasDown = player.controlUseTile;
        }

        private int Hanging(Player player)
        {
            int hanging = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile round = Main.projectile[i];

                if (round.active && round.owner == player.whoAmI && round.type == Round && round.ai[0] == VortexLance.Hanging)
                {
                    hanging++;
                }
            }

            return hanging;
        }

        private void LetGo(Player player)
        {
            int gone = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile round = Main.projectile[i];

                if (round.active && round.owner == player.whoAmI && round.type == Round && round.ai[0] == VortexLance.Hanging)
                {
                    VortexLance.Release(round, Main.MouseWorld, 1 + gone * 3);
                    gone++;
                }
            }

            SoundEngine.PlaySound(SoundID.Item92 with { Pitch = 0.3f, Volume = 0.5f }, player.Center);
        }

        // The circle at the muzzle while it holds them (its shooter's screen).
        public Color HeldCircle(Player player) => stasis && player.whoAmI == Main.myPlayer ? new Color(80, 255, 200) : Color.Transparent;

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<SpectralShredder>(1)
                .AddIngredient(ItemID.FragmentVortex, 14)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}