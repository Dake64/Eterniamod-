using System;

using Microsoft.Xna.Framework;

using Eternia.Content.Items.Weapons.Magic;

namespace Eternia.Content.Progression
{
    // THE CURSE ARSENAL'S SIGNATURES (2026-09-30). The owner: "hiciste que cada arma sea unica?" --
    // eleven of the twelve curse weapons fired the same purple bolt, told apart only by their numbers. Each
    // got a signature then; and on 2026-12-24 a WAY TO FIGHT (D-077): eleven of the twelve no longer fire a bolt
    // at all (the spells are in Projectiles/Curses), and the right button spends what they leave in the world.
    //
    //   HEX       Initiate's Grimoire  black nails that stay in the foe, each a hex (five at most: your curse
    //                                  spells strike it 3% harder a hex); a hammer sinks them all
    //   VOID      Void Rod             pierces three and drags them; two mouths: in by one, out by the other
    //   ECLIPSE   Eclipse Staff        a black sun over your head throws the rays, grows, and is let fall
    //   FORBIDDEN Forbidden Tome       a maw in the ground, held open and shut on what stands there
    //   ABYSS     Abyssal Codex        a skull that grows as it flies, and bites when you say
    //   SIN       Grimoire of Sin      the bolt that leaps to two more (still CurseBolt), and a wheel of seven sins
    //   BLAZE     Cursed Staff         flames that stand where you point; the circle they draw shuts
    //   RIFT      Tome of the Abyss    three tentacles that hold and squeeze
    //   COLLAPSE  Book of Collapse     two giant pages clap shut on the foe nearest the cursor (CollapsePages);
    //                                  the foes around are struck and pulled in
    //   NECRO     Necronomicon         what it kills rises as a wraith; and a domain nothing in it can dodge
    //   SENTENCE  Scepter of the End   an hourglass over the foe, a grain a blow, and a blade at the last
    //   DOOM      Doom Orb             a chained beast: three bites a cast, and hauled home with its prey
    //
    // What each is worth on ONE foe is measured by tests/MagicDpsSourceSmokeTest.ps1, held and played.
    //
    // Pool, Flame, Shard and Wraith are what CurseBolt's signatures leave behind: children of the bolt (a
    // Parent source), so they are curse spells -- the Corruption, the tree and the Ritualist's Shadowflame
    // reach them, as they reach every spell of Projectiles/Curses. Of CurseBolt's looks only Sin, Collapse
    // (its burst) and Wraith are fired today. None sets Shadowflame of its own: it is the Ritualist's.
    public static class CurseSignatures
    {
        public const int Hex = 0;
        public const int Void = 1;
        public const int Eclipse = 2;
        public const int Forbidden = 3;
        public const int Abyss = 4;
        public const int Sin = 5;
        public const int Blaze = 6;
        public const int Rift = 7;
        public const int Collapse = 8;
        public const int Necro = 9;
        public const int Sentence = 10;
        public const int Doom = 11;

        // What the signatures leave behind.
        public const int Pool = 12;
        public const int Flame = 13;
        public const int Shard = 14;
        public const int Wraith = 15;

        public const int Count = 16;

        // --- The numbers --------------------------------------------------------------------
        public const float HexShare = 0.03f;       // a hex: +3% from your curse spells
        public const int HexMax = 5;
        public const int HexTicks = 300;

        public const float VoidKnockback = 6f;

        public const int EclipseEvery = 6;          // (CurseBolt's black sun: nothing fires it since D-077)
        public const float EclipseMult = 2f;

        public const float BlastRange = 96f;       // Forbidden and Rift: half the blow to the foes around
        public const float BlastShare = 0.5f;

        public const int PoolTicks = 90;
        public const int PoolCooldown = 30;
        public const float PoolShare = 0.2f;

        public const float AbyssBonus = 0.40f;
        public const float AbyssReach = 400f;      // 25 tiles of flight for the whole bonus

        public const int SinLeaps = 2;
        public const float SinShare = 0.6f;
        public const float SinRange = 320f;

        public const int BlazeFlameEvery = 10;     // a flame every ten ticks of flight
        public const int FlameTicks = 40;
        public const float FlameShare = 0.15f;
        public const int InfernoTicks = 180;

        public const int RiftShards = 3;
        public const float ShardShare = 0.15f;

        public const float CollapseRange = 160f;
        public const float CollapseKnockback = 7f;

        public const float WraithShare = 0.5f;

