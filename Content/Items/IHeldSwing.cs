using Microsoft.Xna.Framework;

using Terraria;

namespace Eternia.Content.Items
{
    // A sword SWUNG BY HAND (D-069, 2026-12-16). Vanilla swings every sword through the same arc at
    // the same pace; a sword that is IHeldSwing hides that swing (noUseGraphic, noMelee) and is swung
    // by Projectiles.Held.HeldSwing instead: its own eased arc, the arm following the hilt, a COMBO
    // whose last swing is the FINISHER -- wider, slower and harder, and the sword's own strike where
    // it lands. HeldSwingPlayer keeps the combo; HeldWeaponGlobalItem slows the finisher; a bleed
    // sword still throws its slash beside the swing (EterniaGlobalItem).
    //
    // What the finisher adds is counted by tests/SwordDpsSourceSmokeTest.ps1 (D-025: 1.7x).
    public interface IHeldSwing
    {
        // Swings in a combo; the last one is the finisher.
        int ComboLength => 3;

        // The finisher hits this much harder, and lasts this much longer, than a swing.
        float FinisherDamage { get; }

        float FinisherTime { get; }

        // The colour of the swing's light (its ribbon and afterimages).
        Color SwingColor { get; }

        // Where the finisher lands -- on its owner's client only, once a combo: the sword's own
        // strike (the Molten Gutripper splits the ground).
        void Finisher(Player player, Projectile swing, Vector2 point, int damage);
    }
}
