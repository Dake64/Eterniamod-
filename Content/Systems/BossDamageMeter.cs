using System.IO;

using ETERNIA;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;

namespace Eternia.Content.Systems
{
    // THE DAMAGE METER (owner, 2026-09-13: "cuando hay un boss muestre un grafico de dano como en
    // WoW para ver quien hace mas dano").
    //
    // Two halves. The AUTHORITY half runs where damage is real -- the server, or singleplayer:
    // every strike EterniaGlobalNPC tallies against a fight NPC (a boss, or a piece of one per
    // BossCodex) is also added to the running totals of the CURRENT FIGHT here, per player. A
    // fight starts the tick a fight NPC is alive and ends the tick none is; the totals are sent
    // to every client three times a second while it runs, and once more, marked final, when it
    // ends. The CLIENT half is just the last snapshot received, which BossDamageMeterUI draws.
    // In singleplayer the snapshot is written directly, no packet.
    //
    // The totals include the bleed's damage-over-time (credited to the wound's owner) and
    // exclude overkill, exactly like the EXP split, so the meter and the EXP agree.
    public class BossDamageMeter : ModSystem
    {
        private const int BroadcastEvery = 20;

        // ---- authority (server / singleplayer) ----
        private static readonly float[] fightTotals = new float[Main.maxPlayers];
        private static bool fightActive;
        private static uint fightStart;
        private static string fightName = string.Empty;
        private static int sinceBroadcast;

        // ---- client snapshot (what the UI draws) ----
        public static readonly float[] Snapshot = new float[Main.maxPlayers];
        public static bool SnapshotActive;
        public static bool SnapshotFinal;
        public static int SnapshotElapsedTicks;
        public static string SnapshotName = string.Empty;
        public static uint SnapshotReceivedAt;

        public static bool IsFightNpc(NPC npc) =>
            npc != null && npc.active && (npc.boss || BossCodex.IsFightMember(npc.type));

        // Called by EterniaGlobalNPC.RecordDamage on the authority for every tallied strike.
        public static void RecordFightDamage(NPC npc, int player, float amount)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || !IsFightNpc(npc))
            {
                return;
            }

            if (player < 0 || player >= Main.maxPlayers || amount <= 0f)
            {
                return;
            }

            // A strike can land on the very tick the fight begins, before PostUpdateNPCs has
            // opened it: open it here so the first blow is never lost.
            if (!fightActive)
            {
                Begin(npc);
            }

            fightTotals[player] += amount;
        }

        private static void Begin(NPC first)
        {
            System.Array.Clear(fightTotals, 0, fightTotals.Length);
            fightActive = true;
            fightStart = Main.GameUpdateCount;
            fightName = first != null ? first.FullName : string.Empty;
            sinceBroadcast = BroadcastEvery; // publish the opening state at once
        }

        public override void PostUpdateNPCs()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            NPC alive = null;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                if (IsFightNpc(Main.npc[i]))
                {
                    alive = Main.npc[i];
                    break;
                }
            }

            if (alive != null && !fightActive)
            {
                Begin(alive);
            }

            if (!fightActive)
            {
                return;
            }

            // Prefer a real boss's name over a segment's ("The Destroyer", not "Destroyer Body").
            if (alive != null && alive.boss && fightName != alive.FullName)
            {
                fightName = alive.FullName;
            }

            if (alive == null)
            {
                fightActive = false;
                Publish(final: true);
                return;
            }

            if (++sinceBroadcast >= BroadcastEvery)
            {
                sinceBroadcast = 0;
                Publish(final: false);
            }
        }

        private void Publish(bool final)
        {
            int elapsed = (int)(Main.GameUpdateCount - fightStart);

            if (Main.netMode == NetmodeID.Server)
            {
                ModPacket packet = Mod.GetPacket();
                packet.Write((byte)EterniaMessageType.DamageMeter);
                Write(packet, final, elapsed, fightName, fightTotals);
                packet.Send();
                return;
            }

            // Singleplayer: the authority and the viewer are the same process.
            Receive(final, elapsed, fightName, fightTotals);
        }

        public static void Write(BinaryWriter writer, bool final, int elapsedTicks, string name, float[] totals)
        {
            writer.Write(final);
            writer.Write(elapsedTicks);
            writer.Write(name ?? string.Empty);

            int count = 0;

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                if (totals[i] > 0f)
                {
                    count++;
                }
            }

            writer.Write((byte)count);

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                if (totals[i] > 0f)
                {
                    writer.Write((byte)i);
                    writer.Write(totals[i]);
                }
            }
        }

        public static void Read(BinaryReader reader)
        {
            bool final = reader.ReadBoolean();
            int elapsed = reader.ReadInt32();
            string name = reader.ReadString();
            int count = reader.ReadByte();

            float[] totals = new float[Main.maxPlayers];

            for (int n = 0; n < count; n++)
            {
                int player = reader.ReadByte();
                float damage = reader.ReadSingle();

                if (player >= 0 && player < Main.maxPlayers)
                {
                    totals[player] = damage;
                }
            }

            Receive(final, elapsed, name, totals);
        }

        public static void Receive(bool final, int elapsedTicks, string name, float[] totals)
        {
            System.Array.Copy(totals, Snapshot, Main.maxPlayers);
            SnapshotActive = true;
            SnapshotFinal = final;
            SnapshotElapsedTicks = elapsedTicks;
            SnapshotName = name ?? string.Empty;
            SnapshotReceivedAt = Main.GameUpdateCount;
        }

        public override void OnWorldUnload()
        {
            fightActive = false;
            SnapshotActive = false;
            System.Array.Clear(fightTotals, 0, fightTotals.Length);
            System.Array.Clear(Snapshot, 0, Snapshot.Length);
        }
    }
}
