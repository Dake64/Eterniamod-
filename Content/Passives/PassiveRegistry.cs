using System.Collections.Generic;

using Eternia.Content.Progression;
using Eternia.Content.Souls;

namespace Eternia.Content.Passives
{
    public static class PassiveRegistry
    {
        public static List<PassiveNode> GetPassivesForSoul(SoulId soul)
        {
            return soul switch
            {
                SoulId.Warrior => WarriorPassives,
                SoulId.Mage => MagePassives,
                SoulId.Ranger => RangerPassives,
                SoulId.Summoner => SummonerPassives,
                _ => null
            };
        }

        public static bool IsPassiveAllowedForSoul(
            SoulId soul,
            PassiveNode passive)
        {
            if (passive == null)
            {
                return false;
            }

            return IsPassiveAllowedForSoul(
                soul,
                passive.Name);
        }

        public static bool IsPassiveAllowedForSoul(
            SoulId soul,
            string passiveName)
        {
            List<PassiveNode> passives =
                GetPassivesForSoul(soul);

            if (passives == null)
            {
                return false;
            }

            // A node of a branch whose subclass is still being built is closed (D-061).
            return passives.Exists(
                node => node.Name == passiveName &&
                    ClassPromotionRules.IsAffinityOpen(node.AffinityType));
        }

        // =====================================================
        // DIAMOND-LATTICE STRUCTURE
        // =====================================================
        // The tree is non-linear. Within a branch, tiers alternate 1 node, then 2
        // nodes, and so on. A node's prerequisites are ALL nodes in the previous
        // tier, so the node after a 2-node tier requires BOTH of them (a merge/gate)
        // -- you must unlock two together to reach the next one.

        public static List<List<PassiveNode>> BuildTiers(
            List<PassiveNode> branch)
        {
            // A branch with an explicit shape (the Elementalist's fan: Flux, then one chain
            // per element side by side, then the merge) is laid out by its own Tier values,
            // in list order within a tier.
            if (branch.Count > 0 && branch[0].HasExplicitShape)
            {
                var explicitTiers = new SortedDictionary<int, List<PassiveNode>>();

                foreach (PassiveNode node in branch)
                {
                    int ring = node.HasExplicitShape ? node.Tier : int.MaxValue;

                    if (!explicitTiers.TryGetValue(ring, out List<PassiveNode> nodes))
                    {
                        nodes = new List<PassiveNode>();
                        explicitTiers[ring] = nodes;
                    }

                    nodes.Add(node);
                }

                return new List<List<PassiveNode>>(explicitTiers.Values);
            }

            int style =
                branch.Count > 0 ? BranchStyle(branch[0].AffinityType) : 0;

            var tiers = new List<List<PassiveNode>>();

            int index = 0;
            int tier = 0;

            while (index < branch.Count)
            {
                int size = TierSize(style, tier);

                var group = new List<PassiveNode>();

                for (int j = 0; j < size && index < branch.Count; j++)
                {
                    group.Add(branch[index]);
                    index++;
                }

                tiers.Add(group);
                tier++;
            }

            return tiers;
        }

        // Each branch gets a deterministic shape so they don't all look identical:
        // some are diamond ladders, some straight lines, some diamond early / late.
        private static int BranchStyle(string affinityType)
        {
            int sum = 0;

            foreach (char c in affinityType)
            {
                sum += c;
            }

            return sum % 4;
        }

        // Tier size (1 or 2 nodes). A 2-node tier is always followed by a 1-node
        // tier, so every split merges back cleanly (no messy cross-links).
        private static int TierSize(int style, int tier)
        {
            // A periodic wide GATE: an isolated 3-node tier (split from one, merged
            // into one) whose successor requires ALL THREE -- so some nodes need
            // three prerequisites. Kept isolated so the shapes stay readable.
            int phase = tier % 6;

            if (phase == 4)
            {
                return 3;
            }

            if (phase == 3 || phase == 5)
            {
                return 1;
            }

            // Otherwise the branch's style decides. A 2-node tier is always followed
            // by a 1-node tier so every split merges cleanly; no style is a plain
            // straight line -- every branch gets diamonds on a different beat.
            switch (style)
            {
                case 0:
                    // Diamond ladder: split every other tier.
                    return tier % 2 == 0 ? 1 : 2;
                case 1:
                    // Diamonds starting one tier later.
                    return tier >= 2 && tier % 2 == 0 ? 2 : 1;
                case 2:
                    // Diamonds spaced out (every third tier).
                    return tier % 3 == 1 ? 2 : 1;
                default:
                    // Diamonds spaced out on a different beat.
                    return tier % 3 == 2 ? 2 : 1;
            }
        }

        public static List<PassiveNode> GetBranch(
            SoulId soul,
            string affinityType)
        {
            List<PassiveNode> all = GetPassivesForSoul(soul);

            if (all == null)
            {
                return new List<PassiveNode>();
            }

            return all.FindAll(node => node.AffinityType == affinityType);
        }

        public static List<string> GetPrerequisites(
            SoulId soul,
            PassiveNode node)
        {
            if (node == null)
            {
                return new List<string>();
            }

            // An explicit shape names its own prerequisites (a chain's previous node, or
            // the whole fan for a merge).
            if (node.Requires != null)
            {
                return new List<string>(node.Requires);
            }

            List<List<PassiveNode>> tiers =
                BuildTiers(GetBranch(soul, node.AffinityType));

            for (int t = 0; t < tiers.Count; t++)
            {
                if (tiers[t].Exists(n => n.Name == node.Name))
                {
                    if (t == 0)
                    {
                        return new List<string>();
                    }

                    return tiers[t - 1].ConvertAll(n => n.Name);
                }
            }

            return new List<string>();
        }

