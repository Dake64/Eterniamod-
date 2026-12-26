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

        private static string List(Dictionary<string, int> of) => string.Join(" ", of.OrderByDescending(k => k.Value).Select(k => k.Key + "=" + k.Value));

        private static void Case(string line)
        {
            string[] a = line.Split('|');
            string mode = a.Length > 4 ? a[4] : "L";
            float tiles = float.Parse(a[2]);
            int ticks = int.Parse(a[3]);

            errors.Clear();
            died = false;
            Set(a[0], a[1], tiles);
            BenchPlayer.Slots = mode.StartsWith("fleet") || mode.StartsWith("pack") ? 6 : 0;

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
                Tick();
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

            foreach (string e in errors)
            {
                Say("   ERROR " + e);
            }
        }
    }
}
