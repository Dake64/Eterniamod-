using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // PISTOL, after the mechanical bosses (hallowed bars and Souls of Night). A silenced pistol for the
    // patient: every bullet of it that does a weak point's verb gives Dead Eye back a second. 0.92x
    // the Megashark (GunDps).
    //
    // THE SHADOW (D-077, 2026-12-24): hold your fire a moment and you fade; foes look for somebody else, and the bullet
    // out of the dark hits five times as hard. If it kills, nobody saw you (GunMovePlayer). 1.13x the Megashark
    // for who picks the shot, 0.95x for who does not.
    public class Suppressor : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(13f, 23f);

        public override Vector2 HeldMuzzle => new Vector2(64f, 11f);

        public override float HeldRecoil => 0.2f;

        public override float HeldKickback => 3.0f;

        // Its own round (D-065); it keeps the ammo's effect: the ammo's bullet wears it.
        public override int Round => ModContent.ProjectileType<SuppressorRound>();

        public const int DeadEyeRefund = 60;

        public const int VanishTicks = 45;
        public const int ShadowAggro = 750;
        public const float ShadowShare = 5f;

        protected override SoundStyle FireSound => SoundID.Item11 with { Volume = 0.35f, Pitch = 0.35f };

        // Its frames are its light (D-078): the diode pulses; in the shadow it is out, and the barrel is cold.
        public override int HeldFrame(Player player) => player.itemAnimation <= 0 ? 0 : player.itemAnimation > player.itemAnimationMax / 2 ? shadowed ? 3 : 1 : shadowed ? 2 : 0;

        private bool shadowed;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            var moves = cast.Player.GetModPlayer<GunMovePlayer>();
            shadowed = moves.Hidden;
            moves.Reveal();
            return false;
        }

        protected override float DamageFor(int shot) => shadowed ? ShadowShare : 1f;

        protected override bool SpecialFor(int shot) => shadowed;

        public override void OnBulletHit(Projectile bullet, NPC target, Player player, NPC.HitInfo hit, int damageDone)
        {
            if (!IsSpecial(bullet) || bullet.owner != Main.myPlayer)
            {
                return;
            }

            ShotFx.Cone(bullet.Center, bullet.velocity, new Color(150, 116, 214), 12, 7f, 0.3f, 18);

            if (target.life <= 0)
            {
                player.GetModPlayer<GunMovePlayer>().StayHidden();
            }
        }

        public override GunFamily Family => GunFamily.Pistol;

        public override void SetDefaults()
        {
            SetGunDefaults(56, 14, ItemRarityID.Pink, shootSpeed: 15f, knockBack: 2.5f);
            Item.width = 64;
            Item.height = 34;
        }

        public override void OnWeakPoint(Player player, NPC target, WeakVerb verb)
        {
            var skill = player.GetModPlayer<SkillPlayer>();

            if (!skill.CanUseSkill())
            {
                skill.SetCooldown(System.Math.Max(0, skill.SkillCooldown - DeadEyeRefund));
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<MythrilRipper>(1)
                .AddIngredient(ItemID.HallowedBar, 8)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