        public static List<PassiveNode> WarriorPassives =
new List<PassiveNode>()
{
    // =================================================
    // SWORD
    // =================================================

    new PassiveNode(
        "Sword Mastery",
        "+5% melee damage",
        1,
        "Bleed",
        3,
        "",
        80,
        120
    ),

    new PassiveNode(
        "Blood Flow",
        "+3 melee armor pen, +2s bleed duration",
        1,
        "Bleed",
        4,
        "Sword Mastery",
        80,
        230
    ),

    new PassiveNode(
        "Execution",
        "+15% damage vs bleeding enemies",
        2,
        "Bleed",
        5,
        "Blood Flow",
        80,
        340
    ),

    new PassiveNode(
        "Hemorrhage",
        "+8% melee damage",
        2,
        "Bleed",
        6,
        "Execution",
        80,
        450
    ),

    new PassiveNode(
        "Crimson Reaper",
        "+10% melee crit",
        3,
        "Bleed",
        7,
        "Hemorrhage",
        80,
        560
    ),

    new PassiveNode(
        "Rupture",
        "+5 bleed damage",
        3,
        "Bleed",
        8,
        "Crimson Reaper",
        80,
        670
    ),

    new PassiveNode(
        "Hemoplague",
        "+2s bleed duration",
        3,
        "Bleed",
        9,
        "Rupture",
        80,
        780
    ),

    new PassiveNode(
        "Exsanguinate",
        "+25% damage vs bleeding enemies",
        4,
        "Bleed",
        10,
        "Hemoplague",
        80,
        890
    ),

    new PassiveNode(
        "Bloodthirst",
        "Heal when you strike bleeding foes",
        4,
        "Bleed",
        11,
        "Exsanguinate",
        80,
        1000
    ),

    // The deep end of the branch finally pays into CRIMSON TRAIL itself. Every node above
    // this point is generic melee/bleed power: the Swordsman's signature resource had no
    // passive support at all in its own tree, which is what these three fix.

    new PassiveNode(
        "Blood Tithe",
        "+2 Crimson Trail per bleeding hit",
        4,
        "Bleed",
        12,
        "Bloodthirst",
        80,
        1110
    ),

    new PassiveNode(
        "Open Veins",
        "Standing bleed income counts 2 more enemies",
        4,
        "Bleed",
        13,
        "Blood Tithe",
        80,
        1220
    ),

    new PassiveNode(
        "Merciless",
        "Crimson Execution costs 10 less",
        5,
        "Bleed",
        14,
        "Open Veins",
        80,
        1330
    ),
    // The back of the branch used to be five generated "path" nodes (Bleed Adept, Focus...)
    // at 1 point for +2 affinity each. The owner (2026-09-13): the ladder went "de menos a
    // mas" and then everything after Merciless cost 1 -- and they were affinity with no
    // behaviour. These seven are real Swordsman nodes, each read by code, and the cost keeps
    // climbing (5, 5, 5, 6, 6, 6, 7) so the keystone stays the summit. The Bleed branch now
    // has 19 hand nodes: PadBranchesTo adds no filler to it.
    new PassiveNode(
        "Arterial Strike",
        "Crimson Execution hits 30% harder",
        5,
        "Bleed",
        3,
        "Merciless",
        80,
        1440
    ),
    new PassiveNode(
        "Clean Cut",
        "Your bleeding slash flies 25% farther",
        5,
        "Bleed",
        3,
        "Arterial Strike",
        80,
        1550
    ),
    new PassiveNode(
        "Executioner's Eye",
        "Critical hits against bleeding foes deal 20% more",
        5,
        "Bleed",
        3,
        "Clean Cut",
        80,
        1660
    ),
    new PassiveNode(
        "Bloodrush",
        "+10% movement speed and +5% melee speed while a foe bleeds from your wound",
        6,
        "Bleed",
        3,
        "Executioner's Eye",
        80,
        1770
    ),
    new PassiveNode(
        "Blood Debt",
        "Crimson Execution refunds 10 Trail when it kills",
        6,
        "Bleed",
        3,
        "Bloodrush",
        80,
        1880
    ),
    new PassiveNode(
        "Wide Cut",
        "Crimson Execution reaches 4 tiles further",
        6,
        "Bleed",
        3,
        "Blood Debt",
        80,
        1990
    ),
    new PassiveNode(
        "Deathmark",
        "Foes that survive your Crimson Execution take 15% more damage from you for 5 seconds",
        7,
        "Bleed",
        4,
        "Wide Cut",
        80,
        2100
    ),

    // =================================================
    // FIGHTER
    // =================================================

    new PassiveNode(
        "Combo Instinct",
        "Each Combo point: +1% melee damage",
        1,
        "Combo",
        3,
        "",
        300,
        120
    ),

    new PassiveNode(
        "Adrenaline Rush",
        "+1.5s to the Combo window",
        1,
        "Combo",
        4,
        "Combo Instinct",
        300,
        230
    ),

    new PassiveNode(
        "Limit Breaker",
        "Each Combo point: +1% melee damage",
        2,
        "Combo",
        5,
        "Adrenaline Rush",
        300,
        340
    ),

    new PassiveNode(
        "Flow State",
        "Each Combo point: +0.6% attack speed",
        2,
        "Combo",
        6,
        "Limit Breaker",
        300,
        450
    ),

    new PassiveNode(
        "Perfect Rhythm",
        "Each Combo point: +0.5% move speed",
        3,
        "Combo",
        7,
        "Flow State",
        300,
        560
    ),

    new PassiveNode(
        "Rapid Blows",
        "Crit & point-blank hits build +1 Combo",
        3,
        "Combo",
        8,
        "Perfect Rhythm",
        300,
        670
    ),

    new PassiveNode(
        "Unbroken Chain",
        "+10 to your max Combo",
        3,
        "Combo",
        9,
        "Rapid Blows",
        300,
        780
    ),

    new PassiveNode(
        "Thousand Cuts",
        "Keep your Combo when you take damage",
        4,
        "Combo",
        10,
        "Unbroken Chain",
        300,
        890
    ),
    // The Fighter pass (2026-09-13), the same treatment the Bleed branch got: the eleven
    // generated path nodes after Thousand Cuts become real Peleador nodes, each read by code,
    // and the cost keeps climbing (4, 4, 5, 5, 5, 6, 6, 6, 6, 7, 7) so the keystone stays the
    // summit.
    //
    // 2026-09-17, after the Gates (owner: "en el arbol de la pasiva se puedan extender esos
    // buffos"): the branch stays eleven deep -- twenty nodes a branch is the tree's shape --
    // so the gate nodes take the places that the Gates had made weak. The two Gancho nodes
    // fold into one (the Gancho is the opening blow now, not the prize). Haymaker goes: it
    // rewarded HOLDING the chain at its peak, with the keystone's own trigger and number,
    // while a gate asks you to SPEND it. Sure Footing's hit clause was dead -- Thousand Cuts,
    // which it requires, keeps the whole chain first -- and becomes the drain node the readout
    // promised. Open Stance and Inner Gate pull the gate hooks the armour already had.
    new PassiveNode(
        "Counterpunch",
        "The first punch after you take a hit builds +3 Combo",
        4,
        "Combo",
        3,
        "Thousand Cuts",
        300,
        1000
    ),
    new PassiveNode(
        "Follow-Through",
        "The Gancho flies 50% further and dazes the foe it launches for 2 seconds (bosses excepted)",
        4,
        "Combo",
        3,
        "Counterpunch",
        300,
        1110
    ),
    new PassiveNode(
        "Second Wind",
        "Opening a gate heals 1% of your max life per 10 Combo spent (up to 5%)",
        5,
        "Combo",
        3,
        "Follow-Through",
        300,
        1220
    ),
    new PassiveNode(
        "Sure Footing",
        "+1s to the Combo window, and the window bleeds out 30% slower when you stop hitting",
        5,
        "Combo",
        3,
        "Second Wind",
        300,
        1330
    ),
    new PassiveNode(
        "Open Stance",
        "Your gates stay open 25% longer",
        5,
        "Combo",
        3,
        "Sure Footing",
        300,
        1440
    ),
    new PassiveNode(
        "Relentless",
        "Opening a gate keeps 10 Combo instead of spending it all",
        6,
        "Combo",
        4,
        "Open Stance",
        300,
        1550
    ),
    new PassiveNode(
        "Rope-a-Dope",
        "+8% damage reduction while above half Combo",
        6,
        "Combo",
        3,
        "Relentless",
        300,
        1660
    ),
    new PassiveNode(
        "One-Two",
        "Every third punch in a row on the same foe builds +1 Combo",
        6,
        "Combo",
        3,
        "Rope-a-Dope",
        300,
        1770
    ),
    new PassiveNode(
        "Inner Gate",
        "Your gates are 25% stronger",
        6,
        "Combo",
        4,
        "One-Two",
        300,
        1880
    ),
    new PassiveNode(
        "Bare-Knuckle",
        "Point-blank punches build +1 more Combo",
        7,
        "Combo",
        4,
        "Inner Gate",
        300,
        1990
    ),
    new PassiveNode(
        "Ring General",
        "The rest between gates is two seconds shorter",
        7,
        "Combo",
        4,
        "Bare-Knuckle",
        300,
        2100
    ),

    // =================================================
    // GUARDIAN
    // =================================================

    new PassiveNode(
        "Shield Training",
        "+2 defense - Escudero: +20% Shield Aura radius",
        1,
        "Defense",
        3,
        "",
        520,
        120
    ),

    new PassiveNode(
        "Iron Wall",
        "+4 defense - Escudero: +10% Shield Aura damage and +30% radius",
        1,
        "Defense",
        4,
        "Shield Training",
        520,
        230
    ),

    new PassiveNode(
        "Fortress Body",
        "+6% damage reduction - Escudero: +15% Shield Aura damage and +10% radius",
        2,
        "Defense",
        5,
        "Iron Wall",
        520,
        340
    ),

    new PassiveNode(
        "Bulwark",
        "+5 defense - Escudero: +10% Shield Aura radius",
        2,
        "Defense",
        6,
        "Fortress Body",
        520,
        450
    ),

    new PassiveNode(
        "Unbreakable",
        "+5% damage reduction - Escudero: Shield Aura pulses 15% faster and reaches 10% further",
        3,
        "Defense",
        7,
        "Bulwark",
        520,
        560
    ),

    new PassiveNode(
        "Aegis",
        "+5 defense - Escudero: +20% Shield Aura damage and +15% radius",
        3,
        "Defense",
        8,
        "Unbreakable",
        520,
        670
    ),

    new PassiveNode(
        "Stonewall",
        "+4% damage reduction - Escudero: Shield Aura pulses 15% faster and reaches 10% further",
        3,
        "Defense",
        9,
        "Aegis",
        520,
        780
    ),

    new PassiveNode(
        "Last Bastion",
        "+20 max life - Escudero: Shield Aura also heals you each pulse and reaches 10% further",
        4,
        "Defense",
        10,
        "Stonewall",
        520,
        890
    ),
    // --- The deep Defense chain (2026-09-18): the Escudero's Guard, Bastion, Retaliation and
    // reflect, one hook each (GuardianPlayer / GuardianSkillPlayer). Nothing here repeats what
    // the armour sets or the shield accessories give (aura damage / radius / pulse pace, the
    // stance's length by percent): a node changes HOW the wall works.
    new PassiveNode(
        "Shield Wall",
        "Escudero: Guard builds 25% faster; the aura reaches 10% further",
        4,
        "Defense",
        3,
        "Last Bastion",
        520,
        1000
    ),
    new PassiveNode(
        "Held Ground",
        "Escudero: the Bastion holds 1 s longer; the aura reaches 10% further",
        4,
        "Defense",
        3,
        "Shield Wall",
        520,
        1110
    ),
    new PassiveNode(
        "Riposte",
        "Escudero: the reflect reaches half again as far, the aura 10% further",
        5,
        "Defense",
        3,
        "Held Ground",
        520,
        1220
    ),
    new PassiveNode(
        "Steadfast",
        "Escudero: Guard never bleeds while the shield is down; the aura reaches 10% further",
        5,
        "Defense",
        3,
        "Riposte",
        520,
        1330
    ),
    new PassiveNode(
        "Counterweight",
        "Escudero: the Retaliation reaches 25% further and throws twice as hard; the aura reaches 10% further",
        5,
        "Defense",
        3,
        "Steadfast",
        520,
        1440
    ),
    new PassiveNode(
        "Iron Resolve",
        "Escudero: planted, you take a further 10% less; the aura reaches 10% further",
        6,
        "Defense",
        4,
        "Counterweight",
        520,
        1550
    ),
    new PassiveNode(
        "Unyielding",
        "Escudero: the Retaliation hits 20% harder; the aura reaches 10% further",
        6,
        "Defense",
        3,
        "Iron Resolve",
        520,
        1660
    ),
    new PassiveNode(
        "Aftershock",
        "Escudero: a second burst, half as strong, a second after the Retaliation; the aura reaches 10% further",
        6,
        "Defense",
        3,
        "Unyielding",
        520,
        1770
    ),
    new PassiveNode(
        "Phalanx",
        "Escudero: with the shield up you take a further 10% less; the aura reaches 10% further",
        6,
        "Defense",
        4,
        "Aftershock",
        520,
        1880
    ),
    new PassiveNode(
        "Tremor",
        "Escudero: planting the shield is a blow -- everything in the reflect's reach takes three times your defense and is thrown back; the aura reaches 10% further",
        7,
        "Defense",
        4,
        "Phalanx",
        520,
        1990
    ),
    new PassiveNode(
        "Anvil",
        "Escudero: every blow counted while planted weighs half again; the aura reaches 15% further",
        7,
        "Defense",
        4,
        "Tremor",
        520,
        2100
    ),

    // =================================================
    // YOYO
    // =================================================


    new PassiveNode(
        "Precision Flow",
        "Infinite yoyo string",
        1,
        "Precision",
        3,
        "",
        80,
        500
    ),

    new PassiveNode(
        "Taut String",
        "+8% yoyo crit",
        1,
        "Precision",
        4,
        "Precision Flow",
        80,
        610
    ),

    new PassiveNode(
        "True Strike",
        "+15% true damage",
        2,
        "Precision",
        5,
        "Taut String",
        80,
        720
    ),

    new PassiveNode(
        "Keen Edge",
        "+8% melee crit",
        2,
        "Precision",
        6,
        "True Strike",
        80,
        830
    ),

    new PassiveNode(
        "Lethal Precision",
        "+12% melee damage",
        3,
        "Precision",
        7,
        "Keen Edge",
        80,
        940
    ),

    new PassiveNode(
        "Pinpoint",
        "+8% melee crit",
        3,
        "Precision",
        8,
        "Lethal Precision",
        80,
        1050
    ),

    new PassiveNode(
        "Exploit Weakness",
        "+10% melee damage",
        3,
        "Precision",
        9,
        "Pinpoint",
        80,
        1160
    ),

    new PassiveNode(
        "Perfect Aim",
        "+5 melee armor penetration",
        4,
        "Precision",
        10,
        "Exploit Weakness",
        80,
        1270
    ),

    // =================================================
    // BERSERKER
    // =================================================

    new PassiveNode(
        "Blood Rage",
        "+12% melee below 35% HP",
        1,
        "Rage",
        3,
        "",
        300,
        500
    ),

    new PassiveNode(
        "Savage Fury",
        "+10% attack speed below 50% HP",
        1,
        "Rage",
        4,
        "Blood Rage",
        300,
        610
    ),

    new PassiveNode(
        "Last Stand",
        "+20% damage below 25% HP",
        2,
        "Rage",
        5,
        "Savage Fury",
        300,
        720
    ),

    new PassiveNode(
        "Berserk Momentum",
        "+6% melee speed",
        2,
        "Rage",
        6,
        "Last Stand",
        300,
        830
    ),

    new PassiveNode(
        "Undying Wrath",
        "+10% melee damage",
        3,
        "Rage",
        7,
        "Berserk Momentum",
        300,
        940
    ),

    new PassiveNode(
        "Bloodlust",
        "+8% melee damage",
        3,
        "Rage",
        8,
        "Undying Wrath",
        300,
        1050
    ),

    new PassiveNode(
        "Frenzy",
        "+6% melee speed",
        3,
        "Rage",
        9,
        "Bloodlust",
        300,
        1160
    ),

    new PassiveNode(
        "Reckless Assault",
        "+10% melee crit",
        4,
        "Rage",
        10,
        "Frenzy",
        300,
        1270
    ),

    // =================================================
    // STUNNER
    // =================================================

    new PassiveNode(
        "Heavy Impact",
        "+10% knockback",
        1,
        "Control",
        3,
        "",
        520,
        500
    ),

    new PassiveNode(
        "Concussion",
        "+15% stun duration",
        1,
        "Control",
        4,
        "Heavy Impact",
        520,
        610
    ),

    new PassiveNode(
        "Tyrant Smash",
        "+20% charged attack damage",
        2,
        "Control",
        5,
        "Concussion",
        520,
        720
    ),

    new PassiveNode(
        "Crushing Blows",
        "+8% melee damage",
        2,
        "Control",
        6,
        "Tyrant Smash",
        520,
        830
    ),

    new PassiveNode(
        "Overwhelming Force",
        "+2 knockback",
        3,
        "Control",
        7,
        "Crushing Blows",
        520,
        940
    ),

    new PassiveNode(
        "Stagger",
        "+2 knockback",
        3,
        "Control",
        8,
        "Overwhelming Force",
        520,
        1050
    ),

    new PassiveNode(
        "Brutal Force",
        "+8% melee damage",
        3,
        "Control",
        9,
        "Stagger",
        520,
        1160
    ),

    new PassiveNode(
        "Shockwave",
        "+4 melee armor penetration",
        4,
        "Control",
        10,
        "Brutal Force",
        520,
        1270
    )
};
        public static List<PassiveNode> RangerPassives =
          new List<PassiveNode>()
         {
    // ENERGY -- THE DISCHARGE (2026-12-05, the Energy Gunner pass, D-051). The branch is written to
    // the keystone: it was eight nodes of "+stat and a detail" about the old Temperature (cooler
    // shots, a hotter ceiling, more crit in the critical zone), eleven generated path nodes and
    // OVERCHARGED CORE, a flat trade (+22% ranged damage, -12% ranged crit) that touched nothing of
    // the class. All of them are retired and hand their points back (RetiredPassives; Overcharge,
    // whose name the Infinity branch shares, through RewrittenKeystones). Each node gives a plain
    // Ranger bonus (EterniaStatsPlayer) AND, for the Energy Gunner, one turn of the Discharge
    // (EnergyShooterPlayer.ApplyBranch reads them by name; the numbers are EnergyDischargeRules').

    new PassiveNode(
        "Heat Sink",
        "+4% ranged damage - Energy Gunner: your heat waits 1 second more before it starts to cool",
        1,
        "Energy",
        3,
        "",
        40,
        140
    ),

    new PassiveNode(
        "Capacitor",
        "+4% ranged attack speed - Energy Gunner: the Discharge is ready from 25% heat, not 30%",
        1,
        "Energy",
        4,
        "Heat Sink",
        40,
        250
    ),

    new PassiveNode(
        "Focused Lens",
        "+10% ranged crit - Energy Gunner: the Discharge's ray is a third wider",
        2,
        "Energy",
        5,
        "Capacitor",
        40,
        360
    ),

    new PassiveNode(
        "Thermal Feedback",
        "+6% ranged damage - Energy Gunner: your shots heat 15% more",
        2,
        "Energy",
        6,
        "Focused Lens",
        40,
        470
    ),

    new PassiveNode(
        "Overclock",
        "+8% ranged attack speed - Energy Gunner: the heat quickens your fire from 30%, not 40%",
        3,
        "Energy",
        7,
        "Thermal Feedback",
        40,
        580
    ),

    new PassiveNode(
        "Refractory Lining",
        "+6 defense - Energy Gunner: an overheat burns you a third less",
        3,
        "Energy",
        8,
        "Overclock",
        40,
        690
    ),

    new PassiveNode(
        "Expanded Core",
        "+5% ranged damage - Energy Gunner: +20 max heat",
        3,
        "Energy",
        9,
        "Refractory Lining",
        40,
        800
    ),

    new PassiveNode(
        "Scorch",
        "+10% ranged crit - Energy Gunner: the Discharge sets what it hits on fire for 4 seconds",
        4,
        "Energy",
        10,
        "Expanded Core",
        40,
        910
    ),

    new PassiveNode(
        "Afterglow",
        "+5% ranged damage - Energy Gunner: a Discharge leaves your heat at 15%, not 0",
        4,
        "Energy",
        10,
        "Scorch",
        40,
        1020
    ),

    new PassiveNode(
        "Long Exposure",
        "+5% ranged damage - Energy Gunner: the Discharge's ray lasts a third longer, and strikes a third more",
        4,
        "Energy",
        11,
        "Afterglow",
        40,
        1130
    ),

    new PassiveNode(
        "Chain Reaction",
        "+20 max life - Energy Gunner: every foe the Discharge kills gives you back 10% heat",
        5,
        "Energy",
        11,
        "Long Exposure",
        40,
        1240
    ),

    new PassiveNode(
        "Red Zone",
        "+4% ranged crit - Energy Gunner: the red line starts at 85%, not 90% (from Plantera)",
        5,
        "Energy",
        12,
        "Chain Reaction",
        40,
        1350
    ),

    new PassiveNode(
        "Plasma Conduits",
        "+5 ranged armor penetration - Energy Gunner: the Discharge's ray goes through walls",
        5,
        "Energy",
        12,
        "Red Zone",
        40,
        1460
    ),

    new PassiveNode(
        "Emergency Vent",
        "+20 max life - Energy Gunner: an overheat frees your weapon 25% sooner",
        6,
        "Energy",
        13,
        "Plasma Conduits",
        40,
        1570
    ),

    new PassiveNode(
        "Overload Coil",
        "+5% ranged damage - Energy Gunner: an OVERLOAD pays x1.75, not x1.5",
        6,
        "Energy",
        13,
        "Emergency Vent",
        40,
        1680
    ),

    new PassiveNode(
        "Lingering Charge",
        "+4% ranged crit - Energy Gunner: for 3 seconds after the ray, your energy shots hit 15% harder",
        6,
        "Energy",
        14,
        "Overload Coil",
        40,
        1790
    ),

    new PassiveNode(
        "Burning Ground",
        "+5% ranged damage - Energy Gunner: an OVERLOAD's burning line lasts twice as long and burns twice as hard",
        7,
        "Energy",
        14,
        "Lingering Charge",
        40,
        1900
    ),

    new PassiveNode(
        "Pressure Valve",
        "+20 max life - Energy Gunner: an overheat blasts the foes near you for a tenth of what your heat held",
        7,
        "Energy",
        15,
        "Burning Ground",
        40,
        2010
    ),

    new PassiveNode(
        "Twin Coils",
        "+5% ranged damage - Energy Gunner: the Discharge also fires a thin second ray at another foe near you",
        7,
        "Energy",
        15,
        "Pressure Valve",
        40,
        2120
    ),

    // BOW -- THE HUNT (2026-10-02, the Archer pass). The branch is written to the keystone: it was
    // eight nodes whose cards still spoke of the Perfect Shot that went off by itself, then eleven
    // generated path nodes in front of HAWKEYE, a flat trade (+30% ranged crit, -12% ranged damage)
    // that touched nothing of the hunt. Each node gives a plain Ranger bonus (EterniaStatsPlayer)
    // AND, for the promoted Archer, one turn of the hunt -- the arrow, the bar, the prey, the eye
    // (ArcherPlayer and ArcherGlobalProjectile read them by name; the numbers are ArcherHunt's).

    new PassiveNode(
        "Bow Precision",
        "+5% ranged attack speed - Archer: your arrows fly 10% faster",
        1,
        "Bow",
        3,
        "",
        320,
        140
    ),

    new PassiveNode(
        "Eagle Eye",
        "+10% ranged crit - Archer: patience fills your Concentration half again as fast",
        1,
        "Bow",
        4,
        "Bow Precision",
        320,
        250
    ),

    new PassiveNode(
        "Hunter Instinct",
        "+15% arrow damage - Archer: a foe your arrows fell fills 22 Concentration",
        2,
        "Bow",
        5,
        "Eagle Eye",
        320,
        360
    ),

    new PassiveNode(
        "Piercing Shot",
        "+5 ranged armor penetration - Archer: a Perfect Shot pierces 3 more foes",
        2,
        "Bow",
        6,
        "Hunter Instinct",
        320,
        470
    ),

    new PassiveNode(
        "Storm of Arrows",
        "+10% ranged attack speed - Archer: a Perfect Shot hits 45% harder than a plain arrow, not 35%",
        3,
        "Bow",
        7,
        "Piercing Shot",
        320,
        580
    ),

    new PassiveNode(
        "Marksman",
        "+8% ranged damage - Archer: the distance bonus is half again: up to +60% from 50 tiles away, not +40%",
        3,
        "Bow",
        8,
        "Storm of Arrows",
        320,
        690
    ),

    new PassiveNode(
        "True Flight",
        "+8% ranged crit - Archer: a Perfect Shot ignores 30 defense, not 15",
        3,
        "Bow",
        9,
        "Marksman",
        320,
        800
    ),

    new PassiveNode(
        "Volley",
        "+8% ranged attack speed - Archer: your arrows hit a foe still at full health 25% harder",
        4,
        "Bow",
        10,
        "True Flight",
        320,
        910
    ),

    new PassiveNode(
        "Hunter's Mark",
        "+6% ranged damage - Archer: your arrows hit your prey 20% harder, not 10%",
        4,
        "Bow",
        10,
        "Volley",
        320,
        1020
    ),

    new PassiveNode(
        "Tracker",
        "+4% ranged crit - Archer: every arrow that strikes your prey fills 8 Concentration, not 5",
        4,
        "Bow",
        11,
        "Hunter's Mark",
        320,
        1130
    ),

    new PassiveNode(
        "Steady Hands",
        "+4 defense - Archer: a blow rattles your Concentration half as much",
        5,
        "Bow",
        11,
        "Tracker",
        320,
        1240
    ),

    new PassiveNode(
        "Keen Talons",
        "+5 ranged armor penetration - Archer: inside the Hawk's Eye your arrows bend toward your prey twice as hard, from 50 tiles away, not 40",
        5,
        "Bow",
        12,
        "Steady Hands",
        320,
        1350
    ),

    new PassiveNode(
        "Long Watch",
        "+5% ranged damage - Archer: your Hawk's Eye lasts a second longer",
        5,
        "Bow",
        12,
        "Keen Talons",
        320,
        1460
    ),

    new PassiveNode(
        "Tireless Pursuit",
        "+20 max life - Archer: when your prey falls the mark jumps up to 45 tiles, not 30, and the jump fills 15 Concentration",
        6,
        "Bow",
        13,
        "Long Watch",
        320,
        1570
    ),

    new PassiveNode(
        "Exposed Prey",
        "+5 ranged armor penetration - Archer: your arrows ignore 15 of your prey's defense",
        6,
        "Bow",
        13,
        "Tireless Pursuit",
        320,
        1680
    ),

    new PassiveNode(
        "Full Draw",
        "+5% ranged damage - Archer: your bar's own bonus is doubled: +10% damage from 31 Concentration, +20% and +10% crit from 61",
        6,
        "Bow",
        14,
        "Exposed Prey",
        320,
        1790
    ),

    new PassiveNode(
        "Flurry",
        "+4% ranged crit - Archer: after your Hawk's Eye closes, your bows shoot 15% faster until the key is ready again",
        7,
        "Bow",
        14,
        "Full Draw",
        320,
        1900
    ),

    new PassiveNode(
        "Unblinking",
        "+20 max life - Archer: after your Hawk's Eye closes the key rests 8 s, not 10",
        7,
        "Bow",
        15,
        "Flurry",
        320,
        2010
    ),

    new PassiveNode(
        "Sky Sovereign",
        "+5% ranged damage - Archer: every Perfect Shot gains another +10% (45% harder than a plain arrow, 55% with Storm of Arrows), and so does a Legendary Shot",
        7,
        "Bow",
        15,
        "Unblinking",
        320,
        2120
    ),

    // GUN -- THE WEAK POINTS (2026-10-07, the Gunslinger pass). The branch is written to the
    // keystone: it was eight nodes whose cards spoke of MOMENTUM and the automatic DEAD EYE, then
    // eleven generated path nodes in front of TRIGGER DISCIPLINE, a flat trade (+28% fire rate,
    // -14% ranged damage) that touched nothing of the class. The first eight keep their names (a
    // save that bought them keeps them, at the same price); each node gives a plain Ranger bonus
    // (EterniaStatsPlayer) AND, for the Gunslinger, one turn of the weak points -- the key, the
    // sight, a family, a verb, the windows (GunslingerPlayer and WeakPointGlobalProjectile read them
    // by name; the numbers are WeakPointRules').

    new PassiveNode(
        "Quick Trigger",
        "+4% ranged attack speed - Gunslinger: Dead Eye rests 1 second less",
        1,
        "Gun",
        3,
        "",
        600,
        140
    ),

    new PassiveNode(
        "Rapid Chamber",
        "+8% ranged attack speed - Gunslinger: a pistol shot is calm after a third of a second of silence, not half",
        1,
        "Gun",
        4,
        "Quick Trigger",
        600,
        250
    ),

    new PassiveNode(
        "Deadshot",
        "+12% ranged crit - Gunslinger: Dead Eye picks a point up to 15 tiles from your cursor, not 10, and waits 3 seconds for your shot, not 2",
        2,
        "Gun",
        5,
        "Rapid Chamber",
        600,
        360
    ),

    new PassiveNode(
        "Hair Trigger",
        "+8% ranged attack speed - Gunslinger: weak points look 15% bigger to your bullets",
        2,
        "Gun",
        6,
        "Deadshot",
        600,
        470
    ),

    new PassiveNode(
        "Bullet Storm",
        "+12% ranged damage - Gunslinger: two pellets of one blast on one point are POINT BLANK, not three",
        3,
        "Gun",
        7,
        "Hair Trigger",
        600,
        580
    ),

    new PassiveNode(
        "Full Auto",
        "+8% ranged attack speed - Gunslinger: a hose (SMGs, miniguns) does three quarters of a verb, not half",
        3,
        "Gun",
        8,
        "Bullet Storm",
        600,
        690
    ),

    new PassiveNode(
        "Armor Piercing",
        "+5 ranged armor penetration - Gunslinger: Shatter makes hits ignore 65% of a foe's defense, not 50% (a boss still 25%)",
        3,
        "Gun",
        9,
        "Full Auto",
        600,
        800
    ),

    new PassiveNode(
        "Executioner",
        "+10% ranged crit - Gunslinger: Interrupt freezes a common foe half again as long",
        4,
        "Gun",
        10,
        "Armor Piercing",
        600,
        910
    ),

    new PassiveNode(
        "Hamstring",
        "+6% ranged damage - Gunslinger: Cripple slows a common foe 55%, not 40%",
        4,
        "Gun",
        10,
        "Executioner",
        600,
        1020
    ),

    new PassiveNode(
        "Trick Shot",
        "+4% ranged crit - Gunslinger: any gun's bullet does every weak point it lines up (a rifle's gift from Plantera)",
        4,
        "Gun",
        11,
        "Hamstring",
        600,
        1130
    ),

    new PassiveNode(
        "Steady Aim",
        "+4 defense - Gunslinger: every verb of your weak points lasts 15% longer",
        5,
        "Gun",
        11,
        "Trick Shot",
        600,
        1240
    ),

    new PassiveNode(
        "Second Wound",
        "+5 ranged armor penetration - Gunslinger: a weak point you hit scars a quarter shorter",
        5,
        "Gun",
        12,
        "Steady Aim",
        600,
        1350
    ),

    new PassiveNode(
        "Powder Keg",
        "+5% ranged damage - Gunslinger: Rupture's burst reaches half again as far and hits half again as hard",
        5,
        "Gun",
        12,
        "Second Wound",
        600,
        1460
    ),

    new PassiveNode(
        "Marked for Death",
        "+20 max life - Gunslinger: Expose makes a foe take 25% more from everyone, not 15% (a boss still 8%)",
        6,
        "Gun",
        13,
        "Powder Keg",
        600,
        1570
    ),

    new PassiveNode(
        "Jammed",
        "+5 ranged armor penetration - Gunslinger: Disarm cuts a foe's shots 6 seconds, not 4",
        6,
        "Gun",
        13,
        "Marked for Death",
        600,
        1680
    ),

    new PassiveNode(
        "Dead Man's Hand",
        "+5% ranged damage - Gunslinger: the called shot's verb lasts twice as long",
        6,
        "Gun",
        14,
        "Jammed",
        600,
        1790
    ),

    new PassiveNode(
        "Ricochet",
        "+4% ranged crit - Gunslinger: once a second, a bullet that does a weak point's verb ricochets to the nearest open point on another foe within 20 tiles",
        7,
        "Gun",
        14,
        "Dead Man's Hand",
        600,
        1900
    ),

    new PassiveNode(
        "Hammer Back",
        "+20 max life - Gunslinger: the last 20 ticks of a window are the COUNTERSHOT, not 12",
        7,
        "Gun",
        15,
        "Ricochet",
        600,
        2010
    ),

    new PassiveNode(
        "High Noon",
        "+5% ranged damage - Gunslinger: a COUNTERSHOT hits half again as hard, and BROKEN holds a second longer",
        7,
        "Gun",
        15,
        "Hammer Back",
        600,
        2120
    ),

    // MUSIC

    new PassiveNode(
        "Musical Soul",
        "+3% movement speed",
        1,
        "Music",
        3,
        "",
        880,
        140
    ),

    new PassiveNode(
        "Resonance",
        "+2% damage reduction",
        1,
        "Music",
        4,
        "Musical Soul",
        880,
        250
    ),

    new PassiveNode(
        "Symphony Master",
        "+5% damage",
        2,
        "Music",
        5,
        "Resonance",
        880,
        360
    ),

    new PassiveNode(
        "Battle Hymn",
        "+4% movement speed",
        2,
        "Music",
        6,
        "Symphony Master",
        880,
        470
    ),

    new PassiveNode(
        "Grand Finale",
        "+8% damage",
        3,
        "Music",
        7,
        "Battle Hymn",
        880,
        580
    ),

    new PassiveNode(
        "Encore",
        "+4% movement speed",
        3,
        "Music",
        8,
        "Grand Finale",
        880,
        690
    ),

    new PassiveNode(
        "War Anthem",
        "+6% damage",
        3,
        "Music",
        9,
        "Encore",
        880,
        800
    ),

    new PassiveNode(
        "Crescendo",
        "+8% ranged damage",
        4,
        "Music",
        10,
        "War Anthem",
        880,
        910
    )
};
        public static List<PassiveNode> MagePassives =
    new List<PassiveNode>()
{
    // =================================================
    // ELEMENTAL -- ONE branch, the Elementalist's, shaped as a FAN.
    //
    // Owner, 2026-09-19: "el arbol de pasivas tiene que haber 3 rutas: infinity, elemental y
    // curse; en el elemental poner las afinidades de elementos juntos", then "despues del
    // Elemental Flux esa se divida, 1 para cada elemento". So this branch declares its own
    // shape (Tier / Requires, see PassiveNode) instead of the lattice.
    //
    // ONE ELEMENT (2026-10-01): the owner chose "que el elementalista se especialice solo en un
    // elemento", with the four that are the elements -- "fuego agua viento y tierra" -- and the
    // tree to choose it: the chain you feed most IS your element (ElementalAttunement.Chains,
    // ElementalistPlayer.ElementFromTree). So the chains run four deep, a specialisation each:
    //
    //   ring 0  Elemental Flux                                   the opener
    //   ring 1  Kindling     Ripple       Zephyr          Stone Skin       one per element
    //   ring 2  Ember Fury   Undertow     Gale Force      Tremor           each needs its own
    //   ring 3  Pyromancer   Frozen Tide  Tempest Winds   Tectonic         (masters its INFUSION)
    //   ring 4  Wildfire     Tidecaller   Eye of the Storm Mountain Heart  (crowns the element)
    //   ring 5  Elemental Surge  -- needs ANY ONE crown: finish your element and go on
    //   ring 6  Primordial Tide (the Link's node)       ring 7  AVATAR (the keystone)
    //
    // Lightning's chain (Static Charge, Chain Master, Tempest) went with its element, Ice's
    // (Frost Touch, Deep Freeze, Absolute Zero) became Water's, and the switch's own nodes
    // (Momentum Shift, Grand Attunement) went with the switch: RetiredPassives hands their points
    // back. Every node feeds the Elemental affinity (the whole branch: a hundred); the
    // Elementalist reads the element nodes BY NAME.
    // =================================================

    new PassiveNode(
        "Elemental Flux",
        "+4% magic damage - Elementalist: your element's mastery grows half again as fast",
        2, "Elemental", 4, "", 440, 140
    ) { Tier = 0 },

    // --- Ring 1: the four elements open, side by side, each off Flux: the one you feed most is
    //     your element ---
    new PassiveNode(
        "Kindling",
        "+6% magic damage - an Elementalist's element is the chain fed most: this one is FIRE",
        1, "Elemental", 3, "Elemental Flux", 40, 140
    ) { Tier = 1, Requires = new[] { "Elemental Flux" } },
    new PassiveNode(
        "Ripple",
        "+6% magic damage - an Elementalist's element is the chain fed most: this one is WATER",
        1, "Elemental", 3, "Elemental Flux", 147, 140
    ) { Tier = 1, Requires = new[] { "Elemental Flux" } },
    new PassiveNode(
        "Zephyr",
        "+5% magic damage, -5% mana cost - an Elementalist's element is the chain fed most: this one is WIND",
        1, "Elemental", 3, "Elemental Flux", 253, 140
    ) { Tier = 1, Requires = new[] { "Elemental Flux" } },
    new PassiveNode(
        "Stone Skin",
        "+5 defense - an Elementalist's element is the chain fed most: this one is EARTH",
        1, "Elemental", 3, "Elemental Flux", 360, 140
    ) { Tier = 1, Requires = new[] { "Elemental Flux" } },

    // --- Ring 2: the second rank of each element, off its own first ---
    new PassiveNode(
        "Ember Fury",
        "+8% magic damage - Fire: your burn lasts 6 s, not 4",
        2, "Elemental", 5, "Kindling", 40, 250
    ) { Tier = 2, Requires = new[] { "Kindling" } },
    new PassiveNode(
        "Undertow",
        "+10% magic crit - Water: your chill slows harder (55%, bosses 20%)",
        2, "Elemental", 5, "Ripple", 147, 250
    ) { Tier = 2, Requires = new[] { "Ripple" } },
    new PassiveNode(
        "Gale Force",
        "-10% mana cost - Wind: your spells pierce two more foes, not one",
        2, "Elemental", 5, "Zephyr", 253, 250
    ) { Tier = 2, Requires = new[] { "Zephyr" } },
    new PassiveNode(
        "Tremor",
        "+8% magic damage - Earth: the rock burst reaches 7.5 tiles",
        2, "Elemental", 5, "Stone Skin", 360, 250
    ) { Tier = 2, Requires = new[] { "Stone Skin" } },

    // --- Ring 3: the masteries -- each also masters its element's INFUSION (its ULTIMATE, until
    //     the infusion took the Ultimate's place on 2026-10-01) ---
    new PassiveNode(
        "Pyromancer",
        "+10% magic damage - Fire: +30% against burning foes (not 15%), and the Inferno's blast takes 65% of the hit, not half",
        3, "Elemental", 7, "Ember Fury", 40, 360
    ) { Tier = 3, Requires = new[] { "Ember Fury" } },
    new PassiveNode(
        "Frozen Tide",
        "+8% magic damage - Water: one hit in four freezes a lesser foe (not one in eight), and in the Tidal Wave one in two (not one in three)",
        3, "Elemental", 7, "Undertow", 147, 360
    ) { Tier = 3, Requires = new[] { "Undertow" } },
    new PassiveNode(
        "Tempest Winds",
        "+12% magic damage - Wind: even faster projectiles, and the Cyclone's missiles seek from 35 tiles, not 25",
        3, "Elemental", 7, "Gale Force", 253, 360
    ) { Tier = 3, Requires = new[] { "Gale Force" } },
    new PassiveNode(
        "Tectonic",
        "+8 defense, +10% magic damage - Earth: the rock burst reaches 9 tiles, and the Earthquake's stones shatter into five shards, not three",
        3, "Elemental", 7, "Tremor", 360, 360
    ) { Tier = 3, Requires = new[] { "Tremor" } },

    // --- Ring 4: each element's crown (2026-10-01) ---
    new PassiveNode(
        "Wildfire",
        "+8% magic damage - Fire: a foe that dies burning sets every foe within 8 tiles ablaze",
        4, "Elemental", 5, "Pyromancer", 40, 470
    ) { Tier = 4, Requires = new[] { "Pyromancer" } },
    new PassiveNode(
        "Tidecaller",
        "+8% magic damage - Water: two more life a second, and the Tidal Wave heals twice as much",
        4, "Elemental", 5, "Frozen Tide", 147, 470
    ) { Tier = 4, Requires = new[] { "Frozen Tide" } },
    new PassiveNode(
        "Eye of the Storm",
        "+8% magic crit - Wind: +10% cast speed, and 10% more while the Cyclone runs",
        4, "Elemental", 5, "Tempest Winds", 253, 470
    ) { Tier = 4, Requires = new[] { "Tempest Winds" } },
    new PassiveNode(
        "Mountain Heart",
        "+6 defense - Earth: you take 10% less damage with magic in hand, the rock burst reaches two more foes, and the Earthquake gives 5 more defense",
        4, "Elemental", 5, "Tectonic", 360, 470
    ) { Tier = 4, Requires = new[] { "Tectonic" } },

    // --- Ring 5: the merge -- one crowned element is enough ---
    new PassiveNode(
        "Elemental Surge",
        "+6% magic damage - Elementalist: your infusion leaves a SURGE as it fades, +20% magic damage for 5 s",
        4, "Elemental", 6, "Wildfire", 440, 250
    ) { Tier = 5, RequiresAny = true, Requires = new[] { "Wildfire", "Tidecaller", "Eye of the Storm", "Mountain Heart" } },

    // --- Ring 6: the skill's own node (2026-09-24, the Elementalist pass; the skill was the
    // Ultimate then, the infusion since 2026-10-01). It was the generated path node "Elemental
    // Adept" (+magic power, nothing else). The padding ends here; the keystone follows.
    new PassiveNode(
        "Primordial Tide",
        "+8% magic damage - Elementalist: every cast fills the Elemental Link 25% faster",
        5, "Elemental", 7, "Elemental Surge", 440, 360
    ) { Tier = 6, Requires = new[] { "Elemental Surge" } },

    // CURSE

    // The branch's door (2026-09-30): Dark Ritual turns the Mage's mana into Cursed Energy --
    // purple drops where the stars were, spent by the curse spells, refilled at the curse's rate
    // (CursedMagePlayer.EnergyUnlocked). Before it, no curse spell casts.
    new PassiveNode(
        "Dark Ritual",
        "Your mana turns into CURSED ENERGY: purple drops that curse spells spend; it refills with the curse, not with mana regeneration - +3% magic damage - Cursed Mage: +1 Cursed Energy a second",
        1,
        "Curse",
        3,
        "",
        600,
        140
    ),

    new PassiveNode(
        "Forbidden Hex",
        "+4 magic armor penetration",
        1,
        "Curse",
        4,
        "Dark Ritual",
        600,
        250
    ),

    new PassiveNode(
        "Cursed Blood",
        "+15% magic damage - Cursed Mage: each point of Corruption gives half again the magic damage",
        2,
        "Curse",
        5,
        "Forbidden Hex",
        600,
        360
    ),

    new PassiveNode(
        "Withering Curse",
        "+5 magic armor penetration - Cursed Mage: halves Corruption's defense loss",
        2,
        "Curse",
        6,
        "Cursed Blood",
        600,
        470
    ),

    new PassiveNode(
        "Doom Bringer",
        "+12% magic damage - Cursed Mage: each point of Corruption gives half again the cast speed",
        3,
        "Curse",
        7,
        "Withering Curse",
        600,
        580
    ),

    new PassiveNode(
        "Soul Rot",
        "+5 magic armor penetration - Cursed Mage: Corruption takes a point of max life per 8, not per 5",
        3,
        "Curse",
        8,
        "Doom Bringer",
        600,
        690
    ),

    new PassiveNode(
        "Blight",
        "+8% magic damage - Cursed Mage: the Cursed Burst's power is a quarter stronger",
        3,
        "Curse",
        9,
        "Soul Rot",
        600,
        800
    ),

    new PassiveNode(
        "Malediction",
        "+8% magic crit - Cursed Mage: the Burst hands back 70 Energy (not 40), and the Collapse starts at 190",
        4,
        "Curse",
        10,
        "Blight",
        600,
        910
    ),

    // The back half of the branch is the CORRUPTION ITSELF (2026-09-24, the Cursed Mage pass). It
    // used to be eleven generated path nodes and a keystone that was a flat trade (+30% magic
    // damage, -40 max life): nothing past Malediction touched the loop the subclass is built on.
    // Each node below gives a plain Mage bonus (EterniaStatsPlayer) AND, for the promoted Cursed
    // Mage, one turn of the loop (CursedMagePlayer reads them by name) -- the Infinity branch's
    // shape: the climb, the edge, the Burst, the recovery. Since 2026-09-30 the Corruption comes
    // from what you wear and the Burst spends it all, so Hex Weaver and Lingering Hex (a cast built
    // more, cast Corruption bled off slower) hurry its climb back after a Burst instead.
    new PassiveNode(
        "Hex Weaver",
        "+3% magic damage - Cursed Mage: after a Cursed Burst your Corruption comes back 25% faster",
        4,
        "Curse",
        10,
        "Malediction",
        600,
        1020
    ),

    new PassiveNode(
        "Lingering Hex",
        "+4 magic armor penetration - Cursed Mage: after a Cursed Burst your Corruption comes back 50% faster",
        4,
        "Curse",
        11,
        "Hex Weaver",
        600,
        1130
    ),

    new PassiveNode(
        "Unholy Vigor",
        "+20 max life - Cursed Mage: +2 Cursed Energy a second",
        5,
        "Curse",
        11,
        "Lingering Hex",
        600,
        1240
    ),

    new PassiveNode(
        "Black Sacrament",
        "+8% magic damage - Cursed Mage: from 100 Corruption, +10% magic damage",
        5,
        "Curse",
        12,
        "Unholy Vigor",
        600,
        1350
    ),

    new PassiveNode(
        "Grave Tithe",
        "+4% magic crit - Cursed Mage: a magic kill hands back 6 Cursed Energy",
        5,
        "Curse",
        12,
        "Black Sacrament",
        600,
        1460
    ),

    new PassiveNode(
        "Cataclysmic Pact",
        "+5 magic armor penetration - Cursed Mage: the Cursed Burst's power is a tenth stronger",
        6,
        "Curse",
        13,
        "Grave Tithe",
        600,
        1570
    ),

    new PassiveNode(
        "Widening Doom",
        "+5% magic damage - Cursed Mage: the Cursed Burst's power lasts 2 s longer",
        6,
        "Curse",
        13,
        "Cataclysmic Pact",
        600,
        1680
    ),

    new PassiveNode(
        "Profane Ward",
        "+4 defense - Cursed Mage: Corruption's extra damage taken is halved, and so is the life the Burst's power eats",
        6,
        "Curse",
        14,
        "Widening Doom",
        600,
        1790
    ),

    new PassiveNode(
        "Dark Reprieve",
        "+20 max life - Cursed Mage: the Cursed Burst rests 2 s less",
        7,
        "Curse",
        14,
        "Profane Ward",
        600,
        1900
    ),

    new PassiveNode(
        "Residual Malice",
        "+5% magic damage - Cursed Mage: a quarter of your Corruption survives the Burst",
        7,
        "Curse",
        15,
        "Dark Reprieve",
        600,
        2010
    ),

    new PassiveNode(
        "Sovereign of Ruin",
        "+4% magic crit - Cursed Mage: while the Burst's power runs your magic sets Cursed Inferno, and it hands back 20 more Energy",
        7,
        "Curse",
        15,
        "Residual Malice",
        600,
        2120
    ),

    // INFINITY

    new PassiveNode(
        "Infinite Pages",
        "+4% mana efficiency",
        1,
        "Infinity",
        3,
        "",
        1160,
        140
    ),

    new PassiveNode(
        "Endless Wisdom",
        "+10 mana",
        1,
        "Infinity",
        4,
        "Infinite Pages",
        1160,
        250
    ),

    new PassiveNode(
        "Limit Break",
        "+15% magic damage",
        2,
        "Infinity",
        5,
        "Endless Wisdom",
        1160,
        360
    ),

    new PassiveNode(
        "Boundless Mana",
        "+15 mana",
        2,
        "Infinity",
        6,
        "Limit Break",
        1160,
        470
    ),

    new PassiveNode(
        "Eternal Flow",
        "+5% mana efficiency",
        3,
        "Infinity",
        7,
        "Boundless Mana",
        1160,
        580
    ),

    new PassiveNode(
        "Mana Font",
        "+15 mana",
        3,
        "Infinity",
        8,
        "Eternal Flow",
        1160,
        690
    ),

    new PassiveNode(
        "Overflow",
        "+5% mana efficiency",
        3,
        "Infinity",
        9,
        "Mana Font",
        1160,
        800
    ),

    new PassiveNode(
        "Infinite Well",
        "+4 mana regen",
        4,
        "Infinity",
        10,
        "Overflow",
        1160,
        910
    ),

    // The back half of the branch is the OVERFLOW ITSELF (2026-09-23, the Infinity Mage pass).
    // It used to be eleven generated path nodes and a keystone that took magic damage away:
    // nothing in the branch touched the well the subclass is built on. Each node below gives a
    // plain Mage bonus (EterniaStatsPlayer) AND, for the promoted Infinity Mage, one turn of
    // the loop (InfinityMagePlayer reads them by name) -- the Defense branch's shape.

    new PassiveNode(
        "Spellweaver",
        "+3% magic damage - Infinity Mage: the well fills 15% faster",
        4,
        "Infinity",
        10,
        "Infinite Well",
        1160,
        1020
    ),

    new PassiveNode(
        "Deep Reservoir",
        "+10 mana - Infinity Mage: the well settles 20% slower",
        4,
        "Infinity",
        11,
        "Spellweaver",
        1160,
        1130
    ),

    new PassiveNode(
        "Font of Power",
        "+8% magic damage",
        5,
        "Infinity",
        11,
        "Deep Reservoir",
        1160,
        1240
    ),

    new PassiveNode(
        "Surging Well",
        "+3 mana regen - Infinity Mage: at half the well and up, +10% magic damage",
        5,
        "Infinity",
        12,
        "Font of Power",
        1160,
        1350
    ),

    new PassiveNode(
        "Arcane Momentum",
        "+4% mana efficiency - Infinity Mage: brimming, +5 mana regen",
        5,
        "Infinity",
        12,
        "Surging Well",
        1160,
        1460
    ),

    new PassiveNode(
        "Long Burn",
        "+10 mana - Infinity Mage: the Arcane Overload runs 25% longer",
        6,
        "Infinity",
        13,
        "Arcane Momentum",
        1160,
        1570
    ),

    new PassiveNode(
        "Overcharge",
        "+5% magic damage - Infinity Mage: the Overload hits 10% harder",
        6,
        "Infinity",
        13,
        "Long Burn",
        1160,
        1680
    ),

    new PassiveNode(
        "Twin Cast",
        "+4% magic crit - Infinity Mage: the Overload's echo (its drops' bolts) carries 15% more",
        6,
        "Infinity",
        14,
        "Overcharge",
        1160,
        1790
    ),

    new PassiveNode(
        "Wellspring",
        "+15 mana - Infinity Mage: the well fills 15% faster",
        7,
        "Infinity",
        14,
        "Twin Cast",
        1160,
        1900
    ),

    new PassiveNode(
        "Residual Charge",
        "+5% mana efficiency - Infinity Mage: a quarter more of the well survives the Overload",
        7,
        "Infinity",
        15,
        "Wellspring",
        1160,
        2010
    ),

    new PassiveNode(
        "Second Wind",
        "+4 mana regen - Infinity Mage: the closing Overload hands back 100 mana",
        7,
        "Infinity",
        15,
        "Residual Charge",
        1160,
        2120
    ),

    // ARCANE

    new PassiveNode(
        "Arcane Melody",
        "+3% buff power",
        1,
        "Arcane",
        3,
        "",
        1440,
        140
    ),

    new PassiveNode(
        "Mystic Chorus",
        "+8% support effects",
        1,
        "Arcane",
        4,
        "Arcane Melody",
        1440,
        250
    ),

    new PassiveNode(
        "Grand Orchestra",
        "+15% magical buffs",
        2,
        "Arcane",
        5,
        "Mystic Chorus",
        1440,
        360
    ),

    new PassiveNode(
        "Harmonic Field",
        "+4 mana regen",
        2,
        "Arcane",
        6,
        "Grand Orchestra",
        1440,
        470
    ),

    new PassiveNode(
        "Celestial Symphony",
        "+10% magic damage",
        3,
        "Arcane",
        7,
        "Harmonic Field",
        1440,
        580
    ),

    new PassiveNode(
        "Astral Resonance",
        "+4 mana regen",
        3,
        "Arcane",
        8,
        "Celestial Symphony",
        1440,
        690
    ),

    new PassiveNode(
        "Ley Line",
        "+8% magic damage",
        3,
        "Arcane",
        9,
        "Astral Resonance",
        1440,
        800
    ),

    new PassiveNode(
        "Cosmic Chord",
        "+25 mana",
        4,
        "Arcane",
        10,
        "Ley Line",
        1440,
        910
    ),

    // NECROMANCER -- the Shadow route, its own (owner, 2026-09-19: "el nigromante aparte").
    // Moved from the Summoner's tree with the subclass; the nodes still read as the Summoner's
    // (summon damage, minion capacity) until the Necromancer's own pass re-authors them.

    new PassiveNode(
        "Necrotic Pact",
        "+5% summon damage",
        1,
        "Shadow",
        3,
        "",
        880,
        140
    ),

    new PassiveNode(
        "Bone Conduit",
        "+1 necro slot scaling",
        1,
        "Shadow",
        4,
        "Necrotic Pact",
        880,
        250
    ),

    new PassiveNode(
        "Grave Legion",
        "+15% necromancy power",
        2,
        "Shadow",
        5,
        "Bone Conduit",
        880,
        360
    ),

    new PassiveNode(
        "Soul Harvest",
        "+8% summon damage",
        2,
        "Shadow",
        6,
        "Grave Legion",
        880,
        470
    ),

    new PassiveNode(
        "Legion of the Dead",
        "+1 minion capacity",
        3,
        "Shadow",
        7,
        "Soul Harvest",
        880,
        580
    ),

    new PassiveNode(
        "Dark Communion",
        "+8% summon damage",
        3,
        "Shadow",
        8,
        "Legion of the Dead",
        880,
        690
    ),

    new PassiveNode(
        "Wraith Form",
        "+8% summon crit",
        3,
        "Shadow",
        9,
        "Dark Communion",
        880,
        800
    ),

    new PassiveNode(
        "Undying Horde",
        "+1 minion capacity",
        4,
        "Shadow",
        10,
        "Wraith Form",
        880,
        910
    )
};
        public static List<PassiveNode> SummonerPassives =
    new List<PassiveNode>()
{
    // =================================================
    // BEAST
    // =================================================

    // BEAST -- THE PACK (2026-12-08, the Beast Tamer pass, step 6 of D-053). The branch is written to
    // the keystone: it was eight nodes about the old Ferocity (two of them a minion slot for any
    // Summoner, one a crit summons never land), eleven generated path nodes and APEX ALPHA, a flat
    // trade (+30% summon damage, -1 minion). All of them are retired and hand their points back
    // (RetiredPassives). Each node gives a plain Summoner bonus (EterniaStatsPlayer) AND, for the
    // Beast Tamer, one turn of taming, its creatures' life, their healing, Ferocity or the PRIMAL
    // FORM (BeastTamerPlayer.ApplyBranch reads them by name; the numbers are PrimalFormRules' and
    // TamingRules'). Its four minion slots (nodes 3, 8, 13 and 18) are the Beast Tamer's only, as
    // the Fusion branch's are the Advanced Summoner's.

    new PassiveNode(
        "Scent of Blood",
        "+4% summon damage - Beast Tamer: Ferocity fills 25% faster",
        1,
        "Beast",
        3,
        "",
        40,
        140
    ),

    new PassiveNode(
        "Gentle Hand",
        "+6% whip speed - Beast Tamer: a creature can be subdued at 30% of its life, not 20%",
        1,
        "Beast",
        4,
        "Scent of Blood",
        40,
        250
    ),

    new PassiveNode(
        "Growing Pack",
        "+4% summon damage - Beast Tamer: +1 minion slot",
        2,
        "Beast",
        5,
        "Gentle Hand",
        40,
        360
    ),

    new PassiveNode(
        "Mending Lash",
        "+10% whip range - Beast Tamer: your tamer whips heal half again as much",
        2,
        "Beast",
        6,
        "Growing Pack",
        40,
        470
    ),

    new PassiveNode(
        "Thick Hide",
        "+5% summon damage - Beast Tamer: your creatures have 15% more life",
        3,
        "Beast",
        7,
        "Mending Lash",
        40,
        580
    ),

    new PassiveNode(
        "Primal Might",
        "+25% summon knockback - Beast Tamer: the PRIMAL FORM hits 15% harder and knocks foes back twice as hard",
        3,
        "Beast",
        8,
        "Thick Hide",
        40,
        690
    ),

    new PassiveNode(
        "Patient Hunter",
        "+1 sentry slot - Beast Tamer: a subdued creature stays down 45 seconds, not 30, and eats twice as fast",
        3,
        "Beast",
        9,
        "Primal Might",
        40,
        800
    ),

    new PassiveNode(
        "Den of Many",
        "+4% summon damage - Beast Tamer: +1 minion slot",
        4,
        "Beast",
        10,
        "Patient Hunter",
        40,
        910
    ),

    new PassiveNode(
        "Lingering Rage",
        "+20 max life - Beast Tamer: Ferocity waits 10 seconds before it drains, not 5, and drains 40% slower",
        4,
        "Beast",
        10,
        "Den of Many",
        40,
        1020
    ),

    new PassiveNode(
        "Feast of Prey",
        "+5% summon damage - Beast Tamer: a prey that dies bleeding gives 15 Ferocity, not 10",
        4,
        "Beast",
        11,
        "Lingering Rage",
        40,
        1130
    ),

    new PassiveNode(
        "Long Hunt",
        "+6% whip speed - Beast Tamer: the PRIMAL FORM lasts 3 seconds longer",
        5,
        "Beast",
        11,
        "Feast of Prey",
        40,
        1240
    ),

    new PassiveNode(
        "Deep Wounds",
        "+5 summon armor penetration - Beast Tamer: Ferocity counts four bleeding foes at once, not three",
        5,
        "Beast",
        12,
        "Long Hunt",
        40,
        1350
    ),

    new PassiveNode(
        "Great Pack",
        "+4% summon damage - Beast Tamer: +1 minion slot",
        5,
        "Beast",
        12,
        "Deep Wounds",
        40,
        1460
    ),

    new PassiveNode(
        "Will to Live",
        "+6 defense - Beast Tamer: once each call, the blow that would make a creature faint leaves it at 1 life",
        6,
        "Beast",
        13,
        "Great Pack",
        40,
        1570
    ),

    new PassiveNode(
        "Ironhide Form",
        "+5% summon damage - Beast Tamer: the PRIMAL FORM takes half of every blow, not two thirds",
        6,
        "Beast",
        13,
        "Will to Live",
        40,
        1680
    ),

    new PassiveNode(
        "Seasoned Pack",
        "+20 max life - Beast Tamer: your creatures gain experience 50% faster",
        6,
        "Beast",
        14,
        "Ironhide Form",
        40,
        1790
    ),

    new PassiveNode(
        "Swift Return",
        "+5% summon damage - Beast Tamer: the key rests 4 seconds less after the PRIMAL FORM",
        7,
        "Beast",
        14,
        "Seasoned Pack",
        40,
        1900
    ),

    new PassiveNode(
        "Boundless Pack",
        "+4% summon damage - Beast Tamer: +1 minion slot",
        7,
        "Beast",
        15,
        "Swift Return",
        40,
        2010
    ),

    new PassiveNode(
        "Alpha's Call",
        "+20 max life - Beast Tamer: the PRIMAL FORM turns one more creature (two before Plantera, three before the Moon Lord)",
        7,
        "Beast",
        15,
        "Boundless Pack",
        40,
        2120
    ),

    // FUSION -- THE ASCENSION (2026-12-06, the Advanced Summoner pass, D-052). The branch is written
    // to the keystone: it was eight nodes about the old Overclock and the Legion bonus (two of them
    // a minion slot for any Summoner), eleven generated path nodes and LIVING SWARM, a flat trade (+2
    // minions, -15% summon damage). All of them are retired and hand their points back
    // (RetiredPassives). Each node gives a plain Summoner bonus (EterniaStatsPlayer) AND, for the
    // Advanced Summoner, one turn of the bar or the Ascension (AdvancedSummonerPlayer.ApplyBranch
    // reads them by name; the numbers are AscensionRules'). Its four minion slots (nodes 3, 8, 13
    // and 18) are the Advanced Summoner's only (D-052).

    new PassiveNode(
        "Rallying Cry",
        "+4% summon damage - Advanced Summoner: Command fills 15% faster",
        1,
        "Fusion",
        3,
        "",
        320,
        140
    ),

    new PassiveNode(
        "Herald's Mark",
        "+6% whip speed - Advanced Summoner: the foe you mark fills Command x2.5, not x2",
        1,
        "Fusion",
        4,
        "Rallying Cry",
        320,
        250
    ),

    new PassiveNode(
        "Swelling Ranks",
        "+4% summon damage - Advanced Summoner: +1 minion slot",
        2,
        "Fusion",
        5,
        "Herald's Mark",
        320,
        360
    ),

    new PassiveNode(
        "Judgment",
        "+10% whip range - Advanced Summoner: during the Ascension your summons hit the foe you mark 10% harder",
        2,
        "Fusion",
        6,
        "Swelling Ranks",
        320,
        470
    ),

    new PassiveNode(
        "Bright Halo",
        "+5% summon damage - Advanced Summoner: the Ascension lasts 1 second longer",
        3,
        "Fusion",
        7,
        "Judgment",
        320,
        580
    ),

    new PassiveNode(
        "Deep Echo",
        "+25% summon knockback - Advanced Summoner: an echo carries 10% more of the hit",
        3,
        "Fusion",
        8,
        "Bright Halo",
        320,
        690
    ),

    new PassiveNode(
        "Far Echo",
        "+1 sentry slot - Advanced Summoner: an echo leaps up to 40 tiles, not 25",
        3,
        "Fusion",
        9,
        "Deep Echo",
        320,
        800
    ),

    new PassiveNode(
        "Gathering Host",
        "+4% summon damage - Advanced Summoner: +1 minion slot",
        4,
        "Fusion",
        10,
        "Far Echo",
        320,
        910
    ),

    new PassiveNode(
        "Short Vigil",
        "+20 max life - Advanced Summoner: the key rests 3 seconds less after the Ascension",
        4,
        "Fusion",
        10,
        "Gathering Host",
        320,
        1020
    ),

    new PassiveNode(
        "Exaltation",
        "+5% summon damage - Advanced Summoner: in the Ascension your summons hit 10% harder still",
        4,
        "Fusion",
        11,
        "Short Vigil",
        320,
        1130
    ),

    new PassiveNode(
        "Fading Glory",
        "+6% whip speed - Advanced Summoner: for 3 seconds after the Ascension your summons still hit 10% harder",
        5,
        "Fusion",
        11,
        "Exaltation",
        320,
        1240
    ),

    new PassiveNode(
        "Rippling Echo",
        "+5 summon armor penetration - Advanced Summoner: an echo that kills leaps once more",
        5,
        "Fusion",
        12,
        "Fading Glory",
        320,
        1350
    ),

    new PassiveNode(
        "Rising Host",
        "+4% summon damage - Advanced Summoner: +1 minion slot",
        5,
        "Fusion",
        12,
        "Rippling Echo",
        320,
        1460
    ),

    new PassiveNode(
        "Echoing Lash",
        "+6 defense - Advanced Summoner: during the Ascension your whip's hits throw echoes too",
        6,
        "Fusion",
        13,
        "Rising Host",
        320,
        1570
    ),

    new PassiveNode(
        "Unbroken Command",
        "+5% summon damage - Advanced Summoner: Command no longer drains when the fighting stops",
        6,
        "Fusion",
        13,
        "Echoing Lash",
        320,
        1680
    ),

    new PassiveNode(
        "Choir of Echoes",
        "+20 max life - Advanced Summoner: an echo leaps to one more foe (two from the Awakening, three from Plantera)",
        6,
        "Fusion",
        14,
        "Unbroken Command",
        320,
        1790
    ),

    new PassiveNode(
        "Endless Chorus",
        "+5% summon damage - Advanced Summoner: each summon throws echoes twice as often",
        7,
        "Fusion",
        14,
        "Choir of Echoes",
        320,
        1900
    ),

    new PassiveNode(
        "Countless Host",
        "+4% summon damage - Advanced Summoner: +1 minion slot",
        7,
        "Fusion",
        15,
        "Endless Chorus",
        320,
        2010
    ),

    new PassiveNode(
        "First Light",
        "+20 max life - Advanced Summoner: the Ascension ends in the Last Light at every tier -- at half strength before the Moon Lord",
        7,
        "Fusion",
        15,
        "Countless Host",
        320,
        2120
    ),

    // TECH -- ASSEMBLE (2026-12-10, the Tech Summoner pass, step 5 of D-054). The branch is written to the
    // keystone: it was eight nodes about the old Power Core and the drones (two of them a minion slot for
    // any Summoner, three a crit summons never land), eleven generated path nodes and COMBAT PROTOCOL, a
    // flat trade (+30% summon crit, -12% summon attack speed) -- a crit summons never land. All of them
    // are retired and hand their points back (RetiredPassives). Each node gives a plain Summoner bonus
    // (EterniaStatsPlayer) AND, for the Tech Summoner, one turn of the scrap, the plates, the suit, its
    // weapon or its turrets (TechSummonerPlayer.ApplyBranch reads them by name; the numbers are
    // AssembleRules'). Its four minion slots (nodes 3, 8, 13 and 18) are the Tech Summoner's only, as
    // the Fusion branch's are the Advanced Summoner's and the Beast branch's the Beast Tamer's.

    new PassiveNode(
        "Salvage Protocol",
        "+4% summon damage - Tech Summoner: each piece of scrap fills the bar 25% more",
        1,
        "Tech",
        3,
        "",
        600,
        140
    ),

    new PassiveNode(
        "Targeting Uplink",
        "+6% whip speed - Tech Summoner: your drones find targets 40% farther out, and scrap flies to you from twice as far",
        1,
        "Tech",
        4,
        "Salvage Protocol",
        600,
        250
    ),

    new PassiveNode(
        "Spare Chassis",
        "+4% summon damage - Tech Summoner: +1 minion slot",
        2,
        "Tech",
        5,
        "Targeting Uplink",
        600,
        360
    ),

    new PassiveNode(
        "Reinforced Plating",
        "+10% whip range - Tech Summoner: the suit's plates are 15% thicker",
        2,
        "Tech",
        6,
        "Spare Chassis",
        600,
        470
    ),

    new PassiveNode(
        "Calibrated Arms",
        "+5% summon damage - Tech Summoner: the suit's weapon hits 10% harder",
        3,
        "Tech",
        7,
        "Reinforced Plating",
        600,
        580
    ),

    new PassiveNode(
        "Extended Frame",
        "+25% summon knockback - Tech Summoner: the suit holds 2 seconds longer",
        3,
        "Tech",
        8,
        "Calibrated Arms",
        600,
        690
    ),

    new PassiveNode(
        "Field Repairs",
        "+1 sentry slot - Tech Summoner: when the plates break, your drones reboot in 3 seconds, not 5",
        3,
        "Tech",
        9,
        "Extended Frame",
        600,
        800
    ),

    new PassiveNode(
        "Hangar Bay",
        "+4% summon damage - Tech Summoner: +1 minion slot",
        4,
        "Tech",
        10,
        "Field Repairs",
        600,
        910
    ),

    new PassiveNode(
        "Quick Release",
        "+20 max life - Tech Summoner: the key rests 3 seconds less after the suit",
        4,
        "Tech",
        10,
        "Hangar Bay",
        600,
        1020
    ),

    new PassiveNode(
        "Turret Servos",
        "+5% summon damage - Tech Summoner: your turrets fire 25% faster (from Plantera)",
        4,
        "Tech",
        11,
        "Quick Release",
        600,
        1130
    ),

    new PassiveNode(
        "Rapid Cycling",
        "+6% whip speed - Tech Summoner: your drones fire 15% faster, and the suit's weapon carries it",
        5,
        "Tech",
        11,
        "Turret Servos",
        600,
        1240
    ),

    new PassiveNode(
        "Reactive Armor",
        "+5 summon armor penetration - Tech Summoner: the plates' answer to a blow hits 50% harder",
        5,
        "Tech",
        12,
        "Rapid Cycling",
        600,
        1350
    ),

    new PassiveNode(
        "Assembly Line",
        "+4% summon damage - Tech Summoner: +1 minion slot",
        5,
        "Tech",
        12,
        "Reactive Armor",
        600,
        1460
    ),

    new PassiveNode(
        "Self-Repair",
        "+6 defense - Tech Summoner: the plates mend 1% of their strength every second",
        6,
        "Tech",
        13,
        "Assembly Line",
        600,
        1570
    ),

    new PassiveNode(
        "Full Load",
        "+5% summon damage - Tech Summoner: ASSEMBLE leaves a fifth of the scrap in the bar",
        6,
        "Tech",
        13,
        "Self-Repair",
        600,
        1680
    ),

    new PassiveNode(
        "Steady Arms",
        "+20 max life - Tech Summoner: while the plates hold over half, the suit's weapon hits 15% harder",
        6,
        "Tech",
        14,
        "Full Load",
        600,
        1790
    ),

    new PassiveNode(
        "Scrap Furnace",
        "+5% summon damage - Tech Summoner: every foe the suit's weapon kills holds the suit 1 second longer (6 more at most)",
        7,
        "Tech",
        14,
        "Steady Arms",
        600,
        1900
    ),

    new PassiveNode(
        "Grand Hangar",
        "+4% summon damage - Tech Summoner: +1 minion slot",
        7,
        "Tech",
        15,
        "Scrap Furnace",
        600,
        2010
    ),

    new PassiveNode(
        "Final Plate",
        "+20 max life - Tech Summoner: once each suit, the blow that would break the plates leaves them at 1",
        7,
        "Tech",
        15,
        "Grand Hangar",
        600,
        2120
    ),
};

