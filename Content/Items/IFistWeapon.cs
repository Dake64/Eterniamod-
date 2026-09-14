using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items
{
    // Marker for a Peleador fist weapon. Every fist weapon throws the short punch and
    // builds the Combo counter identically; what differs is stats, tier and an
    // OPTIONAL secondary on-hit effect (poison, fire, defense-down, light lifesteal).
    //
    // Deliberately, a fist weapon NEVER touches the Combo system -- weapons evolve in
    // damage / speed / secondary effects, while the subclass powers the Combo.
    //
    // The punch also LOOKS like the fist that threw it (2026-09-14; every fist used to throw
    // the same tan hand). Each weapon ships a <Name>_Punch.png beside its icon, painted in its
    // material with the knuckles in the colour of its effect (tools/gen_punches.ps1), and
    // names the dust the punch trails. Neither touches the numbers.
    public interface IFistWeapon
    {
        // Applied by FighterPunchProjectile on each landing hit. Default: nothing.
        void OnPunchHit(Player owner, NPC target) { }

        // The punch's own sprite: the item's texture path plus "_Punch". A fist without one
        // falls back to the shared punch.
        string PunchTexture => this is ModItem item ? item.Texture + "_Punch" : null;

        // What the punch sheds as it flies. Smoke is the bare knuckle; a fist with an effect
        // trails that effect (poison, fire, frost, ichor...).
        int PunchDust => DustID.Smoke;
    }
}
