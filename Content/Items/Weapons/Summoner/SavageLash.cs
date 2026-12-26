using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // Post-Plantera Beast Tamer whip. Long reach, brutal tag, bleeding and poison.
    // 
    // THE COIL (D-077, 2026-12-25; Kurama, Yu Yu Hakusho): keep the button down as it strikes and the lash stays wound round the
    // foe (WhipMoves.SavageCoil). It tightens SqueezesPerUse times a use, FirstSqueeze of the lash and SqueezeMore each
    // time, up to LastSqueeze. Let go, and it is torn off for RipShare.
    public class SavageLash : SummonerWhip
    {
        public const int SqueezesPerUse = 2;
        public const float FirstSqueeze = 0.5f;
        public const float SqueezeMore = 0.05f;
        public const float LastSqueeze = 0.7f;
        public const float RipShare = 0.6f;
        public const float CoilReach = 480f;

        protected override int WhipProjectile =>
            ModContent.ProjectileType<SavageWhipProjectile>();

        public override void SetDefaults()
        {
            // Step 8 (tests/BeastDpsSourceSmokeTest.ps1): a combat whip hits at 0.85x-1x the vanilla
            // whip of its stage -- here the Dark Harvest (100 every 27 ticks, the Pumpkin Moon). Until
            // 2026-12-08 it was chlorophyte alone, which comes after the mechanical bosses, so at 84 it
            // ran 1.94x the Durendal it stood beside: the Ectoplasm makes it what it says, post-Plantera.
            SetWhipDefaults(80, 22, ItemRarityID.Lime, knockBack: 4.5f);
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<FeralLash>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 12)
                .AddIngredient(ItemID.Ectoplasm, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
