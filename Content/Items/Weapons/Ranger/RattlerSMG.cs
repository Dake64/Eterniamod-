using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Ranger
{    // SUPPRESSION, before the first bosses (iron and gel). A sticky little hose: one bullet in five
    // poisons what it hits. 0.92x the Minishark (GunDps; the poison is a status, not counted).
    public class RattlerSMG : GunnerGun
    {
        public const int PoisonOneIn = 5;
        public const int PoisonTicks = 180;

        protected override float SpreadDegrees => 5f;

        public override GunFamily Family => GunFamily.Suppression;

        public override void SetDefaults() =>
            SetGunDefaults(5, 8, ItemRarityID.Blue, shootSpeed: 12f, knockBack: 1f);

        public override void OnBulletHit(Projectile bullet, NPC target, Player player, NPC.HitInfo hit, int damageDone)
        {
            if (Main.rand.NextBool(PoisonOneIn))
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