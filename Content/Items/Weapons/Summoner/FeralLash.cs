using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // Post-mechs Beast Tamer whip. Heavier tag, longer reach, and it leaves foes bleeding.
    // 
    // TWO WHIPS (D-077, 2026-12-25; God of War): one in each hand, the second the mirror of the first (ai[1] = 1). Each deals
    // EachShare; a foe both of them strike is cut where they cross, for CrossShare more (WhipMoves.FeralCross).
    public class FeralLash : SummonerWhip
    {
        public const float EachShare = 0.5f;
        public const float CrossShare = 0.35f;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int hand = 0; hand < 2; hand++)
            {
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0f, hand);
            }

            return false;
        }

        protected override int WhipProjectile =>
            ModContent.ProjectileType<FeralWhipProjectile>();

        public override void SetDefaults()
        {
            // Step 8 (tests/BeastDpsSourceSmokeTest.ps1): a combat whip hits at 0.85x-1x the vanilla
            // whip of its stage -- here Durendal (55 every 28 ticks), the Hallowed Bar's. It was 68,
            // 1.44x Durendal.
            SetWhipDefaults(45, 24, ItemRarityID.Pink, knockBack: 4f);
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<BloodfangWhip>(1)
                .AddIngredient(ItemID.HallowedBar, 10)
                .AddIngredient(ItemID.SoulofMight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
