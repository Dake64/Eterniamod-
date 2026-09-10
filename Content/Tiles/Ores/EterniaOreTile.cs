using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Tiles.Ores
{
    // Shared base for Eternia's soul-metal ores. The ancient civilisation that built the Prototype
    // vessels left its work bleeding into the rock; these are the traces.
    //
    // They exist to fill a real gap found in playtest: between the start of the game and Hellstone,
    // Eternia gave the player no materials of its own -- so its early gear had nothing to be made
    // of. Each ore is gated by pickaxe power, so they form a real early ladder.
    //
    // Each ore now has its own art at all three levels -- the block in the world, the mineral
    // that drops and the bar it smelts into -- and shares its palette with the armour set of the
    // same name, so the rock a player mines looks like the metal the armour is made of.
    //
    // The tile sheets are 288x270: 16 columns by 15 rows of 18px cells, the full standard
    // solid-tile grid, so every frame the engine can ask for exists. See docs/ore-design.md for
    // why every frame is a full 16x16 block rather than chipping corners the way vanilla does.
    public abstract class EterniaOreTile : ModTile
    {
        protected abstract int MinPickPower { get; }

        protected abstract Color MapColor { get; }

        protected abstract int OreDust { get; }

        protected abstract int DropItem { get; }

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = true;

            // Shines, shows up for Spelunker and the Metal Detector, like any ore.
            Main.tileShine[Type] = 975;
            Main.tileShine2[Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileOreFinderPriority[Type] = 410;

            TileID.Sets.Ore[Type] = true;

            MinPick = MinPickPower;
            HitSound = SoundID.Tink;
            DustType = OreDust;

            AddMapEntry(MapColor, CreateMapEntryName());
            RegisterItemDrop(DropItem);
        }
    }
}
