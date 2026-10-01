namespace Eternia.Content.Items
{
    // Marker for a Cursed Mage weapon. Curse weapons run on Cursed Energy (not mana):
    // they cost EnergyCost to cast (they build no Corruption since 2026-09-30). The marker
    // also lets the Corruption readout stay up while one is held, and lets the Cursed
    // Burst read the held weapon's amplifier.
    public interface ICurseWeapon
    {
        int EnergyCost { get; }

        // The Necronomicon amplifies Cursed Burst (1.25: its power a quarter stronger, ADDED to
        // the tree's and the set's); everything else leaves it at 1.
        float BurstMultiplier => 1f;
    }
}
