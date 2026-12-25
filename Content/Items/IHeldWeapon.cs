using Microsoft.Xna.Framework;

using Terraria;

namespace Eternia.Content.Items
{
    // A weapon HELD IN THE HAND by its own look (D-069, 2026-12-16): a gun that kicks and flashes, a
    // staff that thrusts and opens a rune circle. Vanilla draws it as a still sprite turned toward
    // the cursor; an IHeldWeapon is drawn by Projectiles.Held.HeldWeapon instead while it is used
    // (HeldWeaponGlobalItem hides the vanilla drawing and spawns it). Positions are texture pixels on
    // the item's frame 0 (its sprite as drawn, 2x2 art pixels).
    public interface IHeldWeapon
    {
        // Where the hand holds it.
        Vector2 HeldGrip { get; }

        // Where its shots leave it: the barrel's end, the staff's head.
        Vector2 HeldMuzzle { get; }

        // A staff is drawn on the diagonal, point top-right, and pointed at the cursor; a gun is
        // drawn level, barrel right.
        bool HeldDiagonal => false;

        // How far a use kicks it: radians up, pixels back (a gun). A negative kickback thrusts it
        // forward instead (a staff casting).
        float HeldRecoil => 0f;

        float HeldKickback => 0f;

        // A shield is held UP, face on, on the side its bearer faces: it leans a little toward the cursor
        // but never turns with it, flashes nothing, and pushes out on each pulse of its aura
        // (Projectiles.Held.HeldWeapon.Brace). Its grip and muzzle are its middle.
        bool HeldShield => false;

        // Whether a use flashes at its muzzle: a gun does; a staff opens its circle instead, and a shield
        // or a fist flashes nothing.
        bool HeldFlash => !HeldDiagonal && !HeldShield;

        // Held in both hands (a long gun): the back arm reaches for it too.
        bool HeldTwoHanded => false;

        // One in each hand (a pair of guns): the other is drawn behind the body, and they fire in turn.
        bool HeldPair => false;

        // This use fires nothing (a right click that calls, twirls, plants): no kick and no flash.
        bool HeldQuiet(Player player) => false;

        // Which frame of its sprite it shows (-1: the one its animation is at): a shield whose frames are
        // what it holds -- blows, the tide. Asked on its owner's client, which tells the rest.
        int HeldFrame(Player player) => -1;

        // A staff's rune circle at its head while it casts, in this colour (none: transparent).
        // Asked on every client, so it reads only what every client knows (the player, their shots).
        Color HeldCircle(Player player) => Color.Transparent;

        // Its BIG use (a right-click attack: Both Barrels, Convergence) is seen -- on every client,
        // once, where it leaves the weapon. Its owner marks it with Projectiles.Held.HeldWeapon.MarkBig.
        void HeldBigUse(Player player, Vector2 muzzle, Vector2 aim) { }
    }
}
