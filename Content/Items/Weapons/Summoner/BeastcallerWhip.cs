using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Taming;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // The Beast Tamer's first Hardmode whip and its second TAMER whip (D-053 step 3): it tags foes
    // for the pack, points your creatures at the target and heals the ones it passes over
    // (TamingRules.BeastcallerHeal).
    // 
    // ORDERS (D-077, 2026-12-25; Pokemon): where you crack it is the order. Up, your creatures jump and fall on the foe
    // (DiveShare each, and round it); ahead, they charge through it (ChargeShare each); down, they come back and stand
    // round you, biting what comes near and taking CoverShare of every blow for you (WhipMoves.PackGuard).
    public class BeastcallerWhip : SummonerWhip
    {
        public const int MostCreatures = 4;
        public const float OrderReach = 900f;
        public const float DiveShare = 0.18f;
        public const float ChargeShare = 0.15f;
        public const float GuardShare = 0.15f;
        public const int GuardTicks = 180;
        public const float CoverShare = 0.12f;

        protected override int WhipProjectile =>
            ModContent.ProjectileType<BeastcallerWhipProjectile>();

        // "{0}%" in the tooltip is the heal, read from TamingRules (D-040: one place for a number).
        public override LocalizedText Tooltip =>
            base.Tooltip.WithFormatArgs(TamingRules.WhipHealPercent(Type));

        public override void SetDefaults()
        {
            // Step 8 (tests/BeastDpsSourceSmokeTest.ps1): a tamer whip hits at 0.70x-0.85x the vanilla
            // whip of its stage -- here the Cool Whip (45 every 30 ticks), Mythril's rung. It was 52,
            // 1.33x the Cool Whip and past the Durendal of the next stage, for a whip that heals.
            SetWhipDefaults(32, 26, ItemRarityID.LightPurple);
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<LeatherLash>(1)
                .AddIngredient(ItemID.BoneWhip, 1)
                .AddRecipeGroup("EterniaMythril", 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
