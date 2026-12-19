using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Prototype-01's Mage form drops it (D-070, 2026-12-18; the owner chose it, "el crown shard"): a
    // shard of the Vessel of the Tome's broken crown, for ANY Mage -- Infinity, Cursed and
    // Elementalist alike. Its trick is the boss's own lesson, answering a blow, the Mage's way: when
    // you are hit, for 3 seconds your spells cost half the mana (CrownShardPlayer), so you can answer
    // at once instead of running dry. No recipe: it drops, one for every player, when the 01 fought as
    // a Mage (PrototypeFormDropCondition). Pre-Hardmode, between Skeletron and the Wall of Flesh, like
    // the Warrior's Chainbound Pauldron (+6% of its class's damage and a little more).
    public class CrownShard : MageAccessory
    {
        public const float MagicDamage = 0.06f;
        public const float MagicCrit = 4f;

        public override string Texture => "ETERNIA/Content/Items/Accessories/CrownShard";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.LightRed, 200);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Magic) += MagicDamage;
            player.GetCritChance(DamageClass.Magic) += MagicCrit;
            player.GetModPlayer<CrownShardPlayer>().Worn = true;
        }
    }
}