        // =====================================================
        // RETIRED NODES
        // =====================================================
        // Saves carry raw passive NAMES (EterniaStatsPlayer.UnlockedPassives). A node that is
        // retired or folded into another leaves, in every save written before the change, a
        // name the tree no longer has: dead weight in the list, and points a respec could never
        // give back (the refund looks nodes up by name). So each retired name is kept HERE with
        // the cost it had, and EterniaStatsPlayer drops it on load and pays the cost back.
        //
        //   Haymaker (2026-09-17): rewarded HOLDING the chain at max with the keystone's own
        //     trigger and number, against the gate loop that asks you to spend it.
        //   Knockout (2026-09-17): folded into Follow-Through; the Gancho is the opening blow,
        //     not the prize, and did not need two nodes.
        //   Endless Well (2026-09-23): the Infinity keystone was "-30% mana cost, but -14%
        //     magic damage" -- it took damage away from the one subclass whose loop is "spend
        //     the well and hit harder". Replaced by PERPETUUM, a different name, so the old one
        //     retires at the cost PadBranchesTo gave it (5).
        public static readonly Dictionary<string, int> RetiredPassives =
            new Dictionary<string, int>
            {
                ["Haymaker"] = 5,
                ["Knockout"] = 6,
                ["Endless Well"] = 5,
                // The Elementalist kept ONE element (2026-10-01): Lightning's chain went with its
                // element, Ice's became Water's (new nodes, new names), the switch's nodes went with
                // the switch, and CATACLYSM (all five at once) became AVATAR.
                ["Static Charge"] = 1,
                ["Chain Master"] = 2,
                ["Tempest"] = 3,
                ["Frost Touch"] = 1,
                ["Deep Freeze"] = 2,
                ["Absolute Zero"] = 3,
                ["Momentum Shift"] = 3,
                ["Grand Attunement"] = 4,
                ["Cataclysm"] = 6,
                // The Archer pass (2026-10-02): HAWKEYE, the Bow keystone, was a flat trade (+30%
                // ranged crit, -12% ranged damage) bought at 5 behind eleven generated path nodes.
                // The branch is written to the end now and its summit is LEGEND OF THE HUNT (a
                // new name: "Hawkeye" sat beside the HAWK'S EYE it had nothing to do with).
                ["Hawkeye"] = 5,
                // The Gunslinger pass (2026-10-07): TRIGGER DISCIPLINE, the Gun keystone, was a flat
                // trade (+28% fire rate, -14% ranged damage) bought at 5 behind eleven generated path
                // nodes. The branch is written to the end now; its summit is NO BLIND SPOT.
                ["Trigger Discipline"] = 5,
                // The Energy Gunner pass (2026-12-05, D-051): the Energy branch was eight nodes about
                // the old Temperature and OVERCHARGED CORE, a flat trade (+22% ranged damage, -12%
                // ranged crit) bought at 5 behind eleven generated path nodes. The branch is written
                // to the end now around the Discharge; its summit is MELTDOWN. (Overcharge, whose
                // name the Infinity branch also carries, is in RewrittenKeystones below.)
                ["Energy Core"] = 1,
                ["Plasma Reactor"] = 2,
                ["Ion Surge"] = 2,
                ["Fusion Cannon"] = 3,
                ["Overload"] = 3,
                ["Particle Beam"] = 3,
                ["Reactor Core"] = 4,
                ["Overcharged Core"] = 5,
                // The Advanced Summoner pass (2026-12-06, D-052): the Fusion branch was eight nodes
                // about the old Overclock and the Legion bonus and LIVING SWARM, a flat trade (+2
                // minions, -15% summon damage) bought at 5 behind eleven generated path nodes. The
                // branch is written to the end now around the Ascension; its summit is ETERNAL HOST.
                ["Fusion Mind"] = 1,
                ["Perfect Fusion"] = 1,
                ["Ultimate Fusion"] = 2,
                ["Synchronized Assault"] = 2,
                ["Transcendent Fusion"] = 3,
                ["Hive Mind"] = 3,
                ["Overdrive"] = 3,
                ["Singularity"] = 4,
                ["Living Swarm"] = 5,
                // The Beast Tamer pass (2026-12-08, D-053 step 6): the Beast branch was eight nodes about
                // the old Ferocity (Pack Leader and Apex Predator a minion slot for any Summoner, Bloodhound a
                // crit summons never land) and APEX ALPHA, a flat trade (+30% summon damage, -1 minion) bought
                // at 5 behind eleven generated path nodes. The branch is written to the end now around taming
                // and the PRIMAL FORM; its summit is the WILD HUNT.
                ["Wild Bond"] = 1,
                ["Alpha Beast"] = 1,
                ["Primal Instinct"] = 2,
                ["Pack Leader"] = 2,
                ["Savage Alpha"] = 3,
                ["Feral Roar"] = 3,
                ["Bloodhound"] = 3,
                ["Apex Predator"] = 4,
                ["Apex Alpha"] = 5,
                // The Tech Summoner pass (2026-12-10, D-054 step 5): the Tech branch was eight nodes about
                // the old Power Core and the drones (Autonomous Legion and Drone Fleet a minion slot for any
                // Summoner; Combat AI, Overclocked Core and Targeting Array a crit summons never land) and
                // COMBAT PROTOCOL, a flat trade (+30% summon crit, -12% summon attack speed) bought at 5
                // behind eleven generated path nodes. The branch is written to the end now around the scrap
                // and the suit; its summit is ENDLESS ASSEMBLY.
                ["Tech Protocol"] = 1,
                ["Combat AI"] = 1,
                ["War Machine"] = 2,
                ["Overclocked Core"] = 2,
                ["Autonomous Legion"] = 3,
                ["Targeting Array"] = 3,
                ["Nanoswarm"] = 3,
                ["Drone Fleet"] = 4,
                ["Combat Protocol"] = 5,
            };

