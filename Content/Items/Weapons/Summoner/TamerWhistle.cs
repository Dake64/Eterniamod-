using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Summoner.SummonMoves;
using Eternia.Content.Souls;
using Eternia.Content.UI;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // THE TAMER'S WHISTLE (D-053): one item calls your tamed creatures, every summon the taming
    // gives you. Blowing it sends home the ones out and calls your PACK -- the leader first, then
    // the rest newest first -- as many as your minion slots hold (small 0.5, normal 1, large 2).
    // Right-click opens the Stable (step 2), where the pack and its leader are chosen. Handed over
    // with your first tame; a spare is carved from wood.
    // TWO WHISTLES (D-077, 2026-12-25; a shepherd's): a short one calls the pack. A long one -- hold the button -- brings
    // the ones that are out back to your side at once, wherever they are, and nothing hurts them there for a moment
    // (SummonMoves.WhistleBreath, WhistleHeel).
    public class TamerWhistle : ModItem
    {
        // Held this long it is the long one; for HeelTicks they stay by you unharmed, and not again until HeelRest after.
        public const int LongTicks = 26;
        public const int HeelTicks = 180;
        public const int HeelRest = 720;

        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 40;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.noMelee = true;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 10);
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips) =>
            GunSignatures.AddLines(Mod, tooltips, SummonGestures.LeftOf(Name), SummonGestures.RightOf(Name));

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
            if (player.whoAmI == Main.myPlayer && StaffSpell.Find<WhistleBreath>(player) == null)
            {
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.MountedCenter, Vector2.Zero, ModContent.ProjectileType<WhistleBreath>(), 0, 0f, player.whoAmI);
            }

            return true;
        }

        // What each whistle does, once the breath is out (on its player's client).
        public static void Blow(Player player, IEntitySource source, bool longOne)
        {
            BeastTamingPlayer taming = player.GetModPlayer<BeastTamingPlayer>();

            if (!longOne)
            {
                taming.CallPack(source);
            }
            else if (taming.HeelReady())
            {
                Projectile.NewProjectile(source, player.Center, Vector2.Zero, ModContent.ProjectileType<WhistleHeel>(), 0, 0f, player.whoAmI);
            }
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
