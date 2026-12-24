using Microsoft.Xna.Framework;

namespace Eternia.Content.Progression
{
    // THE CURSE ARSENAL'S SIGNATURES (2026-09-30). The owner: "hiciste que cada arma sea unica?" --
    // eleven of the twelve curse weapons fired the same purple bolt, told apart only by their
    // numbers (the Doom Orb had its orb). Each one curses its own way now, with a look of its own
    // (CurseBolt_<Look>.png, tools/gen_bolts.ps1), tagged by signature in CurseBolt's ai[0]. And then
    // "checa todo en cuestion de numero y que no este muy roto comparado a las demas armas": what a
    // signature adds on ONE foe counts as hits in MagicDps (at most the vanilla weapon of its
    // stage); what it adds on the others -- a leap, a blast, a pull -- is what a group is worth.
    //
    //   HEX       Initiate's Grimoire  every hit hexes the foe (five at most, 5 s): your curse spells
    //                                  strike it 3% harder a hex -- the vanilla ones too
    //   VOID      Void Rod             pierces three, and the void drags them along its way
    //   ECLIPSE   Eclipse Staff        every sixth bolt is a BLACK SUN: twice the size and the blow,
    //                                  and it pierces two
    //   FORBIDDEN Forbidden Tome       bursts on the hit (half to the foes around it) and leaves a
    //                                  cursed pool that burns for a second and a half
    //   ABYSS     Abyssal Codex        a slow skull that grows as it flies: up to 40% harder at 25
    //                                  tiles
    //   SIN       Grimoire of Sin      leaps to two more foes, each leap at 60%
    //   BLAZE     Cursed Staff         Cursed Inferno, and a trail of cursed flames that burn what
    //                                  walks into them
    //   RIFT      Tome of the Abyss    bursts on the hit, and the blast breaks into three shards that
    //                                  seek foes
    //   COLLAPSE  Book of Collapse     two giant pages clap shut on the foe nearest the cursor (it does not
    //                                  fly: CollapsePages, D-077); the foes around are struck and pulled in
    //   NECRO     Necronomicon         what it kills rises as a wraith that hunts the nearest foe
    //   SENTENCE  Scepter of the End   sentences the foe: 3 s later, 30% of what the Scepter dealt it
    //                                  in the meantime strikes it again
    //   DOOM      Doom Orb             its own orb (CurseOrb): it hunts, lingers, and strikes three
    //                                  times at most (it struck every half second for five seconds)
    //
    // Pool, Flame, Shard and Wraith are what the signatures leave behind: CurseBolts too, children
    // of the bolt (a Parent source), so they are curse spells -- the Corruption, the tree and the
    // Ritualist's Shadowflame reach them. The bolt no longer sets Shadowflame of its own: every
    // weapon has its own curse now, and Shadowflame is the Ritualist's.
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

        public const int EclipseEvery = 6;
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

        public static string TextOf(int signature) => signature switch
        {
            Hex => "every hit hexes the foe (up to 5): your curse spells strike it 3% harder per hex",
            Void => "pierces three foes and drags them along its path",
            Eclipse => "every sixth bolt is a black sun: twice the size and damage, and it pierces two",
            Forbidden => "bursts on impact (half damage around it) and leaves a cursed pool that burns for 1.5 s",
            Abyss => "a slow skull that grows as it flies: up to 40% more damage at 25 tiles",
            Sin => "leaps to two more foes, each leap at 60%",
            Blaze => "sets Cursed Inferno and leaves a trail of cursed flames that burn whatever walks into them",
            Rift => "bursts on impact, and the blast breaks into three shards that seek foes",
            Collapse => "two giant pages clap shut on the foe nearest the cursor; those around it are struck and pulled in",
            Necro => "a foe it kills rises as a wraith that hunts the nearest enemy",
            Sentence => "sentences the foe: 3 s later, 30% of what the Scepter dealt it strikes it again",
            Doom => "a homing orb that lingers and strikes up to three times",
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
