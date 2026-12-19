using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Prototype-01's Ranger form drops it (D-070, 2026-12-18; the owner chose it, "el chainstring"): a
    // length of the Vessel of the Bow's string -- its chain of light -- for ANY Ranger: Archer,
    // Gunslinger and Energy Gunner alike. Its trick is the boss's own lesson, answering a blow, the
    // Ranger's way, with the boss's marked shot: when you are hit, your next shot within 3 seconds
    // deals 50% more damage, and an arrow or a bullet pierces every foe (ChainstringPlayer,
    // ChainstringGlobalProjectile). No recipe: it drops, one for every player, when the 01 fought as
    // a Ranger (PrototypeFormDropCondition). Pre-Hardmode, between Skeletron and the Wall of Flesh,
    // like the Warrior's Chainbound Pauldron and the Mage's Crown Shard (+6% of its class's damage
    // and a little more).
    public class Chainstring : RangerAccessory
    {
        public const float RangedDamage = 0.06f;
        public const float RangedCrit = 4f;

        public override string Texture => "ETERNIA/Content/Items/Accessories/Chainstring";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.LightRed, 200);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Ranged) += RangedDamage;
            player.GetCritChance(DamageClass.Ranged) += RangedCrit;
            player.GetModPlayer<ChainstringPlayer>().Worn = true;
        }
    }
}
