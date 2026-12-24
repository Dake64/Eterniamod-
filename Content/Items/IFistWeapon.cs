using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items
{
    // Marker for a Peleador fist weapon. Every fist weapon throws the short punch and
    // builds the Combo counter identically; what differs is stats, tier and its SIGNATURE:
    // the one thing only that fist does (2026-09-14, owner: "que hagan cosas unicas" -- until
    // then most fists were "a debuff for N seconds" and two of them the same debuff).
    //
    // A signature lives in one of three hooks, all optional:
    //   ConfigurePunch  -- shape the punch as it leaves the hand (the Iron Knuckles pierce);
    //   ModifyPunchHit  -- change a landing hit (the Luminite pull, the Molten heat);
    //   OnPunchHit      -- do something when it lands (debuffs, jabs, bursts, icicles...).
    //
    // Deliberately, a fist weapon NEVER touches the Combo system -- weapons evolve in
    // damage / speed / signature, while the subclass powers the Combo. An echo punch the fist
    // itself throws (FistEffects.Echo) arrives flagged in ai[1], so a signature that throws
    // one never fires from one.
    //
    // The punch also LOOKS like the fist that threw it: each weapon ships a <Name>_Punch.png
    // beside its icon, a different HAND per fist (tools/gen_punches.ps1), and names the dust
    // the punch trails. Neither touches the numbers.
    //
    // And it is WORN by its own look (D-069, 2026-12-17): every fist is an IHeldWeapon, so
    // Projectiles.Held.HeldWeapon draws the gauntlet on the hand, knuckles toward the cursor, and
    // drives it forward on every punch (a negative kickback: a thrust, like a staff's), flashing
    // nothing; its glow sheet is drawn over it. Its sprite (tools/weapons/Fists.js) is a gauntlet in
    // profile, cuff left, knuckles right, its frame the item's size: the hand sits at the cuff's end.
    public interface IFistWeapon : IHeldWeapon
    {
        Vector2 IHeldWeapon.HeldGrip => this is ModItem m ? new Vector2(m.Item.width * 0.36f, m.Item.height / 2f) : Vector2.Zero;

        Vector2 IHeldWeapon.HeldMuzzle => this is ModItem m ? new Vector2(m.Item.width - 2f, m.Item.height / 2f) : Vector2.Zero;

        float IHeldWeapon.HeldKickback => -7f;

        bool IHeldWeapon.HeldFlash => false;

        // The punch just left the hand (owner side). Default: nothing.
        void ConfigurePunch(Projectile punch) { }

        // The punch is about to land: damage, crit, knockback and its direction. Default: nothing.
        void ModifyPunchHit(Player owner, NPC target, Projectile punch, ref NPC.HitModifiers modifiers) { }

        // The punch landed (target.life <= 0 means this hit killed it). Default: nothing.
        void OnPunchHit(Player owner, NPC target, Projectile punch, NPC.HitInfo hit) { }

        // The punch's own sprite: the item's texture path plus "_Punch". A fist without one
        // falls back to the shared punch.
        string PunchTexture => this is ModItem item ? item.Texture + "_Punch" : null;

        // The fist as it is WORN (D-078, 2026-12-24): the hand alone, as big as a hand, one for each arm; the
        // item's own picture is the pair on the shelf. Four frames, like it.
        string WornTexture => this is ModItem item ? item.Texture + "_Worn" : null;

        // Which of its frames is worn now (-1: they turn): a fist that stores something shows how much.
        int WornFrame(Player player) => -1;

        // Something drawn round a flying punch, before it (the sphere of the Luminite's).
        void PaintPunch(Projectile punch) { }

        // What the punch sheds as it flies. Smoke is the bare knuckle; a fist with an effect
        // trails that effect (poison, fire, frost, ichor...).
        int PunchDust => DustID.Smoke;
    }
}
