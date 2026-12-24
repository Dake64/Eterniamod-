using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{    // PISTOL, after the mechanical bosses (hallowed bars and Souls of Night). A silenced pistol for the
    // patient: every bullet of it that does a weak point's verb gives Dead Eye back a second. 0.92x
    // the Megashark (GunDps).
    public class Suppressor : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(11f, 19f);

        public override Vector2 HeldMuzzle => new Vector2(56f, 9f);

        public override float HeldRecoil => 0.2f;

        public override float HeldKickback => 3.0f;

        // Its own round (D-065); it keeps the ammo's effect: the ammo's bullet wears it.
        public override int Round => ModContent.ProjectileType<SuppressorRound>();

        public const int DeadEyeRefund = 60;

        public override GunFamily Family => GunFamily.Pistol;

        public override void SetDefaults()
        {
            SetGunDefaults(56, 14, ItemRarityID.Pink, shootSpeed: 15f, knockBack: 2.5f);
            Item.width = 56;
            Item.height = 26;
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
                .AddIngredient(ItemID.HallowedBar, 10)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}