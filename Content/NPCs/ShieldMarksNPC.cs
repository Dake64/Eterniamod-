using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.NPCs
{
    // The marks the shield SIGNATURES leave on an enemy (2026-09-18):
    //   * Chill   the Glacial Shield: pulses in a row on the same foe; at three it freezes;
    //   * Rot     the Corrupt Shield: every pulse strips armour, so it takes more from
    //             everyone (armour penetration on every hit, not only the aura's);
    //   * Plague  the Plaguebringer Wall: every pulse adds a stack, each a share more damage
    //             taken, five at most.
    // Every mark fades a few seconds after the last pulse that fed it.
    public class ShieldMarksNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public const int ChillToFreeze = 3;
        public const int FreezeTicks = 40;
        public const int BossFreezeTicks = 15;

        public const int RotPerStack = 4;
        public const int RotMaxStacks = 5;

        public const float PlaguePerStack = 0.04f;
        public const int PlagueMaxStacks = 5;

        // How long a mark lives after the last pulse that fed it (six seconds).
        public const int MarkTicks = 360;

        public int Chill;
        public int Rot;
        public int Plague;

        private int chillTicks;
        private int rotTicks;
        private int plagueTicks;

        public void AddChill()
        {
            Chill++;
            chillTicks = MarkTicks;
        }

        public void ResetChill()
        {
            Chill = 0;
            chillTicks = 0;
        }

        public void AddRot()
        {
            Rot = System.Math.Min(RotMaxStacks, Rot + 1);
            rotTicks = MarkTicks;
        }

        public void AddPlague()
        {
            Plague = System.Math.Min(PlagueMaxStacks, Plague + 1);
            plagueTicks = MarkTicks;
        }

        public override void ResetEffects(NPC npc)
        {
            if (chillTicks > 0 && --chillTicks == 0) Chill = 0;
            if (rotTicks > 0 && --rotTicks == 0) Rot = 0;
            if (plagueTicks > 0 && --plagueTicks == 0) Plague = 0;
        }

        // Rot strips armour and Plague opens the body: every hit from everyone lands harder.
        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (Rot > 0)
            {
                modifiers.ArmorPenetration += Rot * RotPerStack;
            }

            if (Plague > 0)
            {
                modifiers.FinalDamage *= 1f + Plague * PlaguePerStack;
            }
        }
    }
}
