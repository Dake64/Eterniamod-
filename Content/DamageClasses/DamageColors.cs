using Microsoft.Xna.Framework;

using Terraria.ModLoader;

namespace Eternia.Content.DamageClasses
{
    // Damage wears its class's colour (owner, 2026-09-24: "mejor creamos un colored damage types
    // nosotros para el mod sin tener dependencia"): the number that pops off a hit enemy and the
    // damage line of a weapon's tooltip, in the colour of the Soul the class belongs to -- the
    // family of SoulUI.GetSoulColor (Warrior OrangeRed, Ranger LimeGreen, Mage DeepSkyBlue,
    // Summoner MediumPurple) -- and the shields in the Guardian's gold. A crit is the deeper shade,
    // the way vanilla's DamagedHostileCrit is deeper than DamagedHostile. A class that is no
    // Soul's -- Generic, Throwing, another mod's Rogue, Bard or Clicker -- keeps vanilla's colours.
    //
    // Built in, so Eternia needs no other mod. When a player does run Colored Damage Types, that
    // mod has the say and Eternia paints nothing (DamageColorSystem, DamageColorGlobalItem).
    public static class DamageColors
    {
        public static readonly Color MeleeHit = new Color(255, 115, 70);
        public static readonly Color MeleeCrit = new Color(255, 60, 20);
        public static readonly Color RangedHit = new Color(140, 235, 120);
        public static readonly Color RangedCrit = new Color(55, 205, 55);
        public static readonly Color MagicHit = new Color(120, 210, 255);
        public static readonly Color MagicCrit = new Color(20, 160, 255);
        public static readonly Color SummonHit = new Color(195, 165, 255);
        public static readonly Color SummonCrit = new Color(150, 105, 240);
        public static readonly Color ShieldHit = new Color(240, 205, 110);    // the aura cannot crit

        public const string ColoredDamageTypesMod = "ColoredDamageTypes";

        // Decided once, while the mods load: false when the player runs Colored Damage Types.
        public static bool Active { get; private set; } = true;

        internal static void Decide()
        {
            Active = !ModLoader.HasMod(ColoredDamageTypesMod);
        }

        // The colours of a damage class: its own first (whips are summons, even though they swing
        // at melee speed), then any class that counts as one of the four (a modded melee class,
        // the magic-summon hybrid...). False for a class that belongs to no Soul.
        public static bool TryGet(DamageClass type, out Color hit, out Color crit)
        {
            hit = crit = default;

            if (type == null)
            {
                return false;
            }

            if (type is ShieldDamage)
            {
                hit = crit = ShieldHit;
                return true;
            }

            if (type == DamageClass.Summon || type == DamageClass.SummonMeleeSpeed)
            {
                return Pick(SummonHit, SummonCrit, out hit, out crit);
            }

            if (type == DamageClass.Magic)
            {
                return Pick(MagicHit, MagicCrit, out hit, out crit);
            }

            if (type == DamageClass.Ranged)
            {
                return Pick(RangedHit, RangedCrit, out hit, out crit);
            }

            if (type == DamageClass.Melee || type == DamageClass.MeleeNoSpeed)
            {
                return Pick(MeleeHit, MeleeCrit, out hit, out crit);
            }

            if (type.CountsAsClass(DamageClass.Magic))
            {
                return Pick(MagicHit, MagicCrit, out hit, out crit);
            }

            if (type.CountsAsClass(DamageClass.Ranged))
            {
                return Pick(RangedHit, RangedCrit, out hit, out crit);
            }

            if (type.CountsAsClass(DamageClass.Melee))
            {
                return Pick(MeleeHit, MeleeCrit, out hit, out crit);
            }

            if (type.CountsAsClass(DamageClass.Summon))
            {
                return Pick(SummonHit, SummonCrit, out hit, out crit);
            }

            return false;
        }

        private static bool Pick(Color hitColor, Color critColor, out Color hit, out Color crit)
        {
            hit = hitColor;
            crit = critColor;
            return true;
        }
    }
}
