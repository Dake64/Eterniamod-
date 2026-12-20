using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Prototype-01's Summoner form drops it (D-070, 2026-12-19; the owner chose it, "el garfio del
    // latigo"): the bone hook at the end of the Vessel of the Whip's chain, for ANY Summoner. Its trick
    // is the boss's own lesson, answering a blow, the Summoner's way, with the boss's spur: when you
    // are hit, your summons -- minions, sentries and whips -- deal 50% more for 3 seconds
    // (WhipclawPlayer). No recipe: it drops, one for every player, when the 01 fought as a Summoner
    // (PrototypeFormDropCondition). Pre-Hardmode, between Skeletron and the Wall of Flesh, like the
    // other forms' pieces (+6% of its class's damage; summons have no crit to add).
    public class Whipclaw : SummonerAccessory
    {
        public const float SummonDamage = 0.06f;

        public override string Texture => "ETERNIA/Content/Items/Accessories/Whipclaw";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.LightRed, 200);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Summon) += SummonDamage;
            player.GetModPlayer<WhipclawPlayer>().Worn = true;
        }
    }
}