        // A keystone that KEPT its name while its branch was written to the end in front of it: a
        // save that bought it in the old tree holds it without the node that now leads to it, at
        // the old price -- and a respec would hand back the new one. It leaves the list and its
        // old cost comes back: the summit is bought again, at the summit's price.
        //   Pact of Ruin (2026-09-24): bought at 5 behind generated path nodes; the Curse branch
        //     ends in Sovereign of Ruin now, and the Pact costs 8.
        public static readonly Dictionary<string, (string Predecessor, int OldCost)> RewrittenKeystones =
            new Dictionary<string, (string Predecessor, int OldCost)>
            {
                ["Pact of Ruin"] = ("Sovereign of Ruin", 5),
                // Overcharge (2026-12-05) is not a keystone, but it is the same case: two branches
                // carried the name -- the Energy branch's second node (1 point, retired with the
                // branch) and the Infinity branch's (6, after Long Burn) -- and a save keeps one list
                // of names. Held without Long Burn it was the Energy one: it drops and its point
                // comes back. Held with Long Burn it is the Infinity one, and it stays.
                ["Overcharge"] = ("Long Burn", 1),
                // (Cataclysm was here from 2026-09-24, bought at 5 behind the generated "Elemental
                // Adept"; it is retired now, at the 6 it cost since -- RetiredPassives.)
            };

