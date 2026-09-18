using Microsoft.Xna.Framework;
using Terraria;

namespace Eternia.Content.Items
{
    // Marker for a Shield weapon. Shields are a category of their own: they do NOT
    // swing. Holding left-click raises the shield and, after a brief spin-up, projects
    // a Defensive Aura (DefensiveAuraProjectile) that pulses damage to every enemy in a
    // small radius while the shield stays up.
    //
    // Every shield shares that base mechanic; what differs is its stats (aura damage,
    // pulse speed, radius) and its SIGNATURE -- since 2026-09-18 every shield has one of its
    // own, the way every fist has (Splinters, Temper, Freeze, Rot, Eruption, Sanctuary,
    // Discipline, Resonance, Radiance, Eclipse, Plague, Lunar Tide, Aegis), reached through
    // the hooks below. Any class can wield a shield; the Guardian (Escudero) just gets the
    // most out of the aura via its defense-scaling, Guard and passives.
    public interface IShieldWeapon
    {
        // Ticks between damage pulses (lower = faster). 60 ticks = 1 second.
        int AuraPulseInterval => 30;

        // Aura radius in pixels (16px = 1 tile). It was ~4.5-6.75 tiles by design, so the
        // wielder had to hug the enemy; the owner, on a level-11 Warrior against bosses
        // (2026-09-18): "el rango del aura es muy poco para enfrentarse a un boss", and then
        // "un poquito mas, como para empezar con el rey slime" -- every shield's radius is
        // x1.5 and then x1.2 what it was (8 tiles for the Wooden Shield, 13 for the Eternal
        // Aegis, before the tree, the accessories and the Bastion; the owner's mark for the
        // end: "ya cuando venzas a Moon Lord sea de 40 bloques de radio" -- the Eternal Aegis
        // with Rampart, the Adamant Covenant, every radius node of the branch and the Moon
        // Lord tier).
        // Standing close still pays: the guard bonus and the Guard from blows taken are for
        // the hug.
        float AuraRadius => 80f;

        // Tint of the aura ring visual.
        Color AuraColor => new Color(180, 180, 190);

        // A signature that changes the aura's reach this frame (the Nightfall Barrier at
        // night, the Luminite Barrier's tide). Multiplies the radius.
        float AuraRadiusMult(Player owner) => 1f;

        // A signature that changes this pulse's damage (Resonance, Eclipse, the tide's crest).
        float PulseDamageMult(Player owner) => 1f;

        // Personality effect applied to each enemy struck by a pulse (burn / slow /
        // weaken / ...). Default: nothing.
        void OnAuraHit(Player owner, NPC target) { }

        // Personality effect applied once per pulse, centred on the wielder (e.g. the
        // Holy shield's light ally regen). Default: nothing.
        void OnAuraPulse(Player owner) { }

        // Called once per pulse AFTER the strikes, with how many foes it landed on (owner's
        // client only): the signatures that count pulses live here (Splinters, Temper,
        // Eruption, Resonance, Radiance).
        void OnAuraPulseResolved(Player owner, int landed) { }
    }
}
