using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.NPCs.Bosses;
using Eternia.Content.Passives;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Souls;

namespace Eternia.Content.UI
{
    // A BOSS IN ITS OWN PLACE (2026-12-23), the head of the Codex's card. It was the boss's map icon
    // -- thirty pixels -- blown up to sixty-eight on a flat box. Now it is the boss itself, moving,
    // in front of the land where it is met; while you have not beaten it, only its shadow.
    //
    // Everything of Terraria's is taken from the running game (its landscapes, TextureAssets.MapBGs;
    // its bestiary portraits; its NPC sheets), never copied into the mod. The frames, the crowns'
    // places and the Empress's layers are those of Main.DrawNPCDirect in 1.4.4.9.
    //
    // It is all cut at the scene's frame with EterniaUI.DrawClipped: no scissor, no second batch.
    public static class BossScene
    {
        private enum Seat
        {
            // In the air, round the middle of the scene.
            Air,
            // Feet on the ground.
            Ground,
            // A portrait cut at the bottom: it rises from the frame's edge.
            Edge,
            // Too tall for the scene: seen from the head down.
            Bust
        }

        private enum Weather
        {
            Rise,
            Fall,
            Drift
        }

        // One sheet of a boss. `At` is from the middle of the figure; frames run down the sheet.
        private sealed class Layer
        {
            public Func<Texture2D> Sheet;
            public int Columns = 1;
            public int Rows = 1;
            public int First;
            public int Count = 1;
            public float Speed;
            public Point At;
            public int[] LiftOfFrame;
            public float Scale = 1f;
            public bool Mirrored;
            public Color Tint = Color.White;

            // Drawn as light: it adds to what is behind, and it shows even in the shadow.
            public bool Light;

            // How far it swings on its own (hands, arms), in pixels.
            public float Sway;
        }

        private sealed class Scene
        {
            public int Land;
            public Color Sky = Color.White;
            public Seat Seat;
            public int Height;

            // How much air it needs over it: a small scene cuts the feet, never the face.
            public int Air;
            public int Shift;
            public float Bob;
            public Weather Weather;
            public Color Dust;
            public Layer[] Layers;
        }

        private static readonly Color Night = new Color(13, 11, 25);
        private static readonly Color Shadow = new Color(40, 33, 62);

        private static readonly Color NightSky = new Color(92, 92, 168);
        private static readonly Color Ember = new Color(255, 150, 60);
        private static readonly Color Snow = new Color(226, 238, 255);
        private static readonly Color Firefly = new Color(200, 232, 130);

        private static readonly Dictionary<int, Scene> scenes = new Dictionary<int, Scene>();
        private static readonly Dictionary<string, Asset<Texture2D>> portraits = new Dictionary<string, Asset<Texture2D>>();

        // =====================================================
        // THE SCENE
        // =====================================================

        // `known`: you have beaten it. `arrival` runs from 0 to 1 just after it is chosen.
        public static void Draw(SpriteBatch spriteBatch, Rectangle area, BossCodexEntry entry, bool known, float arrival, float time)
        {
            Rectangle frame = area;
            frame.Inflate(2, 2);
            EterniaUI.DrawBorder(spriteBatch, frame, EterniaUI.GoldDark, 2);

            if (entry.IsMystery)
            {
                // No one has seen it: the sky, and the light of a soul in it.
                Point heart = new Point((area.X + area.Width * 71 / 100) / 2 * 2, area.Center.Y / 2 * 2);
                PassiveTreeArt.DrawSky(spriteBatch, area, time * 5f, 0f, time);
                PassiveTreeArt.DrawMist(spriteBatch, heart, EterniaUI.Brand, true, 1.6f, area);
                PassiveTreeArt.DrawSetting(
                    spriteBatch, PassiveTreeLayout.Shape.Core, heart, EterniaUI.Brand, PassiveTreeArt.NodeState.Unlocked, false, 1f, time, area);
                PassiveTreeArt.DrawChosen(spriteBatch, heart, PassiveTreeLayout.CoreRadius, EterniaUI.Brand, time, area);
                DrawVeil(spriteBatch, area);
                return;
            }

            Scene scene = SceneOf(entry.Id);

            DrawLand(spriteBatch, area, scene, known, time);

            // It comes in from the right as it is chosen, and breathes after.
            float eased = 1f - (1f - arrival) * (1f - arrival);
            int breath = 2 * (int)Math.Round(Math.Sin(time * 1.6f) * scene.Bob / 2f);
            Point middle = new Point(
                area.X + (int)(area.Width * (area.Width < 420 ? 0.66f : 0.71f)) + (int)((1f - eased) * 46f),
                MiddleOf(area, scene) + breath);

            foreach (Layer layer in scene.Layers)
            {
                DrawLayer(spriteBatch, layer, middle, known, eased, time, area);
            }

            DrawWeather(spriteBatch, area, scene, known, time);
            DrawVeil(spriteBatch, area);
        }

