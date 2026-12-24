using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Progression;
using Eternia.Content.Systems;
using Eternia.Content.Items.Accessories;
using Eternia.Content.Items.Bosses;
using Eternia.Content.Items.Souls;
using Eternia.Content.Items.Weapons.Fighter;
using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Players;
using Eternia.Content.Souls;

namespace Eternia.Content.NPCs
{
    // The Eternal is the mod's only town NPC, and the one who hands out Souls. He does three
    // things no other part of the game does:
    //   1. gives you your Empty Soul (the entry point to everything),
    //   2. stocks gear FOR THE SOUL YOU CARRY -- his shop rebuilds itself per class, and
    //   3. reads where your soul is LEANING. Promotion is decided by whichever affinity you fed
    //      most, and nothing else in the game tells you which subclass you are heading toward.
    //      He does. Without him that is hidden information you only discover at the Wall of Flesh.
    //
    // [AutoloadHead] loads EternalNPC_Head.png as its head: the icon on the map, the minimap and
    // the housing menu. Without it the Eternal never showed on the map (the owner, 2026-12-20),
    // and it broke the OTHER townsfolk too (gros oeuf's report, 0.11): the game asks for head -1,
    // Main.DrawNPCHousesInWorld throws right after hanging his empty banner, and every banner
    // still to be drawn that frame is lost.
    [AutoloadHead]
    public class EternalNPC : ModNPC
    {
        private const string ShopName = "Shop";

        public override void SetStaticDefaults()
        {
            // EXPLICIT, not copied from the Guide -- all three numbers.
            //
            // The frame count used to be Main.npcFrameCount[NPCID.Guide], and that is what made
            // him come apart while walking: the sheet is 25 frames of 40x56, but the game slices
            // it by whatever number this holds. Nothing throws when the two disagree.
            //
            // The other two say which frames are which, and the sheet (tools/gen_eternal.ps1)
            // is drawn to match: 0 standing, 1 falling, 2-15 walking, then the 9 extra frames --
            // 16 sitting, 17-20 talking, 21-24 the throw (the 4 attack frames). Inherit the
            // Guide's counts (he has 26 frames) and sitting picks a walking frame.
            Main.npcFrameCount[NPC.type] = 25;
            NPCID.Sets.ExtraFramesCount[NPC.type] = 9;
            NPCID.Sets.AttackFrameCount[NPC.type] = 4;
            NPCID.Sets.DangerDetectRange[NPC.type] = 500;
            NPCID.Sets.AttackType[NPC.type] = 0;
            NPCID.Sets.AttackTime[NPC.type] = 90;
            NPCID.Sets.AttackAverageChance[NPC.type] = 30;
            NPCID.Sets.HatOffsetY[NPC.type] = 4;
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 18;
            NPC.height = 40;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 10;
            NPC.defense = 30;
            NPC.lifeMax = 250;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.5f;

            AnimationType = NPCID.Guide;
        }

        // Allow the Eternal to move into any vacant house so it stays available.
        public override bool CanTownNPCSpawn(int numTownNPCs) => true;

        // AttackType 0 (throwing) was set without saying what he throws, so the throw frames
        // played and nothing left his hand. He throws the light he carries: a pale bolt.
        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 18;
            knockback = 3f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 30;
            randExtraCooldown = 30;
        }

        public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
        {
            projType = ProjectileID.SapphireBolt;
            attackDelay = 12;   // the light leaves on the throw frame, not the wind-up
        }

        public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
        {
            multiplier = 11f;
            randomOffset = 1.5f;
        }

        public override List<string> SetNPCNameList() =>
            new List<string> { "Eternal" };

        public override bool CanChat() => true;

        // ==============================================================================
        // SHOP -- registered with a spare Empty Soul; everything else is stocked per-soul
        // in ModifyActiveShop, because what he sells depends on WHO YOU ARE.
        // ==============================================================================

        public override void AddShops()
        {
            new NPCShop(Type, ShopName)
                .Add(ModContent.ItemType<EmptySoul>(), Condition.Hardmode)
                .Register();
        }

