using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // The best pre-Hardmode whip. Sets tagged foes ablaze -- take it into the Wall of Flesh.
    //
    // RING OF FIRE (D-077, 2026-12-23): a click is a lash, like any whip. The button held after it, the
    // whip goes round over your head instead of lashing again (MoltenRing): a wall of fire that burns
    // what comes near and grows until it is let go -- and if it had time to grow, it leaves as one long
    // lash that sets the ground alight (MoltenWhipProjectile, MoltenLashFire). The round trip deals a
    // whip's damage a second (tests/WeaponMovesSourceSmokeTest.ps1): the ring keeps them off, the end pays.
    public class MoltenLash : SummonerWhip
    {
        protected override int WhipProjectile =>
            ModContent.ProjectileType<MoltenWhipProjectile>();

        public override void SetDefaults()
        {
            SetWhipDefaults(40, 24, ItemRarityID.LightRed, knockBack: 4f);
            Item.width = 40;
            Item.height = 40;
            Item.channel = true;        // held, it goes round
        }

        // The button was let go since the last lash (its owner's client).
        private bool letGo = true;

        public override void HoldItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer && !player.controlUseItem)
            {
                letGo = true;
            }
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (letGo)
            {
                letGo = false;
                return true;
            }

            Projectile.NewProjectile(source, player.MountedCenter, velocity, ModContent.ProjectileType<MoltenRing>(),
                damage, knockback, player.whoAmI);
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HellstoneBar, 14)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