        private static int MiddleOf(Rectangle area, Scene scene)
        {
            int highest = area.Y + scene.Air + scene.Height / 2;

            return scene.Seat switch
            {
                Seat.Ground => Math.Max(highest, area.Bottom - 10 + scene.Shift - scene.Height / 2),
                Seat.Edge => Math.Max(highest, area.Bottom + scene.Shift - scene.Height / 2),
                Seat.Bust => highest,
                _ => area.Center.Y + scene.Shift
            };
        }

        // Terraria's own landscape of the place, big and soft behind the boss (each is 115 x 65: at
        // this size it is out of focus, which is what sets the boss in front of it). Darker while
        // the boss is unknown.
        private static void DrawLand(SpriteBatch spriteBatch, Rectangle area, Scene scene, bool known, float time)
        {
            Texture2D land = TextureAssets.MapBGs[scene.Land].Value;

            int scale = Math.Max(
                (int)Math.Ceiling((area.Width + 24) / (float)land.Width),
                (int)Math.Ceiling(area.Height / (float)land.Height));

            int width = land.Width * scale;
            int height = land.Height * scale;
            int slack = Math.Max(0, width - area.Width);
            int drift = (int)(slack / 2f + Math.Sin(time * 0.11f) * Math.Min(12f, slack / 2f));

            EterniaUI.DrawClipped(
                spriteBatch,
                land,
                new Rectangle(area.X - drift, area.Bottom - height, width, height),
                land.Bounds,
                known ? scene.Sky : Color.Lerp(scene.Sky, Night, 0.62f),
                area);
        }

        private static void DrawLayer(SpriteBatch spriteBatch, Layer layer, Point middle, bool known, float arrival, float time, Rectangle area)
        {
            Texture2D sheet = layer.Sheet();

            if (sheet == null)
            {
                return;
            }

            int step = layer.Count > 1 ? (int)(time * layer.Speed) % layer.Count : 0;
            int cell = layer.First + step;
            int width = sheet.Width / layer.Columns;
            int height = sheet.Height / layer.Rows;
            Rectangle source = new Rectangle(cell % layer.Columns * width, cell / layer.Columns * height, width, height);

            int w = (int)(width * layer.Scale);
            int h = (int)(height * layer.Scale);
            int x = middle.X + layer.At.X;
            int y = middle.Y + layer.At.Y;

            if (layer.LiftOfFrame != null)
            {
                // It rides on the body: the body's step, not its own.
                y += layer.LiftOfFrame[(int)(time * layer.Speed) % layer.LiftOfFrame.Length];
            }

            if (layer.Sway > 0f)
            {
                y += 2 * (int)Math.Round(Math.Sin(time * 1.9f + layer.At.X * 0.05f) * layer.Sway / 2f);
            }

            Color color = layer.Tint;

            if (layer.Light)
            {
                color *= (known ? 0.85f : 0.55f) * (0.8f + 0.2f * (float)Math.Sin(time * 4f));
                color.A = 0;
            }
            else if (!known)
            {
                color = new Color(
                    Shadow.R * color.R / 255,
                    Shadow.G * color.G / 255,
                    Shadow.B * color.B / 255,
                    color.A);
            }

            EterniaUI.DrawClipped(
                spriteBatch, sheet, new Rectangle(x - w / 2, y - h / 2, w, h), source, color * arrival, area, layer.Mirrored);
        }