        public override void ModifyActiveShop(string shopName, Item[] items)
        {
            // tModLoader hands over the FULL shop name ("ETERNIA/EternalNPC/Shop"), never the
            // short one. This compared against "Shop", so it always returned here and the
            // Eternal sold NOTHING before hardmode -- no starter gear, no Corrupted Soul Core --
            // and only the Empty Soul after. The owner: "no me sale que venda el Corrupted Soul
            // Core". Compare against what the database calls this shop.
            if (shopName != NPCShopDatabase.GetShopName(Type, ShopName))
            {
                return;
            }

            Player player = Main.LocalPlayer;
            var soul = player.GetModPlayer<EterniaPlayer>();

            // Starter gear for the soul you actually carry.
            switch (soul.ActiveSoul)
            {
                case SoulId.Warrior:
                    Stock(items, ModContent.ItemType<TrainingGauntlet>());
                    Stock(items, ModContent.ItemType<TrainingShield>());
                    Stock(items, ModContent.ItemType<SoulOfSteel>());
                    break;

                case SoulId.Mage:
                    Stock(items, ModContent.ItemType<ApprenticeWand>());
                    Stock(items, ModContent.ItemType<SoulOfEmber>());
                    break;

                case SoulId.Ranger:
                    Stock(items, ModContent.ItemType<TrainingBow>());
                    Stock(items, ModContent.ItemType<TrainingPistol>());
                    Stock(items, ModContent.ItemType<SoulOfTheHunt>());
                    break;

                case SoulId.Summoner:
                    Stock(items, ModContent.ItemType<TrainingWhip>());
                    Stock(items, ModContent.ItemType<SoulOfThePack>());
                    break;
            }

            // He can sense the dormant vessels and sell you the means to wake them -- a way to reach
            // the Prototypes without scavenging all the tech yourself.
            if (soul.HasClassSoulNow)
            {
                Stock(items, ModContent.ItemType<CorruptedSoulCore>(), Item.buyPrice(gold: 3));

                if (Main.hardMode)
                {
                    Stock(items, ModContent.ItemType<AwakenedSoulCore>(), Item.buyPrice(gold: 12));
                }
            }

            // Once the world turns, he will sell you a way out of your build -- for a fortune.
            if (Main.hardMode && soul.HasClassSoulNow)
            {
                Stock(items, ModContent.ItemType<SoulReforge>(), Item.buyPrice(gold: 25));
            }
        }

        private static void Stock(Item[] items, int type, int overridePrice = 0)
        {
            for (int i = 0; i < items.Length - 1; i++)
            {
                if (items[i] == null || items[i].type == ItemID.None)
                {
                    items[i] = new Item(type);

                    if (overridePrice > 0)
                    {
                        items[i].shopCustomPrice = overridePrice;
                    }

                    return;
                }
            }
        }

        // ==============================================================================
        // CHAT
        // ==============================================================================

        public override string GetChat()
        {
            Player player = Main.LocalPlayer;
            var soul = player.GetModPlayer<EterniaPlayer>();
            var sub = player.GetModPlayer<SubclassPlayer>();

            if (!SoulInventory.HasAnySoulItem(player))
            {
                return "I sense the emptiness within you... your soul has not yet awakened.";
            }

            if (soul.EffectiveSoul == SoulId.Empty)
            {
                return "Your Empty Soul sustains you, but you have not yet chosen a base class.";
            }

            if (!soul.HasClassSoulNow)
            {
                return "You already carry a Soul. Equip it before asking me for another.";
            }

            string className = SoulRules.GetDisplayName(soul.ActiveSoul);
            string baseClass = ClassPromotionRules.GetBaseClassName(soul.ActiveSoul);

            // Already promoted -- speak to who they became.
            if (Main.hardMode && sub.CurrentSubclass != baseClass)
            {
                return $"You walk as {sub.CurrentSubclass} now. The soul remembers every point you spent to get here.";
            }

            // The Wall has fallen, but the Awakening also waits for level 20 (LevelCapRules).
            if (Main.hardMode &&
                player.GetModPlayer<EterniaLevelPlayer>().level < LevelCapRules.PromotionLevel)
            {
                return $"The Wall has fallen, {className}, but your soul is too young to awaken. At level {LevelCapRules.PromotionLevel} it will.";
            }

            if (Main.hardMode)
            {
                return $"The world has turned, {className}, yet your soul leans nowhere. Feed a branch of your tree and it will choose for you.";
            }

            if (sub.DominantAffinityValue() <= 0)
            {
                return $"Your base class is {className}. Spend your passive points -- the branch you feed decides who you awaken as.";
            }

            return $"Your base class is {className}. I can see where your soul is leaning. Ask, and I will tell you.";
        }

        public override void SetChatButtons(ref string button, ref string button2)
        {
            Player player = Main.LocalPlayer;

            if (!SoulInventory.HasAnySoulItem(player))
            {
                button = "Empty Soul";
                button2 = "";
                return;
            }

            button = Language.GetTextValue("LegacyInterface.28"); // "Shop"
            button2 = player.GetModPlayer<EterniaPlayer>().HasClassSoul ? "Read my soul" : "";
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            Player player = Main.LocalPlayer;

            if (firstButton)
            {
                if (!SoulInventory.HasAnySoulItem(player))
                {
                    GiveEmptySoul(player);
                    return;
                }

                shopName = ShopName;
                return;
            }

            ReadSoul(player);
        }

