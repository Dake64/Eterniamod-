namespace Eternia.Content.Taming
{
    // How a tamed creature's vanilla sprite turns as it moves. Every vanilla NPC sheet faces
    // LEFT; the minion flips it when heading right.
    public enum TameRotation
    {
        // Stays upright (walkers).
        Upright,

        // Leans a little into its speed (bats, birds, the shark).
        Tilt,

        // Points along its flight, the sprite facing left (Demon Eyes).
        Velocity,

        // Points along its flight, the sprite facing DOWN (Eater of Souls, Crimera).
        VelocityDown
    }
}
