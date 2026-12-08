namespace Eternia.Content.Taming
{
    // What a subdued creature eats while it is being tamed (D-053). The items are in TameFood.
    // NEVER reorder: only append (a value is only ever compared, but keep the habit of the registry).
    public enum TameDiet
    {
        // Critters caught with a net, or fish.
        Meat,

        // Fruit or mushrooms.
        Plants,

        // Bait: worms, fireflies, grasshoppers, Lavaflies...
        Insects,

        // Fish only.
        Fish,

        // The five mythic creatures of the mod (step 5) each eat only their own DELICACY, cooked
        // from hardmode materials (Content/Items/Taming).
        GriffinDelicacy,
        ManticoreDelicacy,
        PhoenixDelicacy,
        HydraDelicacy,
        StarDragonDelicacy
    }
}