        // A few specks of the place in the air: embers, snow, motes. Each one's path is only its
        // number and the hour, so nothing is kept between frames.
        private static void DrawWeather(SpriteBatch spriteBatch, Rectangle area, Scene scene, bool known, float time)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;

            for (int i = 0; i < 30; i++)
            {
                float pace = 0.6f + i * 7 % 10 / 12f;
                float x, y, light;

                switch (scene.Weather)
                {
                    case Weather.Fall:
                        y = Wrap(time * 38f * pace + i * 61, area.Height);
                        x = Wrap(i * 89 - time * 30f * pace, area.Width);
                        light = 0.75f;
                        break;

                    case Weather.Rise:
                        y = area.Height - Wrap(time * 24f * pace + i * 53, area.Height);
                        x = Wrap(i * 97 + (float)Math.Sin(time * 0.9f + i) * 9f, area.Width);
                        light = y / area.Height;
                        break;

                    default:
                        y = Wrap(i * 47 + (float)Math.Sin(time * 0.35f * pace + i * 2) * 16f, area.Height);
                        x = Wrap(i * 101 + time * 5f * pace, area.Width);
                        light = 0.5f + 0.5f * (float)Math.Sin(time * 1.4f * pace + i * 1.7f);
                        break;
                }

                int size = i % 5 == 0 ? 4 : 2;
                Rectangle speck = Rectangle.Intersect(
                    new Rectangle(area.X + 2 * (int)(x / 2f), area.Y + 2 * (int)(y / 2f), size, size), area);

                if (speck.Width > 0 && speck.Height > 0 && light > 0.05f)
                {
                    spriteBatch.Draw(pixel, speck, scene.Dust * (light * (known ? 0.8f : 0.35f)));
                }
            }
        }

        private static float Wrap(float value, float size) => ((value % size) + size) % size;

        // The night that comes in from the left, where the words go, and from under them.
        private static void DrawVeil(SpriteBatch spriteBatch, Rectangle area)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            int reach = (int)(area.Width * 0.66f);

            for (int x = 0; x < reach; x += 4)
            {
                float t = 1f - x / (float)reach;
                float strength = t > 0.55f ? 0.86f : 0.86f * (t / 0.55f) * (t / 0.55f) * (3f - 2f * t / 0.55f);
                spriteBatch.Draw(pixel, new Rectangle(area.X + x, area.Y, Math.Min(4, reach - x), area.Height), Night * strength);
            }