        public const int SentenceTicks = 180;
        public const float SentenceShare = 0.30f;

        public const int DoomStrikes = 3;

        // How many foes a bolt of this signature passes through.
        public static int PierceOf(int signature, bool blackSun)
        {
            return signature switch
            {
                Void => 3,
                Necro or Sentence => 2,
                Eclipse when blackSun => 2,
                _ => 1,
            };
        }

        public static string NameOf(int signature) => signature switch
        {
            Hex => "Hex",
            Void => "Void",
            Eclipse => "Eclipse",
            Forbidden => "Forbidden",
            Abyss => "Abyss",
            Sin => "Sin",
            Blaze => "Cursed Blaze",
            Rift => "Rift",
            Collapse => "Collapse",
            Necro => "Necromancy",
            Sentence => "Sentence",
            Doom => "Doom",
            _ => "",
        };

        private static int Pct(float share) => (int)Math.Round(share * 100f);

        // What the left button does, in the player's words; the numbers are the weapons' own (D-040).
        public static string TextOf(int signature) => signature switch
        {
            Hex => $"each nail stays in the foe and hexes it (up to {InitiatesGrimoire.MostNails}): your curse spells strike it {Pct(HexShare)}% harder per hex",
            Void => $"pierces {PierceOf(Void, false)} foes and drags them along its path",
            Eclipse => "a black sun over your head throws the rays, and grows with each one",
            Forbidden => "a maw opens in the ground under the cursor; hold to widen it and draw foes in, let go to shut it",
            Abyss => $"a slow skull that grows as it flies: up to {Pct(AbyssalCodex.GrowBonus)}% more damage at {(int)(AbyssalCodex.GrowReach / 16f)} tiles",
            Sin => $"leaps to {SinLeaps} more foes, each leap at {Pct(SinShare)}%; every hit turns the wheel to the next of seven sins",
            Blaze => "the flames stand where you point and burn, each joined to the last; draw a circle and it shuts on what is inside",
            Rift => $"three tentacles hold the foes by the cursor; keep holding and they squeeze harder, up to {Pct(TomeOfTheAbyss.Squeeze(99f) - 1f)}%",
            Collapse => "two giant pages clap shut on the foe nearest the cursor; those around it are struck and pulled in",
            Necro => "a foe it kills rises as a wraith that hunts the nearest enemy",
            Sentence => $"every foe it strikes gets an hourglass: at the blow number {ScepterOfTheEnd.FullGlass} a blade falls on it",
            Doom => $"looses a chained beast on the foe you point at: {DoomOrb.Bites} bites a cast",
            _ => "",
        };

        // And the right one ("" for a weapon that has nothing on it).
        public static string SecondOf(int signature) => signature switch
        {
            Hex => "a hammer falls on every foe with nails in it and sinks them all, harder the more there are",
            Void => "opens a mouth of the void, two at most: a bolt that goes into one comes out of the other, hunting",
            Eclipse => "the sun falls where you point, harder the bigger it has grown",
            Abyss => $"the skull bites right where it is, {Pct(AbyssalCodex.ToldBonus)}% harder",
            Sin => "commits the sin on top of the wheel, each with an effect of its own",
            Blaze => $"shuts the circle now ({CursedStaff.FewestToClose} flames or more, apart from each other); the more flames, the harder",
            Necro => $"with {NecronomiconOfEternia.DomainCorruption} Corruption, spends {NecronomiconOfEternia.DomainEnergy} Energy and shuts a domain round you for {NecronomiconOfEternia.DomainTicks / 60} s: inside it nothing you cast can miss",
            Sentence => "every sentence falls at once, for the sand that has run",
            Doom => "hauls the beast home with whatever it has in its teeth",
            _ => "",
        };

        // Each signature's light and dust colour.
        public static Color TintOf(int signature) => signature switch
        {
            Hex => new Color(200, 120, 255),
            Void => new Color(120, 70, 200),
            Eclipse => new Color(230, 190, 255),
            Forbidden or Pool => new Color(150, 220, 90),
            Abyss => new Color(170, 60, 220),
            Sin => new Color(230, 60, 110),
            Blaze or Flame => new Color(140, 255, 60),
            Rift or Shard => new Color(190, 110, 255),
            Collapse => new Color(150, 80, 230),
            Necro or Wraith => new Color(120, 255, 170),
            Sentence => new Color(255, 70, 70),
            _ => new Color(170, 90, 210),
        };
    }
}
