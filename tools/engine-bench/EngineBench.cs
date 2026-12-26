// The part of the bench that runs INSIDE the game (tools/engine-bench.ps1 copies it into a private copy of the mod; it is
// never compiled into Eternia: ETERNIA.csproj leaves tools/ out).
//
// It runs on a dedicated server's own thread, on its first tick, with the game told it is a single player's: a player with
// the Soul on, a foe that stands still with nine million life and no defence, and the engine's own Player.Update,
// NPC.UpdateNPC and Projectile.Update, tick by tick. What a server has no graphics for is taken away.
//
// A case is a line:   Item|Subclass|tiles|ticks|mode|species     (species only for the Tamer's Whistle)
//   Subclass: one of the twelve and, before the Wall, Warrior, Mage, Ranger or Summoner (None is the Summoner).
//   L     the left button held            holdL  held 90 ticks and let go, for what charges
//   tapL  pressed again and again              R      the right button, 60 ticks of every 90
//   call  the left button once, then wait fleet  six slots filled, then wait  fleetR the same, then the right button
//   LthenR  left, then right              pack   the whistle once             packlong  and then the long whistle
//   rest  six slots filled and no foe near: where each creature stands by you, how much air there is between its drawing and
//         your body, and how many lie over each other (several kinds: Item+Item+Item)     restturn  the same while you look one way and the other
//         resthill  the same with a step of three blocks at your right and a wall at your left (put it last: the step stays)
//   tame  a whip at every creature that can be tamed, in the air and weak: does it fall, does it lie still, does the whip then
//         kill it (it must without its food in the bag: tame; it must not with it: tamefed)
//   hunt  the great beasts let loose on you (BeastWhip|Beast Tamer|0|1500|hunt|Griffin,Hydra; all five with no names): each act
//         of theirs and how long it took, what they fired, how often they hit you, over a floor with a step and a wall
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Souls;
using Eternia.Content.Players;

namespace Eternia.Bench
{
    public class BenchPlayer : ModPlayer
    {
        public static bool Left, Right;
        public static int Slots;
        public static int Hurts;

        public override void OnHurt(Player.HurtInfo info) => Hurts++;

        public override void SetControls()
        {
            Player.controlUseItem = Left;
            Player.controlUseTile = Right;
        }

        public override void PostUpdateEquips()
        {
            if (Slots > 0)
            {
                Player.maxMinions = Slots;
            }
        }
    }

    public class BenchHits : GlobalProjectile
    {
        public static readonly Dictionary<string, int> Hits = new(), Spawned = new();

        public static string Name(Projectile p) => p.ModProjectile?.GetType().Name ?? ProjectileID.Search.GetName(p.type);

        private static void Add(Dictionary<string, int> to, string key) => to[key] = to.GetValueOrDefault(key) + 1;

        public override void OnSpawn(Projectile p, IEntitySource source) => Add(Spawned, Name(p));

        public override void OnHitNPC(Projectile p, NPC target, NPC.HitInfo hit, int damageDone) => Add(Hits, Name(p));
    }

    public class EngineBench : ModSystem
    {
        private static readonly FieldInfo Clock = typeof(Main).GetFields(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)
            .First(f => f.FieldType == typeof(uint) && f.Name.ToLowerInvariant().Contains("gameupdatecount"));

        private static StreamWriter output;
        private static int began;
        private static bool died;
        private static Player player;
        private static NPC foe;
        private static Vector2 floor, mouse;
        private static readonly List<string> errors = new();

        private static void Say(string line)
        {
            output.WriteLine(line);
            output.Flush();
        }

