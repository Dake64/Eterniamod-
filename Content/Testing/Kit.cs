using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Souls;
using Eternia.Content.Passives;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Souls;
using Eternia.Content.Systems;
using Eternia.Content.Taming;

namespace Eternia.Content.Testing
{
    // What /eternia kit does (KitCommand, D-101). The things come from tools\kits.txt, made from the guides' own roads
    // (tools/gen_kits.js); the level, the points and the subclass go through the mod's own rules, as if they had been played for.
    public static class Kit
    {
        public readonly record struct Stop(string Id, string Name, string How, string[] Alias);

        public readonly record struct Path(string Name, SoulId Soul, string[] Alias);

        // In the guides' order (tools/guides/routes.js): each means "ready to fight it", with all before it beaten.
        public static readonly Stop[] Stops =
        {
            new("KS", "el King Slime", "usa la Slime Crown.", new[] { "kingslime", "reyslime" }),
            new("EYE", "el Eye of Cthulhu", "de noche, usa el Suspicious Looking Eye.", new[] { "ojo", "eyeofcthulhu", "eye" }),
            new("EVIL", "el Eater of Worlds o el Brain of Cthulhu", "en la Corruption o el Crimson, usa lo que llevas en la mochila.", new[] { "eater", "brain", "cerebro", "devorador" }),
            new("BEE", "la Queen Bee", "en la jungla, usa la Abeemination.", new[] { "abeja", "queenbee", "bee", "reinaabeja" }),
            new("SKEL", "Skeletron", "/eternia jefe (lo trae, y se hace de noche).", new[] { "skeletron", "esqueletron" }),
            new("DEER", "Deerclops", "en la nieve, usa la Deer Thing.", new[] { "deerclops", "ciervo" }),
            new("P1", "el Prototype-01", "usa el Corrupted Soul Core.", new[] { "prototipo1", "prototype01", "prototype1", "p1" }),
            new("WALL", "el Wall of Flesh", "tira el Guide Voodoo Doll a la lava del Inframundo, con el Guía vivo.", new[] { "muro", "wallofflesh", "wall", "murodecarne" }),
            new("QS", "la Queen Slime", "/eternia jefe (lo trae; el Gelatin Crystal solo funciona en el Hallow).", new[] { "queenslime", "reinaslime" }),
            new("TWINS", "los Twins", "de noche, usa el Mechanical Eye.", new[] { "gemelos", "twins", "thetwins" }),
            new("DEST", "el Destroyer", "de noche, usa el Mechanical Worm.", new[] { "destroyer", "destructor", "thedestroyer" }),
            new("PRIME", "Skeletron Prime", "de noche, usa la Mechanical Skull.", new[] { "prime", "skeletronprime" }),
            new("P2", "el Prototype-02", "usa el Awakened Soul Core.", new[] { "prototipo2", "prototype02", "prototype2", "p2" }),
            new("PLANT", "Plantera", "baja a la jungla subterránea y escribe /eternia jefe.", new[] { "plantera" }),
            new("GOLEM", "Golem", "en el altar del templo de la jungla, usa la Lihzahrd Power Cell.", new[] { "golem" }),
            new("FISH", "el Duke Fishron o la Empress of Light", "Duke: pesca en el mar con la Truffle Worm. Empress: de noche, suelta la Prismatic Lacewing y mátala.", new[] { "duke", "fishron", "empress", "emperatriz", "dukefishron" }),
            new("CULT", "el Lunatic Cultist", "/eternia jefe (lo trae).", new[] { "cultista", "cultist", "lunaticcultist" }),
            new("ML", "el Moon Lord", "usa el Celestial Sigil.", new[] { "moonlord", "lunar", "senordelaluna", "señordelaluna", "ml" }),
            new("END", "lo que quieras", "es el equipo final, con el Moon Lord ya vencido.", new[] { "final", "end" })
        };