        // A node that only CHANGED ITS NAME (same place, cost and effect): a save that bought it
        // under the old name keeps it under the new one. Retiring it instead would refund it and
        // leave the next node in the chain standing on nothing.
        //   Weakpoint Detection -> Taut String (2026-12-05): "Weak Point" belongs to the
        //     Gunslinger's weak points since 0.9; the Yoyo Master's node has nothing to do with them.
        public static readonly Dictionary<string, string> RenamedPassives =
            new Dictionary<string, string>
            {
                ["Weakpoint Detection"] = "Taut String",
            };

        // Swaps every old name in `unlocked` for its new one (once: a save already holding the
        // new name just loses the old copy). Returns how many names changed.
        public static int ApplyRenames(List<string> unlocked)
        {
            int renamed = 0;

            for (int i = unlocked.Count - 1; i >= 0; i--)
            {
                if (!RenamedPassives.TryGetValue(unlocked[i], out string newName))
                {
                    continue;
                }

                if (unlocked.Contains(newName))
                {
                    unlocked.RemoveAt(i);
                }
                else
                {
                    unlocked[i] = newName;
                }

                renamed++;
            }

            return renamed;
        }

        // Removes every retired name from `unlocked` and returns the points owed back for them.
        //
        // (Nodes of a closed branch leave through DropClosed, below.)
        //
        // A GENERATED PATH NODE that no longer exists counts as retired too, at its cost of 1.
        // Writing a branch to the end (Bleed and Combo 2026-09-17, Defense 09-18, Infinity
        // 09-23) deletes the padding it used to end with -- "Infinity Adept", "Bleed Veteran"
        // -- and a save that spent points on one kept both the name and the points: the name is
        // in no list any more, so nothing refunded it and nothing gave it an effect. Named
        // nodes are never guessed at here: only a name PadBranchesTo itself could have
        // generated, and that the registry no longer holds.
        public static int DropRetired(List<string> unlocked, List<string> dropped)
        {
            int refund = 0;

            for (int i = unlocked.Count - 1; i >= 0; i--)
            {
                if (RetiredPassives.TryGetValue(unlocked[i], out int cost))
                {
                    refund += cost;
                    dropped?.Add(unlocked[i]);
                    unlocked.RemoveAt(i);
                    continue;
                }

                if (RewrittenKeystones.TryGetValue(unlocked[i], out var rewritten) &&
                    !unlocked.Contains(rewritten.Predecessor))
                {
                    refund += rewritten.OldCost;
                    dropped?.Add(unlocked[i]);
                    unlocked.RemoveAt(i);
                    continue;
                }

                if (IsOrphanedPathNode(unlocked[i]))
                {
                    refund += 1;
                    dropped?.Add(unlocked[i]);
                    unlocked.RemoveAt(i);
                }
            }

            return refund;
        }

