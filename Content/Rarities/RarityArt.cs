using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.Rarities
{
    // The rarities' own drawings (tools/gen_rarity.js), asked for once.
    public class RarityArt : ModSystem
    {
        private const string Folder = "ETERNIA/Content/Rarities/";

        public static Asset<Texture2D> Marks { get; private set; }
        public static Asset<Texture2D> Star { get; private set; }
        public static Asset<Texture2D> Seal { get; private set; }
        public static Asset<Texture2D> Halo { get; private set; }
        public static Asset<Texture2D> Shards { get; private set; }
        public static Asset<Texture2D> Slabs { get; private set; }
        public static Asset<Texture2D> Tablet { get; private set; }
        public static Asset<Texture2D> Eye { get; private set; }
        public static Asset<Texture2D> GreatEye { get; private set; }

        public override void Load()
        {
            if (Main.dedServ)
            {
                return;
            }

            Marks = ModContent.Request<Texture2D>(Folder + "RarityMarks");
            Star = ModContent.Request<Texture2D>(Folder + "RarityStar");
            Seal = ModContent.Request<Texture2D>(Folder + "RaritySeal");
            Halo = ModContent.Request<Texture2D>(Folder + "RarityHalo");
            Shards = ModContent.Request<Texture2D>(Folder + "RarityShards");
            Slabs = ModContent.Request<Texture2D>(Folder + "RaritySlabs");
            Tablet = ModContent.Request<Texture2D>(Folder + "RarityTablet");
            Eye = ModContent.Request<Texture2D>(Folder + "RarityEye");
            GreatEye = ModContent.Request<Texture2D>(Folder + "RarityGreatEye");
        }

        public override void Unload()
        {
            Marks = Star = Seal = Halo = Shards = Slabs = Tablet = Eye = GreatEye = null;
        }

        // The emblem of a rarity: 24x24.
        public const int MarkSize = 24;

        public static void DrawMark(SpriteBatch spriteBatch, int tier, Vector2 topLeft, float opacity, float scale = 1f)
        {
            if (Marks == null || tier < RarityLook.Uncommon)
            {
                return;
            }

            spriteBatch.Draw(Marks.Value, topLeft, new Rectangle(0, (tier - 1) * MarkSize, MarkSize, MarkSize),
                Color.White * opacity, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }

        // A four-point star: `size` 0 a dot, 3 its largest.
        public static void DrawStar(SpriteBatch spriteBatch, Vector2 centre, int size, Color color, float scale = 1f)
        {
            if (Star == null)
            {
                return;
            }

            spriteBatch.Draw(Star.Value, centre, new Rectangle(0, 18 * (size < 0 ? 0 : size > 3 ? 3 : size), 18, 18),
                color, 0f, new Vector2(9f, 9f), scale, SpriteEffects.None, 0f);
        }

        // The magic circle nearest to that width, turned.
        public static void DrawSeal(SpriteBatch spriteBatch, Vector2 centre, float width, float turn, Color color)
        {
            if (Seal == null)
            {
                return;
            }

            Rectangle cell = width < 130f ? new Rectangle(0, 0, 98, 98) : width < 220f ? new Rectangle(98, 0, 162, 162) : new Rectangle(260, 0, 258, 258);
            spriteBatch.Draw(Seal.Value, centre, cell, color, turn, cell.Size() / 2f, 1f, SpriteEffects.None, 0f);
        }

        // A soft round light (a glow colour) or dark (a paint) about that wide.
        public static void DrawHalo(SpriteBatch spriteBatch, Vector2 centre, float width, Color color)
        {
            if (Halo == null)
            {
                return;
            }

            Rectangle cell = width < 170f ? new Rectangle(0, 0, 96, 96) : new Rectangle(96, 0, 272, 272);
            float scale = width < 170f ? (width < 130f ? 1f : 1.5f) : width < 330f ? 1f : (float)System.Math.Round(width / 272f * 2f) / 2f;
            spriteBatch.Draw(Halo.Value, centre, cell, color, 0f, cell.Size() / 2f, scale, SpriteEffects.None, 0f);
        }

        // An eye in the dark, `open` 0..3, looking along `look` (at most one long).
        public static void DrawEye(SpriteBatch spriteBatch, Vector2 centre, bool small, int open, Vector2 look, float opacity, float scale = 1f)
        {
            if (Eye == null)
            {
                return;
            }

            Rectangle cell = new Rectangle(small ? 36 : 0, open * 24, small ? 24 : 36, 24);
            Vector2 origin = small ? new Vector2(11f, 13f) : new Vector2(19f, 13f);
            spriteBatch.Draw(Eye.Value, centre, cell, Color.White * opacity, 0f, origin, scale, SpriteEffects.None, 0f);

            if (open >= 2)
            {
                float w = small ? 2f : 4f, h = small ? 2f : open == 3 ? 8f : 6f;
                Vector2 at = centre + new Vector2(RarityPaint.Grid(look.X * (small ? 2.4f : 4.4f)), RarityPaint.Grid(look.Y * 2.4f)) * scale;
                RarityPaint.Block(spriteBatch, at.X - w / 2f * scale, at.Y - h / 2f * scale, w * scale, h * scale, new Color(10, 0, 6) * opacity);
            }
        }
    }
}