        public static readonly Path[] Subclasses =
        {
            new("Swordsman", SoulId.Warrior, new[] { "swordsman", "espadachin", "espadachín", "espada" }),
            new("Fighter", SoulId.Warrior, new[] { "fighter", "peleador", "puños" }),
            new("Guardian", SoulId.Warrior, new[] { "guardian", "guardián", "escudero", "escudo" }),
            new("Infinity Mage", SoulId.Mage, new[] { "infinity", "infinito", "infinitymage" }),
            new("Cursed Mage", SoulId.Mage, new[] { "cursed", "maldito", "cursedmage" }),
            new("Elementalist", SoulId.Mage, new[] { "elementalist", "elementalista" }),
            new("Archer", SoulId.Ranger, new[] { "archer", "arquero" }),
            new("Gunslinger", SoulId.Ranger, new[] { "gunslinger", "pistolero" }),
            new("Energy Gunner", SoulId.Ranger, new[] { "energy", "energia", "energía", "energygunner" }),
            new("Beast Tamer", SoulId.Summoner, new[] { "beast", "domador", "bestias", "beasttamer" }),
            new("Advanced Summoner", SoulId.Summoner, new[] { "advanced", "avanzado", "legion", "legión", "advancedsummoner" }),
            new("Tech Summoner", SoulId.Summoner, new[] { "tech", "drones", "techsummoner" })
        };

        // The four nothing in a bag can wake: in a new world there is no Old Man, no bulb, no cultists and no Hallow for the Gelatin
        // Crystal. 0 for the rest.
        public static int Bring(Player player, int stop)
        {
            int boss = Stops[stop].Id switch
            {
                "SKEL" => NPCID.SkeletronHead,
                "QS" => NPCID.QueenSlimeBoss,
                "PLANT" => NPCID.Plantera,
                "CULT" => NPCID.CultistBoss,
                _ => 0
            };

            if (boss == 0 || NPC.AnyNPCs(boss))
            {
                return boss;
            }

            if (boss == NPCID.SkeletronHead)
            {
                Main.dayTime = false;
                Main.time = 0.0;
            }

            NPC.SpawnOnPlayer(player.whoAmI, boss);
            return boss;
        }

        // As it is typed, or its beginning if it can only be one ("plan", "sword").
        public static int FindStop(string typed) => Find(Stops.Select(s => s.Alias).ToArray(), typed);

        public static string FindSubclass(string typed)
        {
            int i = Find(Subclasses.Select(s => s.Alias).ToArray(), typed);
            return i < 0 ? null : Subclasses[i].Name;
        }

        private static int Find(string[][] all, string typed)
        {
            string word = (typed ?? "").ToLowerInvariant().Replace("-", "").Replace("_", "").Replace(" ", "");
            int whole = Array.FindIndex(all, names => names.Contains(word));

            if (whole >= 0 || word.Length < 3)
            {
                return whole;
            }

            int[] some = Enumerable.Range(0, all.Length).Where(i => all[i].Any(n => n.StartsWith(word))).ToArray();
            return some.Length == 1 ? some[0] : -1;
        }

        // Null when everything was given; if not, what could not be. THE CALLER has made sure the character and the world are for tests.
        public static string Give(Player player, string subclass, int stop, string[] table)
        {
            string[] row = table.Select(l => l.Split('|')).FirstOrDefault(c => c.Length == 8 && c[0] == subclass && c[1] == Stops[stop].Id);

            if (row == null)
            {
                return $"tools\\kits.txt no tiene {subclass} contra {Stops[stop].Id} (node tools/gen_kits.js)";
            }

            var missing = new List<string>();
            SoulId soul = Subclasses.First(s => s.Name == subclass).Soul;

            SetWorld(stop);
            Grow(player, subclass, soul);
            Dress(player, soul, row, missing);

            if (row[7].Length > 0)
            {
                FillStable(player, row[7].Split(' '), missing);
            }

            Recipe.FindRecipes();
            return missing.Count == 0 ? null : string.Join(", ", missing);
        }

