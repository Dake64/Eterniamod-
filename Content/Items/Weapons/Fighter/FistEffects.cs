using ETERNIA;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // A fist's secondary effect, applied so that it LANDS.
    //
    // Owner, 2026-09-13: "no veo que envenene el Thornfist Gauntlets". It did call AddBuff --
    // and vanilla marks the jungle's own creatures (hornets, man eaters, the bee) immune to
    // Poisoned, so the jungle fists' poison never stuck where the fists are made. The same rule
    // the Warrior's bleed follows applies here: nothing shrugs off a Warrior's fist. The
    // immunity is lifted before the debuff goes on.
    //
    // Online the immunity table that matters is the SERVER's (a vanilla AddNPCBuff request is
    // checked there), so a multiplayer client applies quietly for instant feedback and asks the
    // server through an InflictDebuff packet, exactly as the bleed does.
    public static class FistEffects
    {
        public static void Inflict(NPC target, int buff, int ticks)
        {
            if (target == null || !target.active || buff <= 0)
            {
                return;
            }

            if (buff < target.buffImmune.Length)
            {
                target.buffImmune[buff] = false;
            }

            target.AddBuff(buff, ticks, quiet: Main.netMode == NetmodeID.MultiplayerClient);

            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                ModPacket packet = ModContent.GetInstance<ETERNIA.ETERNIA>().GetPacket();
                packet.Write((byte)EterniaMessageType.InflictDebuff);
                packet.Write((short)target.whoAmI);
                packet.Write((short)buff);
                packet.Write(ticks);
                packet.Send();
            }
        }

        // The server's half of the packet: lift the immunity and apply; AddBuff on the server
        // syncs the buff to every client on its own.
        public static void Receive(int target, int buff, int ticks)
        {
            if (target < 0 || target >= Main.maxNPCs || !Main.npc[target].active)
            {
                return;
            }

            if (buff <= 0 || buff >= BuffLoader.BuffCount)
            {
                return;
            }

            NPC npc = Main.npc[target];

            if (buff < npc.buffImmune.Length)
            {
                npc.buffImmune[buff] = false;
            }

            npc.AddBuff(buff, System.Math.Clamp(ticks, 1, 60 * 60));
        }
    }
}