        // Removes every node of a CLOSED branch -- one whose subclass is still being built
        // (D-061) -- and returns the points owed back for them. The branch reopens by itself
        // when ReleaseState lists its subclass, and the nodes can be bought again.
        public static int DropClosed(List<string> unlocked, List<string> dropped)
        {
            int refund = 0;

            for (int i = unlocked.Count - 1; i >= 0; i--)
            {
                PassiveNode node = FindAnyNode(unlocked[i]);

                if (node == null || ClassPromotionRules.IsAffinityOpen(node.AffinityType))
                {
                    continue;
                }

                refund += node.Cost;
                dropped?.Add(unlocked[i]);
                unlocked.RemoveAt(i);
            }

            return refund;
        }

        private static PassiveNode FindAnyNode(string name)
        {
            foreach (List<PassiveNode> list in
                new[] { WarriorPassives, RangerPassives, MagePassives, SummonerPassives })
            {
                PassiveNode node = list.Find(n => n.Name == name);

                if (node != null)
                {
                    return node;
                }
            }

            return null;
        }

        // A name PadBranchesTo could have generated ("<affinity> <title>", with a numeral past
        // the first lap) that no node in any list carries any more.
        private static bool IsOrphanedPathNode(string name)
        {
            if (string.IsNullOrEmpty(name) || KnownPassiveNames.Contains(name))
            {
                return false;
            }

            foreach (string affinity in AllAffinities)
            {
                for (int step = 0; step < BranchTarget; step++)
                {
                    if (PathNodeName(affinity, step) == name)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // Every affinity the four lists carry, and every node name in them. Built once, after
        // the padding, so "no longer exists" means exactly that.
        private static readonly List<string> AllAffinities = new List<string>();

        private static readonly HashSet<string> KnownPassiveNames = new HashSet<string>();

        private static void IndexPassives()
        {
            foreach (List<PassiveNode> list in
                new[] { WarriorPassives, RangerPassives, MagePassives, SummonerPassives })
            {
                foreach (PassiveNode node in list)
                {
                    KnownPassiveNames.Add(node.Name);

                    if (!AllAffinities.Contains(node.AffinityType))
                    {
                        AllAffinities.Add(node.AffinityType);
                    }
                }
            }
        }

        // THE ONE RULE FOR "CAN I TAKE IT": every prerequisite owned -- or, for a merge that
        // RequiresAny (the node after the Elementalist's fan), any one of them. The unlock,
        // the card's state and the connectors' colour all ask here, so they never disagree.
        public static bool PrerequisitesMet(
            SoulId soul,
            PassiveNode node,
            ICollection<string> unlocked)
        {
            List<string> prerequisites = GetPrerequisites(soul, node);

            if (prerequisites.Count == 0)
            {
                return true;
            }

            if (node.RequiresAny)
            {
                return prerequisites.Exists(unlocked.Contains);
            }

            return prerequisites.TrueForAll(unlocked.Contains);
        }

        // =====================================================
        // BRANCH PADDING
        // =====================================================

        // Each tree is hand-authored with its notable nodes, then padded up to
        // BranchTarget nodes per affinity branch with minor "path" nodes so the
        // tree is extensive for v1. Minor nodes grant affinity (feeding subclass
        // choice + milestones); the milestone system is the reward for filling in.

        public const int BranchTarget = 20;

        // Eighteen titles: a branch with a single hand node needs eighteen path nodes
        // (BranchTarget - 1 - 1). It was fourteen, and the Mage's element spokes (three hand
        // nodes each, sixteen path nodes) wrapped past the end: "Fire Adept" twice, "Fire Focus"
        // twice, and PassiveUI's name dictionary threw -- the tree never drew for a Mage and
        // took the cursor with it (Workshop report, 2026-09-18: "i cannot spend passive points,
        // the mouse disappears when i try"; the owner reproduced it on 2026-09-19). The lap
        // suffix below keeps a name unique even if this list is ever shorter than a branch.
        private static readonly string[] MasteryTitles =
        {
            "Adept", "Focus", "Discipline", "Insight", "Resolve",
            "Veteran", "Expert", "Ascendant", "Paragon", "Apex",
            "Pinnacle", "Zenith", "Sovereign", "Eternal",
            "Master", "Grandmaster", "Legend", "Myth"
        };

        // A path node's name: "<affinity> <title>", and a numeral once the titles have all
        // been used ("Fire Adept II") -- generated names must never collide, saves store them.
        public static string PathNodeName(string affinity, int step)
        {
            string title = MasteryTitles[step % MasteryTitles.Length];
            int lap = step / MasteryTitles.Length;

            return lap == 0
                ? affinity + " " + title
                : affinity + " " + title + " " + new string('I', lap + 1);
        }

        static PassiveRegistry()
        {
            PadBranchesTo(WarriorPassives, BranchTarget);
            PadBranchesTo(RangerPassives, BranchTarget);
            PadBranchesTo(MagePassives, BranchTarget);
            PadBranchesTo(SummonerPassives, BranchTarget);

            IndexPassives();
        }

        // Short themed description of what a branch's minor nodes give, matching the
        // generic affinity bonus in EterniaStatsPlayer.
        public static string AffinityEffectText(string affinity)
        {
            return affinity switch
            {
                "Bleed" => "+melee power",
                "Combo" => "+melee speed",
                "Defense" => "+toughness",
                "Precision" => "+melee crit",
                "Rage" => "+melee power",
                "Control" => "+knockback",
                "Energy" => "+ranged power",
                "Bow" => "+ranged crit",
                "Gun" => "+fire rate",
                "Music" => "+mobility",
                "Elemental" => "+magic power",
                "Curse" => "+magic power",
                "Infinity" => "+mana",
                "Arcane" => "+mana regen",
                "Beast" => "+summon power",
                "Fusion" => "+summon speed",
                "Tech" => "+summon armor penetration",
                "Shadow" => "+summon power",
                _ => "+affinity"
            };
        }

        // The build-defining keystone at the end of each branch. Names are unique
        // (they never collide with notable/minor nodes). Effects live in
        // KeystonePlayer; these strings are just what the player reads.
        public static string KeystoneName(string affinity)
        {
            return affinity switch
            {
                "Bleed" => "Hemorrhagic Frenzy",
                "Combo" => "Perpetual Motion",
                "Defense" => "Immovable Object",
                "Precision" => "Assassin's Mark",
                "Rage" => "Death Wish",
                "Control" => "Juggernaut",
                "Energy" => "Meltdown",
                "Bow" => "Legend of the Hunt",
                "Gun" => "No Blind Spot",
                "Music" => "Grand Maestro",
                "Elemental" => "Avatar",
                "Curse" => "Pact of Ruin",
                "Infinity" => "Perpetuum",
                "Arcane" => "Ley Conduit",
                "Beast" => "Wild Hunt",
                "Fusion" => "Eternal Host",
                "Tech" => "Endless Assembly",
                "Shadow" => "Lichdom",
                _ => affinity + " Keystone"
            };
        }

        public static string KeystoneDescription(string affinity)
        {
            return affinity switch
            {
                // The old cost was -10% attack speed, which fought the subclass instead of
                // testing it: fewer swings means less Crimson Trail, so the keystone quietly
                // broke the resource it was supposed to complement. The price is now paid by
                // the finisher itself -- you hit harder all the time, and execute far less often.
                "Bleed" => "KEYSTONE: +20% melee damage, but Crimson Execution costs 25 more.",
                "Combo" => "KEYSTONE - FRENZY: while at max Combo, +15% melee damage, +10% attack speed and +8% damage reduction.",
                // It used to be +15% damage reduction for -25% move speed -- a price paid by a
                // class that has to hug its enemy to hit it at all. Conditional now, like FRENZY:
                // the shield up is the condition, and the Bastion pays it back.
                "Defense" => "KEYSTONE - IMMOVABLE OBJECT: with the shield up, +15% damage reduction and nothing knocks you back; the Retaliation returns everything absorbed TRIPLED.",
                "Precision" => "KEYSTONE: +30% melee crit, but -15% melee damage.",
                "Rage" => "KEYSTONE: +25% melee damage, but -40 max life.",
                "Control" => "KEYSTONE: +120% knockback and +12% melee, but -12% attack speed.",
                // It was OVERCHARGED CORE until 2026-12-05: +22% ranged damage for -12% ranged crit,
                // a flat trade any Ranger could buy, and nothing in it touched the heat. Held by
                // EnergyShooterPlayer now.
                "Energy" => "KEYSTONE - MELTDOWN: at 100% heat your weapon no longer locks: the heat leaves by itself as a free OVERLOAD (from the Awakening on), its line burning. The overheat still burns you.",
                // It was HAWKEYE until 2026-10-02: +30% ranged crit for -12% ranged damage, a flat
                // trade any Ranger could buy -- and its card never said that it also made every
                // eighth Perfect Shot Legendary. Held by ArcherPlayer now.
                "Bow" => "KEYSTONE - LEGEND OF THE HUNT: every 8th Perfect Shot is a LEGENDARY SHOT (80% harder than a plain arrow, +50% crit, through 40 defense, piercing everything), and a prey felled inside the Hawk's Eye keeps it open a second longer (3 s more at most).",
                // It was TRIGGER DISCIPLINE until 2026-10-07: +28% fire rate for -14% ranged damage, a flat
                // trade any Ranger could buy -- and its kills only lengthened the old automatic Dead Eye.
                // Held by GunslingerPlayer now.
                "Gun" => "KEYSTONE - NO BLIND SPOT: every Interrupt and every COUNTERSHOT you land readies Dead Eye at once (a boss's part still rests 20 seconds before it can be interrupted again).",
                "Music" => "KEYSTONE: +14% damage, but -12% damage reduction.",
                // It used to be a flat trade (+25% magic damage, +25% mana cost): nothing in it
                // touched the elements. Then CATACLYSM, all five Ultimates at once (2026-09-24), until
                // the Elementalist kept one element (2026-10-01): AVATAR, the element worn -- and since
                // the infusion took the Ultimate's place the same day, the infusion made longer and
                // its effect double. Held by ElementalistPlayer and the affinity global.
                "Elemental" => "KEYSTONE - AVATAR: your infusion lasts a quarter longer, and its element's effect is doubled -- the Inferno's blast (up to the whole hit), the Tidal Wave's freezes and its heal, the Cyclone's pierce, the Earthquake's shards and its stance.",
                // It used to be a flat trade (+30% magic damage, -40 max life) any Mage could buy:
                // nothing in it touched the Corruption. Held by CursedMagePlayer now, and the price
                // is the Collapse's own drain: "your power and your poison are the same thing".
                "Curse" => "KEYSTONE - PACT OF RUIN: over the Collapse line your spells hit 30% harder, and a Cursed Burst unleashed from over it is 15% stronger.",
                // It used to be -30% mana cost for -14% magic damage: a keystone that took
                // damage away from a subclass whose whole loop is "spend the well and hit
                // harder" fought the mechanic it sat on. Held by InfinityMagePlayer now.
                "Infinity" => "KEYSTONE - PERPETUUM: every spell of your arsenal cast during the Arcane Overload prolongs it (up to 3 s more), and when it ends the well refills to half.",
                "Arcane" => "KEYSTONE: +8 mana regen, but -40 max mana.",
                // It was APEX ALPHA until 2026-12-08: +30% summon damage for -1 minion, a flat trade any
                // Summoner could buy, and the Primal Form hit 20% harder. Held by BeastTamerPlayer now.
                "Beast" => "KEYSTONE - WILD HUNT: during the PRIMAL FORM the prey that die bleeding still feed Ferocity, and if the bar is full when the form ends, the hunt goes on: the form begins again at once, without resting (once; the second form ends with the rest).",
                // It was LIVING SWARM until 2026-12-06: +2 minions for -15% summon damage, a flat
                // trade any Summoner could buy, and nothing in it touched the Ascension. Held by
                // AdvancedSummonerPlayer now.
                "Fusion" => "KEYSTONE - ETERNAL HOST: every foe your summons kill during the Ascension prolongs it half a second (3 s more at most), and when it ends Command is left at a quarter.",
                // It was COMBAT PROTOCOL until 2026-12-10: +30% summon crit for -12% summon attack speed, a
                // flat trade any Summoner could buy -- and summons never land a crit. Held by
                // TechSummonerPlayer now.
                "Tech" => "KEYSTONE - ENDLESS ASSEMBLY: in the suit the scrap still falls from everything its weapon hits, and if the bar is full when the suit comes off on the clock, your drones ASSEMBLE again at once, without resting (once; the second suit ends with the rest).",
                "Shadow" => "KEYSTONE: +30% summon damage, but -40 max life.",
                _ => "KEYSTONE"
            };
        }

        private static void PadBranchesTo(List<PassiveNode> list, int perBranch)
        {
            var order = new List<string>();

            foreach (PassiveNode node in list)
            {
                if (!order.Contains(node.AffinityType))
                {
                    order.Add(node.AffinityType);
                }
            }

            var additions = new List<PassiveNode>();

            foreach (string affinity in order)
            {
                List<PassiveNode> branch =
                    list.FindAll(node => node.AffinityType == affinity);

                int have = branch.Count;
                string previous = branch[have - 1].Name;
                int previousCost = branch[have - 1].Cost;

                // An explicit shape continues ring by ring: the path node and the keystone
                // each need only the node before them.
                bool explicitShape = branch[0].HasExplicitShape;
                int nextTier = explicitShape ? branch[have - 1].Tier + 1 : -1;

                // Minor "path" nodes fill the branch up to one short of the target.
                // They always cost 1 and grant 2 affinity: they used to cost up to 2
                // for 1 affinity, which made the back half of every branch a dead
                // zone worth ~40x less per point than a notable node.
                for (int i = have; i < perBranch - 1; i++)
                {
                    int step = i - have;
                    string name = PathNodeName(affinity, step);

                    PassiveNode minor =
                        new PassiveNode(
                            name,
                            AffinityEffectText(affinity)
                                + " (deepens your " + affinity + " path)",
                            1,
                            affinity,
                            2,
                            previous);
                    minor.Kind = PassiveKind.Minor;

                    if (explicitShape)
                    {
                        minor.Tier = nextTier++;
                        minor.Requires = new[] { previous };
                    }

                    additions.Add(minor);
                    previous = name;
                    previousCost = 1;
                }

                // The branch's build-defining KEYSTONE caps it off. It is always the summit:
                // one point more than the node before it, never under 5. A branch padded with
                // 1-point path nodes keeps its 5; a branch authored to the end (Bleed, whose
                // last node costs 7) gets a keystone worth its place.
                int keystoneCost =
                    System.Math.Max(5, previousCost + 1);

                PassiveNode keystone =
                    new PassiveNode(
                        KeystoneName(affinity),
                        KeystoneDescription(affinity),
                        keystoneCost,
                        affinity,
                        3,
                        previous);
                keystone.Kind = PassiveKind.Keystone;

                if (explicitShape)
                {
                    keystone.Tier = nextTier;
                    keystone.Requires = new[] { previous };
                }

                additions.Add(keystone);
            }

            list.AddRange(additions);
        }
    }
}