        // Every boss before this one has fallen in this world, and none from it on.
        private static void SetWorld(int stop)
        {
            bool Past(string id) => Array.FindIndex(Stops, s => s.Id == id) < stop;

            NPC.downedSlimeKing = Past("KS");
            NPC.downedBoss1 = Past("EYE");
            NPC.downedBoss2 = Past("EVIL");
            NPC.downedQueenBee = Past("BEE");
            NPC.downedBoss3 = Past("SKEL");
            NPC.downedDeerclops = Past("DEER");
            EterniaDownedBosses.DownedPrototype01 = Past("P1");
            Main.hardMode = Past("WALL");
            NPC.downedQueenSlime = Past("QS");
            NPC.downedMechBoss2 = Past("TWINS");
            NPC.downedMechBoss1 = Past("DEST");
            NPC.downedMechBoss3 = Past("PRIME");
            NPC.downedMechBossAny = NPC.downedMechBoss1 || NPC.downedMechBoss2 || NPC.downedMechBoss3;
            EterniaDownedBosses.DownedPrototype02 = Past("P2");
            NPC.downedPlantBoss = Past("PLANT");
            NPC.downedGolemBoss = Past("GOLEM");
            NPC.downedFishron = NPC.downedEmpressOfLight = Past("FISH");
            NPC.downedAncientCultist = Past("CULT");
            NPC.downedTowerSolar = NPC.downedTowerVortex = NPC.downedTowerNebula = NPC.downedTowerStardust = Past("CULT");
            NPC.downedMoonlord = Past("ML");
        }

        // The level the world allows, its points spent the plain way (a third in life, a third in damage, a third in what the class
        // lives on) and the passives of its own branch, in order, as far as they reach.
        private static void Grow(Player player, string subclass, SoulId soul)
        {
            var level = player.GetModPlayer<EterniaLevelPlayer>();
            var stats = player.GetModPlayer<EterniaStatsPlayer>();
            var worn = player.GetModPlayer<EterniaPlayer>();

            // (the Soul it will wear, from now: the passives ask for it)
            worn.PreUpdate();
            worn.ActivateSoul(soul);
            ProgressionService.ResetPassives(player);

            level.LoadData(new Terraria.ModLoader.IO.TagCompound
            {
                ["level"] = LevelCaps.Current(),
                ["currentExp"] = 0
            });
            level.passivePoints = level.level - 1;
            stats.Vitality = stats.Power = stats.Precision = stats.Agility = stats.Focus = 0;
            stats.StatPoints = 3 * (level.level - 1);

            StatId third = soul switch
            {
                SoulId.Warrior => StatId.Agility,
                SoulId.Mage => StatId.Focus,
                SoulId.Ranger => StatId.Precision,
                _ => StatId.Power
            };

            ProgressionService.TrySpendStatPoints(player, StatId.Vitality, level.level - 1);
            ProgressionService.TrySpendStatPoints(player, StatId.Power, level.level - 1);
            ProgressionService.TrySpendStatPoints(player, third, level.level - 1);

            List<PassiveNode> branch = PassiveRegistry.GetBranch(soul, ClassPromotionRules.PromotionAffinity[subclass]);

            while (branch.Any(node => ProgressionService.TryUnlockPassive(player, node)))
            {
            }

            // What it had awakened as before is forgotten: it awakens again from its passives (SubclassPlayer).
            player.GetModPlayer<SubclassPlayer>().ReceiveLocks(null, null, null, null);

            // (the level cap it finds is the one it has: no LIMIT BROKEN at every kit)
            level.OnEnterWorld();
        }

