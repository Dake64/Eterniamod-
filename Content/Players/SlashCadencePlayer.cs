using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.Players
{
    // A sword's thrown slash flies at most once every CooldownTicks, whatever the sword (owner,
    // 2026-09-24, from a player's feedback: "the weapons are overtuned ... many of the early-game
    // swords have large and/or rapid-fire projectiles"). Every bleed sword threw its slash on EVERY
    // swing, so a fast blade fired four a second and the slash alone matched the blade -- a sword
    // hit about twice as hard as a vanilla sword of its tier. Half a second keeps the slash for what
    // it is for (reach: a flying boss, a target across a gap) and leaves a slow blade exactly as it
    // was: at 30 ticks or slower per swing, nothing changes.
    //
    // Per player, on the swinging client (a projectile is only ever made there, then synced), and
    // on the game clock, so a pause does not count.
    public class SlashCadencePlayer : ModPlayer
    {
        public const int CooldownTicks = 30;

        private uint lastSlash;
        private bool hasSlashed;

        // True, and the clock restarts, when a slash may fly now.
        public bool TryFire()
        {
            uint now = Main.GameUpdateCount;

            if (hasSlashed && now - lastSlash < CooldownTicks)
            {
                return false;
            }

            lastSlash = now;
            hasSlashed = true;
            return true;
        }
    }
}