            for (int y = 0; y < 24; y += 4)
            {
                spriteBatch.Draw(pixel, new Rectangle(area.X, area.Bottom - 24 + y, area.Width, 4), Night * (0.08f * (y / 4 + 1)));
            }
        }

        // =====================================================
        // THE CAST
        // =====================================================

        private static Scene SceneOf(int id)
        {
            // Prototype-01 stands before you in the form of your Soul, so it has one scene for each.
            int key = id == ModContent.NPCType<Prototype01>() ? -1 - (int)YourSoul : id;

            if (!scenes.TryGetValue(key, out Scene scene))
            {
                scenes[key] = scene = Compose(id);
            }

            return scene;
        }

        private static SoulId YourSoul => Main.LocalPlayer.GetModPlayer<EterniaPlayer>().EffectiveSoul;

        private static Scene Compose(int id)
        {
            if (id == ModContent.NPCType<Prototype01>() || id == ModContent.NPCType<Prototype02>())
            {
                bool first = id == ModContent.NPCType<Prototype01>();
                string name = !first ? "Prototype02" : YourSoul switch
                {
                    SoulId.Warrior => "Prototype01_Warrior",
                    SoulId.Mage => "Prototype01_Mage",
                    SoulId.Ranger => "Prototype01_Ranger",
                    SoulId.Summoner => "Prototype01_Summoner",
                    _ => "Prototype01"
                };

                return new Scene
                {
                    // The granite caves and the shattered ice: no land of theirs is told yet.
                    Land = first ? 16 : 35,
                    Sky = first ? new Color(196, 176, 236) : new Color(150, 140, 176),
                    Seat = Seat.Bust,
                    Height = first ? 384 : 648,
                    // 02 is far bigger than its window: its crown and its face, the halo and the gear round them.
                    Air = first ? 6 : -78,
                    Bob = 4f,
                    Weather = Weather.Rise,
                    Dust = first ? new Color(176, 96, 255) : EterniaUI.GoldLight,
                    Layers = new[]
                    {
                        new Layer { Sheet = Own(name), Rows = PrototypeBoss.Frames, Count = PrototypeBoss.Frames, Speed = 6f },
                        new Layer { Sheet = Own(name + "_Glow"), Rows = PrototypeBoss.Frames, Count = PrototypeBoss.Frames, Speed = 6f, Light = true }
                    }
                };
            }

            switch (id)
            {
                case NPCID.KingSlime:
                    return new Scene
                    {
                        Land = 0, Seat = Seat.Ground, Height = 120, Air = 30, Weather = Weather.Drift, Dust = new Color(150, 200, 255),
                        Layers = new[]
                        {
                            new Layer { Sheet = () => TextureAssets.Ninja.Value, At = new Point(0, 8), Sway = 4f },
                            new Layer { Sheet = Npc(NPCID.KingSlime), Rows = 6, Count = 4, Speed = 5f, Tint = Color.White * 0.88f },
                            new Layer { Sheet = Extra(39), At = new Point(0, -60), LiftOfFrame = new[] { 2, -6, 2, 10 }, Speed = 5f }
                        }
                    };

                case NPCID.EyeofCthulhu:
                    return new Scene
                    {
                        Land = 0, Sky = NightSky, Bob = 8f, Weather = Weather.Drift, Dust = Firefly,
                        Layers = new[] { new Layer { Sheet = Npc(NPCID.EyeofCthulhu), Rows = 6, Count = 3, Speed = 7f } }
                    };

                case NPCID.EaterofWorldsHead:
                    return new Scene
                    {
                        Land = 5, Seat = Seat.Edge, Height = 168, Weather = Weather.Drift, Dust = new Color(178, 140, 255),
                        Layers = new[] { new Layer { Sheet = Portrait(NPCID.EaterofWorldsHead), Scale = 2f } }
                    };

                case NPCID.BrainofCthulhu:
                    return new Scene
                    {
                        Land = 6, Bob = 6f, Weather = Weather.Rise, Dust = new Color(230, 70, 70),
                        Layers = new[] { new Layer { Sheet = Npc(NPCID.BrainofCthulhu), Rows = 8, Count = 4, Speed = 7f } }
                    };

                case NPCID.QueenBee:
                    return new Scene
                    {
                        Land = 12, Bob = 8f, Weather = Weather.Drift, Dust = new Color(255, 210, 90),
                        Layers = new[] { new Layer { Sheet = Npc(NPCID.QueenBee), Rows = 12, First = 4, Count = 8, Speed = 15f } }
                    };

                case NPCID.SkeletronHead:
                    return new Scene
                    {
                        Land = 4, Bob = 6f, Weather = Weather.Drift, Dust = new Color(120, 170, 255),
                        Layers = new[]
                        {
                            new Layer { Sheet = Npc(NPCID.SkeletronHand), Rows = 2, At = new Point(-96, 34), Sway = 8f, Mirrored = true },
                            new Layer { Sheet = Npc(NPCID.SkeletronHand), Rows = 2, At = new Point(96, 34), Sway = 8f },
                            new Layer { Sheet = Npc(NPCID.SkeletronHead), Rows = 2, At = new Point(0, -8) }
                        }
                    };

                case NPCID.Deerclops:
                    return new Scene
                    {
                        Land = 11, Sky = new Color(140, 150, 200), Seat = Seat.Ground, Height = 240, Air = -26, Shift = 34, Weather = Weather.Fall, Dust = Snow,
                        Layers = new[] { new Layer { Sheet = Npc(NPCID.Deerclops), Columns = 5, Rows = 5, Mirrored = true } }
                    };

                case NPCID.WallofFlesh:
                    return new Scene
                    {
                        Land = 2, Seat = Seat.Edge, Height = 208, Air = -16, Weather = Weather.Rise, Dust = Ember,
                        Layers = new[] { new Layer { Sheet = Portrait(NPCID.WallofFlesh), Scale = 2f } }
                    };

                case NPCID.QueenSlimeBoss:
                    // Her own sheet is a map for a shader (green and orange as it stands), so she wears
                    // the King's body: his blue, with red light added until it is hers.
                    return new Scene
                    {
                        Land = 7, Seat = Seat.Ground, Height = 120, Air = 30, Weather = Weather.Rise, Dust = new Color(255, 170, 240),
                        Layers = new[]
                        {
                            new Layer { Sheet = Npc(NPCID.KingSlime), Rows = 6, Count = 4, Speed = 5f, Tint = new Color(255, 120, 214, 236) },
                            new Layer { Sheet = Npc(NPCID.KingSlime), Rows = 6, Count = 4, Speed = 5f, Tint = new Color(255, 34, 20, 0) },
                            new Layer { Sheet = Npc(NPCID.KingSlime), Rows = 6, Count = 4, Speed = 5f, Tint = new Color(226, 26, 0, 0) },
                            new Layer { Sheet = Extra(186), At = new Point(0, 14), Sway = 4f },
                            new Layer { Sheet = Extra(177), At = new Point(0, -60), LiftOfFrame = new[] { 2, -6, 2, 10 }, Speed = 5f }
                        }
                    };

                case NPCID.Retinazer:
                    return new Scene
                    {
                        Land = 0, Sky = NightSky, Bob = 6f, Weather = Weather.Drift, Dust = new Color(255, 110, 90),
                        Layers = new[]
                        {
                            new Layer { Sheet = Npc(NPCID.Spazmatism), Rows = 6, First = 3, Count = 3, Speed = 7f, At = new Point(62, 6), Sway = 8f },
                            new Layer { Sheet = Npc(NPCID.Retinazer), Rows = 6, First = 3, Count = 3, Speed = 7f, At = new Point(-58, -6), Sway = 8f }
                        }
                    };

                case NPCID.TheDestroyer:
                    return new Scene
                    {
                        Land = 9, Sky = NightSky, Bob = 6f, Shift = 10, Weather = Weather.Rise, Dust = new Color(255, 90, 90),
                        Layers = new[] { new Layer { Sheet = Portrait(NPCID.TheDestroyer), Scale = 2f, At = new Point(22, 0) } }
                    };

                case NPCID.SkeletronPrime:
                    return new Scene
                    {
                        Land = 32, Sky = new Color(120, 96, 150), Bob = 6f, Weather = Weather.Rise, Dust = new Color(255, 90, 70),
                        Layers = new[]
                        {
                            new Layer { Sheet = Npc(NPCID.PrimeCannon), Rows = 2, At = new Point(-104, -22), Sway = 8f },
                            new Layer { Sheet = Npc(NPCID.PrimeSaw), Rows = 2, Count = 2, Speed = 12f, At = new Point(-92, 52), Sway = 6f },
                            new Layer { Sheet = Npc(NPCID.PrimeLaser), Rows = 1, At = new Point(104, -22), Sway = 8f },
                            new Layer { Sheet = Npc(NPCID.PrimeVice), Rows = 2, Count = 2, Speed = 2f, At = new Point(92, 52), Sway = 6f },
                            new Layer { Sheet = Npc(NPCID.SkeletronPrime), Rows = 6, At = new Point(0, -4) }
                        }
                    };

                case NPCID.Plantera:
                    return new Scene
                    {
                        Land = 12, Bob = 6f, Weather = Weather.Drift, Dust = new Color(255, 150, 220),
                        Layers = new[] { new Layer { Sheet = Npc(NPCID.Plantera), Rows = 8, Count = 4, Speed = 7f } }
                    };

                case NPCID.Golem:
                    return new Scene
                    {
                        Land = 13, Seat = Seat.Edge, Height = 208, Shift = 22, Weather = Weather.Rise, Dust = Ember,
                        Layers = new[] { new Layer { Sheet = Portrait(NPCID.Golem), Scale = 2f } }
                    };

                case NPCID.DukeFishron:
                    return new Scene
                    {
                        Land = 10, Bob = 8f, Weather = Weather.Rise, Dust = new Color(190, 236, 255),
                        Layers = new[] { new Layer { Sheet = Npc(NPCID.DukeFishron), Rows = 8, Count = 6, Speed = 8f, Mirrored = true } }
                    };

                case NPCID.HallowBoss:
                    return new Scene
                    {
                        Land = 7, Sky = new Color(120, 108, 190), Bob = 6f, Shift = 2, Weather = Weather.Rise, Dust = new Color(255, 214, 250),
                        Layers = new[]
                        {
                            new Layer { Sheet = Extra(159), Rows = 11, Count = 11, Speed = 15f, Scale = 2f, Tint = new Color(255, 190, 255) * 0.75f },
                            new Layer { Sheet = Extra(157), Rows = 11, Count = 11, Speed = 15f, Scale = 2f, Tint = new Color(255, 150, 214), Light = true },
                            new Layer { Sheet = Npc(NPCID.HallowBoss), Rows = 2 },
                            new Layer { Sheet = Extra(158), Rows = 7 },
                            new Layer { Sheet = Extra(160), Rows = 7 }
                        }
                    };

                case NPCID.CultistBoss:
                    return new Scene
                    {
                        Land = 4, Sky = new Color(150, 170, 255), Bob = 4f, Weather = Weather.Drift, Dust = new Color(255, 226, 130),
                        Layers = new[]
                        {
                            new Layer { Sheet = Extra(34), Scale = 0.5f, Tint = new Color(255, 226, 150), Light = true },
                            new Layer { Sheet = Npc(NPCID.CultistBoss), Rows = 16, At = new Point(-70, 26), Sway = 6f, Tint = Color.White * 0.55f },
                            new Layer { Sheet = Npc(NPCID.CultistBoss), Rows = 16, At = new Point(70, 26), Sway = 6f, Mirrored = true, Tint = Color.White * 0.55f },
                            new Layer { Sheet = Npc(NPCID.CultistBoss), Rows = 16, First = 3, Count = 3, Speed = 6f }
                        }
                    };

                case NPCID.MoonLordCore:
                    return new Scene
                    {
                        // So large that only its face fits.
                        Land = 30, Seat = Seat.Bust, Height = 338, Weather = Weather.Drift, Dust = new Color(120, 255, 226),
                        Layers = new[] { new Layer { Sheet = Portrait(NPCID.MoonLordCore), Scale = 2f } }
                    };

                default:
                    // A boss added to the Codex and not here yet: its first frame, in the air.
                    return new Scene
                    {
                        Land = 0, Sky = NightSky, Bob = 6f, Weather = Weather.Drift, Dust = Firefly,
                        Layers = new[] { new Layer { Sheet = Npc(id), Rows = Math.Max(1, Main.npcFrameCount[id]) } }
                    };
            }
        }

        // The mod is unloading: its own pictures must not outlive it.
        public static void Forget()
        {
            scenes.Clear();
            portraits.Clear();
        }

        private static Func<Texture2D> Npc(int type) => () =>
        {
            Main.instance.LoadNPC(type);
            return TextureAssets.Npc[type].Value;
        };

        private static Func<Texture2D> Extra(int index) => () => TextureAssets.Extra[index].Value;

        // The bestiary's own picture of the bosses made of many pieces.
        private static Func<Texture2D> Portrait(int type) => () => Kept(
            "Images/UI/Bestiary/NPCs/NPC_" + type, path => Main.Assets.Request<Texture2D>(path, AssetRequestMode.ImmediateLoad));

        private static Func<Texture2D> Own(string name) => () => Kept(
            "ETERNIA/Content/NPCs/Bosses/" + name, path => ModContent.Request<Texture2D>(path, AssetRequestMode.ImmediateLoad));

        private static Texture2D Kept(string path, Func<string, Asset<Texture2D>> load)
        {
            if (!portraits.TryGetValue(path, out Asset<Texture2D> asset))
            {
                portraits[path] = asset = load(path);
            }

            return asset.Value;
        }
    }
}
