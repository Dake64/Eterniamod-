using System.Collections.Generic;

using Terraria.ModLoader;

using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Base for the nine guns of the lab (2026-12-24): what the Ranger builds before the Wall out of a meteorite and the
    // Dungeon's wiring. They fire bullets and no heat gathers in them (they are no IEnergyWeapon). A GunnerGun
    // in all it does -- its gesture, its right button, its frames -- so any Ranger shoots one; every one of them
    // CONVERTS its ammo into its own round (D-065), which adds only its damage, knockback and speed.
    //
    // Each fights in its own way (D-077): what it leaves in the world is in Projectiles/Ranger/LabMoves, and what it
    // does is said by LabSignatures.
    public abstract class PrototypeGun : GunnerGun
    {
        public sealed override bool ConvertsAmmo => true;

        public override void ModifyTooltips(List<TooltipLine> tooltips) =>
            GunSignatures.AddLines(Mod, tooltips, LabSignatures.LeftOf(Name), LabSignatures.RightOf(Name));
    }
}
