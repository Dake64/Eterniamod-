using Terraria.ModLoader;

namespace Eternia.Content.Players
{
    // Tracks whether any beast minion is alive this frame, so a single shared buff can keep the
    // whole pack (mixed beast types) summoned. Set true by each living beast minion's AI, read by
    // BeastMinionBuff, and reset every frame here.
    public class BeastMinionPlayer : ModPlayer
    {
        // Is any out? LAST tick's answer: the engine updates a player's buffs (UpdateBuffs) right after ResetEffects and
        // BEFORE the creatures move and report, so a flag wiped in ResetEffects always read "none" there, and the buff
        // took itself off, and every summon with it, one tick after being called (2026-12-25).
        public bool BeastMinionActive;

        // Set by each one that is out, every tick.
        public bool Reported;

        public override void ResetEffects()
        {
            BeastMinionActive = Reported;
            Reported = false;
        }
    }
}
