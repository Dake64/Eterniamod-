using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Souls;
using Eternia.Content.UI;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // THE TAMER'S WHISTLE (D-053): one item calls your tamed creatures, every summon the taming
    // gives you. Blowing it sends home the ones out and calls your PACK -- the leader first, then
    // the rest newest first -- as many as your minion slots hold (small 0.5, normal 1, large 2).
    // Right-click opens the Stable (step 2), where the pack and its leader are chosen. Handed over
    // with your first tame; a spare is carved from wood.
    public class TamerWhistle : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.noMelee = true;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 10);
            Item.UseSound = SoundID.Item44 with { Pitch = 0.5f };
        }

        public override bool AltFunctionUse(Player player) => true;

        // A Summoner's call. Anyone else blows it and nothing answers. Right-click: the Stable.
        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                if (player.whoAmI == Main.myPlayer && StableUI.Available(player))
                {
                    EterniaHubUI.Open(EterniaUI.MajorPanel.Stable);
                }

                return false;
            }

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
