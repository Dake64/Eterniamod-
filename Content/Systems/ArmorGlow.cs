using System.Collections.Generic;

using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.Systems
{
    // THE GLOW OF AN ARMOUR PIECE (owner, 2026-12-16: "si ... haz los efectos").
    //
    // What a set's drawing calls light -- visors, eyes, seams, runes, crystals, never gold or
    // polished metal -- is also written alone by tools/gen_armor_sets.js, on a sheet laid out like
    // the piece's own: <Piece>_Head_Glow.png, _Body_Glow.png, _Legs_Glow.png, _Back_Glow.png.
    // EterniaArmor draws it over the piece at full brightness, in every layer the game draws the
    // piece in, so that light keeps shining in a cave. This keeps one answer per equip texture:
    // its glow sheet, or none (most pieces of plain sets have none).
    public class ArmorGlow : ModSystem
    {
        private static readonly Dictionary<string, Asset<Texture2D>> glowOf = new Dictionary<string, Asset<Texture2D>>();

        // The glow sheet drawn over this equip texture, or null.
        public static Texture2D For(EquipTexture equipTexture)
        {
            string texture = equipTexture?.Texture;

            if (texture == null || Main.dedServ)
            {
                return null;
            }

            if (!glowOf.TryGetValue(texture, out Asset<Texture2D> glow))
            {
                string path = texture + "_Glow";
                glow = ModContent.HasAsset(path) ? ModContent.Request<Texture2D>(path) : null;
                glowOf[texture] = glow;
            }

            return glow?.Value;
        }

        public override void Unload() => glowOf.Clear();
    }
}
