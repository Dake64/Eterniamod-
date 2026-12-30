using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

using Eternia.Content.Buffs;
using Eternia.Content.Globals;
using ETERNIA;
using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Souls;
using Eternia.Content.Taming;

namespace Eternia.Content.Players
{
    // The tamer's side of taming (D-053, docs/beast-tamer-taming.md). The creature's side (the
    // subdued state, the bar, the hits) is TamingGlobalNPC. Here: the Stable (every creature you
    // tamed, saved with the player), feeding (with its food in hand, click your subdued creature),
    // the arrival of a fresh tame, and (step 3) a creature's wounds, fainting and cures -- a tamer
    // whip's lash and FEED in the Stable. Any Summoner tames the creatures from before the Wall.
    //
    // Until 2026-12-07 a whip strike on a weakened creature had a 30-90% CHANCE to tame one of six
    // beasts drawn by the mod and handed you a staff. That list ("TamedBeasts") is not loaded any
    // more: those beasts went back to the wild and the player is told once.
    public class BeastTamingPlayer : ModPlayer
    {
        public List<TamedCreature> Stable = new List<TamedCreature>();

        private int nextId = 1;
        private int hintCooldown;
        private bool oldBeastsReleased;

        // The long whistle (TamerWhistle): while it lasts nothing hurts the ones at your side, and when it may be blown again.
        private uint heelUntil;
        private uint heelRest;

        public bool Heeling => Main.GameUpdateCount <= heelUntil;

        public void Heel() => heelUntil = Main.GameUpdateCount + 2;

        public bool HeelReady()
        {
            if (Main.GameUpdateCount < heelRest)
            {
                Hint(Player.Hitbox, $"your pack needs {(heelRest - Main.GameUpdateCount + 59) / 60} s more");
                return false;
            }

            heelRest = Main.GameUpdateCount + TamerWhistle.HeelRest;
            return true;
        }

        public bool StableFull => Stable.Count >= TamingRules.MaxStable;

        public int StableCount => Stable.Count;

        // One of its kind is in the Stable already.
        public bool Has(TameSpecies species)
        {
            foreach (TamedCreature creature in Stable)
            {
                if (creature.Entry == species)
                {
                    return true;
                }
            }

            return false;
        }

        // --- The Field Guide (D-103) -------------------------------------------------------------

        // The tameable creatures this player has laid eyes on, by species id: the Beastkeeper's guide draws those, and only
        // the shadow of the rest.
        private readonly HashSet<string> met = new HashSet<string>();
        private int lookAround;

        public bool HasMet(TameSpecies species) => met.Contains(species.Id) || Has(species);

        // Twice a second, what is on the screen and not behind a wall. The player's own client only.
        private void LookAround()
        {
            if (Player.whoAmI != Main.myPlayer || ++lookAround < 30)
            {
                return;
            }

            lookAround = 0;
            var screen = new Rectangle((int)Main.screenPosition.X, (int)Main.screenPosition.Y, Main.screenWidth, Main.screenHeight);

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (npc.active && screen.Contains(npc.Center.ToPoint()))
                {
                    TameSpecies species = TameSpeciesRegistry.ByType(npc.type);

                    if (species != null && !met.Contains(species.Id) &&
                        Collision.CanHitLine(Player.Center, 1, 1, npc.Center, 1, 1))
                    {
                        met.Add(species.Id);
                    }
                }
            }
        }

        // --- The lessons (D-104) -----------------------------------------------------------------

        // The creatures this player can tame, a bit for each (BeastLessons.Bit). The server and the other clients hold a copy:
        // what a lesson costs falls only for who still has it to learn (LessonDropCondition).
        private long lessons;

        // Those it has been told this session that it cannot tame yet.
        private long toldUntaught;

        // Whoever has one in the Stable knows its kind: nobody loses what they tamed before there were lessons.
        public bool Knows(TameSpecies species) =>
            BeastLessons.Of(species).Free || (lessons & BeastLessons.Bit(species)) != 0;

        // What the lesson costs is in the bag, and it is this player's to learn.
        public bool CanLearn(TameSpecies species)
        {
            BeastLesson lesson = BeastLessons.Of(species);

            return !Knows(species) && TamingGlobalNPC.CanTame(Player, species) &&
                Player.CountItem(lesson.Item, lesson.Count) >= lesson.Count;
        }

