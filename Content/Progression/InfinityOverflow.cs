using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.Progression
{
    // THE OVERFLOW: what the Infinity Mage's casting buys. Owner, 2026-09-19: "hagamos que el
    // mago del infinito de mana sea el de overflow", and on the pass itself: "que esta subclase
    // sea una version mejorada del mago que ya existe" -- the plain Mage, perfected. ANY magic
    // weapon, vanilla or the mod's, in hands that never run dry: no element, no curse, no
    // undead. The well amplifies whatever you already cast.
    //
    // OVERFLOW is the resource: every spell that costs mana overfills the well -- four points a
    // cast plus a little per point of mana it cost, so a cheap wand fills it by rhythm and a
    // heavy tome by weight. Stop casting and it settles. The fuller the well, the harder every
    // spell hits, up to a sixth more at the brim (nine tenths full or more, where the sets and
    // the deep nodes read "brimming").
    //
    // At FULL Overflow the skill key opens ARCANE OVERLOAD: for five seconds every spell is
    // FREE, hits a quarter harder and casts TWICE -- an echo of the same spell follows it at a
    // third of the damage -- while the mana pours back. The well is sealed while it runs.
    // Awakened, the Overload burns the whole well and the key rests ten seconds; Plantera
    // teaches it to keep half the well and to rest five; the Moon Lord, to keep the whole well
    // and to run half again as long -- the mana truly loops.
    //
    // It is the Mage's own loop made into a verb ("cast, and you may cast more") and a
    // different shape from the Elementalist's attunement and the Cursed Mage's poison: nothing
    // to switch, nothing that turns on you. The price is the rhythm: stop casting and the well
    // settles.
    //
    // THE ARSENAL'S WELL (2026-09-26). The owner, on the Infinity Mage wielding anyone's weapons:
    // "deberias hacer que las armas del mago infinito si llenen el pozo, que tengan esa
    // caracteristica", and then "haz que tambien las armas que ya existen del vanilla sean parte
    // del mago infinito". So the well is the Infinity Mage's ARSENAL (IsArsenal): the Infinity
    // weapons, vanilla's magic weapons, and any magic weapon that is not ANOTHER subclass's. Only
    // their casts fill it and prolong the Overload, and only they carry its weight, the Overload's
    // free casts and damage, and the echo. The Elementalist's staves, the curse weapons and the
    // Necromancer's books are just spells to it, and the well settles while you cast them.
    public static class InfinityOverflow
    {
        // --- Overflow: the resource -------------------------------------------------------
        public const float Max = 100f;

        // A cast: four, plus a little per point of mana it cost -- 4.3 for the 4-mana Mana Spark,
        // 5.2 for the 16-mana Wellspring Tome, 6.4 for the 32-mana Codex. Casting without pause,
        // the arsenal fills the well in six to eight seconds: the heavy weapons by weight, the
        // light ones by rhythm. The weight is half a point per two of mana since 2026-09-26, when
        // the arsenal's mana costs doubled (the owner: "aumentar el costo de mana de ellas para que
        // la eficiencia valga la pena") -- it was 0.15 a point, and the well kept its pace.
        public const float GainBase = 4f;
        public const float GainPerMana = 0.075f;

        // SILENCE settles the well: a second and a half after the last cast it starts to drain,
        // full to empty in fourteen seconds. (It drained on every tick at first, casting or not,
        // and a slow heavy staff -- a cast every 40 ticks -- lost most of what it poured in: the
        // Razorblade Typhoon needed half a minute to fill it. Rhythm is the price, not the tax.)
        public const int DecayGraceTicks = 90;
        public const float DecayPerTick = 0.12f;

        // Brimming: nine tenths or more. What the sets and the deep nodes read.
        public const float BrimFraction = 0.9f;

        // The well's weight on every spell: a sixth more at the brim, less below it.
        public const float BrimDamage = 0.15f;

        // --- Arcane Overload ---------------------------------------------------------------
        public const int OverloadTicks = 300;
        public const int Cooldown = 600;
        public const float OverloadDamage = 0.25f;
        public const int OverloadManaRegen = 20;

        // The echo's share of a spell: what the drops' bolts carry between them (below). It was a
        // pale second copy of the spell until 2026-09-26.
        public const float EchoDamage = 0.35f;

        // --- The Overload's DROPS (2026-09-26) -----------------------------------------------
        // The owner: "siento que esta muy normal que solo no te haga consumir mana y te de dano".
        // The Overload rebuilt around the well itself:
        //   * the drop over you BURSTS into drops of mana that orbit you (OverloadDrop);
        //   * CRESCENDO: it opens with one, every spell of the arsenal adds another -- up to three,
        //     four from Plantera, five from the Moon Lord (DropCapFor);
        //   * every spell of the arsenal is answered by every ready drop: a homing bolt of mana
        //     (OverloadDropBolt) carrying DropShare of the echo -- the echo, made visible;
        //   * a MANA SHIELD: casting is free, so your mana guards you -- half of every blow is paid
        //     with mana while there is any (ManaShieldShare);
        //   * the FINALE: when it closes, the drops dive at the nearest foes and burst, each for
        //     FinaleShare of your last spell.
        public const float DropShare = 0.4f;          // each drop's bolt: this share of the echo
        public const int DropFireCooldown = 20;       // ticks between one drop's bolts
        public const float DropOrbitRadius = 52f;     // three tiles and a bit
        public const float DropOrbitSpeed = 0.05f;    // radians a tick: a turn every two seconds
        public const float DropReach = 640f;          // forty tiles: whom a bolt or a dive seeks
        public const float DropBoltSpeed = 12f;
        public const float FinaleShare = 0.6f;        // each diving drop: this share of your last spell
        public const float ManaShieldShare = 0.5f;    // half of every blow paid with mana

        // How many drops can orbit at this tier: three, four from Plantera, five from the Moon Lord.
        public static int DropCapFor(int tier)
        {
            return tier >= MechanicTier.Perfected ? 5
                : tier >= MechanicTier.Deepened ? 4
                : 3;
        }

        // DEEPENED (Plantera): half the well survives the cast, the key rests half as long.
        public const float DeepenedKeep = 0.5f;

        // PERFECTED (Moon Lord): the whole well survives, and the Overload runs half again as long.
        public const float PerfectedDurationMult = 1.5f;

        // PERPETUUM (the Infinity keystone): every spell cast during the Overload prolongs it
        // nine ticks, three seconds at most; when it ends the well refills to at least half.
        public const int KeystoneExtendTicks = 9;
        public const int KeystoneExtendCap = 180;
        public const float KeystoneRefill = 0.5f;

        public static readonly Color OverflowColor = new Color(120, 180, 255);
        public static readonly Color OverloadColor = new Color(200, 235, 255);

        // The Infinity Mage's arsenal: every magic weapon that is not another subclass's -- its own
        // eight and the promotion's tome, vanilla's (the owner's "tambien las armas que ya existen
        // del vanilla"), the mod's plain mage weapons. The only weapons whose casts fill the well
        // and carry its weight, the Overload and the echo. The Infinity weapons print it on their
        // tooltip; for an Infinity Mage, InfinityArsenalGlobalItem tells every other magic weapon
        // whether it fills the well.
        public const string ArsenalText =
            "INFINITY - its casts fill the Infinity Mage's well and carry its power";

        public static bool IsArsenal(Item item) =>
            item != null && !item.IsAir
            && item.DamageType.CountsAsClass(DamageClass.Magic)
            && !IsOtherSubclassWeapon(item);

        // Another subclass's weapon: the Elementalist's staves and staff, the Cursed Mage's curse
        // weapons and tome, the Necromancer's books and grimoires, the Arcane Bard's focus. Never
        // the Infinity Mage's well.
        public static bool IsOtherSubclassWeapon(Item item) =>
            item.ModItem is Eternia.Content.Items.Weapons.Magic.ElementalStaff
            || item.ModItem is Eternia.Content.Items.Weapons.Magic.ElementalApprenticeStaff
            || item.ModItem is Eternia.Content.Items.Weapons.Magic.CurseWeapon
            || item.ModItem is Eternia.Content.Items.Weapons.Magic.CursedApprenticeTome
            || item.ModItem is Eternia.Content.Items.Weapons.Summoner.BeginnerNecromancyBook
            || item.ModItem is Eternia.Content.Items.Weapons.Summoner.SpecializedGrimoire
            || item.ModItem is Eternia.Content.Items.Weapons.Promotion.ArcaneFocus;

        // What a cast of `mana` adds to the well.
        public static float GainForCast(int mana)
        {
            return GainBase + GainPerMana * Math.Max(0, mana);
        }

        // The well's weight on every spell, for the stats, the readout and the sheet.
        public static float WeightBonus(float overflow, float brimBonus)
        {
            return MathHelper.Clamp(overflow / Max, 0f, 1f) * brimBonus;
        }

        // How long an Overload runs at this tier, before the hooks.
        public static int DurationFor(int tier)
        {
            return tier >= MechanicTier.Perfected
                ? (int)(OverloadTicks * PerfectedDurationMult)
                : OverloadTicks;
        }

        // What the well keeps when the Overload opens, at this tier, before the hooks.
        public static float KeepFor(int tier)
        {
            return tier switch
            {
                >= MechanicTier.Perfected => 1f,
                >= MechanicTier.Deepened => DeepenedKeep,
                _ => 0f,
            };
        }

        public static int CooldownFor(int tier)
        {
            return tier >= MechanicTier.Deepened ? Cooldown / 2 : Cooldown;
        }

        // What the Overload gives, for the readout and the sheet.
        public static string OverloadText(int tier)
        {
            string text = $"Arcane Overload: your arsenal casts free and a quarter harder, up to {DropCapFor(tier)} drops of mana orbit you and fire with it, your mana shields you";

            if (tier >= MechanicTier.Perfected)
            {
                text += "; the well survives whole and it runs half again as long";
            }
            else if (tier >= MechanicTier.Deepened)
            {
                text += "; half the well survives";
            }
            else
            {
                text += "; it burns the whole well";
            }

            return text;
        }
    }
}
