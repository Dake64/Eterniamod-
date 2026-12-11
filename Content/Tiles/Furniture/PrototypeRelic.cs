using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Eternia.Content.Tiles.Furniture
{
    // Both Prototypes' RELICS (2026-12-11, D-059), Master Mode's gold statues, as ExampleMod's
    // MinionBossRelic builds them: a 3x4 pedestal (this tile's own texture, PrototypeRelic.png, its
    // two facings stacked) and, floating over it, the statue the code draws itself
    // (PrototypeRelic_Relic.png, one 50x50 frame per boss, stacked: frame 0 is Prototype-01's).
    // The item's place style picks the statue: each style takes two columns of styles (the two
    // facings), so a placed tile's frame X over the pedestal's width is the statue's frame.
    public class PrototypeRelic : ModTile
    {
        public const int FrameWidth = 18 * 3;
        public const int FrameHeight = 18 * 4;
        public const int Statues = 2;
        public const int StatueSize = 50;

        private Asset<Texture2D> statues;

        public override void Load()
        {
            if (!Main.dedServ)
            {
                statues = ModContent.Request<Texture2D>("ETERNIA/Content/Tiles/Furniture/PrototypeRelic_Relic");
            }
        }

        public override void Unload() => statues = null;

        public override void SetStaticDefaults()
        {
            Main.tileShine[Type] = 400;
            Main.tileFrameImportant[Type] = true;
            TileID.Sets.InteractibleByNPCs[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x4);
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newTile.StyleHorizontal = false;
            // Every style draws the same pedestal; the facing is the second row of styles.
            TileObjectData.newTile.StyleWrapLimitVisualOverride = 2;
            TileObjectData.newTile.StyleMultiplier = 2;
            TileObjectData.newTile.StyleWrapLimit = 2;
            TileObjectData.newTile.styleLineSkipVisualOverride = 0;

            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(233, 207, 94), Language.GetText("MapObject.Relic"));
        }

        public override bool CreateDust(int i, int j, ref int type) => false;

        // One pedestal for every statue: whatever the style, draw the first column.
        public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
        {
            tileFrameX %= FrameWidth;
            tileFrameY %= FrameHeight * 2;
        }

        // The top-left tile asks for a special draw, where the statue is drawn (once a relic).
        public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
        {
            if (drawData.tileFrameX % FrameWidth == 0 && drawData.tileFrameY % FrameHeight == 0)
            {
                Main.instance.TilesRenderer.AddSpecialPoint(i, j, TileDrawing.TileCounterType.CustomNonSolid);
            }
        }

        public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            if (!tile.HasTile || statues == null)
            {
                return;
            }

            Texture2D texture = statues.Value;
            int statue = Math.Clamp(tile.TileFrameX / FrameWidth, 0, Statues - 1);
            Rectangle frame = texture.Frame(1, Statues, 0, statue);
            Vector2 origin = frame.Size() / 2f;
            Vector2 worldPos = new Point(i, j).ToWorldCoordinates(24f, 64f);
            Color color = Lighting.GetColor(i, j);
            SpriteEffects effects = tile.TileFrameY / FrameHeight != 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            // It bobs over its pedestal, a five-second breath, and a soft gold glow pulses round it.
            const float TwoPi = MathF.PI * 2f;
            float bob = MathF.Sin(Main.GlobalTimeWrappedHourly * TwoPi / 5f);
            Vector2 drawPos = worldPos - Main.screenPosition + new Vector2(0f, -40f) + new Vector2(0f, bob * 4f);
            spriteBatch.Draw(texture, drawPos, frame, color, 0f, origin, 1f, effects, 0f);

            float pulse = MathF.Sin(Main.GlobalTimeWrappedHourly * TwoPi / 2f) * 0.3f + 0.7f;
            Color glow = color;
            glow.A = 0;
            glow *= 0.1f * pulse;
            for (float k = 0f; k < 1f; k += 355f / (678f * MathF.PI))
            {
                spriteBatch.Draw(texture, drawPos + (TwoPi * k).ToRotationVector2() * (6f + bob * 2f), frame, glow, 0f, origin, 1f, effects, 0f);
            }
        }

        // The placement preview shows only the pedestal; this lays the statue over it, a tile at a
        // time (a tile's frame on the pedestal is the same piece of the statue's frame).
        public override void PostDrawPlacementPreview(int i, int j, SpriteBatch spriteBatch, Rectangle frame, Vector2 position, Color color, bool validPlacement, SpriteEffects spriteEffects)
        {
            if (statues == null)
            {
                return;
            }

            bool facingRight = frame.Y / FrameHeight != 0;
            spriteEffects = facingRight ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            int statue = Math.Clamp(frame.X / FrameWidth, 0, Statues - 1);
            frame.X = frame.X % FrameWidth / 18 * 16;
            frame.Y = frame.Y % FrameHeight / 18 * 16;
            if (facingRight && frame.X != 16)
            {
                frame.X = frame.X == 0 ? 32 : 0;
            }

            // Only the part of a tile that lies on the statue's own frame.
            frame.Width = Math.Min(frame.Width, StatueSize - frame.X);
            frame.Height = Math.Min(frame.Height, StatueSize - frame.Y);
            if (frame.Width <= 0 || frame.Height <= 0)
            {
                return;
            }

            frame.Y += statue * StatueSize;
            spriteBatch.Draw(statues.Value, position, frame, color, 0f, Vector2.Zero, 1f, spriteEffects, 0f);
        }
    }
}