        // Handed over to the Beastkeeper (BeastGuideUI). The player's own client: the bag is told to the server by the game, the
        // lesson by SendClientChanges.
        public bool Learn(TameSpecies species)
        {
            if (Player.whoAmI != Main.myPlayer || !CanLearn(species))
            {
                return false;
            }

            BeastLesson lesson = BeastLessons.Of(species);
            int owed = lesson.Count;

            for (int i = 0; i < 58 && owed > 0; i++)
            {
                Item item = Player.inventory[i];

                if (item.IsAir || item.type != lesson.Item)
                {
                    continue;
                }

                int paid = System.Math.Min(owed, item.stack);
                owed -= paid;
                item.stack -= paid;

                if (item.stack <= 0)
                {
                    item.TurnToAir();
                }
            }

            lessons |= BeastLessons.Bit(species);

            SoundEngine.PlaySound(SoundID.Item4 with { Pitch = 0.2f, Volume = 0.8f });
            Main.NewText(Language.GetTextValue("Mods.ETERNIA.BeastGuide.LearnedNews", species.DisplayName), new Color(255, 200, 120));
            return true;
        }

        // Only the owner's test kit starts the lessons over.
        public void ForgetLessons() => lessons = 0;

        // Why it did not fall: once for each kind, and only to who carries its food.
        public void SayUntaught(NPC npc, TameSpecies species)
        {
            if (species == null || Knows(species) || (toldUntaught & BeastLessons.Bit(species)) != 0 ||
                !TameFood.Carries(Player, species.Diet))
            {
                return;
            }

            toldUntaught |= BeastLessons.Bit(species);
            Hint(npc, "ask the Beastkeeper how to tame it");
        }

        public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
        {
            ModPacket packet = Mod.GetPacket();
            packet.Write((byte)EterniaMessageType.BeastLessons);
            packet.Write((byte)Player.whoAmI);
            packet.Write(lessons);
            packet.Send(toWho, fromWho);
        }

        public override void CopyClientState(ModPlayer targetCopy) => ((BeastTamingPlayer)targetCopy).lessons = lessons;

        public override void SendClientChanges(ModPlayer clientPlayer)
        {
            if (((BeastTamingPlayer)clientPlayer).lessons != lessons)
            {
                SyncPlayer(toWho: -1, fromWho: Main.myPlayer, newPlayer: false);
            }
        }

        public void ReceiveLessons(long known) => lessons = known;

        public TamedCreature FindCreature(int id)
        {
            foreach (TamedCreature creature in Stable)
            {
                if (creature.Id == id)
                {
                    return creature;
                }
            }

            return null;
        }

        // --- The Stable (step 2): the pack, its leader, names, releasing ------------------------

        // The LEADER answers the whistle first (and, in step 4, takes the PRIMAL FORM). 0 = none.
        public int LeaderId;

        public TamedCreature Leader => LeaderId > 0 ? FindCreature(LeaderId) : null;

        // The minion slots the whole pack would fill.
        public float PackSlots
        {
            get
            {
                float slots = 0f;

                foreach (TamedCreature creature in Stable)
                {
                    if (creature.InPack)
                    {
                        slots += creature.Entry.Slots;
                    }
                }

                return slots;
            }
        }

        // The leader is always in the pack.
        public void SetLeader(TamedCreature creature)
        {
            LeaderId = creature.Id;
            creature.InPack = true;
        }

        // Out of the pack, out of the lead. The change is felt at the next whistle.
        public void TogglePack(TamedCreature creature)
        {
            creature.InPack = !creature.InPack;

            if (!creature.InPack && creature.Id == LeaderId)
            {
                LeaderId = 0;
            }
        }

        public void Rename(TamedCreature creature, string name)
        {
            name = (name ?? "").Replace("\n", "").Trim();

            if (name.Length > TamingRules.MaxNameLength)
            {
                name = name.Substring(0, TamingRules.MaxNameLength).Trim();
            }

            creature.Name = name.Length > 0 ? name : creature.Entry.DisplayName;
        }