        private static void Dress(Player player, SoulId soul, string[] row, List<string> missing)
        {
            foreach (Item[] bag in new[] { player.inventory, player.armor, player.dye, player.miscEquips })
            {
                for (int i = 0; i < bag.Length; i++)
                {
                    bag[i] = new Item();
                }
            }

            foreach (Projectile mine in Main.projectile)
            {
                if (mine.active && mine.owner == player.whoAmI && mine.minion)
                {
                    mine.active = false;
                }
            }

            string[] weapons = row[2].Split(' '), armour = row[3].Split(' '), worn = row[4].Split(' '), rest = row[5].Split(' ');
            int next = 0, ammo = 54;

            foreach (string weapon in weapons)
            {
                player.inventory[next++] = Make(weapon, missing);
            }

            for (int i = 0; i < 3; i++)
            {
                player.armor[i] = Make(armour[i], missing);
            }

            // the Soul first, and what does not fit goes in the bag
            player.armor[3] = new Item(soul switch
            {
                SoulId.Warrior => ModContent.ItemType<WarriorSoul>(),
                SoulId.Mage => ModContent.ItemType<MageSoul>(),
                SoulId.Ranger => ModContent.ItemType<RangerSoul>(),
                _ => ModContent.ItemType<SummonerSoul>()
            });

            for (int i = 0; i < worn.Length; i++)
            {
                Item piece = Make(worn[i], missing);

                if (i < 4)
                {
                    player.armor[4 + i] = piece;
                }
                else
                {
                    player.inventory[next++] = piece;
                }
            }

            foreach (string thing in rest)
            {
                Item item = Make(thing, missing);

                if (item.IsAir || thing.StartsWith(WorldGen.crimson ? nameof(ItemID.WormFood) : nameof(ItemID.BloodySpine)))
                {
                    continue;
                }

                if (Main.projHook[item.shoot])
                {
                    player.miscEquips[4] = item;
                }
                else if (item.ammo > 0 && item.maxStack > 1 && ammo < 58)
                {
                    player.inventory[ammo++] = item;
                }
                else
                {
                    player.inventory[next++] = item;
                }
            }

            string[] life = row[6].Split(' ');
            player.ConsumedLifeCrystals = int.Parse(life[0]);
            player.ConsumedLifeFruit = int.Parse(life[1]);
            player.ConsumedManaCrystals = int.Parse(life[2]);
            player.statLifeMax = 100 + 20 * player.ConsumedLifeCrystals + 5 * player.ConsumedLifeFruit;
            player.statManaMax = 20 + 20 * player.ConsumedManaCrystals;
            player.statLife = player.statLifeMax;
            player.statMana = player.statManaMax;
            player.selectedItem = 0;
        }

        // "HealingPotion:30": one of ours or one of the game's, and how many.
        private static Item Make(string thing, List<string> missing)
        {
            string[] parts = thing.Split(':');
            int type = ModContent.TryFind("ETERNIA", parts[0], out ModItem ours) ? ours.Type :
                ItemID.Search.TryGetId(parts[0], out int id) ? id : 0;

            if (type <= 0)
            {
                missing.Add(parts[0]);
                return new Item();
            }

            var item = new Item(type);
            item.stack = parts.Length > 1 ? Math.Min(int.Parse(parts[1]), item.maxStack) : 1;
            return item;
        }

        // The Beast Tamer's: the creatures it could have by then, half grown. All in the pack and the newest leads: the whistle calls
        // the leader, then from the newest to the oldest, as many as fit.
        private static void FillStable(Player player, string[] creatures, List<string> missing)
        {
            var taming = player.GetModPlayer<BeastTamingPlayer>();

            foreach (TamedCreature old in taming.Stable.ToArray())
            {
                taming.Release(old);
            }

            // (what it brings it knows; the other lessons are to learn, D-104)
            taming.ForgetLessons();

            foreach (string name in creatures.Reverse())
            {
                int index = TameSpeciesRegistry.All.ToList().FindIndex(s => s.Id == name);

                if (index < 0)
                {
                    missing.Add(name);
                    continue;
                }

                TameSpecies species = TameSpeciesRegistry.Get(index);
                TamedCreature creature = taming.Enrol(index, species.DefaultLook, 50);
                creature.Level = Math.Max(1, species.MaxLevel / 2);
                creature.InPack = true;
                taming.SetLeader(creature);
            }
        }
    }
}
