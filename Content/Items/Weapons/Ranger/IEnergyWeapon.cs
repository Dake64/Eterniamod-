using Terraria;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Marks an energy weapon: only these build HEAT (D-051). The pre-Hardmode prototype guns
    // deliberately do NOT implement this, so a promoted Energy Gunner holding one still fires it
    // cold -- and so does any vanilla gun. The Energy Sidearm (the promotion weapon) does.
    //
    // Everything past the first two has a default, so a weapon only says what its SIGNATURE bends
    // (EnergySignatureRules). The owner's client asks, at the moment of the shot or the Discharge.
    public interface IEnergyWeapon
    {
        // How much heat one shot adds. Each weapon runs a different amount of heat, so the player
        // reaches the Discharge (and the red line, and the overheat) at a different pace with each.
        float HeatPerShot { get; }

        // How many bolts one shot fires (a shotgun's pellets): the heat stores the damage of every
        // one of them, and the Discharge pays a share of it back (EnergyDischargeRules).
        int BoltsPerShot { get; }

        // The heat THIS shot adds, before the tree and the gear: a signature may bend it (the Pulse
        // SMG's cold burst).
        float HeatThisShot(Player player) => HeatPerShot;

        // How many shots' worth of heat this use costs, and of damage for the heat to keep (D-077): one; a
        // right click says its own, and one that fires nothing costs none -- it works on a locked gun too.
        int HeatShots(Player player) => 1;

        // Is it loaded? One that is not refuses by itself, and heats nothing.
        bool Ready(Player player) => true;

        // The Discharge fired while holding it: how much longer the ray lasts (the Laser Rifle)...
        float DischargeLengthMult => 1f;

        // ...whether it follows the cursor before the Moon Lord (the Hyper Beam)...
        bool DischargeSweeps => false;

        // ...and how many rays it fires (the Eternia Reactor Cannon's two).
        int DischargeRays => 1;

        // Pings when the heat reaches the Discharge (the Energy Sidearm: it teaches the key).
        bool PingsWhenReady => false;
    }
}
