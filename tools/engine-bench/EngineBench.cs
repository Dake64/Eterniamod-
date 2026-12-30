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
//         walk      the summons again, and you go 150 ticks one way, stop, go back through them, jump twice and stop: how far
//         walkrun   behind you they are (every 30 ticks, nearest..farthest, less than 0: ahead of you), and for how long one lies over you
//                   (walkrun: the same with boots on; walkhill: up a stair of seven blocks and down again, how often one is in the
//                   ground; put it last: the stair stays; walkfly: over it in the air, 47 tiles up and down again; each says too how many lie over each other and how high the feet of
//                   those that go on foot are over the floor, and writes a track like idle's)
//   idle  the summons again (a vanilla staff goes too: HornetStaff|None|12|1500|idle), and you stand still: how fast each goes, for
//         how much of the time it does not move at all, how far from side to side and up and down it has been, for how long it lies
//         over you, how many lie over each other. Every place it was in goes to %TEMP%\eternia_bench\track-<case>.txt
//         (idlecave: the same in a tunnel six blocks high; put it last: the roof stays)
//   kit   the owner's test command (D-101), as it is typed, for a subclass (or All) against every boss: is it that subclass, with
//         the world's level, dressed and alive, and do its weapons work for so many ticks (WoodenSword|All|0|40|kit)
//   tame  a whip at every creature that can be tamed, in the air and weak (tiles: how far, near the ground; 0, eleven, in the air): does it fall, does it lie still, does the whip then
//         kill it (it must without its food in the bag: tame; it must not with it: tamefed)
//   tamepack  your summons at every creature that can be tamed, no whip in your hand (HornetStaff|Beast Tamer|0|0|tamepack, or
//         TamerWhistle|Beast Tamer|0|0|tamepack|0,1): does it fall or do they kill it, and once it gets up
//         (tamepackowned: with one of its kind in the Stable already; tamepackfed: with its food in the bag)
//   worn  accessories (WoodenSword|Warrior|2|600|worn|FirstBloodSpur,HeadsmansBuckle): the same weapon with nothing on and with
//         each of them, on a foe always whole, half dead, almost dead, and one that dies with another eight tiles behind. A summon's
//         staff and a whip: HornetStaff+BeastWhip
//   fly   wings (WoodenSword|Warrior|3|0|fly|DemonWings,IronfeatherWings): how long and how high, then down with Down held
//   join  every pair of wings there is (or those named), made into the Winged Terraspark Boots by their recipe (WoodenSword|Warrior|0|0|join):
//         everything the game keeps about you, wearing the piece and wearing the two apart, standing, running and flying; saved, sent,
//         reforged; joined again with another pair; and what it can be worn beside
//   keeper  the Beastkeeper and their Field Guide (WoodenSword|Summoner|0|0|keeper): who they come for, what they sell and for how
//         much, what they say, what they throw at a zombie; that every food in the guide is one the creature takes, that every
//         mythic meal has its recipe and every creature its home in words; and whom the player is said to have met
//   lesson  the Beastkeeper's lessons (BeastWhip|Beast Tamer|0|0|lesson): how many hunts each takes in a normal and an expert
//         world, that untaught it dies and taught it falls, how it is paid, who gets the parts, and that it is kept
//   hunt  the great beasts let loose on you (BeastWhip|Beast Tamer|0|1500|hunt|Griffin,Hydra; all five with no names): each act
//         of theirs and how long it took, what they fired, how often they hit you, over a floor with a step and a wall
//   boss  a Prototype from its entrance to its death (WoodenSword|Swordsman|0|2400|boss|Prototype02; the Soul worn picks the form
//         of Prototype01): so many ticks in each phase, each action and how long it took, what it fired, how often it hit you
//         while you run to and fro, how near it rests and with what defence, whether what the server sends is read whole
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
        public static int Go;
        public static bool Jump, Down;

        public override void OnHurt(Player.HurtInfo info) => Hurts++;

        public override void SetControls()
        {
            Player.controlUseItem = Left;
            Player.controlUseTile = Right;
            Player.controlLeft = Go < 0;
            Player.controlRight = Go > 0;
            Player.controlJump = Jump;
            Player.controlDown = Down;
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
        private static NPC foe, other;
        private static bool thirsty;
        private static Vector2 floor, mouse;
        private static readonly List<string> errors = new();
        private static int tracks;

        // What one of them does while you stand still.
        private class Life
        {
            public string Name;
            public Vector2 Was, Low = new(9999f), High = new(-9999f);
            public float Way;
            public int Ticks, Still, Over, Turns, Looked;

            public void Sees(Projectile p, Vector2 at, bool over)
            {
                float step = Vector2.Distance(p.Center, Was);
                Was = p.Center;
                Way += step;
                Still += step < 0.25f ? 1 : 0;
                Turns += Looked != 0 && Looked != p.spriteDirection ? 1 : 0;
                Looked = p.spriteDirection;
                Over += over ? 1 : 0;
                Low = Vector2.Min(Low, at);
                High = Vector2.Max(High, at);
                Ticks++;
            }
        }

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
            Terraria.GameContent.Achievements.On_AchievementsHelper.HandleSpecialEvent += (orig, who, id) => { };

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
                if (line.StartsWith("VANILLA"))
                {
                    ItemDump.WriteVanilla(Path.Combine(Main.SavePath, "vanilla.json"));
                    continue;
                }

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

            BenchPlayer.Left = BenchPlayer.Right = BenchPlayer.Jump = BenchPlayer.Down = thirsty = false;
            other = null;
            BenchPlayer.Go = 0;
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

            if (!thirsty)
            {
                player.statMana = player.statManaMax2 = 400;
            }

            player.statLife = player.statLifeMax2;

            Safe("player", () => player.Update(0));
            Main.mouseLeftRelease = !Main.mouseLeft;
            Main.mouseRightRelease = !Main.mouseRight;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (npc.active && npc != foe && npc != other)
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
                "rest" or "restturn" or "resthill" or "walk" or "walkrun" or "walkhill" or "walkfly" or "idle" or "idlecave" => player.HeldItem.ModItem is Content.Items.Weapons.Summoner.TamerWhistle ? t < 4 : t < 260,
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

        // Your summons let loose on every creature that can be tamed, as the game makes it, and no whip in your hand (D-093).
        private static void TamePack(string item, string pack, string mode)
        {
            var tally = new Dictionary<string, int>();

            foreach (Content.Taming.TameSpecies species in Content.Taming.TameSpeciesRegistry.All)
            {
                errors.Clear();
                Set(item, "Beast Tamer", 6f);
                foe.active = false;
                mouse = player.Center + new Vector2(60f, -40f);
                var stable = player.GetModPlayer<BeastTamingPlayer>();
                stable.ReceiveLessons(-1L);
                stable.Stable.Clear();
                BenchPlayer.Slots = 6;

                foreach (string own in pack.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    stable.ReceiveTame(int.Parse(own), Content.Taming.TameSpeciesRegistry.Get(int.Parse(own)).SourceNPCs[0], 1, player.Center);
                }

                for (int t = 0; t < 200; t++)
                {
                    BenchPlayer.Left = pack.Length > 0 ? t is >= 20 and < 24 : t < 160;
                    Tick();
                }

                BenchPlayer.Left = false;

                // (owned: one of them is already in the Stable, and stays there)
                if (mode == "tamepackowned")
                {
                    stable.ReceiveTame(Content.Taming.TameSpeciesRegistry.IndexOfType(species.SourceNPCs[0]), species.SourceNPCs[0], 1, player.Center);
                }

                if (mode == "tamepackfed")
                {
                    player.inventory[1] = new Item(Enumerable.Range(1, ItemLoader.ItemCount - 1).First(i => Content.Taming.TameFood.Accepts(species.Diet, i)));
                }

                foe = Main.npc[NPC.NewNPC(new EntitySource_Misc("bench"), (int)floor.X + 220, (int)floor.Y - 60, species.SourceNPCs[0])];
                foe.life = Math.Min(foe.life, 400);
                foe.lifeMax = Math.Min(foe.lifeMax, 1000);
                Content.Globals.TamingGlobalNPC state = Content.Globals.TamingGlobalNPC.Of(foe);
                int down = -1, up = -1, end = -1, least = 0, most = foe.life;

                for (int t = 0; t < (mode == "tamepackfed" ? 1400 : 4200) && end < 0; t++)
                {
                    player.statLife = player.statLifeMax2;
                    foe.timeLeft = 700;
                    stable.Stable.ForEach(c => c.Health = 1f);

                    // (it does not get to run away)
                    if (foe.active && !state.Subdued && Math.Abs(foe.Center.X - player.Center.X) > 420f || foe.Center.Y < floor.Y - 400f)
                    {
                        foe.Bottom = floor + new Vector2(220f, -40f);
                        foe.velocity = Vector2.Zero;
                    }

                    Tick();

                    if (!foe.active || foe.life <= 0)
                    {
                        end = t;
                    }
                    else if (state.Subdued && down < 0)
                    {
                        down = t;
                        least = foe.life;
                    }
                    else if (state.Subdued && up < 0)
                    {
                        least = Math.Min(least, foe.life);
                    }
                    else if (!state.Subdued && down >= 0 && up < 0)
                    {
                        up = t;
                    }
                }

                string how = down < 0 ? end < 0 ? Main.projectile.Any(p => p.active && p.minion) ? "still up" : "NO SUMMONS OUT" : "KILLED" : up < 0 && end >= 0 ? "KILLED ON THE GROUND" : "falls";
                tally[how] = tally.GetValueOrDefault(how) + 1;
                Say($"   {species.Id}: {how}; {most} life{(down < 0 && end < 0 ? $" and now {foe.life}" : "")}, down at {down} with {least} left, up at {up}, dead at {end}, its cleanness {state.Clean}");

                foreach (string e in errors)
                {
                    Say("   ERROR " + e);
                }

                foe.active = false;
            }

            Say($"TAMEPACK {mode} {item} {pack}: {List(tally)}");
        }

        // Every creature that can be tamed, eight tiles up and at 15% of its life, under the whip (D-089).
        private class Caller : CommandCaller
        {
            public List<string> Said = new List<string>();
            public CommandType CommandType => CommandType.Chat;
            public Player Player => player;
            public void Reply(string text, Color color = default) => Said.Add(text);
        }

        private static void Kits(string only, int ticks)
        {
            var command = new Content.Testing.KitCommand();
            string world = Main.worldName;
            int mode = Main.netMode, good = 0, bad = 0;
            Main.netMode = NetmodeID.SinglePlayer;

            List<string> Type(params string[] words)
            {
                var caller = new Caller();
                command.Action(caller, "/eternia " + string.Join(" ", words), words);
                return caller.Said;
            }

            // it must not touch any other character or world
            foreach ((string who, string where) in new[] { ("prueba mele", "Kit"), ("Kit", "escudero"), ("invocador", "shibuya") })
            {
                Set("WoodenSword", "Warrior", 12f);
                player.name = who;
                Main.worldName = where;
                bool hard = Main.hardMode;
                string said = string.Join(" / ", Type("kit", "swordsman", "plantera"));
                Say($"   {who} in {where}: {(player.HeldItem.type == ItemID.WoodenSword && Main.hardMode == hard && player.GetModPlayer<EterniaLevelPlayer>().level == 1 ? "left alone" : "TOUCHED")}; {said}");
            }

            foreach (Content.Testing.Kit.Path path in Content.Testing.Kit.Subclasses.Where(p => only == "All" || p.Name == only))
            {
                Set("WoodenSword", "Warrior", 12f);
                player.name = "Kit";
                Main.worldName = "Kit";

                for (int stop = 0; stop < Content.Testing.Kit.Stops.Length; stop++)
                {
                    errors.Clear();
                    died = false;
                    var wrong = new List<string>();
                    List<string> said = stop == 0 ? Type("kit", path.Alias[^1], Content.Testing.Kit.Stops[stop].Alias[^1]) : Type("siguiente");

                    if (said.Count != 1 || !said[0].StartsWith(path.Name + ", contra "))
                    {
                        wrong.Add(string.Join(" / ", said));
                    }

                    foe.life = foe.lifeMax;
                    foe.active = true;
                    foe.Bottom = floor + new Vector2(12f * 16f, 0f);
                    player.Bottom = floor;
                    mouse = foe.Center;

                    for (int t = 0; t < 12; t++)
                    {
                        Tick();
                    }

                    var level = player.GetModPlayer<EterniaLevelPlayer>();
                    var stats = player.GetModPlayer<EterniaStatsPlayer>();
                    var sub = player.GetModPlayer<SubclassPlayer>();
                    string now = Main.hardMode ? sub.CurrentSubclass : sub.PredictedSubclass();
                    if (now != path.Name) wrong.Add("it is a " + now);
                    if (level.level != Content.Progression.LevelCaps.Current()) wrong.Add($"level {level.level} of {Content.Progression.LevelCaps.Current()}");
                    if (stats.StatPoints != 0) wrong.Add(stats.StatPoints + " stat points left");
                    if (Enumerable.Range(0, 8).Any(i => player.armor[i].IsAir)) wrong.Add("a slot is empty");
                    if (player.miscEquips[4].IsAir) wrong.Add("no hook");

                    int pets = 0;
                    var did = new List<string>();

                    for (int w = 0; w < 3 && player.inventory[w].damage + player.inventory[w].useAnimation > 0 && ticks > 0; w++)
                    {
                        // (the two or three weapons, and the whistle)
                        if (player.inventory[w].wingSlot > 0 || player.inventory[w].accessory || player.inventory[w].pick > 0) break;

                        // (the last swing over and an energy weapon cold: a change of weapon in the middle of one does nothing)
                        for (int t = 0; t < 600 && (player.itemAnimation > 0 || player.GetModPlayer<EnergyShooterPlayer>().Overheated); t++)
                        {
                            Tick();
                        }

                        player.selectedItem = w;
                        BenchHits.Spawned.Clear();
                        int life = foe.life;

                        for (int t = 0; t < ticks; t++)
                        {
                            mouse = foe.Center;
                            BenchPlayer.Left = t > 2 && t % (ticks > 60 ? 80 : 20) < (ticks > 60 ? 72 : 17);
                            Tick();
                        }

                        BenchPlayer.Left = false;
                        if (BenchHits.Spawned.Count == 0 && foe.life == life) wrong.Add(player.inventory[w].Name + " did nothing");
                        did.Add(player.inventory[w].Name + " " + (life - foe.life));
                    }

                    pets = Main.projectile.Count(p => p.active && p.minion);

                    // the four it brings itself
                    if (Content.Testing.Kit.Stops[stop].Id is "SKEL" or "QS" or "PLANT" or "CULT")
                    {
                        Type("jefe");
                        NPC boss = Main.npc.FirstOrDefault(n => n.active && n.boss);
                        if (boss == null) wrong.Add("no boss came"); else { did.Add(boss.TypeName + " comes"); boss.active = false; }
                        foreach (NPC part in Main.npc.Where(n => n.active && n != foe)) part.active = false;
                    }
                    if (died || player.dead) wrong.Add("IT DIED");
                    wrong.AddRange(errors);
                    if (wrong.Count == 0) good++; else bad++;
                    Say($"{(wrong.Count == 0 ? "ok " : "!! ")}{path.Name} {Content.Testing.Kit.Stops[stop].Id}: level {level.level}, {stats.UnlockedPassives.Count} passives, {level.passivePoints} points left, life {player.statLifeMax2}, mana {player.statManaMax2}, defence {player.statDefense}, slots {player.maxMinions}, out {pets} | {string.Join(", ", did)}{(wrong.Count > 0 ? " | " + string.Join("; ", wrong) : "")}");
                }
            }

            Say($"KITS: {good} right, {bad} wrong");
            Main.worldName = world;
            Main.netMode = mode;
        }

        private static void Keeper()
        {
            int type = ModContent.NPCType<Content.NPCs.BeastkeeperNPC>();

            foreach (string soul in new[] { "Warrior", "Mage", "Ranger", "Summoner", "Beast Tamer" })
            {
                Set("WoodenSword", soul, 40f);
                for (int t = 0; t < 5; t++) Tick();
                Say($"   comes for the {soul}: {NPCLoader.GetNPC(type).CanTownNPCSpawn(5)}");
            }

            // the pantry
            NPCShopDatabase.TryGetNPCShop(NPCShopDatabase.GetShopName(type, "Shop"), out AbstractNPCShop shop);
            Say("   sells " + string.Join(", ", shop.ActiveEntries.Select(e => $"{e.Item.Name} {e.Item.shopCustomPrice ?? e.Item.value} copper")));

            // what they say, with an empty bag, with food in it, and to one with no Summoner's Soul
            foreach ((string soul, int food) in new[] { ("Warrior", 0), ("Summoner", 0), ("Summoner", ItemID.Apple), ("Summoner", ItemID.Lens), ("Beast Tamer", ItemID.Bass) })
            {
                Set("WoodenSword", soul, 40f);
                if (food > 0) player.inventory[3] = new Item(food, 5);
                for (int t = 0; t < 5; t++) Tick();
                var said = new SortedSet<string>();
                for (int i = 0; i < 300; i++) said.Add(ModContent.GetInstance<Content.NPCs.BeastkeeperNPC>().GetChat());
                Say($"   to the {soul} with {(food > 0 ? Lang.GetItemNameValue(food) : "nothing")}: {said.Count} lines{(said.Any(l => l.Contains("Mods.") || l.Contains("{")) ? " BROKEN" : "")}; {said.First()}");
            }

            // the guide
            foreach (Content.Taming.TameSpecies species in Content.Taming.TameSpeciesRegistry.All)
            {
                int[] meals = Content.Taming.TameFood.Meals(species.Diet), best = Content.Taming.TameFood.PerfectMeals(species.Diet);
                var wrong = meals.Where(m => !Content.Taming.TameFood.Accepts(species.Diet, m, out bool p) || p)
                    .Concat(best.Where(m => !Content.Taming.TameFood.Accepts(species.Diet, m, out bool p) || !p)).ToList();
                int known = Enumerable.Range(1, ItemLoader.ItemCount - 1).Count(i => Content.Taming.TameFood.Accepts(species.Diet, i));
                string home = Terraria.Localization.Language.GetTextValue("Mods.ETERNIA.BeastGuide.Habitat." + species.Id);
                Recipe cooked = Content.Taming.TameFood.IsDelicacy(species.Diet) ? Main.recipe.Take(Recipe.numRecipes).FirstOrDefault(r => r.createItem.type == meals[0]) : null;
                NPC sample = ContentSamples.NpcsByNetId[species.DefaultLook];
                Say($"   {species.Id} npc {sample.type} frames {Main.npcFrameCount[sample.type]} colour {sample.color.R},{sample.color.G},{sample.color.B}: {meals.Length}+{best.Length} of {known} foods" +
                    $"{(wrong.Count > 0 || known != meals.Length + best.Length ? " WRONG" : "")}; {(home.StartsWith("Mods.") ? "NO HOME" : home)}" +
                    (cooked != null ? " <- " + string.Join(", ", cooked.requiredItem.Select(i => i.stack + " " + i.Name)) : ""));
            }

            // whom you have met: one before your eyes, one behind a wall, and both after saving
            Set("WoodenSword", "Summoner", 40f);
            Main.screenPosition = floor - new Vector2(Main.screenWidth / 2f, Main.screenHeight / 2f);
            foe.active = false;
            NPC bat = foe = Main.npc[NPC.NewNPC(new EntitySource_Misc("bench"), (int)floor.X + 200, (int)floor.Y - 60, NPCID.CaveBat)];
            NPC crab = other = Main.npc[NPC.NewNPC(new EntitySource_Misc("bench"), (int)floor.X + 200, (int)floor.Y + 200, NPCID.Crab)];
            bat.aiStyle = crab.aiStyle = -1;
            crab.noGravity = bat.noGravity = true;
            string where = $"{Collision.CanHitLine(player.Center, 1, 1, bat.Center, 1, 1)} and {Collision.CanHitLine(player.Center, 1, 1, crab.Center, 1, 1)}";
            for (int t = 0; t < 40; t++) Tick();
            var taming = player.GetModPlayer<BeastTamingPlayer>();
            string Met(BeastTamingPlayer p) => string.Join(", ", Content.Taming.TameSpeciesRegistry.All.Where(p.HasMet).Select(s => s.Id));
            var tag = new Terraria.ModLoader.IO.TagCompound();
            taming.SaveData(tag);
            var bytes = new MemoryStream();
            Terraria.ModLoader.IO.TagIO.ToStream(tag, bytes);
            bytes.Position = 0;
            Player again = new Player();
            again.GetModPlayer<BeastTamingPlayer>().LoadData(Terraria.ModLoader.IO.TagIO.FromStream(bytes));
            again.GetModPlayer<BeastTamingPlayer>().SaveData(new Terraria.ModLoader.IO.TagCompound());
            var old = new Player();
            old.GetModPlayer<BeastTamingPlayer>().LoadData(new Terraria.ModLoader.IO.TagCompound());
            Say($"   a bat in the air and a crab under the floor (in sight: {where}), met: {Met(taming)}; saved and loaded: {Met(again.GetModPlayer<BeastTamingPlayer>())}; an old save: '{Met(old.GetModPlayer<BeastTamingPlayer>())}'");

            // a zombie at the door
            Set("WoodenSword", "Summoner", 10f);
            player.Bottom = floor - new Vector2(480f, 0f);
            foe.damage = 10;
            BenchHits.Spawned.Clear();
            BenchHits.Hits.Clear();
            NPC keeper = other = Main.npc[NPC.NewNPC(new EntitySource_Misc("bench"), (int)floor.X, (int)floor.Y, type)];
            for (int t = 0; t < 1200; t++) Tick();
            Say($"   {keeper.GivenOrTypeName} against a zombie, 20 s: alive {keeper.active}, threw {string.Join(", ", BenchHits.Spawned.Select(p => p.Key + " x" + p.Value))}, hit {string.Join(", ", BenchHits.Hits.Select(p => p.Key + " x" + p.Value))}");
            Say("   errors: " + (errors.Count == 0 ? "none" : string.Join(" / ", errors.Take(4))));
        }

        // The Beastkeeper's lessons (D-104).
        private static void Lessons(string whip)
        {
            errors.Clear();
            BeastTamingPlayer Me() => player.GetModPlayer<BeastTamingPlayer>();
            int had = Main.GameMode;

            // one hunted for good: what of this it leaves for the player
            int Loot(int npcType, int wanted)
            {
                foreach (Item i in Main.item) i.active = false;
                NPC prey = Main.npc[NPC.NewNPC(new EntitySource_Misc("bench"), (int)floor.X + 200, (int)floor.Y - 60, npcType)];
                prey.playerInteraction[0] = true;
                Main.ItemDropSolver.TryDropping(new Terraria.GameContent.ItemDropRules.DropAttemptInfo
                    { player = player, npc = prey, IsExpertMode = Main.expertMode, IsMasterMode = Main.masterMode, IsInSimulation = false, rng = Main.rand });
                prey.active = false;
                return Main.item.Where(i => i.active && i.type == wanted).Sum(i => i.stack);
            }

            // lashed at 6% of its life, with its food in the bag: does it fall or die
            string Lash(Content.Taming.TameSpecies species)
            {
                foreach (Projectile p in Main.projectile) p.active = false;
                player.Bottom = floor;
                player.inventory[1] = new Item(Enumerable.Range(1, ItemLoader.ItemCount - 1).First(i => Content.Taming.TameFood.Accepts(species.Diet, i)));
                foe = Main.npc[NPC.NewNPC(new EntitySource_Misc("bench"), (int)floor.X + 80, (int)floor.Y - 40, species.SourceNPCs[0])];
                foe.lifeMax = 1000;
                foe.life = 60;
                string end = "NOTHING";

                for (int t = 0; t < 700 && end == "NOTHING"; t++)
                {
                    // (it does not get to fly off)
                    if (Vector2.Distance(foe.Center, player.Center) > 140f)
                    {
                        foe.Center = player.Center + new Vector2(90f, -20f);
                        foe.velocity = Vector2.Zero;
                    }

                    mouse = foe.Center;
                    BenchPlayer.Left = t % 50 is >= 5 and < 45;
                    Tick();
                    end = !foe.active || foe.life <= 0 ? "dies" : Content.Globals.TamingGlobalNPC.Of(foe).Subdued ? "falls" : end;
                }

                BenchPlayer.Left = false;
                foe.active = false;
                return end;
            }

            foreach (Content.Taming.TameSpecies species in Content.Taming.TameSpeciesRegistry.All)
            {
                Content.Taming.BeastLesson lesson = Content.Taming.BeastLessons.Of(species);
                Set(whip, "Beast Tamer", 6f);
                foe.active = false;
                for (int t = 0; t < 5; t++) Tick();

                if (lesson.Free)
                {
                    Say($"   {species.Id}: free; lashed it {Lash(species)}");
                    continue;
                }

                // how many hunts it takes, in a normal world and in an expert one
                var hunts = new List<string>();

                foreach (int world in new[] { 0, 1 })
                {
                    Main.GameMode = world;
                    int kills = 0;

                    for (int round = 0; round < 60; round++)
                    {
                        for (int got = 0, n = 0; got < lesson.Count && n < 100; n++)
                        {
                            got += Loot(species.SourceNPCs[round % species.SourceNPCs.Length], lesson.Item);
                            kills++;
                        }
                    }

                    hunts.Add((kills / 60f).ToString("0.0"));
                }

                Main.GameMode = had;

                // untaught, short of one, paid in two piles, taught
                string before = Lash(species);
                player.inventory[20] = new Item(lesson.Item, 1);
                if (lesson.Count > 2) player.inventory[30] = new Item(lesson.Item, lesson.Count - 2);
                bool early = Me().Learn(species);
                player.inventory[40] = new Item(lesson.Item, 4);
                bool learned = Me().Learn(species), twice = Me().Learn(species);
                int left = player.CountItem(lesson.Item, 999);
                string after = Lash(species);
                int more = lesson.DropsOneIn > 0 ? Enumerable.Range(0, 30).Sum(_ => Loot(species.SourceNPCs[0], lesson.Item)) : 0;
                bool right = before == "dies" && !early && learned && !twice && left == (lesson.Count > 1 ? 3 : 4) && after == "falls" && more == 0;

                Say($"   {species.Id}: {lesson.Count} {Lang.GetItemNameValue(lesson.Item)}, {string.Join(" hunts, expert ", hunts)}; untaught it {before}, one short {early}, paid {learned}, again {twice}, left {left}, taught it {after}" +
                    $"{(lesson.DropsOneIn > 0 ? $", in 30 more it leaves {more}" : "")}{(right ? "" : "  WRONG")}");
            }

            // who gets the parts
            foreach (string soul in new[] { "Warrior", "Summoner", "Beast Tamer" })
            {
                Set(whip, soul, 40f);
                foe.active = false;
                for (int t = 0; t < 5; t++) Tick();
                Say($"   60 Cave Bats and 60 Pigrons leave the {soul}: {Enumerable.Range(0, 60).Sum(_ => Loot(NPCID.CaveBat, ModContent.ItemType<Content.Items.Taming.CaveBatWing>()))} wings, " +
                    $"{Enumerable.Range(0, 60).Sum(_ => Loot(NPCID.PigronHallow, ModContent.ItemType<Content.Items.Taming.PigronSnout>()))} snouts");
            }

            // kept: saved and loaded, from before the lessons, and told to another machine
            string Known(BeastTamingPlayer p) => string.Join(", ", Content.Taming.TameSpeciesRegistry.All.Where(p.Knows).Select(s => s.Id));
            BeastTamingPlayer Reload(Terraria.ModLoader.IO.TagCompound tag)
            {
                var bytes = new MemoryStream();
                Terraria.ModLoader.IO.TagIO.ToStream(tag, bytes);
                bytes.Position = 0;
                var again = new Player().GetModPlayer<BeastTamingPlayer>();
                again.LoadData(Terraria.ModLoader.IO.TagIO.FromStream(bytes));
                return again;
            }

            Set(whip, "Beast Tamer", 40f);
            player.inventory[20] = new Item(ItemID.Lens, 2);
            for (int t = 0; t < 5; t++) Tick();
            Me().Learn(Content.Taming.TameSpeciesRegistry.ByType(NPCID.DemonEye));
            var saved = new Terraria.ModLoader.IO.TagCompound();
            Me().SaveData(saved);
            Say($"   saved and loaded: {Known(Reload(saved))}");
            Me().Enrol(Content.Taming.TameSpeciesRegistry.IndexOf("Hornet"), NPCID.Hornet, 50);
            var old = new Terraria.ModLoader.IO.TagCompound();
            Me().SaveData(old);
            old.Remove("LearnedBeasts");
            Say($"   a save from before, with a Hornet in the Stable: {Known(Reload(old))}");

            int net = Main.netMode;
            Main.netMode = NetmodeID.MultiplayerClient;
            var wire = new MemoryStream();
            var writer = new BinaryWriter(wire);
            writer.Write((byte)global::ETERNIA.EterniaMessageType.BeastLessons);
            writer.Write((byte)0);
            writer.Write(Content.Taming.BeastLessons.Bit(Content.Taming.TameSpeciesRegistry.ByType(NPCID.Shark)));
            wire.Position = 0;
            ModContent.GetInstance<global::ETERNIA.ETERNIA>().HandlePacket(new BinaryReader(wire), 0);
            Main.netMode = net;
            Say($"   told by the network: {Known(Me())}");
            Say("   errors: " + (errors.Count == 0 ? "none" : string.Join(" / ", errors.Take(4))));
        }

        private static void Tame(string item, bool fed, string subclass, float tiles)
        {
            foreach (Content.Taming.TameSpecies species in Content.Taming.TameSpeciesRegistry.All)
            {
                errors.Clear();
                Set(item, subclass, 6f);
                player.GetModPlayer<BeastTamingPlayer>().ReceiveLessons(-1L);
                foe.active = false;
                float x = tiles > 0f ? player.Center.X + tiles * 16f : floor.X + 80f;
                foe = Main.npc[NPC.NewNPC(new EntitySource_Misc("bench"), (int)x, (int)floor.Y - (tiles > 0f ? 40 : 128), species.SourceNPCs[0])];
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
                    // (clicked, not held: most of the game's own whips do not swing again by themselves)
                    mouse = foe.Center;
                    BenchPlayer.Left = t % 50 is >= 5 and < 45;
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

        private static int Id(string name) => ModContent.TryFind("ETERNIA", name, out ModItem ours) ? ours.Type : ItemID.Search.GetId(name);

        // What an accessory is worth (D-095): the same weapon with nothing on, with a piece, with the next. On a foe that is always
        // whole, on one half dead, on one almost dead; then the foe dies at the first blow, with another one eight tiles behind it.
        private static void Worn(string item, string subclass, float tiles, int ticks, string pieces)
        {
            foreach (string piece in ("," + pieces).Split(','))
            {
                string said = "";

                foreach (float life in new[] { 1f, 0.5f, 0.15f, 0f })
                {
                    errors.Clear();
                    string[] kinds = item.Split('+');
                    Set(kinds[0], subclass, tiles);
                    player.ConsumedManaCrystals = Player.ManaCrystalMax;
                    player.armor[5] = piece.Length > 0 ? new Item(Id(piece)) : new Item();
                    BenchPlayer.Slots = kinds.Length > 1 ? 4 : 0;
                    int first = kinds.Length > 1 ? 200 : 20;

                    // (a whip after the summons it points for)
                    for (int t = 0; t < first; t++)
                    {
                        BenchPlayer.Left = kinds.Length > 1 && t < 160;
                        Tick();
                    }

                    player.inventory[0] = new Item(Id(kinds[^1]));
                    foe.life = life > 0f ? (int)(foe.lifeMax * life) : 1;
                    BenchHits.Hits.Clear();
                    BenchHits.Spawned.Clear();
                    int dealt = 0, blows = 0, ammo = player.inventory.Sum(i => i.ammo > 0 ? i.stack : 0), mana = 0;

                    if (life == 0f)
                    {
                        other = Main.npc[NPC.NewNPC(new EntitySource_Misc("bench"), (int)(foe.Center.X + 128f), (int)floor.Y, NPCID.Zombie)];
                        other.aiStyle = -1;
                        other.lifeMax = other.life = 9000000;
                        other.defense = other.damage = 0;
                        other.knockBackResist = 0f;
                        thirsty = true;
                        player.statMana = 100;
                    }

                    for (int t = 0; t < ticks; t++)
                    {
                        BenchPlayer.Left = foe.active && t % 2 == 0;
                        int had = foe.life, drunk = player.statMana;
                        Tick();
                        mana = Math.Max(mana, player.statMana - drunk);
                        dealt += Math.Max(0, had - foe.life);
                        blows += foe.life < had ? 1 : 0;
                        foe.life = life > 0f ? (int)(foe.lifeMax * life) : foe.life;
                    }

                    said += life > 0f
                        ? $" | at {life:0%}: {dealt} in {blows} blows = {(float)dealt / Math.Max(1, blows):0.0} each, {dealt * 60f / ticks:0} a second, ammo {ammo - player.inventory.Sum(i => i.ammo > 0 ? i.stack : 0)}, spawned {List(BenchHits.Spawned)}"
                        : $" | killed {!foe.active}, the other lost {other.lifeMax - other.life}, mana back {mana}, spawned {List(BenchHits.Spawned)}";

                    foreach (string e in errors)
                    {
                        said += Environment.NewLine + "   ERROR " + e;
                    }
                }

                Say($"WORN {(piece.Length > 0 ? piece : "nothing")} [{subclass}] {item}{said}");
            }
        }

        // A pair of wings (D-096): Jump held until they are spent, then Down held to the ground, by a foe three tiles off.
        private static void Fly(string item, string subclass, string wings)
        {
            errors.Clear();
            Set(item, subclass, 3f);
            player.ConsumedManaCrystals = Player.ManaCrystalMax;
            player.armor[5] = new Item(Id(wings));
            BenchPlayer.Slots = 6;

            for (int t = 0; t < 260; t++)
            {
                BenchPlayer.Left = t < 200;
                Tick();
            }

            BenchPlayer.Left = false;
            BenchHits.Spawned.Clear();
            thirsty = true;
            player.statMana = 200;
            float hung = 0f, top = 0f, fall = 0f, crit = player.GetCritChance(DamageClass.Ranged), aimed = 0f;
            int up = 0, most = player.wingTimeMax, spent = 0, rise = 0;

            for (int t = 0; t < 700 && top < 90f && (t < 20 || BenchPlayer.Down || player.velocity.Y < 0f); t++)
            {
                BenchPlayer.Jump = true;
                BenchPlayer.Down = t is >= 60 and < 100;     // held as well: do they hang there?
                int drunk = player.statMana;
                float was = player.position.Y;
                Tick();
                hung += t is >= 80 and < 100 ? Math.Abs(player.position.Y - was) : 0f;
                up = t;
                rise += player.velocity.Y < -0.5f ? 1 : 0;
                spent += t > 0 ? Math.Max(0, drunk - player.statMana) : 0;
                aimed = Math.Max(aimed, player.GetCritChance(DamageClass.Ranged) - crit);
                top = Math.Max(top, (floor.Y - player.Bottom.Y) / 16f);
            }

            BenchPlayer.Jump = false;
            BenchPlayer.Down = true;

            // (its summons do not strike it meanwhile)
            foreach (Projectile p in Main.projectile) p.active = false;
            int life = foe.life, down = 0;

            for (; down < 900 && (down < 5 || player.velocity.Y != 0f); down++)
            {
                Tick();
                fall = Math.Max(fall, player.velocity.Y);
            }

            for (int t = 0; t < 5; t++) Tick();
            Say($"FLY {wings} [{subclass}]: wingTimeMax {most}, in the air {up} ticks ({rise} rising), {top:0} tiles up, moves {hung / 20f:0.0} px a tick with Down held too, mana spent {spent}, ranged crit +{aimed:0}, slots in use {player.slotsMinions:0.#}; down in {down} at {fall:0.0} px a tick, the foe lost {life - foe.life}");

            foreach (string e in errors)
            {
                Say("   ERROR " + e);
            }
        }

        // What the game knows of you: every number and yes-or-no it keeps about a player, this mod's too.
        private static Dictionary<string, string> Known()
        {
            var all = new Dictionary<string, string>();

            void Add(string of, object from)
            {
                foreach (FieldInfo field in from.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                {
                    if (field.FieldType.IsPrimitive || field.FieldType == typeof(Vector2) || field.FieldType == typeof(Player.DefenseStat))
                    {
                        all[of + field.Name] = field.GetValue(from) is float f ? f.ToString("0.###") : field.GetValue(from)?.ToString();
                    }
                }
            }

            Add("", player);
            Add("wings:", player.GetModPlayer<ClassWingPlayer>());
            all["equippedWings"] = player.equippedWings?.Name ?? "none";
            return all;
        }

        private static Dictionary<string, string>[] Wear(params Item[] pieces)
        {
            Set("WoodenSword", "Warrior", 60f);

            for (int i = 0; i < 2; i++)
            {
                player.armor[5 + i] = i < pieces.Length ? pieces[i].Clone() : new Item();
            }

            var seen = new List<Dictionary<string, string>>();

            for (int t = 0; t < 150; t++)
            {
                BenchPlayer.Go = t is >= 20 and < 120 ? 1 : 0;
                BenchPlayer.Jump = t is >= 60 and < 110;
                BenchPlayer.Down = t is >= 90;
                Tick();

                if (t is 10 or 58 or 75 or 100 or 149)
                {
                    seen.Add(Known());
                }
            }

            return seen.ToArray();
        }

        private static Item Craft(params Item[] with)
        {
            for (int i = 0; i < 50; i++) player.inventory[i] = i < with.Length ? with[i] : new Item();
            foreach (Item i in Main.item) i.active = false;
            Main.mouseItem = new Item();
            int type = Id("WingedTerrasparkBoots");
            bool again = with.Any(i => i.type == type);
            Recipe recipe = Main.recipe.First(r => r.createItem.type == type && r.requiredItem.Any(i => i.type == type) == again);
            typeof(Main).GetMethod("CraftItem", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public).Invoke(null, new object[] { recipe });
            return Main.mouseItem;
        }

        private static string Pair(Item joined) => joined.ModItem is Eternia.Content.Items.Accessories.Wings.WingedTerrasparkBoots boots ? $"{boots.Wings.Name}/{joined.wingSlot}/{joined.prefix}" : "NOT ONE";

        private static void Join(int[] named)
        {
            errors.Clear();
            int type = Id("WingedTerrasparkBoots");
            int[] all = named ?? ContentSamples.ItemsByType.Values.Where(i => i.wingSlot > 0 && i.type != type).Select(i => i.type).ToArray();
            Set("WoodenSword", "Warrior", 60f);
            Item boots = new(ItemID.TerrasparkBoots);
            Say($"JOIN {all.Length} pairs; the boots are rare {boots.rare}, worth {boots.value}, slot {boots.shoeSlot}; the group holds {RecipeGroup.recipeGroups[RecipeGroup.recipeGroupIDs["EterniaAnyWings"]].ValidItems.Count}");
            int alike = 0;

            // what differs from one time to the next by itself is not the piece's (nor what counts the slot it is worn in)
            var once = Wear(boots, new Item(all[0]));
            var twice = Wear(boots, new Item(all[0]));
            var restless = once.Zip(twice).SelectMany(p => p.First.Where(k => p.Second[k.Key] != k.Value).Select(k => k.Key)).ToHashSet();
            Say("   by itself: " + string.Join(", ", restless));

            foreach (int pair in all)
            {
                Item wings = new(pair);
                wings.Prefix(PrefixID.Warding);
                Item made = Craft(new Item(ItemID.TerrasparkBoots), wings, new Item(ItemID.SoulofMight, 5), new Item(ItemID.SoulofSight, 5), new Item(ItemID.SoulofFright, 5));
                string is_ = Pair(made), wrong = "";
                int left = player.inventory.Take(50).Sum(i => i.stack);
                wrong += made.type != type ? " NOT MADE" : "";
                wrong += !is_.StartsWith(new Item(pair).Name + "/" + new Item(pair).wingSlot + "/") ? " CARRIES " + is_ : "";
                wrong += left != 0 ? $" {left} left in the bag" : "";

                if (wrong.Length == 0)
                {
                    Item saved = Terraria.ModLoader.IO.ItemIO.Load(Terraria.ModLoader.IO.ItemIO.Save(made)), reforged = made.Clone();
                    using var stream = new MemoryStream();
                    Terraria.ModLoader.IO.ItemIO.Send(made, new BinaryWriter(stream), true, true);
                    stream.Position = 0;
                    Item sent = Terraria.ModLoader.IO.ItemIO.Receive(new BinaryReader(stream), true, true);
                    wrong += Pair(saved) != is_ ? " SAVED " + Pair(saved) : "";
                    wrong += Pair(sent) != is_ || stream.Position != stream.Length ? " SENT " + Pair(sent) : "";
                    reforged.ResetPrefix();
                    reforged.Prefix(PrefixID.Menacing);
                    wrong += Pair(reforged) != is_[..(is_.LastIndexOf('/') + 1)] + PrefixID.Menacing ? " REFORGED " + Pair(reforged) : "";

                    // another pair on the same boots: the first comes back as it was
                    Item second = Craft(reforged, new Item(pair == ItemID.FishronWings ? ItemID.BeetleWings : ItemID.FishronWings));
                    Item back = Main.item.FirstOrDefault(i => i.active && i.wingSlot > 0);
                    wrong += !Pair(second).EndsWith("/" + PrefixID.Menacing) || Pair(second).StartsWith(new Item(pair).Name) ? " SECOND " + Pair(second) : "";
                    wrong += back == null || back.type != pair || back.prefix != PrefixID.Warding ? $" GAVE BACK {back?.Name} {back?.prefix}" : "";

                    made.ResetPrefix();
                    var apart = Wear(boots, new Item(pair));
                    var joined = Wear(made);
                    var off = apart.Zip(joined).SelectMany((p, i) => p.First.Where(k => !restless.Contains(k.Key) && k.Key is not ("wings:Joined" or "yoraiz0rEye") && p.Second[k.Key] != k.Value).Select(k => $"{k.Key}@{i} {k.Value}->{p.Second[k.Key]}")).ToList();
                    wrong += off.Count > 0 ? $" {off.Count} THINGS DIFFER: " + string.Join(", ", off.Take(8)) : "";
                }

                alike += wrong.Length == 0 ? 1 : 0;

                if (wrong.Length > 0)
                {
                    Say($"   {new Item(pair).Name}:{wrong}");
                }
            }

            Say($"   {alike} of {all.Length} do the same joined as apart, and keep their pair saved, sent, reforged and joined again");

            // beside what (a true from the game's own check is a no)
            MethodInfo check = typeof(Terraria.UI.ItemSlot).GetMethods(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public).First(m => m.Name == "AccCheck_ForPlayer");
            Item one = Craft(new Item(ItemID.TerrasparkBoots), new Item(all[^1]), new Item(ItemID.SoulofMight, 5), new Item(ItemID.SoulofSight, 5), new Item(ItemID.SoulofFright, 5));

            foreach (int beside in new[] { ItemID.TerrasparkBoots, ItemID.AngelWings, Id("FourfoldWings"), type, ItemID.WarriorEmblem, ItemID.FrostsparkBoots })
            {
                string Try(Item worn, Item put)
                {
                    for (int i = 0; i < player.armor.Length; i++) player.armor[i] = new Item();
                    player.armor[4] = worn.Clone();
                    return (bool)check.Invoke(null, new object[] { player, player.armor, put.Clone(), 6 }) ? "no" : "yes";
                }

                Say($"   beside {new Item(beside).Name}: {Try(one, new Item(beside))}, and the other way round {Try(new Item(beside), one)}");
            }

            var lines = new List<TooltipLine> { new(ModContent.GetInstance<ETERNIA.ETERNIA>(), "x", "x") };
            typeof(TooltipLine).GetField("Mod", BindingFlags.Public | BindingFlags.Instance)?.SetValue(lines[0], "Terraria");
            typeof(TooltipLine).GetField("Name", BindingFlags.Public | BindingFlags.Instance)?.SetValue(lines[0], "Tooltip0");
            one.ModItem.ModifyTooltips(lines);
            Say("   says: " + string.Join(" / ", lines.Skip(1).Select(l => l.Text)));

            foreach (string e in errors)
            {
                Say("   ERROR " + e);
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

        private static void Boss(string name, string item, string subclass, int ticks)
        {
            errors.Clear();
            Set(item, subclass, 6f);
            foe.active = false;
            Main.hardMode = true;
            BenchHits.Spawned.Clear();
            foe = Main.npc[NPC.NewNPC(new EntitySource_Misc("bench"), (int)(floor.X + 320f), (int)floor.Y - 200, ModContent.Find<ModNPC>("ETERNIA", name).Type)];
            var boss = (Content.NPCs.Bosses.PrototypeBoss)foe.ModNPC;
            int fight = 0, gone = -1;
            double worst = 0, all = 0;
            var watch = new System.Diagnostics.Stopwatch();

            foreach (float life in new[] { 1f, 0.69f, 0.34f, 0f })
            {
                BenchHits.Spawned.Clear();
                BenchPlayer.Hurts = 0;
                string acts = "";
                int was = -1, since = 0, rest = 0, near = 0, bare = 0, unread = 0;
                float under = 0f, far = 0f;

                if (life > 0f && life < 1f)
                {
                    foe.life = (int)(foe.lifeMax * life);
                }
                else if (life == 0f)
                {
                    foe.life = 1;
                    foe.SimpleStrikeNPC(9999, 1);
                }

                for (int t = 0; t < (life == 0f ? 600 : ticks) && foe.active; t++, fight++)
                {
                    if (boss.CurrentAction != was)
                    {
                        acts += was < 0 ? "" : $"{was}:{t - since} ";
                        was = boss.CurrentAction;
                        since = t;
                    }

                    player.position.X = floor.X + (float)Math.Sin(fight * 0.012f) * 160f;
                    player.position.Y = floor.Y - player.height - Math.Max(0f, (float)Math.Sin(fight * 0.05f)) * 90f;
                    player.velocity = Vector2.Zero;
                    mouse = foe.Center;
                    watch.Restart();
                    Tick();
                    double took = watch.Elapsed.TotalMilliseconds;
                    all += took;
                    worst = fight > 60 ? Math.Max(worst, took) : 0;
                    gone = foe.active ? -1 : t;

                    if (boss.CurrentAction == 199 && boss.ActionTimer > 50)
                    {
                        rest++;
                        bare += foe.defense == 0 ? 1 : 0;
                        near += Math.Abs(foe.Center.X - player.Center.X) < 300f ? 1 : 0;
                    }

                    under = Math.Max(under, foe.Bottom.Y - floor.Y);
                    far = Math.Max(far, Vector2.Distance(foe.Center, player.Center));

                    if (t % 7 == 0)
                    {
                        using var stream = new MemoryStream();
                        boss.SendExtraAI(new BinaryWriter(stream));
                        long wrote = stream.Position;
                        stream.Position = 0;
                        Safe("read", () => boss.ReceiveExtraAI(new BinaryReader(stream)));
                        unread += stream.Position == wrote ? 0 : 1;
                    }
                }

                Say($"{name} ({subclass}) at {life:0%}: {acts}{(gone >= 0 ? $"DEAD after {gone} " : "")}| fired {List(BenchHits.Spawned)} | hit you {BenchPlayer.Hurts} | rests {rest}, bare {bare}, near {near} | {under:0} px under the floor, {far / 16f:0} tiles at most | {unread} packets not read whole");
                errors.ForEach(e => Say("   ERROR " + e));
            }

            Say($"   {all / Math.Max(1, fight):0.00} ms a tick, {worst:0.0} at worst, {fight} ticks");
        }

        private static string Line(int t, Projectile p) =>
            FormattableString.Invariant($"{t} {p.whoAmI} {BenchHits.Name(p)} {p.frame} {p.Center.X - floor.X:0.0} {p.Center.Y - floor.Y:0.0} {p.spriteDirection} {p.rotation:0.000} {p.height}");

        private static void Case(string line)
        {
            string[] a = line.Split('|');
            string mode = a.Length > 4 ? a[4] : "L";

            if (mode == "hunt")
            {
                Hunt(a.Length > 5 ? a[5] : "", int.Parse(a[3]));
                return;
            }

            if (mode == "boss")
            {
                Boss(a[5], a[0], a[1], int.Parse(a[3]));
                return;
            }

            if (mode.StartsWith("tamepack"))
            {
                TamePack(a[0], a.Length > 5 ? a[5] : "", mode);
                return;
            }

            if (mode == "worn")
            {
                Worn(a[0], a[1], float.Parse(a[2]), int.Parse(a[3]), a[5]);
                return;
            }

            if (mode == "fly")
            {
                a[5].Split(',').ToList().ForEach(wings => Fly(a[0], a[1], wings));
                return;
            }

            if (mode == "join")
            {
                Join(a.Length > 5 ? a[5].Split(',').Select(Id).ToArray() : null);
                return;
            }

            if (mode == "keeper")
            {
                Keeper();
                return;
            }

            if (mode == "lesson")
            {
                Lessons(a[0]);
                return;
            }

            if (mode == "kit")
            {
                Kits(a[1], int.Parse(a[3]));
                return;
            }

            if (mode is "tame" or "tamefed")
            {
                Tame(a[0], mode == "tamefed", a[1], float.Parse(a[2]));
                return;
            }

            float tiles = float.Parse(a[2]);
            int ticks = int.Parse(a[3]);

            errors.Clear();
            died = false;
            string[] kinds = a[0].Split('+');
            Set(kinds[0], a[1], tiles);
            BenchPlayer.Slots = mode.StartsWith("fleet") || mode.StartsWith("pack") || mode.StartsWith("rest") || mode.StartsWith("walk") || mode.StartsWith("idle") ? (a.Length > 5 && a[0] != "TamerWhistle" ? int.Parse(a[5]) : 6) : 0;
            var trail = new List<string>();
            int going = 1, sinceTurn = 0, ahead = 0, onYou = 0, steps = 0, buried = 0;
            float nearest = 9999f;
            int crossed = 0;

            if (mode == "walkrun")
            {
                player.armor[5] = new Item(ItemID.LightningBoots);
            }

            for (int x = 8; x < 40 && mode == "walkhill"; x++)
            {
                for (int y = 1; y <= Math.Min(7, (x - 5) / 3); y++)
                {
                    Tile tile = Main.tile[Main.spawnTileX - x, Main.spawnTileY - y];
                    tile.HasTile = true;
                    tile.TileType = TileID.Stone;
                }
            }

            for (int x = -70; x <= 70 && mode == "idlecave"; x++)
            {
                for (int y = 7; y <= 9; y++)
                {
                    Tile tile = Main.tile[Main.spawnTileX + x, Main.spawnTileY - y];
                    tile.HasTile = true;
                    tile.TileType = TileID.Stone;
                }
            }

            if (mode.StartsWith("rest") || mode.StartsWith("walk") || mode.StartsWith("idle"))
            {
                mouse = player.Center + new Vector2(120f, -60f);
                foe.Bottom = floor + new Vector2(1900f, 0f);

                // (some of vanilla's see it from there)
                if (mode.StartsWith("idle"))
                {
                    foe.active = false;
                }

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

            if (a.Length > 5 && a[0] == "TamerWhistle")
            {
                player.maxMinions = 6;

                foreach (string species in a[5].Split(','))
                {
                    player.GetModPlayer<BeastTamingPlayer>().ReceiveTame(int.Parse(species), Content.Taming.TameSpeciesRegistry.Get(int.Parse(species)).SourceNPCs[0], 1, player.Center);
                }
            }

            for (int i = 0; i < 20; i++)
            {
                Tick();
            }

            BenchHits.Hits.Clear();
            BenchHits.Spawned.Clear();
            int life = foe.life, first = -1, uses = 0, last = 0;
            var lives = new Dictionary<int, Life>();
            float lifted = 0f;
            StreamWriter track = mode.StartsWith("idle") || mode.StartsWith("walk") ? new StreamWriter(Path.Combine(Main.SavePath, $"track-{++tracks}.txt")) : null;
            int piled = 0;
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

                int walked = t - (ticks - 600);

                if (mode.StartsWith("walk") && walked >= 0)
                {
                    BenchPlayer.Go = walked < 150 ? -1 : walked < 240 ? 0 : walked < 520 ? 1 : 0;
                    BenchPlayer.Jump = walked is >= 380 and < 395 or >= 450 and < 465;
                }

                if (mode == "walkfly" && walked is >= 240 and < 520)
                {
                    player.position.Y = floor.Y - player.height - 760f * (float)Math.Sin(Math.PI * (walked - 240) / 280f);
                    player.velocity.Y = 0f;
                    player.fallStart = (int)(player.position.Y / 16f);
                }

                Tick();

                if (mode.StartsWith("walk") && walked >= 0)
                {
                    sinceTurn = BenchPlayer.Go != 0 && BenchPlayer.Go != going ? 0 : sinceTurn + 1;
                    going = BenchPlayer.Go != 0 ? BenchPlayer.Go : going;
                    Projectile[] all = Main.projectile.Where(p => p.active && p.minion).ToArray();
                    float[] behind = all.Select(p => (player.Center.X - p.Center.X) * going).DefaultIfEmpty(0f).ToArray();
                    onYou += all.Count(p => Utils.CenteredRectangle(p.Center, Drawn(p)).Intersects(player.Hitbox));
                    ahead += sinceTurn > 60 ? behind.Count(b => b < 0f) : 0;
                    steps += all.Length;
                    buried += Resting().sunk;
                    piled += Resting().over;
                    lifted += all.Sum(p => (Content.Projectiles.Guardian.ShieldGround.Floor(p.Center.X, p.Center.Y, 0, 40) ?? p.Center.Y) - p.Center.Y - Drawn(p).Y / 2f);
                    all.Where(_ => walked % 3 == 0).ToList().ForEach(p => track.WriteLine(Line(t, p)));

                    if (walked % 3 == 0)
                    {
                        track.WriteLine(FormattableString.Invariant($"{t} 999 YOU 0 {player.Center.X - floor.X:0.0} {player.Center.Y - floor.Y:0.0} {player.direction} 0 {player.height}"));
                    }

                    if (walked % 30 == 29)
                    {
                        trail.Add($"{(BenchPlayer.Go < 0 ? "<" : BenchPlayer.Go > 0 ? ">" : "o")}{behind.Min():0}..{behind.Max():0}");
                    }
                }

                if (mode.StartsWith("idle") && t >= 420)
                {
                    piled += Resting().over;

                    foreach (Projectile p in Main.projectile.Where(p => p.active && p.minion))
                    {
                        if (!lives.TryGetValue(p.whoAmI, out Life one))
                        {
                            lives[p.whoAmI] = one = new Life { Name = BenchHits.Name(p), Was = p.Center };
                        }

                        one.Sees(p, p.Center - player.Center, Utils.CenteredRectangle(p.Center, Drawn(p)).Intersects(player.Hitbox));

                        if (t % 3 == 0)
                        {
                            track.WriteLine(Line(t, p));
                        }
                    }
                }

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

            // (what the ones in the Stable learned from it, D-100)
            if (a[0] == "TamerWhistle" && !mode.StartsWith("walk") && !mode.StartsWith("idle"))
            {
                Say("   STABLE: " + string.Join(", ", player.GetModPlayer<BeastTamingPlayer>().Stable.Select(c => $"{c.Name} level {c.Level} and {c.Experience} points")));
            }

            track?.Dispose();

            foreach (IGrouping<string, Life> kind in lives.Values.GroupBy(l => l.Name))
            {
                Say($"   IDLE {kind.Count()} {kind.Key}: speed {kind.Average(l => l.Way / l.Ticks):0.00}, does not move {100f * kind.Average(l => l.Still / (float)l.Ticks):0}% of the time, looks round {kind.Average(l => l.Turns * 60f / l.Ticks):0.00} a second," +
                    $" each {kind.Average(l => l.High.X - l.Low.X):0} wide and {kind.Average(l => l.High.Y - l.Low.Y):0} high, all from {kind.Min(l => l.Low.X):0} to {kind.Max(l => l.High.X):0} and from {kind.Min(l => l.Low.Y):0} to {kind.Max(l => l.High.Y):0}, over you {100f * kind.Average(l => l.Over / (float)l.Ticks):0}%, pairs over each other {piled / (float)Math.Max(1, ticks - 420):0.0}");
            }

            if (mode.StartsWith("walk"))
            {
                Say($"   WALK over you {100f * onYou / Math.Max(1, steps):0}% of the time, ahead of you a second after you turned {100f * ahead / Math.Max(1, steps):0}%, in the ground {100f * buried / Math.Max(1, steps):0}%, pairs over each other {piled / 600f:0.0}, feet {lifted / Math.Max(1, steps):0} px over the floor | {string.Join(" ", trail)}");
            }

            if (mode.StartsWith("rest") || mode.StartsWith("walk"))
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