        // Back to the wild, for good: the Stable holds TamingRules.MaxStable.
        public void Release(TamedCreature creature)
        {
            Stable.Remove(creature);

            if (creature.Id == LeaderId)
            {
                LeaderId = 0;
            }

            SendHome(creature.Id);
        }

        // Its minion, if it is out, leaves.
        private void SendHome(int creatureId)
        {
            FindMinion(creatureId)?.Kill();
        }

        // The creature's minion, if it is out.
        public Projectile FindMinion(int creatureId)
        {
            int type = ModContent.ProjectileType<TamedCreatureMinion>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];

                if (projectile.active && projectile.owner == Player.whoAmI && projectile.type == type &&
                    (int)projectile.ai[1] == creatureId)
                {
                    return projectile;
                }
            }

            return null;
        }

        // The Summoner's Soul, whatever its subclass or before it has one: whoever tames, calls them and sees them grow.
        public bool IsSummoner()
        {
            var soul = Player.GetModPlayer<EterniaPlayer>();
            return soul.HasClassSoulNow && soul.EffectiveSoul == SoulId.Summoner;
        }

        // LEVELS (D-053 rule 5; D-100: any Summoner's, until 2026-12-27 only a Beast Tamer's): every point of damage a
        // creature deals at a Summoner's side is a point of experience, up to its species' ceiling. Its owner's client keeps the Stable,
        // so only it counts; the minion's damage is raised on the spot.
        public void GainExperience(TamedCreature creature, int amount)
        {
            TameSpecies species = creature.Entry;

            if (Player.whoAmI != Main.myPlayer || amount <= 0 || creature.Level >= species.MaxLevel || !IsSummoner())
            {
                return;
            }

            // Seasoned Pack (the Beast branch): half again as much.
            creature.Experience += (int)System.Math.Round(amount * Player.GetModPlayer<BeastTamerPlayer>().ExperienceMult);
            bool grew = false;

            while (creature.Level < species.MaxLevel &&
                creature.Experience >= TamingRules.ExperienceToNext(creature.Level))
            {
                creature.Experience -= TamingRules.ExperienceToNext(creature.Level);
                creature.Level++;
                grew = true;
            }

            if (creature.Level >= species.MaxLevel)
            {
                creature.Experience = 0;
            }

            if (!grew)
            {
                return;
            }

            Projectile minion = FindMinion(creature.Id);
            Rectangle where = minion != null ? minion.Hitbox : Player.Hitbox;

            if (minion != null)
            {
                minion.originalDamage = creature.Damage;
            }

            CombatText.NewText(where, new Color(255, 214, 90), $"{creature.Name}: level {creature.Level}!", true);
            SoundEngine.PlaySound(SoundID.Item4 with { Pitch = 0.6f, Volume = 0.6f }, where.Center.ToVector2());

            for (int i = 0; i < 16; i++)
            {
                Dust dust = Dust.NewDustDirect(where.TopLeft(), where.Width, where.Height, DustID.GoldFlame, 0f, -2f, 100, default, 1.2f);
                dust.noGravity = true;
            }
        }

        // --- Life, fainting and healing (step 3) ------------------------------------------------

        // A blow its minion took (TamedCreatureMinion decides them on this, the owner's, client).
        // At 0 it FAINTS: it leaves the fight and will not answer the whistle until it eats.
        public void Wound(TamedCreature creature, Projectile minion, int damage)
        {
            if (Player.whoAmI != Main.myPlayer || creature.Fainted || damage <= 0)
            {
                return;
            }

            int maxLife = creature.MaxLife(Player);
            creature.Health -= damage / (float)maxLife;

            CombatText.NewText(minion.Hitbox, CombatText.DamagedFriendly, damage);
            SoundEngine.PlaySound(SoundID.NPCHit1 with { Volume = 0.45f, Pitch = 0.15f }, minion.Center);

            if (creature.Health <= 0f)
            {
                Faint(creature, minion);
            }
        }

        private void Faint(TamedCreature creature, Projectile minion)
        {
            creature.Health = 0f;
            creature.Fainted = true;

            Vector2 where = minion.Center;

            for (int i = 0; i < 18; i++)
            {
                Dust dust = Dust.NewDustDirect(minion.position, minion.width, minion.height, DustID.Smoke, 0f, -1.2f, 100, default, 1.3f);
                dust.velocity *= 0.6f;
            }

            SoundEngine.PlaySound(SoundID.NPCDeath1 with { Volume = 0.5f, Pitch = 0.25f }, where);
            CombatText.NewText(minion.Hitbox, new Color(255, 110, 90), $"{creature.Name} fainted!", true);
            Main.NewText($"{creature.Name} fainted. Feed it its food in the Stable (P) to bring it back.",
                new Color(255, 140, 110));

            minion.Kill();
        }

        // A tamer whip's lash (BaseEterniaWhipProjectile): a share of its life back, up to whole.
        public void Heal(TamedCreature creature, float share, Projectile minion)
        {
            if (Player.whoAmI != Main.myPlayer || creature.Fainted || share <= 0f)
            {
                return;
            }

            int before = creature.Life(Player);
            creature.Health = System.Math.Min(1f, creature.Health + share);
            int healed = creature.Life(Player) - before;

            if (healed > 0)
            {
                CombatText.NewText(minion.Hitbox, CombatText.HealLife, healed);
            }

            for (int i = 0; i < 6; i++)
            {
                Dust dust = Dust.NewDustDirect(minion.position, minion.width, minion.height, DustID.GreenFairy, 0f, -1.5f, 120, default, 0.9f);
                dust.noGravity = true;
            }
        }

        // FEED, in the Stable: one meal of its diet from your bag makes it whole and, if it had
        // fainted, stands it up. Plain food goes first: a gold critter is kept for taming.
        public bool Feed(TamedCreature creature)
        {
            if (Player.whoAmI != Main.myPlayer || !creature.Wounded)
            {
                return false;
            }

            int slot = FindMeal(creature.Entry.Diet);

            if (slot < 0)
            {
                return false;
            }

            Item meal = Player.inventory[slot];
            meal.stack--;

            if (meal.stack <= 0)
            {
                meal.TurnToAir();
            }

            bool revived = creature.Fainted;
            creature.Fainted = false;
            creature.Health = 1f;

            SoundEngine.PlaySound(SoundID.Item2);
            CombatText.NewText(Player.Hitbox, CombatText.HealLife, revived ? $"{creature.Name} is back!" : $"{creature.Name} healed");

            return true;
        }

        // The inventory slot of a meal for this diet: plain food first, then a perfect one. -1: none.
        public int FindMeal(TameDiet diet)
        {
            int perfectSlot = -1;

            for (int i = 0; i < 58; i++)
            {
                Item item = Player.inventory[i];

                if (item.IsAir || !TameFood.Accepts(diet, item.type, out bool perfect))
                {
                    continue;
                }

                if (!perfect)
                {
                    return i;
                }

                if (perfectSlot < 0)
                {
                    perfectSlot = i;
                }
            }

            return perfectSlot;
        }

        public override void SaveData(TagCompound tag)
        {
            var list = new List<TagCompound>();

            foreach (TamedCreature creature in Stable)
            {
                list.Add(creature.Save());
            }

            tag["Stable"] = list;
            tag["StableNextId"] = nextId;
            tag["StableLeader"] = LeaderId;
            tag["MetBeasts"] = new List<string>(met);

            var learned = new List<string>();

            foreach (TameSpecies species in TameSpeciesRegistry.All)
            {
                if ((lessons & BeastLessons.Bit(species)) != 0)
                {
                    learned.Add(species.Id);
                }
            }

            tag["LearnedBeasts"] = learned;
        }

        public override void LoadData(TagCompound tag)
        {
            Stable = new List<TamedCreature>();

            if (tag.ContainsKey("Stable"))
            {
                foreach (TagCompound entry in tag.GetList<TagCompound>("Stable"))
                {
                    TamedCreature creature = TamedCreature.Load(entry);

                    if (creature != null)
                    {
                        Stable.Add(creature);
                        nextId = System.Math.Max(nextId, creature.Id + 1);
                    }
                }
            }

            if (tag.ContainsKey("StableNextId"))
            {
                nextId = System.Math.Max(nextId, tag.GetInt("StableNextId"));
            }

            met.Clear();
            met.UnionWith(tag.GetList<string>("MetBeasts"));

            lessons = 0;

            foreach (string id in tag.GetList<string>("LearnedBeasts"))
            {
                int index = TameSpeciesRegistry.IndexOf(id);

                if (index >= 0)
                {
                    lessons |= 1L << index;
                }
            }

            // Who it tamed before the guide and the lessons existed (2026-12-30), it has met and knows, even if it lets it go.
            foreach (TamedCreature creature in Stable)
            {
                met.Add(creature.Entry.Id);
                lessons |= BeastLessons.Bit(creature.Entry);
            }

            // A leader released or lost with its species is no leader.
            LeaderId = tag.ContainsKey("StableLeader") ? tag.GetInt("StableLeader") : 0;

            if (Leader == null)
            {
                LeaderId = 0;
            }

            // The old six beasts (before 2026-12-07). Not kept: the player is told once.
            oldBeastsReleased =
                tag.ContainsKey("TamedBeasts") && tag.GetList<string>("TamedBeasts").Count > 0;
        }

        public override void OnEnterWorld()
        {
            if (oldBeastsReleased)
            {
                oldBeastsReleased = false;
                Main.NewText(
                    "Your old beasts went back to the wild. Tame creatures now: learn how from the Beastkeeper, " +
                    "weaken one, carry its food, lash it with a whip and feed it.", new Color(255, 190, 110));
            }
        }

        public override void PostUpdate()
        {
            if (hintCooldown > 0)
            {
                hintCooldown--;
            }

            LookAround();
        }

        // A floating word over a creature, for the local player only, at most every 2 seconds.
        public void Hint(NPC npc, string text) => Hint(npc.Hitbox, text);

        public void Hint(Rectangle where, string text)
        {
            if (Player.whoAmI != Main.myPlayer || hintCooldown > 0)
            {
                return;
            }

            CombatText.NewText(where, new Color(220, 210, 140), text);
            hintCooldown = 120;
        }

        // --- Feeding ------------------------------------------------------------------------------

        // With its food in hand, click your subdued creature. Input runs before the item is used,
        // so the meal is spent here and TamingFoodGlobalItem stops the fruit being eaten or the
        // bunny being released.
        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (!Main.mouseLeft || !Main.mouseLeftRelease || Player.mouseInterface ||
                Player.lastMouseInterface)
            {
                return;
            }

            Item held = Player.HeldItem;

            if (held == null || held.IsAir || !TameFood.IsFood(held.type))
            {
                return;
            }

            NPC target = TamingGlobalNPC.FindFeedTarget(Player, held.type);

            if (target == null)
            {
                return;
            }

            int itemType = held.type;

            held.stack--;

            if (held.stack <= 0)
            {
                held.TurnToAir();
            }

            SoundEngine.PlaySound(SoundID.Item2, target.Center);
            CombatText.NewText(target.Hitbox, new Color(150, 230, 120), "+meal");

            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                TamingGlobalNPC.Feed(target, Player.whoAmI, itemType);
            }
            else
            {
                ModPacket packet = Mod.GetPacket();
                packet.Write((byte)EterniaMessageType.TameFeed);
                packet.Write((short)target.whoAmI);
                packet.Write(itemType);
                packet.Send();
            }
        }

        // --- Calling the pack (the Tamer's Whistle) ---------------------------------------------

        // Sends home the creatures out and calls your PACK (chosen in the Stable, step 2): the
        // leader first, then the rest newest first, as many as the minion slots left by your
        // other summons hold.
        public void CallPack(IEntitySource source)
        {
            if (Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            int type = ModContent.ProjectileType<TamedCreatureMinion>();
            float used = 0f;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];

                if (!projectile.active || projectile.owner != Player.whoAmI || !projectile.minion)
                {
                    continue;
                }

                if (projectile.type == type)
                {
                    projectile.Kill();
                }
                else
                {
                    used += projectile.minionSlots;
                }
            }

            float free = Player.maxMinions - used;
            int called = 0;
            int fainted = 0;
            bool anyInPack = false;
            TamedCreature leader = Leader;

            // A fainted creature stays in the Stable until it eats (step 3).
            if (leader != null && leader.InPack)
            {
                anyInPack = true;

                if (leader.Fainted)
                {
                    fainted++;
                }
                else if (TryCall(source, leader, ref free))
                {
                    called++;
                }
            }

            for (int i = Stable.Count - 1; i >= 0; i--)
            {
                TamedCreature creature = Stable[i];

                if (!creature.InPack || creature == leader)
                {
                    continue;
                }

                anyInPack = true;

                if (creature.Fainted)
                {
                    fainted++;
                }
                else if (TryCall(source, creature, ref free))
                {
                    called++;
                }
            }

            if (called > 0)
            {
                Player.AddBuff(ModContent.BuffType<BeastMinionBuff>(), 2);
            }

            if (called == 0 || fainted > 0)
            {
                Hint(Player.Hitbox,
                    !anyInPack ? "choose your pack in the Stable"
                    : fainted > 0 ? (fainted == 1 ? "1 fainted: feed it in the Stable" : $"{fainted} fainted: feed them in the Stable")
                    : "no free minion slots");
            }
        }

        private bool TryCall(IEntitySource source, TamedCreature creature, ref float free)
        {
            TameSpecies species = creature.Entry;

            if (species.Slots > free + 0.01f)
            {
                return false;
            }

            free -= species.Slots;

            int damage = creature.Damage;
            Projectile minion = Projectile.NewProjectileDirect(
                source, Player.Center, new Vector2(Player.direction * 2f, -3f),
                ModContent.ProjectileType<TamedCreatureMinion>(), damage, species.Knockback, Player.whoAmI,
                TamedCreatureMinion.Pack(creature.SpeciesIndex, creature.Look), creature.Id);

            minion.originalDamage = damage;
            return true;
        }

        // --- A fresh tame -----------------------------------------------------------------------

        // The server (or singleplayer) says the bar filled. Only the tamer's own client keeps a
        // Stable, so only it adds the creature.
        // Into the Stable, if it has room, without a word: ReceiveTame says it.
        public TamedCreature Enrol(int speciesIndex, int look, int quality)
        {
            TameSpecies species = TameSpeciesRegistry.Get(speciesIndex);

            var creature = new TamedCreature
            {
                Id = nextId++,
                Species = species.Id,
                SpeciesIndex = speciesIndex,
                Look = look,
                Name = species.DisplayName,
                Quality = quality,
                // It joins the pack while the pack still fits your minion slots.
                InPack = PackSlots + species.Slots <= Player.maxMinions + 0.01f
            };

            lessons |= BeastLessons.Bit(species);

            if (!StableFull)
            {
                Stable.Add(creature);

                // Your first creature leads until you choose another.
                if (Leader == null)
                {
                    SetLeader(creature);
                }
            }

            return creature;
        }

        public void ReceiveTame(int speciesIndex, int look, int quality, Vector2 where)
        {
            TameSpecies species = TameSpeciesRegistry.Get(speciesIndex);

            if (Player.whoAmI != Main.myPlayer || species == null)
            {
                return;
            }

            if (!ContentSamples.NpcsByNetId.ContainsKey(look))
            {
                look = species.DefaultLook;
            }

            TamedCreature creature = Enrol(speciesIndex, look, quality);

            // The whistle that calls them, once.
            int whistle = ModContent.ItemType<TamerWhistle>();

            if (!Player.HasItem(whistle))
            {
                Player.QuickSpawnItem(Player.GetSource_Misc("Taming"), whistle);
            }

            for (int i = 0; i < 26; i++)
            {
                Dust dust = Dust.NewDustDirect(where - new Vector2(16f), 32, 32, DustID.GoldFlame, 0f, -1f, 100, default, 1.4f);
                dust.noGravity = true;
            }

            SoundEngine.PlaySound(SoundID.Item4 with { Pitch = 0.3f }, where);

            string grade = TamingRules.Grade(quality);

            CombatText.NewText(Player.Hitbox, new Color(255, 170, 60), $"{species.DisplayName} tamed!", true);
            Main.NewText(
                $"{species.DisplayName} joined your stable: quality {quality} ({grade})" +
                (creature.InPack ? ", in your pack." : ". Your pack is full: choose it in the Stable (P)."),
                new Color(255, 200, 120));

            // Until step 4 (2026-12-08) a new kind gave a Beast Tamer +25 Ferocity: Ferocity is blood now.
        }
    }
}
