namespace Eternia.Content.Taming
{
    // How a tamed creature moves and fights (D-053). PRIMAL FORM is shared by family (step 4),
    // so this is also the creature's transformation group.
    public enum TameFamily
    {
        // On the ground: runs and jumps after its prey, flies back to you when left behind.
        Walker,

        // Through the air, diving at its prey.
        Flyer,

        // Hovers at a distance and shoots.
        Shooter,

        // Fast and stronger in water; out of it, it swims through the air, slower.
        Swimmer
    }
}
