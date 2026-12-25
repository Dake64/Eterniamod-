using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Globals;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // SUPPRESSION, before the first bosses (iron and gel). A sticky little hose: one bullet in five
    // poisons what it hits. 0.92x the Minishark (GunDps; the poison is a status, not counted).
    //
    // THE VIPER (D-077, 2026-12-24): the right button lets it out (GunMoves.ViperStrike). It bites one foe and stays
    // on it, and every fang goes there by itself, a little harder, wherever the gun looks. 1.1x.
    public class RattlerSMG : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(21f, 23f);

        public override Vector2 HeldMuzzle => new Vector2(60f, 11f);

        public override float HeldRecoil => 0.12f;

        public override float HeldKickback => 3.0f;

        // Its own round (D-065); it converts its ammo: its signature is its round.
        public override int Round => ModContent.ProjectileType<RattlerFang>();

        public override bool ConvertsAmmo => true;

        public const int PoisonOneIn = 5;
        public const int PoisonTicks = 180;

        public const float ViperShare = 4f;
        public const float ViperReach = 192f;
        public const float ViperLeap = 200f;
        public const int ViperTicks = 270;
        public const float MarkBonus = 0.15f;

        protected override float SpreadDegrees => 5f;

        protected override bool SecondUse(Player player) => StaffSpell.Find<ViperStrike>(player) == null;

        protected override float SecondUsePace => 3f;

        // Its frames are its snake (D-078): coiled in the magazine and shaking its rattle; gone when it is out.
        public override int HeldFrame(Player player) => StaffSpell.Find<ViperStrike>(player) != null ? 3 : player.itemAnimation > 0 ? shotCount % 3 : 0;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (cast.Right)
            {
                cast.Cast<ViperStrike>(cast.Head(24f), cast.Aim * 17f, ViperShare);
            }

            return cast.Right;
        }

        protected override void ModifyBullet(Projectile bullet)
        {
            // (a called shot has its own point to go to)
            if (ViperStrike.MarkOf(Main.player[bullet.owner]) is NPC foe && !bullet.GetGlobalProjectile<WeakPointGlobalProjectile>().Homing)
            {
                bullet.ai[0] = foe.whoAmI + 1f;
                bullet.netUpdate = true;
            }
        }

        public override void ModifyBulletHit(Projectile bullet, NPC target, Player player, ref NPC.HitModifiers modifiers)
        {
            if (bullet.type == Round && bullet.ai[0] == target.whoAmI + 1f)
            {
                modifiers.SourceDamage *= 1f + MarkBonus;
            }
        }

        public override GunFamily Family => GunFamily.Suppression;

        public override void SetDefaults()
        {
            SetGunDefaults(5, 8, ItemRarityID.Blue, shootSpeed: 12f, knockBack: 1f);
            Item.width = 60;
            Item.height = 38;
        }

        public override void OnBulletHit(Projectile bullet, NPC target, Player player, NPC.HitInfo hit, int damageDone)
        {
            if (bullet.type == Round && bullet.ai[0] > 0f || Main.rand.NextBool(PoisonOneIn))
            {
                target.AddBuff(BuffID.Poisoned, PoisonTicks);
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("IronBar", 14)
                .AddIngredient(ItemID.Gel, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
