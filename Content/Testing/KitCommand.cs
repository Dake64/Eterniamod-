using System;
using System.IO;
using System.Linq;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Globals;
using Eternia.Content.NPCs;
using Eternia.Content.Players;
using Eternia.Content.Taming;

namespace Eternia.Content.Testing
{
    // THE OWNER'S TEST COMMAND (D-101, 2026-12-27): a subclass ready to fight a boss, in one line of chat, to try in minutes
    // what would take days of play. In Spanish: only the owner reads it.
    //
    //   /eternia kit swordsman plantera     everything the Swordsman carries against Plantera, with every boss before it beaten
    //   /eternia siguiente                  the same subclass against the next boss
    //   /eternia jefe                       brings the boss of the last kit, if nothing in the bag wakes it (Kit.Bring)
    //   /eternia noche   /eternia dia       many bosses only wake at night
    //   /eternia cocinero                   the Beastkeeper beside you, without building them a house (D-103)
    //   /eternia cocinero todo              and in your bag, what every lesson you have still to learn costs (D-104)
    //
    // Two locks. It LOADS only where the mod's source folder has tools\kits.txt, which never enters the .tmod: no player has the
    // command. And it only touches a character AND a world whose names begin with "Kit", because it replaces what they had:
    // the bag, the level, the passives and the bosses beaten.
    public class KitCommand : ModCommand
    {
        public const string Prefix = "Kit";

        private static readonly Color Good = new Color(150, 230, 150);
        private static readonly Color Bad = new Color(255, 170, 120);

        public static string Table => Path.Combine(Main.SavePath, "ModSources", "ETERNIA", "tools", "kits.txt");

        public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ && File.Exists(Table);

        public override CommandType Type => CommandType.Chat;

        public override string Command => "eternia";

        public override string Usage => "/eternia kit <subclase> <jefe>  |  /eternia siguiente  |  /eternia jefe  |  /eternia noche  |  /eternia dia  |  /eternia cocinero [todo]";

        public override string Description => "Prueba de Eternia: una subclase lista para un jefe (solo en personajes y mundos llamados Kit...)";

        private static string lastSubclass;
        private static int lastStop = -1;

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            string what = args.Length > 0 ? args[0] : "";

            if (what is not ("kit" or "siguiente" or "jefe" or "noche" or "dia" or "día" or "cocinero"))
            {
                caller.Reply(Usage, Good);
                caller.Reply("Subclases: " + string.Join(", ", Kit.Subclasses.Select(s => s.Alias[0])), Good);
                caller.Reply("Jefes: " + string.Join(", ", Kit.Stops.Select(s => s.Alias[0])), Good);
                return;
            }

            if (Main.netMode != NetmodeID.SinglePlayer)
            {
                caller.Reply("Solo en un jugador: prepara el personaje ahí y luego llévalo al multijugador.", Bad);
                return;
            }

            if (!IsForTests(caller.Player.name) || !IsForTests(Main.worldName))
            {
                caller.Reply($"Para no tocar tus partidas, solo funciona si el personaje Y el mundo se llaman \"{Prefix}\" o empiezan así. " +
                    $"Ahora: \"{caller.Player.name}\" en \"{Main.worldName}\".", Bad);
                return;
            }

            if (what is "noche" or "dia" or "día")
            {
                Main.dayTime = what != "noche";
                Main.time = 0.0;
                caller.Reply(Main.dayTime ? "Es de día." : "Es de noche.", Good);
                return;
            }

            if (what == "cocinero")
            {
                int keeper = ModContent.NPCType<BeastkeeperNPC>();
                int found = NPC.FindFirstNPC(keeper);
                Vector2 beside = caller.Player.Bottom + new Vector2(64f * caller.Player.direction, 0f);

                if (found < 0)
                {
                    NPC.NewNPC(caller.Player.GetSource_Misc("KitCommand"), (int)beside.X, (int)beside.Y, keeper);
                }
                else
                {
                    Main.npc[found].Bottom = beside;
                }

                if (args.Length > 1 && args[1] == "todo")
                {
                    var taming = caller.Player.GetModPlayer<BeastTamingPlayer>();

                    foreach (TameSpecies species in TameSpeciesRegistry.All.Where(s => !taming.Knows(s) && TamingGlobalNPC.CanTame(caller.Player, s)))
                    {
                        BeastLesson lesson = BeastLessons.Of(species);
                        caller.Player.QuickSpawnItem(caller.Player.GetSource_Misc("KitCommand"), lesson.Item, lesson.Count);
                    }
                }

                caller.Reply("El cocinero de bestias está a tu lado: háblale.", Good);
                return;
            }

            if (what is "siguiente" or "jefe")
            {
                if (lastSubclass == null)
                {
                    caller.Reply("Primero un kit: /eternia kit swordsman plantera", Bad);
                    return;
                }

                if (what == "jefe")
                {
                    if (Kit.Bring(caller.Player, lastStop) == 0)
                    {
                        caller.Reply($"Para {Kit.Stops[lastStop].Name}: {Kit.Stops[lastStop].How}", Bad);
                    }

                    return;
                }

                if (lastStop + 1 >= Kit.Stops.Length)
                {
                    caller.Reply("Ese era el último.", Bad);
                    return;
                }

                Give(caller, lastSubclass, lastStop + 1);
                return;
            }

            string subclass = args.Length > 1 ? Kit.FindSubclass(args[1]) : null;
            int stop = args.Length > 2 ? Kit.FindStop(string.Concat(args.Skip(2))) : -1;

            if (subclass == null || stop < 0)
            {
                caller.Reply(subclass == null ? "Subclases: " + string.Join(", ", Kit.Subclasses.Select(s => s.Alias[0])) :
                    "Jefes: " + string.Join(", ", Kit.Stops.Select(s => s.Alias[0])), Bad);
                return;
            }

            Give(caller, subclass, stop);
        }

        public static bool IsForTests(string name) => name != null && name.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase);

        private static void Give(CommandCaller caller, string subclass, int stop)
        {
            string wrong;

            try
            {
                wrong = Kit.Give(caller.Player, subclass, stop, File.ReadAllLines(Table));
            }
            catch (IOException e)
            {
                wrong = e.Message;
            }

            if (wrong != null)
            {
                caller.Reply("Falta algo: " + wrong, Bad);
            }

            lastSubclass = subclass;
            lastStop = stop;
            caller.Reply($"{subclass}, contra {Kit.Stops[stop].Name}: {Kit.Stops[stop].How}", Good);
        }
    }
}
