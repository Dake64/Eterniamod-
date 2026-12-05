namespace Eternia.Content.Items.Weapons.Ranger
{
    // Marks a Hardmode energy weapon: only these build HEAT (D-051). The pre-Hardmode prototype
    // guns deliberately do NOT implement this, so a promoted Energy Gunner holding one still fires
    // it cold -- and so does any vanilla gun.
    public interface IEnergyWeapon
    {
        // How much heat one shot adds. Each weapon runs a different amount of heat, so the player
        // reaches the Discharge (and the red line, and the overheat) at a different pace with each.
        float HeatPerShot { get; }

        // How many bolts one shot fires (a shotgun's pellets): the heat stores the damage of every
        // one of them, and the Discharge pays a share of it back (EnergyDischargeRules).
        int BoltsPerShot { get; }
    }
}
