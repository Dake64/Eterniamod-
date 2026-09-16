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
    public interface IFistWeapon
    {
        // The punch just left the hand (owner side). Default: nothing.
        void ConfigurePunch(Projectile punch) { }

        // The punch is about to land: damage, crit, knockback and its direction. Default: nothing.
        void ModifyPunchHit(Player owner, NPC target, Projectile punch, ref NPC.HitModifiers modifiers) { }

        // The punch landed (target.life <= 0 means this hit killed it). Default: nothing.
        void OnPunchHit(Player owner, NPC target, Projectile punch, NPC.HitInfo hit) { }

        // The punch's own sprite: the item's texture path plus "_Punch". A fist without one
        // falls back to the shared punch.
        string PunchTexture => this is ModItem item ? item.Texture + "_Punch" : null;

        // What the punch sheds as it flies. Smoke is the bare knuckle; a fist with an effect
        // trails that effect (poison, fire, frost, ichor...).
        int PunchDust => DustID.Smoke;
    }
}