        public override void Load()
        {
            if (!Main.dedServ)
            {
                return;
            }

            // a server has no screen: what writes, lights or colours it goes
            On_Player.ManageSpecialBiomeVisuals += (orig, self, name, on, at) => { };
            On_Player.UpdateBiomes += (orig, self) => { };
            On_Player.ItemCheck_PlayInstruments += (orig, self, item) => { };
            On_Lighting.AddLight_int_int_float_float_float += (orig, i, j, r, g, b) => { };
            On_CombatText.NewText_Rectangle_Color_string_bool_bool += (orig, where, color, text, dramatic, dot) => 0;
            On_PopupText.NewText_PopupTextContext_Item_int_bool_bool += (orig, context, item, stack, noStack, longText) => -1;
            Terraria.GameContent.Achievements.On_AchievementsHelper.HandleRunning += (orig, moved) => { };

            // the player of the bench has no file to be saved in, which is what dying does; a weapon of another class kills
            // (the Soul's penalty), and that is said
            On_Player.KillMe += (orig, self, reason, damage, direction, pvp) => died = true;

            for (int i = 0; i < Main.popupText.Length; i++) Main.popupText[i] ??= new PopupText();
            for (int i = 0; i < Main.combatText.Length; i++) Main.combatText[i] ??= new CombatText();

            // the server's own loop, held here for as long as the bench runs: nothing else touches the world meanwhile
            On_Netplay.UpdateConnectedClients += orig =>
            {
                if (Interlocked.Exchange(ref began, 1) == 1)
                {
                    Thread.Sleep(5);
                    return;
                }

                output = new StreamWriter(Path.Combine(Main.SavePath, "bench.txt"));

                try
                {
                    Run();
                }
                catch (Exception e)
                {
                    Say("FATAL " + e);
                }

                Say("END");
            };
        }

        private static void Run()
        {
            Main.netMode = NetmodeID.SinglePlayer;
            Main.myPlayer = 0;
            Main.gameMenu = false;
            Main.hasFocus = true;
            Main.screenWidth = 1920;
            Main.screenHeight = 1080;
            Main.dayTime = true;
            Main.time = 20000;

            // a stone floor and nothing above it
            for (int x = Main.spawnTileX - 130; x <= Main.spawnTileX + 130; x++)
            {
                for (int y = Main.spawnTileY - 70; y <= Main.spawnTileY + 6; y++)
                {
                    Tile tile = Main.tile[x, y];
                    tile.ClearEverything();

                    if (y >= Main.spawnTileY)
                    {
                        tile.HasTile = true;
                        tile.TileType = TileID.Stone;
                    }
                }
            }

            floor = new Vector2(Main.spawnTileX, Main.spawnTileY) * 16f;

            foreach (string line in File.ReadAllLines(Path.Combine(Main.SavePath, "bench.in")))
            {
                if (line.StartsWith("DUMP"))
                {
                    Set("TrainingBlade", "Swordsman", 8f);
                    ItemDump.Write(Path.Combine(Main.SavePath, "items.json"), player);
                    continue;
                }

                if (line.Trim().Length == 0)
                {
                    continue;
                }

                try
                {
                    Case(line.Trim());
                }
                catch (Exception e)
                {
                    Say("!! " + line + ": " + e);
                }
            }
        }