        // ==============================================================================
        // "READ MY SOUL" -- the one place the game will tell you where you are heading.
        // ==============================================================================

        private static void ReadSoul(Player player)
        {
            var soul = player.GetModPlayer<EterniaPlayer>();
            var sub = player.GetModPlayer<SubclassPlayer>();

            if (!soul.HasClassSoulNow)
            {
                Main.NewText("You carry no class Soul. There is nothing in you to read.", 255, 120, 120);
                return;
            }

            // The Eternal can feel how far you have ascended your Soul.
            var ascension = player.GetModPlayer<SoulAscensionPlayer>();

            if (ascension.SoulTier > 0)
            {
                Main.NewText(
                    ascension.SoulTier >= SoulAscensionPlayer.MaxTier
                        ? "Your Soul burns at its peak -- fully ascended."
                        : $"Your Soul has ascended to Tier {ascension.SoulTier} of {SoulAscensionPlayer.MaxTier}. I could take it further.",
                    255, 220, 120);
            }

            // How far this world lets the soul grow, and what raises it (LevelCaps): every boss of
            // the list the world has not yet beaten.
            int level = player.GetModPlayer<EterniaLevelPlayer>().level;
            int cap = LevelCaps.Current();
            string breaker = LevelCaps.NextBreaker();

            Main.NewText(
                breaker.Length == 0
                    ? $"Your soul may grow to level {cap}, as far as any soul can."
                    : level >= cap
                        ? $"Your soul has grown as far as this world allows (level {cap}). Every boss this world has not yet beaten raises the limit -- {breaker} is the next -- and nothing you earn meanwhile is lost."
                        : $"This world lets your soul grow to level {cap}. Every boss it has not yet beaten raises the limit; {breaker} is the next.",
                120, 190, 255);

            string affinity = sub.DominantAffinityName();
            int value = sub.DominantAffinityValue();
            string baseClass = ClassPromotionRules.GetBaseClassName(soul.ActiveSoul);

            var accent = new Color(180, 140, 255);

            if (value <= 0)
            {
                Main.NewText(
                    "Your soul leans nowhere. Every passive you unlock feeds an affinity, and the " +
                    "strongest affinity is the subclass you will awaken as.",
                    accent.R, accent.G, accent.B);
                return;
            }

            // Already promoted: tell them what sealed it, then -- the part that matters -- that
            // their mechanic is NOT finished. Nothing else in the game says the subclass
            // mechanic keeps growing, so a promoted player reads it as a fixed reward.
            if (Main.hardMode && sub.CurrentSubclass != baseClass)
            {
                // A panel rather than chat lines: this is the one screen that explains your
                // build, and chat is where combat spam lives. The rung is drawn as pips there,
                // which reads faster than any wording of "1 of 3".
                Content.UI.SoulReadingUI.Show(
                    sub.CurrentSubclass,
                    AwakeningCeremony.MechanicOf(sub.CurrentSubclass),
                    $"{affinity} affinity ({value}) sealed this path",
                    MechanicGrowthLine(sub.CurrentSubclass),
                    MechanicTier.Current(),
                    MechanicTier.Perfected,
                    accent);

                Main.NewText(
                    "A Soul Reforge would undo it -- and cost you dearly.",
                    200, 160, 160);
                return;
            }

            // Not promoted yet: the useful case. Tell them where they are going.
            Main.NewText(
                $"Your soul leans toward {affinity} ({value}).",
                accent.R, accent.G, accent.B);

            string predicted = sub.PredictedSubclass();

            // The Awakening asks for the Wall AND level 20 (LevelCapRules.PromotionLevel).
            bool young = level < LevelCapRules.PromotionLevel;

            Main.NewText(
                Main.hardMode
                    ? young
                        ? $"At level {LevelCapRules.PromotionLevel} you will awaken as {predicted}. You are level {level}."
                        : $"Feed it further and you will awaken as {predicted}."
                    : young
                        ? $"When the Wall of Flesh falls and you reach level {LevelCapRules.PromotionLevel}, you will awaken as {predicted}."
                        : $"If the Wall of Flesh fell today, you would awaken as {predicted}.",
                accent.R, accent.G, accent.B);

            // The Elementalist keeps ONE element (2026-10-01): the chain of the Elemental branch fed
            // most. The soul says which, before the Wall seals the path.
            if (predicted == "Elementalist")
            {
                var elementalist = Main.LocalPlayer.GetModPlayer<ElementalistPlayer>();
                int element = elementalist.ElementFromTree();

                Main.NewText(
                    $"The element that answers you is {ElementalAttunement.Names[element]}: the chain you fed most. Feed another, and another answers.",
                    accent.R, accent.G, accent.B);
            }

            // A path that is still being built (ReleaseState): said here, before the Wall seals
            // it, because the Workshop page is not something a player rereads mid-run.
            string note = ReleaseState.InProgressNote(predicted);

            if (note.Length > 0)
            {
                Main.NewText(note, 255, 170, 80);
            }
        }

