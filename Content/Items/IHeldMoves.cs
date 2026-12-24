using Microsoft.Xna.Framework;

using Terraria;

namespace Eternia.Content.Items
{
    // A SWORD WITH MOVES OF ITS OWN (D-077, 2026-12-23; the owner: "quiero que cada arma no se sienta
    // otra arma de la subclase si no que se sienta una identidad por arma"). Every IHeldSwing sword
    // shares one combo -- down, up, finisher -- and only the finisher differs. A sword that is
    // IHeldMoves has no combo: on each use it says which of ITS moves it makes (StartMove), and that
    // move is a projectile of its own built on Projectiles.Held.HeldMove -- a blade of mercury that is
    // a dagger, a sword or a spear, a sabre that comes apart into vertebrae, a syringe that draws and
    // injects.
    //
    // It is still a held sword (IHeldSwing) for everything that asks -- hidden from vanilla's swing,
    // sheathed on the back, its colour read by its strikes -- with a combo of one and no finisher.
    // What its moves deal a second is counted by tests/SwordDpsSourceSmokeTest.ps1 (D-025: 1.7x).
    public interface IHeldMoves : IHeldSwing
    {
        int IHeldSwing.ComboLength => 1;

        float IHeldSwing.FinisherDamage => 1f;

        float IHeldSwing.FinisherTime => 1f;

        void IHeldSwing.Finisher(Player player, Projectile swing, Vector2 point, int damage) { }

        // A use began and its length is set (player.itemAnimationMax): start the move, on the
        // swinging player's own client only. right: it was the right click.
        void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right);
    }
}
