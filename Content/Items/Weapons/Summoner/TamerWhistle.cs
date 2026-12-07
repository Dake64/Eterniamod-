using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Souls;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // THE TAMER'S WHISTLE (D-053): one item calls your tamed creatures, every summon the taming
    // gives you. Blowing it sends home the ones out and calls your Stable, newest first, as many
    // as your minion slots hold (small 0.5, normal 1, large 2). Handed over with your first tame;
    // a spare is carved from wood. The Stable (step 2) will let you choose who answers.
    public class TamerWhistle : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 24;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.noMelee = true;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 10);
            Item.UseSound = SoundID.Item44 with { Pitch = 0.5f };
        }

        // A Summoner's call. Anyone else blows it and nothing answers.
        public override bool CanUseItem(Player player)
        {
            var soul = player.GetModPlayer<EterniaPlayer>();

            if (!soul.HasClassSoulNow || soul.ActiveSoul != SoulId.Summoner)
            {
                player.GetModPlayer<BeastTamingPlayer>().Hint(player.Hitbox, "only a Summoner is answered");
                return false;
            }

            if (player.GetModPlayer<BeastTamingPlayer>().StableCount == 0)
            {
                player.GetModPlayer<BeastTamingPlayer>().Hint(player.Hitbox, "no tamed creatures yet");
                return false;
            }

            return true;
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                player.GetModPlayer<BeastTamingPlayer>().CallPack(player.GetSource_ItemUse(Item));
            }

            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup(RecipeGroupID.Wood, 8)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
