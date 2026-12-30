using System.Collections.Generic;

using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Globals;
using Eternia.Content.Players;
using Eternia.Content.Souls;
using Eternia.Content.Taming;
using Eternia.Content.UI;

namespace Eternia.Content.NPCs
{
    // THE BEASTKEEPER (D-103, 2026-12-30): a traveller in furs with a great pot on their back, who cooks for wild beasts.
    // The owner: "estaria bueno meter un npc que te ayude a descubrir con que puedes tamear a los animales". They do two
    // things: lend you the FIELD GUIDE (Content/UI/BeastGuideUI.cs), where they also teach you to tame each creature for a
    // piece of what it drops (D-104, BeastLessons), and sell a net and ONE simple food of each kind (TameFood.Sold). The golden foods and the mythic delicacies are for you to find and cook (the owner's choice).
    //
    // They come to a free house once anybody in the world carries a Summoner's Soul. The sheet, head included, is drawn by
    // tools/gen_beastkeeper.js on the Merchant's own 25 frames: 0 standing, 1 falling, 2-15 walking, 16-17 the hands,
    // 18 sitting, 19 speaking, 20 blinking, 21-24 the throw.
    //
    // [AutoloadHead] is not optional: without a head the banners of every house break (D-076).
    [AutoloadHead]
    public class BeastkeeperNPC : ModNPC
    {
        private const string ShopName = "Shop";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 25;
            NPCID.Sets.ExtraFramesCount[Type] = 9;
            NPCID.Sets.AttackFrameCount[Type] = 4;
            NPCID.Sets.DangerDetectRange[Type] = 500;
            NPCID.Sets.AttackType[Type] = 0;
            NPCID.Sets.AttackTime[Type] = 90;
            NPCID.Sets.AttackAverageChance[Type] = 30;
            NPCID.Sets.HatOffsetY[Type] = 4;
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 18;
            NPC.height = 40;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 10;
            NPC.defense = 15;
            NPC.lifeMax = 250;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.5f;

            AnimationType = NPCID.Merchant;
        }

        // The server asks (a Soul is a worn accessory, so it knows everybody's).
        public override bool CanTownNPCSpawn(int numTownNPCs)
        {
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];

                if (player.active && player.GetModPlayer<EterniaPlayer>().EffectiveSoul == SoulId.Summoner)
                {
                    return true;
                }
            }

            return false;
        }

        public override List<string> SetNPCNameList() =>
            new List<string> { "Bramble", "Hazel", "Tansy", "Rowan", "Sorrel", "Juniper", "Burdock", "Moss" };

        public override bool CanChat() => true;

        // A soup bone, thrown.
        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 16;
            knockback = 4f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 30;
            randExtraCooldown = 30;
        }

        public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
        {
            projType = ProjectileID.Bone;
            attackDelay = 12;
        }

        public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
        {
            multiplier = 10f;
            gravityCorrection = 2f;
            randomOffset = 1.5f;
        }

        // --- The pantry ---------------------------------------------------------------------------

        public override void AddShops()
        {
            var shop = new NPCShop(Type, ShopName).Add(ItemID.BugNet);

            foreach (int food in TameFood.Sold)
            {
                // Fruit is dear in the game's own price (1 gold): the first meals of a Summoner cost half of that. Not less, or
                // with every discount there is it could be bought here and sold for more.
                shop.Add(food == ItemID.Apple ? new Item(food) { shopCustomPrice = Item.buyPrice(silver: 50) } : new Item(food));
            }

            shop.Register();
        }

        // --- Talk ---------------------------------------------------------------------------------

        public override string GetChat()
        {
            Player player = Main.LocalPlayer;
            var taming = player.GetModPlayer<BeastTamingPlayer>();

            if (!taming.IsSummoner())
            {
                return Line("NoSoul");
            }

            // What a lesson costs, in your bag: that is always the talk.
            if (Lesson(taming, true, out TameSpecies lesson))
            {
                return Line("Payment", Lang.GetItemNameValue(BeastLessons.Of(lesson).Item), lesson.DisplayName);
            }

            // Something in the bag that a creature you do not have would come for: half the time, that is the talk.
            if (Main.rand.NextBool() && Craving(player, taming, out TameSpecies species, out Item food))
            {
                return Line("Craving", species.DisplayName, food.Name);
            }

            if (taming.StableCount == 0 && Main.rand.NextBool())
            {
                return Line("First");
            }

            if (Main.rand.NextBool(3) && Lesson(taming, false, out lesson))
            {
                BeastLesson cost = BeastLessons.Of(lesson);
                return Line("Errand", lesson.DisplayName, cost.Count, Lang.GetItemNameValue(cost.Item));
            }

            return Line("Tip" + Main.rand.Next(1, 7));
        }

        // A creature you have still to learn, any of them: one you can pay for, or one you cannot yet.
        private static bool Lesson(BeastTamingPlayer taming, bool payable, out TameSpecies species)
        {
            int start = Main.rand.Next(TameSpeciesRegistry.All.Length);

            for (int n = 0; n < TameSpeciesRegistry.All.Length; n++)
            {
                species = TameSpeciesRegistry.All[(start + n) % TameSpeciesRegistry.All.Length];

                if (!taming.Knows(species) && TamingGlobalNPC.CanTame(taming.Player, species) &&
                    (!species.TamerOnly || Main.hardMode) && taming.CanLearn(species) == payable)
                {
                    return true;
                }
            }

            species = null;
            return false;
        }

        private string Line(string key, params object[] args) => this.GetLocalization("Chat." + key).Format(args);

        private static bool Craving(Player player, BeastTamingPlayer taming, out TameSpecies species, out Item food)
        {
            int start = Main.rand.Next(TameSpeciesRegistry.All.Length);

            for (int n = 0; n < TameSpeciesRegistry.All.Length; n++)
            {
                species = TameSpeciesRegistry.All[(start + n) % TameSpeciesRegistry.All.Length];

                if (taming.Has(species) || !taming.Knows(species) || (species.TamerOnly && !Main.hardMode))
                {
                    continue;
                }

                for (int i = 0; i < 50; i++)
                {
                    food = player.inventory[i];

                    if (!food.IsAir && TameFood.Accepts(species.Diet, food.type))
                    {
                        return true;
                    }
                }
            }

            species = null;
            food = null;
            return false;
        }

        public override void SetChatButtons(ref string button, ref string button2)
        {
            button = Language.GetTextValue("LegacyInterface.28"); // "Shop"
            button2 = Language.GetTextValue("Mods.ETERNIA.BeastGuide.Title");
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            if (firstButton)
            {
                shopName = ShopName;
                return;
            }

            // The book opens where the talk was: the chat closes first, and the bag with it, or they would lie one on another.
            Main.CloseNPCChatOrSign();
            Main.playerInventory = false;
            BeastGuideUI.OpenPanel();
        }
    }
}