        private static void Set(string item, string subclass, float tiles)
        {
            foreach (Projectile p in Main.projectile) p.active = false;
            foreach (NPC n in Main.npc) n.active = false;
            foreach (Item i in Main.item) i.active = false;

            BenchPlayer.Left = BenchPlayer.Right = false;
            bool promoted = subclass is not ("None" or "Warrior" or "Mage" or "Ranger" or "Summoner");
            Main.hardMode = promoted;

            player = Main.player[0] = new Player { name = "Bench", whoAmI = 0, active = true };
            player.statLifeMax = player.statLife = 500;
            player.statManaMax = player.statMana = 200;
            player.Bottom = floor;
            player.direction = 1;
            player.fallStart = player.fallStart2 = (int)(player.position.Y / 16f);
            player.selectedItem = 0;

            // whose it is: the Soul worn, and the promotion locked in (SubclassPlayer works the subclass out again every tick)
            string soul = subclass switch
            {
                "Warrior" or "Swordsman" or "Fighter" or "Guardian" or "Yoyo Master" or "Berserker" or "Stunner" => nameof(WarriorSoul),
                "Mage" or "Elementalist" or "Infinity Mage" or "Cursed Mage" or "Necromancer" or "Arcane Bard" => nameof(MageSoul),
                "Ranger" or "Archer" or "Gunslinger" or "Energy Gunner" or "Virtuoso" => nameof(RangerSoul),
                _ => nameof(SummonerSoul)
            };
            player.armor[3] = new Item(ModContent.Find<ModItem>("ETERNIA", soul).Type);

            if (promoted)
            {
                typeof(SubclassPlayer).GetField("locked" + soul.Replace("Soul", "Promotion"), BindingFlags.NonPublic | BindingFlags.Instance)
                    .SetValue(player.GetModPlayer<SubclassPlayer>(), subclass);
            }

            player.inventory[0] = new Item(ModContent.TryFind("ETERNIA", item, out ModItem ours) ? ours.Type : ItemID.Search.GetId(item));

            // ammunition for whatever shoots
            int slot = 54;

            foreach (int ammo in new int[] { ItemID.WoodenArrow, ItemID.MusketBall, ItemID.RocketI, ItemID.Gel })
            {
                player.inventory[slot++] = new Item(ammo, 9999);
            }

            foe = Main.npc[NPC.NewNPC(new EntitySource_Misc("bench"), (int)(floor.X + tiles * 16f), (int)floor.Y, NPCID.Zombie)];
            foe.aiStyle = -1;
            foe.lifeMax = foe.life = 9000000;
            foe.defense = foe.damage = 0;
            foe.knockBackResist = foe.value = 0f;
            foe.Bottom = floor + new Vector2(tiles * 16f, 0f);
            mouse = foe.Center;
        }

        private static void Safe(string who, Action what)
        {
            try
            {
                what();
            }
            catch (Exception e)
            {
                string line = who + ": " + e.GetType().Name + " " + string.Join(" < ", e.StackTrace.Split('\n').Take(4).Select(s => s.Trim()));

                if (!errors.Contains(line))
                {
                    errors.Add(line);
                }
            }
        }

