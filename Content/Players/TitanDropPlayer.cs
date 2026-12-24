using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.Players
{
    // THE TITAN'S FALL (D-077; Projectiles.Warrior.Moves.TitanDrop): while the Titan's Gutcleaver comes down,
    // its owner falls faster than the game lets anyone fall. The game caps the fall speed before
    // PreUpdateMovement and moves the player right after it, so it is set here, a tick at a time: the
    // move asks for it every tick, and the tick it stops asking the fall is an ordinary one.
    public class TitanDropPlayer : ModPlayer
    {
        // One tile a tick: fast, and never through a floor.
        public const float FallSpeed = 16f;

        private bool falling;

        // Was the fall pushed down this tick? Then a player who is not moving has met the ground.
        public bool Pushed { get; private set; }

        public void Fall() => falling = true;

        public override void PreUpdateMovement()
        {
            Pushed = false;

            if (!falling)
            {
                return;
            }

            falling = false;

            if (Player.velocity.Y * Player.gravDir <= 0f && Player.velocity.Y != 0f)
            {
                return;     // something threw them up: the fall does not fight it
            }

            Pushed = true;
            Player.velocity.Y = FallSpeed * Player.gravDir;
            Player.velocity.X *= 0.85f;
        }
    }
}
