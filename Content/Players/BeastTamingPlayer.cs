using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

using ETERNIA;
using Eternia.Content.Buffs;
using Eternia.Content.Globals;
using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Taming;

namespace Eternia.Content.Players
{
    // The tamer's side of taming (D-053, docs/beast-tamer-taming.md). The creature's side (the
    // subdued state, the bar, the hits) is TamingGlobalNPC. Here: the Stable (every creature you
    // tamed, saved with the player), feeding (with its food in hand, click your subdued creature)
    // and the arrival of a fresh tame. Any Summoner tames the creatures from before the Wall.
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

        public bool StableFull => Stable.Count >= TamingRules.MaxStable;

        public int StableCount => Stable.Count;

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

        public override void SaveData(TagCompound tag)
        {
            var list = new List<TagCompound>();

            foreach (TamedCreature creature in Stable)
            {
                list.Add(creature.Save());
            }

            tag["Stable"] = list;
            tag["StableNextId"] = nextId;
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
                    "Your old beasts went back to the wild. Tame creatures now: weaken one, carry its " +
                    "food, lash it with a whip and feed it.", new Color(255, 190, 110));
            }
        }

        public override void PostUpdate()
        {
            if (hintCooldown > 0)
            {
                hintCooldown--;
            }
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

        // Sends home the creatures out and calls the Stable, newest first, as many as the minion
        // slots left by your other summons hold. The Stable (step 2) will let you choose.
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

            for (int i = Stable.Count - 1; i >= 0; i--)
            {
                TamedCreature creature = Stable[i];
                TameSpecies species = creature.Entry;

                if (species.Slots > free + 0.01f)
                {
                    continue;
                }

                free -= species.Slots;

                int damage = TamingRules.CreatureDamage(species, creature.Quality);
                Projectile minion = Projectile.NewProjectileDirect(
                    source, Player.Center, new Vector2(Player.direction * 2f, -3f), type, damage,
                    species.Knockback, Player.whoAmI,
                    TamedCreatureMinion.Pack(creature.SpeciesIndex, creature.Look), creature.Id);

                minion.originalDamage = damage;
                called++;
            }

            if (called > 0)
            {
                Player.AddBuff(ModContent.BuffType<BeastMinionBuff>(), 2);
            }
            else
            {
                Hint(Player.Hitbox, "no free minion slots");
            }
        }

        // --- A fresh tame -----------------------------------------------------------------------

        // The server (or singleplayer) says the bar filled. Only the tamer's own client keeps a
        // Stable, so only it adds the creature.
        public void ReceiveTame(int speciesIndex, int look, int quality, Vector2 where)
        {
            TameSpecies species = TameSpeciesRegistry.Get(speciesIndex);

            if (Player.whoAmI != Main.myPlayer || species == null)
            {
                return;
            }

            bool firstOfKind = true;

            foreach (TamedCreature owned in Stable)
            {
                if (owned.SpeciesIndex == speciesIndex)
                {
                    firstOfKind = false;
                    break;
                }
            }

            if (!ContentSamples.NpcsByNetId.ContainsKey(look))
            {
                look = species.DefaultLook;
            }

            var creature = new TamedCreature
            {
                Id = nextId++,
                Species = species.Id,
                SpeciesIndex = speciesIndex,
                Look = look,
                Name = species.DisplayName,
                Quality = quality
            };

            if (!StableFull)
            {
                Stable.Add(creature);
            }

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
                $"{species.DisplayName} joined your stable: quality {quality} ({grade}).",
                new Color(255, 200, 120));

            // A new kind stokes a Beast Tamer's Ferocity.
            var tamer = Player.GetModPlayer<BeastTamerPlayer>();

            if (firstOfKind && tamer.IsActiveBeastTamer())
            {
                tamer.Ferocity = System.Math.Min(BeastTamerPlayer.MaxFerocity, tamer.Ferocity + 25f);
            }
        }
    }
}
