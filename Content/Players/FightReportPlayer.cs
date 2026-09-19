using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

using Eternia.Content.Globals;
using Eternia.Content.Systems;

namespace Eternia.Content.Players
{
    // YOUR FIGHT (2026-09-18, for 0.4; owner: "solo necesito verificar bien el balanceado del
    // escudero"). The damage meter says how much everyone dealt; this counts what happened to
    // YOU during a boss fight, on your own client, and the meter's card shows it once the boss
    // is dead: the blows you took and what they cost, and what your subclass did with them --
    // the Escudero's Retaliations (how much was absorbed, how much came back), the Peleador's
    // gates and peak Combo. A fight begins the tick a fight NPC is alive (BossDamageMeter's
    // definition) and ends the tick none is; the counters then freeze for the card to read.
    public class FightReportPlayer : ModPlayer
    {
        public bool Tracking;
        public uint StartTick;
        public string BossName = string.Empty;
        public EterniaGlobalNPC.EnemyRarity BossRarity = EterniaGlobalNPC.EnemyRarity.Common;

        public int HitsTaken;
        public int DamageTaken;
        public int Deaths;

        // The Escudero
        public int Retaliations;
        public int Absorbed;
        public int Returned;

        // The Peleador
        public int GatesOpened;
        public int PeakCombo;

        public int ElapsedTicks => Tracking ? (int)(Main.GameUpdateCount - StartTick) : frozenElapsed;

        private int frozenElapsed;

        // PostUpdate does not run while dead: a fight that ends during your respawn must still
        // freeze the count, or the card would show nothing (or the next fight's zeros).
        public override void PostUpdate() => Track();

        public override void UpdateDead() => Track();

        private void Track()
        {
            if (Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            NPC alive = null;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                if (BossDamageMeter.IsFightNpc(Main.npc[i]))
                {
                    alive = Main.npc[i];

                    if (alive.boss)
                    {
                        break;
                    }
                }
            }

            if (alive != null && !Tracking)
            {
                Begin(alive);
            }

            if (Tracking)
            {
                // A real boss's name and rarity over a segment's, whichever came alive first.
                if (alive != null && alive.boss)
                {
                    BossName = alive.FullName;
                    BossRarity = alive.GetGlobalNPC<EterniaGlobalNPC>().rarity;
                }

                var fighter = Player.GetModPlayer<FighterPlayer>();

                if (fighter.Combo > PeakCombo)
                {
                    PeakCombo = fighter.Combo;
                }

                if (alive == null)
                {
                    frozenElapsed = (int)(Main.GameUpdateCount - StartTick);
                    Tracking = false;
                }
            }
        }

        private void Begin(NPC first)
        {
            Tracking = true;
            StartTick = Main.GameUpdateCount;
            BossName = first.FullName;
            BossRarity = first.GetGlobalNPC<EterniaGlobalNPC>().rarity;
            HitsTaken = 0;
            DamageTaken = 0;
            Deaths = 0;
            Retaliations = 0;
            Absorbed = 0;
            Returned = 0;
            GatesOpened = 0;
            PeakCombo = 0;
            frozenElapsed = 0;
        }

        public override void OnHurt(Player.HurtInfo info)
        {
            if (!Tracking)
            {
                return;
            }

            HitsTaken++;
            DamageTaken += info.Damage;
        }

        // Kill runs on every client for every player; only your own fight counts here.
        public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
        {
            if (Tracking && Player.whoAmI == Main.myPlayer)
            {
                Deaths++;
            }
        }

        // The Escudero's burst: called by GuardianSkillPlayer.Retaliate with what was absorbed
        // and what the burst dealt in total.
        public void RecordRetaliation(int absorbed, int dealt)
        {
            if (!Tracking)
            {
                return;
            }

            Retaliations++;
            Absorbed += absorbed;
            Returned += dealt;
        }

        // The Retaliation's aftershock (a second burst, a second later): returned, not a new one.
        public void RecordReturned(int dealt)
        {
            if (Tracking)
            {
                Returned += dealt;
            }
        }

        // The Peleador's gate: called by FighterSkillPlayer.OpenGate.
        public void RecordGate()
        {
            if (Tracking)
            {
                GatesOpened++;
            }
        }
    }
}
