namespace Eternia.Content.Projectiles
{
    // The class skills that open with a rite of their own (D-086). It travels in SkillRite's ai[0]: new
    // ones go at the end.
    public enum RiteKind
    {
        HawkEye,       // Archer: a great hawk's eye opens behind you
        DeadEye,       // Gunslinger: a cylinder turns round you and stops on its round
        Discharge,     // Energy Gunner: rings of shock along the ray, and the backblast
        Ascension,     // Advanced Summoner: a column of light brings the crown down, and you wear it
        PrimalForm,    // Beast Tamer: a burning paw stamped behind you
        Assemble,      // Tech Summoner: you are scanned, and the plates fly to you
        Execution,     // Swordsman: a crimson moon rises behind you and is cut in two
        Gate,          // Fighter: a gate of stone opens on its light (ai[1]: which)
        Bastion,       // Guardian: a tower shield falls and plants itself
        Overload,      // Infinity Mage: two lights draw the sign of infinity
        Burst,         // Cursed Mage: a black sun opens, and the air cracks round it
        Infusion,      // Elementalist: a pyre, a wave, a whirlwind or rock (ai[1]: the element)
    }
}
