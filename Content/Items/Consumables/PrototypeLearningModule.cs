using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Consumables
{
    // Prototype-01's other drop: a permanent, ONCE-per-character upgrade in the Life Crystal /
    // Demon Heart mould. Owner, 2026-09-13: "que el Prototype-01 soltara un item consumible que
    // te haga ganar un 5% mas de exp y solo se pueda consumir una vez".
    //
    // The machine learned by fighting you; absorbing its learning module teaches you to learn
    // faster. The bonus is applied where EXP is received (EterniaLevelPlayer.AddExperience), so
    // it counts in singleplayer and for the EXP packet a server sends the killer alike. A second
    // copy cannot be used (CanUseItem) and says so in its tooltip; it still sells.
    public class PrototypeLearningModule : ModItem
    {
        public const string UpgradeKey = "PrototypeLearningModule";
        public const int ExpBonusPercent = 5;

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(gold: 1);

            // Held up over the head, like every permanent upgrade the player already knows.
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useTurn = true;
            Item.consumable = true;
            Item.UseSound = SoundID.Item4;
        }

        // Once per character: the second copy is inert, not wasted.
        public override bool CanUseItem(Player player) =>
            !player.GetModPlayer<EterniaLevelPlayer>().HasPermanentUpgrade(UpgradeKey);

        public override bool? UseItem(Player player)
        {
            // The ledger lives with the character; only its own client writes it.
            if (player.whoAmI != Main.myPlayer)
            {
                return true;
            }

            var levels = player.GetModPlayer<EterniaLevelPlayer>();

            if (!levels.TryTakePermanentUpgrade(UpgradeKey, ExpBonusPercent))
            {
                return false;
            }

            CombatText.NewText(
                player.getRect(),
                new Color(96, 224, 255),
                $"+{ExpBonusPercent}% EXP",
                true);

            SoundEngine.PlaySound(SoundID.Item29, player.position);

            for (int i = 0; i < 24; i++)
            {
                Dust d = Dust.NewDustDirect(
                    player.position, player.width, player.height,
                    DustID.Electric, Scale: 1.1f);
                d.velocity *= 1.6f;
                d.noGravity = true;
            }

            return true;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (!Main.LocalPlayer.GetModPlayer<EterniaLevelPlayer>().HasPermanentUpgrade(UpgradeKey))
            {
                return;
            }

            tooltips.Add(new TooltipLine(Mod, "EterniaAlreadyLearned", "Already absorbed: one per character")
            {
                OverrideColor = Color.Gray,
            });
        }
    }
}
