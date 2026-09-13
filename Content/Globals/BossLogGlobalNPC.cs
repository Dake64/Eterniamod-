using ETERNIA;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Globals
{
    // Times boss fights and writes them into your personal Boss Codex. Each boss NPC remembers the
    // frame it spawned; when the fight ends (the last living piece falls) we log the duration, the
    // kill, and the rarity the boss rolled.
    //
    // In singleplayer the local player is credited directly. Online, OnKill runs on the SERVER,
    // which has no codex of its own: it sends a BossLogRecord packet to every player who fought
    // (vanilla's playerInteraction flags, the same ones that decide loot), and each client
    // writes its own codex. Until 2026-09-13 this returned early on a dedicated server, so no one
    // was ever credited in multiplayer.
    public class BossLogGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        private uint spawnTick;
        private bool stamped;

        public override void OnSpawn(NPC npc, Terraria.DataStructures.IEntitySource source)
        {
            if (npc.boss || IsTrackedPiece(npc.type))
            {
                spawnTick = Main.GameUpdateCount;
                stamped = true;
            }
        }

        public override void OnKill(NPC npc)
        {
            // OnKill is server-side online; a multiplayer client never gets here.
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            if (!BossCodex.TryResolveCompletion(npc, out BossCodexEntry entry))
            {
                return;
            }

            int durationTicks =
                stamped && Main.GameUpdateCount > spawnTick
                    ? (int)(Main.GameUpdateCount - spawnTick)
                    : 0;

            byte rarity =
                (byte)npc.GetGlobalNPC<EterniaGlobalNPC>().rarity;

            if (Main.netMode == NetmodeID.Server)
            {
                SendRecordToParticipants(npc, entry.Id, rarity, durationTicks);
                return;
            }

            Main.LocalPlayer
                .GetModPlayer<BossLogPlayer>()
                .Record(entry.Id, rarity, durationTicks);
        }

        // Everyone who damaged the boss gets the entry; if the flags somehow say no one did
        // (a fight ended by the world, say), the last player to touch it still gets credit.
        private void SendRecordToParticipants(NPC npc, int bossId, byte rarity, int durationTicks)
        {
            bool anyone = false;

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                if (!Main.player[i].active || !npc.playerInteraction[i])
                {
                    continue;
                }

                SendRecord(i, bossId, rarity, durationTicks);
                anyone = true;
            }

            if (!anyone &&
                npc.lastInteraction >= 0 &&
                npc.lastInteraction < Main.maxPlayers &&
                Main.player[npc.lastInteraction].active)
            {
                SendRecord(npc.lastInteraction, bossId, rarity, durationTicks);
            }
        }

        private void SendRecord(int toClient, int bossId, byte rarity, int durationTicks)
        {
            ModPacket packet = Mod.GetPacket();
            packet.Write((byte)EterniaMessageType.BossLogRecord);
            packet.Write(bossId);
            packet.Write(rarity);
            packet.Write(durationTicks);
            packet.Send(toClient);
        }

        // Is this NPC type part of any tracked fight? Lets worm/segment pieces (which are not
        // flagged npc.boss) still get their spawn frame stamped. The entry list is tiny.
        private static bool IsTrackedPiece(int type)
        {
            foreach (BossCodexEntry entry in BossCodex.Entries)
            {
                foreach (int member in entry.Group)
                {
                    if (member == type)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
