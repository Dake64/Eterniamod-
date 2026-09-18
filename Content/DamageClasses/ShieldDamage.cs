using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.DamageClasses
{
    // The shields' own damage class (2026-09-18). Owner: "me pongo armadura pero no veo que el
    // numero del dano cambie" -- the aura's scaling with Defense used to be applied inside the
    // aura at pulse time, so the number on the weapon never moved. Now the aura's damage is a
    // STAT of this class: the tree, the accessories, the sets, the Escudero's quarter and the
    // Defense scaling all go into Player.GetDamage<ShieldDamage>() (GuardianPlayer.
    // PostUpdateEquips), the item is of this class, and the number on the weapon climbs the
    // moment you put armour on -- the way the Combo's damage became a melee stat for the fists.
    //
    // It inherits every Generic modifier (the Power stat, "all damage" bonuses), like the real
    // classes do, and nothing from any class: a shield is still no class's weapon (SoulRules
    // treats it as neutral by name, so any Soul can raise one). No crit and no speed line on the
    // tooltip: the aura cannot crit, and "speed" means nothing for a channelled ring.
    public class ShieldDamage : DamageClass
    {
        public override StatInheritanceData GetModifierInheritance(DamageClass damageClass) =>
            damageClass == Generic ? StatInheritanceData.Full : StatInheritanceData.None;

        public override bool GetEffectInheritance(DamageClass damageClass) => false;

        public override bool UseStandardCritCalcs => false;

        public override bool ShowStatTooltipLine(Player player, string lineName) =>
            lineName != "CritChance" && lineName != "Speed";
    }
}
