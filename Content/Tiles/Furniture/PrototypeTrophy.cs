using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Eternia.Content.Tiles.Furniture
{
    // Both Prototypes' TROPHIES (2026-12-11, D-059): a 3x3 plaque hung on a wall (ExampleMod's
    // MinionBossTrophy), one style each -- 0 is Prototype-01's, 1 is Prototype-02's -- side by side
    // on PrototypeTrophy.png (tools/gen_bossloot.ps1). Breaking it drops the item that places that
    // style (tModLoader matches createTile and placeStyle).
    public class PrototypeTrophy : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileID.Sets.FramesOnKillWall[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3Wall);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(120, 85, 60), Language.GetText("MapObject.Trophy"));
            DustType = DustID.WoodFurniture;
        }
    }
}
