using System.IO;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

using Eternia.Content.NPCs.Bosses;

namespace Eternia.Content.Systems
{
    // WHICH OF ETERNIA'S BOSSES THIS WORLD HAS BEATEN (0.4). The Boss Codex remembers kills per
    // character; this is the WORLD's memory -- the flag Boss Checklist reads through
    // BossChecklistSupport, and anything else that asks "has this world beaten it?". Set by
    // PrototypeBoss.OnKill on the authority (server / singleplayer), saved with the world, and
    // sent to every client with the world data (NetSend / NetReceive ride MessageID.WorldData).
    public class EterniaDownedBosses : ModSystem
    {
        public static bool DownedPrototype01;
        public static bool DownedPrototype02;

        public override void OnWorldLoad()
        {
            DownedPrototype01 = false;
            DownedPrototype02 = false;
        }

        public override void OnWorldUnload()
        {
            DownedPrototype01 = false;
            DownedPrototype02 = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (DownedPrototype01)
            {
                tag["DownedPrototype01"] = true;
            }

            if (DownedPrototype02)
            {
                tag["DownedPrototype02"] = true;
            }
        }

        public override void LoadWorldData(TagCompound tag)
        {
            DownedPrototype01 = tag.GetBool("DownedPrototype01");
            DownedPrototype02 = tag.GetBool("DownedPrototype02");
        }

        public override void NetSend(BinaryWriter writer)
        {
            BitsByte flags = new BitsByte();
            flags[0] = DownedPrototype01;
            flags[1] = DownedPrototype02;
            writer.Write(flags);
        }

        public override void NetReceive(BinaryReader reader)
        {
            BitsByte flags = reader.ReadByte();
            DownedPrototype01 = flags[0];
            DownedPrototype02 = flags[1];
        }

        // The boss fell (PrototypeBoss.OnKill, authority only): the world remembers, and every
        // client hears it with the next world data.
        public static void MarkBeaten(int npcType)
        {
            if (npcType == ModContent.NPCType<Prototype01>())
            {
                DownedPrototype01 = true;
            }
            else if (npcType == ModContent.NPCType<Prototype02>())
            {
                DownedPrototype02 = true;
            }
            else
            {
                return;
            }

            if (Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendData(MessageID.WorldData);
            }
        }
    }
}
