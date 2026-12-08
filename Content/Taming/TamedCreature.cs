using Terraria;
using Terraria.ID;
using Terraria.ModLoader.IO;

using Eternia.Content.Players;

namespace Eternia.Content.Taming
{
    // One creature in your Stable (D-053). Saved with the player (BeastTamingPlayer). The fields
    // later steps added (the pack in step 2, life and fainting in step 3) load with a default
    // when an older save lacks them.
    public class TamedCreature
    {
        // Unique within the player's Stable; a called creature's minion carries it in ai[1].
        public int Id;

        // TameSpecies.Id (the save key, never an index) and, not saved, its index this session.
        public string Species;
        public int SpeciesIndex;

        // The netID of the NPC it was tamed from: the minion draws that NPC's sprite.
        public int Look;

        public string Name;
        public int Quality;
        public int Level = 1;
        public int Experience;

        // In the PACK: the whistle calls it (step 2: chosen in the Stable).
        public bool InPack = true;

        // LIFE (step 3), as a share of its maximum (1 = whole): the maximum follows your own life
        // (TamingRules.MaxLife), so a creature keeps its wounds in proportion when that changes.
        // It never heals by itself; at 0 it FAINTS and will not answer the whistle until it eats.
        public float Health = 1f;
        public bool Fainted;

        public TagCompound Save() => new TagCompound
        {
            ["Id"] = Id,
            ["Species"] = Species,
            ["Look"] = Look,
            ["Name"] = Name ?? "",
            ["Quality"] = Quality,
            ["Level"] = Level,
            ["Experience"] = Experience,
            ["InPack"] = InPack,
            ["Health"] = Health,
            ["Fainted"] = Fainted
        };

        // Null when the species no longer exists (it is then left out of the Stable).
        public static TamedCreature Load(TagCompound tag)
        {
            string species = tag.GetString("Species");
            int index = TameSpeciesRegistry.IndexOf(species);

            if (index < 0)
            {
                return null;
            }

            var creature = new TamedCreature
            {
                Id = tag.GetInt("Id"),
                Species = species,
                SpeciesIndex = index,
                Look = tag.GetInt("Look"),
                Name = tag.GetString("Name"),
                Quality = tag.GetInt("Quality"),
                Level = tag.ContainsKey("Level") ? tag.GetInt("Level") : 1,
                Experience = tag.GetInt("Experience"),
                // Saved since step 2; a creature tamed before it is in the pack.
                InPack = !tag.ContainsKey("InPack") || tag.GetBool("InPack"),
                // Saved since step 3; a creature from before it is whole.
                Health = tag.ContainsKey("Health") ? tag.GetFloat("Health") : 1f,
                Fainted = tag.ContainsKey("Fainted") && tag.GetBool("Fainted")
            };

            TameSpecies entry = TameSpeciesRegistry.All[index];

            creature.Level = System.Math.Clamp(creature.Level, 1, entry.MaxLevel);
            creature.Experience = System.Math.Max(0, creature.Experience);
            creature.Health = creature.Fainted ? 0f : System.Math.Clamp(creature.Health, 0f, 1f);

            if (creature.Health <= 0f)
            {
                creature.Fainted = true;
            }

            if (string.IsNullOrEmpty(creature.Name))
            {
                creature.Name = entry.DisplayName;
            }

            // A look the game no longer knows falls back to the species' own.
            if (!ContentSamples.NpcsByNetId.ContainsKey(creature.Look))
            {
                creature.Look = entry.DefaultLook;
            }

            return creature;
        }

        public TameSpecies Entry => TameSpeciesRegistry.All[SpeciesIndex];

        // What it hits for (before your summon damage): its species, its quality, its level.
        public int Damage => TamingRules.CreatureDamage(Entry, Quality, Level);

        // Its life against its owner's: the maximum (Thick Hide, the Beast branch, adds to it), and
        // what is left (a sliver shows as 1).
        public int MaxLife(Player owner) =>
            TamingRules.MaxLife(Entry, Level, owner.statLifeMax2, owner.GetModPlayer<BeastTamerPlayer>().CreatureLifeMult);

        public int Life(Player owner) => Fainted ? 0 : (int)System.Math.Ceiling(Health * MaxLife(owner));

        public bool Wounded => Fainted || Health < 0.999f;
    }
}