        // ONE line about what the next milestone brings. A subclass whose mechanic changes in
        // KIND describes that change; everyone else gets the shared promise. They are never
        // both printed: the generic line only restated the same milestone in vaguer words,
        // which read as the Eternal repeating himself.
        private static string MechanicGrowthLine(string subclass)
        {
            // The Peleador's gates: three at the Awakening, the fourth at Plantera, the fifth at
            // the Moon Lord (FighterGates).
            if (subclass == "Fighter")
            {
                if (!NPC.downedPlantBoss)
                {
                    return "Three gates answer you now: Breath, Pulse and Blood -- one sacrifice each, at " +
                        "max Combo, one on top of the other. When Plantera falls a fourth sacrifice will open " +
                        "the Gate of Bone -- the body that no longer gives.";
                }

                if (!NPC.downedMoonlord)
                {
                    return "The Gate of Bone is yours. When the Moon Lord falls the last gate opens: a fifth " +
                        "sacrifice, the Gate of Dusk, which closes with a Gancho of its own.";
                }

                return "All five gates answer you. Only ascending your Soul carries the chain further.";
            }

            // The Escudero's Bastion: the Retaliation learns to stun at Plantera and to heal at
            // the Moon Lord (GuardianBastion); the reflect hardens with it.
            if (subclass == "Guardian")
            {
                if (!NPC.downedPlantBoss)
                {
                    return "Hold the line with the shield up to build Guard; full, plant it for a Bastion and " +
                        "everything it absorbs comes back doubled. When Plantera falls the Retaliation will " +
                        "STUN what it hits, and the reflect will return every blow in full.";
                }

                if (!NPC.downedMoonlord)
                {
                    return "Your Retaliation stuns. When the Moon Lord falls a tenth of what it returns will " +
                        "come back to you as life, and the reflect will exceed the wound.";
                }

                return "Your wall is complete: the Retaliation stuns and heals, the reflect exceeds the wound. " +
                    "Only ascending your Soul carries it further.";
            }

            // The Infinity Mage's well: the Overload learns to spare half the well at Plantera
            // and the whole of it at the Moon Lord (InfinityOverflow).
            if (subclass == "Infinity Mage")
            {
                if (!NPC.downedPlantBoss)
                {
                    return "Your spells fill the well -- never another subclass's weapon -- and the well weighs on them; full, open the Arcane " +
                        "Overload -- they cast free and harder, drops of mana orbit you and fire with them, your mana shields you -- and it burns the whole well. When " +
                        "Plantera falls half the well will survive it, and the key will rest half as long.";
                }

                if (!NPC.downedMoonlord)
                {
                    return "Half your well survives the Overload. When the Moon Lord falls the whole of it will, " +
                        "and the Overload will run half again as long: the mana will truly loop.";
                }

                return "Your well is bottomless: the Overload spares it whole and runs long. Only ascending your " +
                    "Soul carries it further.";
            }

            if (subclass != "Swordsman")
            {
                return MechanicTier.NextMilestoneHint();
            }

            if (!NPC.downedPlantBoss)
            {
                return "When Plantera falls your execution will open its own wounds -- it will " +
                    "no longer need you to bleed them first, and it will reach further.";
            }

            if (!NPC.downedMoonlord)
            {
                return "Your execution already opens its own wounds. When the Moon Lord falls " +
                    "it will stop wounding the dying and simply erase them.";
            }

            return "Your execution is complete: all that bleeds within the zone dies outright. " +
                "Only ascending your Soul widens that mercy further.";
        }

        private static void GiveEmptySoul(Player player)
        {
            if (SoulInventory.HasAnySoulItem(player))
            {
                Main.NewText("You already possess a Soul.", 255, 80, 80);
                return;
            }

            player.QuickSpawnItem(
                player.GetSource_GiftOrReward(),
                ModContent.ItemType<EmptySoul>());

            Main.NewText(
                "You received an Empty Soul. Craft it into Warrior, Mage, Ranger or Summoner from your inventory, then EQUIP it in an accessory slot.",
                150, 100, 255);
        }
    }
}
