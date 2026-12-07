using Terraria.ID;
using Terraria.ModLoader.IO;

namespace Eternia.Content.Taming
{
    // One creature in your Stable (D-053). Saved with the player (BeastTamingPlayer). The fields
    // the later steps use (name, level, experience; life and fainting in step 3) are saved from
    // the start, so a Stable never has to be migrated.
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

        public TagCompound Save() => new TagCompound
        {
            ["Id"] = Id,
            ["Species"] = Species,
            ["Look"] = Look,
            ["Name"] = Name ?? "",
            ["Quality"] = Quality,
            ["Level"] = Level,
            ["Experience"] = Experience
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
                Experience = tag.GetInt("Experience")
            };

            TameSpecies entry = TameSpeciesRegistry.All[index];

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
    }
}