        private static void Tick()
        {
            Clock.SetValue(null, Main.GameUpdateCount + 1);
            Main.screenPosition = player.Center - new Vector2(960f, 540f);
            Main.mouseX = (int)(mouse.X - Main.screenPosition.X);
            Main.mouseY = (int)(mouse.Y - Main.screenPosition.Y);
            Main.mouseLeft = BenchPlayer.Left;
            Main.mouseRight = BenchPlayer.Right;
            player.statMana = player.statManaMax2 = 400;
            player.statLife = player.statLifeMax2;

            Safe("player", () => player.Update(0));
            Main.mouseLeftRelease = !Main.mouseLeft;
            Main.mouseRightRelease = !Main.mouseRight;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (npc.active && npc != foe)
                {
                    npc.active = false;
                }
                else if (npc.active)
                {
                    Safe("npc", () => npc.UpdateNPC(npc.whoAmI));
                }
            }

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active)
                {
                    Safe(BenchHits.Name(p), () => p.Update(p.whoAmI));
                }
            }

            foreach (ModSystem system in ModContent.GetInstance<ETERNIA.ETERNIA>().GetContent<ModSystem>())
            {
                Safe(system.Name, system.PostUpdateEverything);
            }
        }

        private static void Press(string mode, int t)
        {
            BenchPlayer.Left = mode switch
            {
                "L" => true,
                "tapL" => t % 2 == 0,
                "holdL" => t % 110 < 90,
                "call" or "pack" => t < 4,
                "packlong" => t < 4 || t is >= 200 and < 260,
                "fleet" or "fleetR" => t < 260,
                "rest" or "restturn" or "resthill" => player.HeldItem.ModItem is Content.Items.Weapons.Summoner.TamerWhistle ? t < 4 : t < 260,
                "LthenR" => t < 300,
                _ => false
            };
            BenchPlayer.Right = mode switch
            {
                "R" => t % 90 < 60,
                "fleetR" => t is >= 400 and < 470 or >= 700 and < 770,
                "LthenR" => t is >= 330 and < 390,
                _ => false
            };
        }

        // How large it is drawn: its sheet (four frames, one under another), or its own box when it wears another's.
        private static Vector2 Drawn(Projectile p)
        {
            string sheet = p.ModProjectile?.Texture[(p.ModProjectile.Texture.IndexOf('/') + 1)..] + ".rawimg";
            Mod mod = ModContent.GetInstance<ETERNIA.ETERNIA>();

            if (p.ModProjectile is Content.Projectiles.Summoner.TamedCreatureMinion || !mod.FileExists(sheet))
            {
                return p.Size;
            }

            byte[] image = mod.GetFileBytes(sheet);
            return new Vector2(BitConverter.ToInt32(image, 4), BitConverter.ToInt32(image, 8) / Main.projFrames[p.type]);
        }

        // Where they all stand now: the air between the nearest one and your body (less than 0: over it), the pairs that lie over
        // each other by more than a few pixels, those with their feet in the floor.
        private static (float air, int over, int sunk, string where) Resting()
        {
            Projectile[] all = Main.projectile.Where(p => p.active && p.minion).ToArray();
            Rectangle[] seen = all.Select(p => Utils.CenteredRectangle(p.Center, Drawn(p))).ToArray();
            float air = 9999f;
            int over = 0, sunk = 0;

            for (int i = 0; i < all.Length; i++)
            {
                Rectangle body = player.Hitbox;
                float x = Math.Max(seen[i].Left - body.Right, body.Left - seen[i].Right), y = Math.Max(seen[i].Top - body.Bottom, body.Top - seen[i].Bottom);
                air = Math.Min(air, Math.Max(x, y));
                sunk += WorldGen.SolidTile((int)(seen[i].Center.X / 16f), (int)((seen[i].Bottom - 7f) / 16f)) ? 1 : 0;

                for (int j = 0; j < i; j++)
                {
                    Rectangle both = Rectangle.Intersect(seen[i], seen[j]);
                    over += both.Width > 8 && both.Height > 8 ? 1 : 0;
                }
            }

            return (air, over, sunk, string.Join(" ", all.Select((p, i) => $"{BenchHits.Name(p)}@{p.Center.X - player.Center.X:0},{p.Center.Y - player.Center.Y:0}:{p.spriteDirection}")));
        }

        private static string List(Dictionary<string, int> of) => string.Join(" ", of.OrderByDescending(k => k.Value).Select(k => k.Key + "=" + k.Value));

        // Every creature that can be tamed, eight tiles up and at 15% of its life, under the whip (D-089).
        private static void Tame(string item, bool fed)
        {
            foreach (Content.Taming.TameSpecies species in Content.Taming.TameSpeciesRegistry.All)
            {
                errors.Clear();
                Set(item, "Beast Tamer", 6f);
                foe.active = false;
                foe = Main.npc[NPC.NewNPC(new EntitySource_Misc("bench"), (int)(floor.X + 80f), (int)floor.Y - 128, species.SourceNPCs[0])];
                foe.lifeMax = 100000;
                foe.life = 15000;

                if (fed)
                {
                    player.inventory[1] = new Item(Enumerable.Range(1, ItemLoader.ItemCount - 1).First(i => Content.Taming.TameFood.Accepts(species.Diet, i)));
                }

                Content.Globals.TamingGlobalNPC state = Content.Globals.TamingGlobalNPC.Of(foe);
                int down = -1, ground = -1;

                for (int t = 0; t < 600 && down < 0; t++)
                {
                    mouse = foe.Center;
                    BenchPlayer.Left = true;
                    Tick();
                    down = state.Subdued ? t : -1;
                }

                BenchPlayer.Left = false;
                Vector2 was = foe.Center;
                float moved = 0f;

                for (int t = 0; t < 300 && down >= 0; t++)
                {
                    Tick();
                    ground = ground < 0 && foe.velocity.Y == 0f && t > 1 ? t : ground;
                    moved = t < 200 ? 0f : moved + Vector2.Distance(foe.Center, was);
                    was = foe.Center;
                }

                bool still = foe.active && state.Subdued;
                foe.life = Math.Min(foe.life, 20);

                for (int t = 0; t < 120 && down >= 0; t++)
                {
                    mouse = foe.Center;
                    BenchPlayer.Left = true;
                    Tick();
                }

                Say($"{species.Id}{(fed ? " with its food" : "")}: down at {down}, on the ground after {ground}, {(foe.Bottom.Y - floor.Y) / 16f:0.0} tiles from the floor, moved {moved:0.0} px from then on," +
                    $" {(still ? "down" : "NOT DOWN")} at 300, lashed again it {(foe.active && foe.life > 0 ? "lives" : "dies")}");

                foreach (string e in errors)
                {
                    Say("   ERROR " + e);
                }
            }
        }

        // A great beast against you: whole, then at 40% of its life, then at 15%. You run ten tiles one way and ten the other.
        private static void Hunt(string only, int ticks)
        {
            for (int y = 1; y <= 9; y++)
            {
                foreach (int x in y <= 2 ? new[] { 14, 15, 16, 17, -20 } : new[] { -20 })
                {
                    Tile tile = Main.tile[Main.spawnTileX + x, Main.spawnTileY - y];
                    tile.HasTile = true;
                    tile.TileType = TileID.Stone;
                }
            }

            foreach (string name in (only.Length > 0 ? only : "Griffin,Manticore,Phoenix,Hydra,StarDragon").Split(','))
            {
                foreach (float life in new[] { 1f, 0.4f, 0.15f })
                {
                    errors.Clear();
                    Set("BeastWhip", "Beast Tamer", 6f);
                    foe.active = false;
                    BenchHits.Spawned.Clear();
                    BenchPlayer.Hurts = 0;
                    foe = Main.npc[NPC.NewNPC(new EntitySource_Misc("bench"), (int)(floor.X + 480f), (int)floor.Y, ModContent.Find<ModNPC>("ETERNIA", name).Type)];
                    foe.life = (int)(foe.lifeMax * life);
                    string acts = "";
                    float was = -1f, high = 0f, low = 0f;
                    int since = 0, below = 0;

                    for (int t = 0; t < ticks && foe.active; t++)
                    {
                        if (foe.ai[0] != was)
                        {
                            acts += was < 0f ? "" : $"{"RGSX"[(int)was % 10]}{(int)was / 10}:{t - since} ";
                            was = foe.ai[0];
                            since = t;
                        }

                        player.position.X = floor.X + (float)Math.Sin(t * 0.012f) * 160f;
                        player.velocity = Vector2.Zero;
                        mouse = foe.Center;
                        Tick();
                        high = Math.Max(high, floor.Y - foe.Bottom.Y);
                        low = Math.Max(low, foe.Bottom.Y - floor.Y);
                        below += foe.Bottom.Y > floor.Y + 2f ? 1 : 0;
                    }

                    Say($"{name} at {life:0%}: {(foe.active ? "" : "GONE ")}{acts}| fired {List(BenchHits.Spawned)} | hit you {BenchPlayer.Hurts} | up to {high / 16f:0.0} tiles, {low:0} px under the floor for {below} ticks, ends {(foe.Center.X - player.Center.X) / 16f:0} tiles away");

                    foreach (string e in errors)
                    {
                        Say("   ERROR " + e);
                    }
                }
            }
        }

        private static void Case(string line)
        {
            string[] a = line.Split('|');
            string mode = a.Length > 4 ? a[4] : "L";

            if (mode == "hunt")
            {
                Hunt(a.Length > 5 ? a[5] : "", int.Parse(a[3]));
                return;
            }

            if (mode is "tame" or "tamefed")
            {
                Tame(a[0], mode == "tamefed");
                return;
            }

            float tiles = float.Parse(a[2]);
            int ticks = int.Parse(a[3]);

            errors.Clear();
            died = false;
            string[] kinds = a[0].Split('+');
            Set(kinds[0], a[1], tiles);
            BenchPlayer.Slots = mode.StartsWith("fleet") || mode.StartsWith("pack") || mode.StartsWith("rest") ? 6 : 0;
            float nearest = 9999f;
            int crossed = 0;

            if (mode.StartsWith("rest"))
            {
                mouse = player.Center + new Vector2(120f, -60f);
                foe.Bottom = floor + new Vector2(1900f, 0f);

                for (int y = 1; y <= 30 && mode == "resthill"; y++)
                {
                    foreach (int x in y <= 3 ? new[] { 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, -12 } : new[] { -12 })
                    {
                        Tile tile = Main.tile[Main.spawnTileX + x, Main.spawnTileY - y];
                        tile.HasTile = true;
                        tile.TileType = TileID.Stone;
                    }
                }
            }

            if (a.Length > 5)
            {
                player.maxMinions = 6;

                foreach (string species in a[5].Split(','))
                {
                    player.GetModPlayer<BeastTamingPlayer>().ReceiveTame(int.Parse(species), 0, 1, player.Center);
                }
            }

            for (int i = 0; i < 20; i++)
            {
                Tick();
            }

            BenchHits.Hits.Clear();
            BenchHits.Spawned.Clear();
            int life = foe.life, first = -1, uses = 0, last = 0;
            float reach = 0f;
            var leaps = new Dictionary<string, int>();
            var alive = new List<string>();

            for (int t = 0; t < ticks; t++)
            {
                Press(mode, t);

                if (kinds.Length > 1 && t < 260 && t % 40 == 0)
                {
                    player.inventory[0] = new Item(ModContent.Find<ModItem>("ETERNIA", kinds[t / 40 % kinds.Length]).Type);
                }

                if (mode == "restturn" && t >= ticks - 360)
                {
                    player.direction = (ticks - 1 - t) / 90 % 2 == 0 ? 1 : -1;
                }

                Tick();

                if (mode.StartsWith("rest") && t >= ticks - 360)
                {
                    float air = Resting().air;
                    nearest = Math.Min(nearest, air);
                    crossed += air < 0f ? 1 : 0;
                }

                uses += player.itemAnimation > last ? 1 : 0;
                last = player.itemAnimation;
                first = first < 0 && foe.life < life ? t : first;

                foreach (Projectile p in Main.projectile)
                {
                    // a step longer than itself and the foe together: it can go past without touching (unless its own Colliding looks back)
                    if (p.active && p.friendly && !p.minion && p.velocity.Length() > Math.Max(p.width, p.height) + foe.width)
                    {
                        leaps[BenchHits.Name(p)] = (int)Math.Max(leaps.GetValueOrDefault(BenchHits.Name(p)), p.velocity.Length());
                    }

                    if (p.active && ProjectileID.Sets.IsAWhip[p.type])
                    {
                        p.WhipPointsForCollision.Clear();
                        Projectile.FillWhipControlPoints(p, p.WhipPointsForCollision);
                        reach = Math.Max(reach, p.WhipPointsForCollision.Max(q => Vector2.Distance(q, player.MountedCenter)));
                    }
                }

                if (t == 1 || t == 30 || t == ticks - 1)
                {
                    alive.Add(t + ":" + string.Join(",", Main.projectile.Where(p => p.active && p.minion).GroupBy(BenchHits.Name).Select(g => g.Count() + " " + g.Key)));
                }
            }

            int dealt = life - foe.life;
            Say($"{a[0]} [{a[1]}] {mode} at {tiles}{(a.Length > 5 ? " species " + a[5] : "")}: uses {uses}, dealt {dealt}, dps {dealt * 60f / ticks:0}, first hit {first}" +
                (reach > 0f ? $", reach {reach / 16f:0.0}" : "") + $" | hits {List(BenchHits.Hits)} | spawned {List(BenchHits.Spawned)}" +
                (alive.Any(x => !x.EndsWith(":")) ? " | out " + string.Join("  ", alive) : "") + (leaps.Count > 0 ? " | LEAPS " + List(leaps) : "") + (died ? " | IT KILLS THE PLAYER" : ""));

            if (mode.StartsWith("rest"))
            {
                (float air, int over, int sunk, string where) = Resting();
                Say($"   REST {all(where)} of them, air {air:0}, over each other {over}, in the floor {sunk}, last 6 s: nearest {nearest:0}, over you {crossed / 3.6f:0}% | {where}");

                static int all(string where) => where.Split(' ').Length;
            }

            foreach (string e in errors)
            {
                Say("   ERROR " + e);
            }
        }
    }
}
