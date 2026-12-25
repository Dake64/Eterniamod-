using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Tech
{
    // The SCRAP on the ground (D-054). Your drones' shots knock pieces off what they hit
    // (TechSummonerPlayer.OnHitNPCWithProj, on your own client); they fall, bounce and lie there a
    // while; walk near and they fly to you, touch them and they fill your bar. Everything here is
    // local to the Tech Summoner's client -- in multiplayer each player sees and picks up only their
    // own -- so nothing is sent: the bar is theirs alone (D-038).
    public class ScrapSystem : ModSystem
    {
        private static readonly List<ScrapPiece> pieces = new List<ScrapPiece>();

        private static Asset<Texture2D> texture;

        public override void Load()
        {
            if (!Main.dedServ)
            {
                texture = ModContent.Request<Texture2D>("ETERNIA/Content/Tech/ScrapPiece");
            }
        }

        public override void Unload()
        {
            pieces.Clear();
            texture = null;
        }

        public override void OnWorldUnload() => pieces.Clear();

        // Pieces knocked off at `where`, flying up and out. The oldest go when there are too many.
        public static void Drop(Vector2 where, int count)
        {
            if (Main.dedServ)
            {
                return;
            }

            for (int i = 0; i < count; i++)
            {
                if (pieces.Count >= AssembleRules.MaxPieces)
                {
                    pieces.RemoveAt(0);
                }

                pieces.Add(new ScrapPiece
                {
                    Position = where - new Vector2(ScrapPiece.Size / 2f),
                    Velocity = new Vector2(Main.rand.NextFloat(-3f, 3f), Main.rand.NextFloat(-5f, -2.5f)),
                    TimeLeft = AssembleRules.PieceLifeTicks,
                    Frame = Main.rand.Next(ScrapPiece.Frames),
                    Rotation = Main.rand.NextFloat(MathHelper.TwoPi),
                    Spin = Main.rand.NextFloat(-0.3f, 0.3f),
                });
            }
        }

        // The Tech Whip's claw (D-077, 2026-12-25) takes up to so many of those within its reach; how many it got.
        public static int Take(Vector2 at, float reach, int most)
        {
            int taken = 0;

            for (int i = pieces.Count - 1; i >= 0 && taken < most; i--)
            {
                if (Vector2.DistanceSquared(pieces[i].Center, at) < reach * reach)
                {
                    pieces.RemoveAt(i);
                    taken++;
                }
            }

            return taken;
        }

        // Every tick on the client: gravity, the ground, the pull toward you and the pick-up.
        public override void PostUpdateDusts()
        {
            if (Main.dedServ || pieces.Count == 0)
            {
                return;
            }

            Player player = Main.LocalPlayer;
            var tech = player.GetModPlayer<TechSummonerPlayer>();
            bool collecting = player.active && !player.dead && tech.CanCollectScrap;
            Rectangle body = player.Hitbox;
            float reach = AssembleRules.MagnetRange * tech.MagnetMult;
            float magnet = reach * reach;

            for (int i = pieces.Count - 1; i >= 0; i--)
            {
                ScrapPiece piece = pieces[i];

                if (--piece.TimeLeft <= 0)
                {
                    pieces.RemoveAt(i);
                    continue;
                }

                if (collecting && Vector2.DistanceSquared(piece.Center, player.Center) < magnet)
                {
                    // Pulled in, through walls, as items are.
                    Vector2 pull = (player.Center - piece.Center).SafeNormalize(Vector2.Zero) * 9f;
                    piece.Velocity = Vector2.Lerp(piece.Velocity, pull, 0.25f);
                    piece.Position += piece.Velocity;
                    piece.Rotation += piece.Spin * 2f;

                    if (piece.Hitbox.Intersects(body))
                    {
                        pieces.RemoveAt(i);
                        tech.CollectScrap();
                        SoundEngine.PlaySound(SoundID.Grab with { Volume = 0.4f, Pitch = 0.4f }, player.Center);
                    }

                    continue;
                }

                // Falls, lands, slides to a stop.
                piece.Velocity.Y = System.Math.Min(piece.Velocity.Y + 0.25f, 8f);
                Vector2 moved = Collision.TileCollision(piece.Position, piece.Velocity, ScrapPiece.Size, ScrapPiece.Size);
                bool grounded = moved.Y != piece.Velocity.Y && piece.Velocity.Y > 0f;
                piece.Velocity = moved;

                if (grounded)
                {
                    piece.Velocity.X *= 0.8f;
                    piece.Spin *= 0.6f;
                }

                piece.Position += piece.Velocity;
                piece.Rotation += piece.Spin;
            }
        }

        public override void PostDrawTiles()
        {
            if (pieces.Count == 0 || texture == null)
            {
                return;
            }

            Texture2D sheet = texture.Value;
            int frameHeight = sheet.Height / ScrapPiece.Frames;
            Vector2 origin = new Vector2(sheet.Width / 2f, frameHeight / 2f);

            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp,
                DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            foreach (ScrapPiece piece in pieces)
            {
                // The last second and a half it blinks, so you know it is about to go.
                if (piece.TimeLeft < 90 && piece.TimeLeft / 6 % 2 == 0)
                {
                    continue;
                }

                Point tile = piece.Center.ToTileCoordinates();
                Color light = Lighting.GetColor(tile.X, tile.Y);

                // A faint glint so it reads in the dark too.
                light = Color.Lerp(light, Color.White, 0.25f);

                Main.spriteBatch.Draw(sheet, piece.Center - Main.screenPosition,
                    new Rectangle(0, piece.Frame * frameHeight, sheet.Width, frameHeight),
                    light, piece.Rotation, origin, 1f, SpriteEffects.None, 0f);
            }

            Main.spriteBatch.End();
        }
    }
}
