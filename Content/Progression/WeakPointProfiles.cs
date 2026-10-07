using System.Collections.Generic;

using Terraria;
using Terraria.ID;

namespace Eternia.Content.Progression
{
    // When a point can be shot (Weak Point I's situations).
    public enum SpotWhen : byte
    {
        Always,
        Behind,     // only from behind it (a strap, a back plate)
        Airborne,   // only while it is off the ground (a Mimic's lid, mid-leap)
        Wounded     // only under half its life (a Prototype's core opens as it breaks)
    }

    // One weak point: a zone on the foe and its verb. X and Y are fractions of the foe's half-size
    // from its centre: +X is the way it faces (or toward its target, for the bosses that turn to
    // you), +Y is down.
    public readonly struct WeakSpot
    {
        public readonly WeakVerb Verb;
        public readonly float X;
        public readonly float Y;
        public readonly float Radius;
        public readonly SpotWhen When;
        public readonly int MinTier;
        public readonly int RevealedBy;   // -1, or the spot whose scar reveals this one (Weak Point II's layers)
        public readonly int Debuff;       // Rupture's poison (a BuffID), 0 for a bare burst
        public readonly bool Window;      // an attack point: from Weak Point III it opens only when the foe shoots

        public WeakSpot(WeakVerb verb, float x, float y, float radius, SpotWhen when, int minTier, int revealedBy, int debuff, bool window)
        {
            Verb = verb;
            X = x;
            Y = y;
            Radius = System.Math.Max(WeakPointRules.MinRadius, radius);
            When = when;
            MinTier = WeakPointRules.MinTierFor(verb, minTier);
            RevealedBy = revealedBy;
            Debuff = debuff;
            Window = window;
        }
    }

    // An Eternia boss that writes its own points and windows (the Prototypes, and the future Omega).
    // Its spots replace any profile; its windows are its own, not a projectile's.
    public interface IWeakPointBoss
    {
        WeakSpot[] WeakSpots { get; }

        // Is this authored window open now, and how many ticks are left in it?
        bool WindowOpen(int spot, out int ticksLeft);

        // A Gunslinger's bullet hit the open window. Runs where the boss's AI runs (single player, the
        // server); countershot when it landed as the ring touched the point (Weak Point III).
        void OnWindowHit(int spot, bool countershot);
    }

    // WHO has weak points, and where (docs/gunslinger-weak-points.md §6). Not everyone: the foes a
    // fight lasts with, or that have an attack worth cutting -- the trash has none. The profiles go by
    // FAMILIES of behaviour, so a point is learnt once: wings cripple, a casting hand interrupts, a
    // ranged weapon disarms, armour from behind shatters, a gland ruptures, a head is exposed (from
    // Plantera). Foes of other mods have none; their bosses get a core in the middle.
    public static class WeakPointProfiles
    {
        private static readonly Dictionary<int, WeakSpot[]> byType = new Dictionary<int, WeakSpot[]>();

        // The bosses whose front is toward the player they hunt (they turn, their direction does not).
        private static readonly HashSet<int> facesTarget = new HashSet<int>();

        // A boss part that must NOT get the fallback core: the Cultist's clones -- so a Gunslinger
        // sees which one is real -- and the parts that are only scenery.
        private static readonly HashSet<int> noSpots = new HashSet<int>();

        private static readonly WeakSpot[] none = new WeakSpot[0];
        private static readonly WeakSpot[] bossCore = { S(WeakVerb.Shatter, 0f, 0f, 24f) };

        public static WeakSpot[] For(NPC npc)
        {
            if (npc.ModNPC is IWeakPointBoss authored)
            {
                return authored.WeakSpots ?? none;
            }

            if (byType.TryGetValue(npc.type, out WeakSpot[] spots))
            {
                return spots;
            }

            if (noSpots.Contains(npc.type) || npc.friendly || npc.townNPC || npc.CountsAsACritter)
            {
                return none;
            }

            return npc.boss ? bossCore : none;
        }

        public static bool FacesTarget(NPC npc) => facesTarget.Contains(npc.type);

        public static bool IsBossLike(NPC npc)
        {
            return npc.boss || npc.realLife >= 0 && Main.npc[npc.realLife].boss || bossParts.Contains(npc.type);
        }

        // The parts of a boss that are not flagged as one themselves: they take the boss's caps.
        private static readonly HashSet<int> bossParts = new HashSet<int>();

        private static WeakSpot S(WeakVerb verb, float x, float y, float radius = 18f, SpotWhen when = SpotWhen.Always,
            int tier = 1, int revealedBy = -1, int debuff = 0, bool window = false)
        {
            return new WeakSpot(verb, x, y, radius, when, tier, revealedBy, debuff, window);
        }

        private static void Add(WeakSpot[] spots, params int[] types)
        {
            foreach (int type in types)
            {
                byType[type] = spots;
            }
        }

        // The families: the same zone does the same verb on every foe that has it.
        private static WeakSpot Wings(float radius = 18f) => S(WeakVerb.Cripple, -0.3f, -0.3f, radius);
        private static WeakSpot Legs(float radius = 18f) => S(WeakVerb.Cripple, 0f, 0.6f, radius);
        private static WeakSpot CastingHand(float x = 0.7f) => S(WeakVerb.Interrupt, x, 0f, 16f, window: true);
        private static WeakSpot Weapon(float x = 0.7f, float y = -0.1f) => S(WeakVerb.Disarm, x, y, 16f);
        private static WeakSpot Back() => S(WeakVerb.Shatter, -0.6f, -0.1f, 18f, SpotWhen.Behind);
        private static WeakSpot Head(float x = 0f, float y = -0.65f, int revealedBy = -1) => S(WeakVerb.Expose, x, y, 16f, revealedBy: revealedBy);
        private static WeakSpot Core(float radius = 20f) => S(WeakVerb.Shatter, 0f, 0f, radius);
        private static WeakSpot Gland(int debuff, float y = 0.3f) => S(WeakVerb.Rupture, 0f, y, 16f, debuff: debuff);

        static WeakPointProfiles()
        {
            // --- WEAK POINT I's foes (one point; the head joins from Plantera) -------------------

            // Fliers: the wings.
            Add(new[] { Wings() }, NPCID.Harpy, NPCID.Pixie, NPCID.Parrot, NPCID.GiantFlyingFox, NPCID.Moth, NPCID.FlyingSnake, NPCID.DD2WyvernT1, NPCID.DD2WyvernT2, NPCID.DD2WyvernT3, NPCID.DD2KoboldFlyerT2, NPCID.DD2KoboldFlyerT3);
            Add(new[] { Wings(24f) }, NPCID.Mothron);
            Add(new[] { S(WeakVerb.Cripple, 0f, 0f, 22f) }, NPCID.WyvernHead);
            Add(new[] { S(WeakVerb.Cripple, 0f, -0.7f, 16f) }, NPCID.ElfCopter);
            Add(new[] { S(WeakVerb.Cripple, -0.5f, -0.2f, 16f) }, NPCID.VortexRifleman);

            // Casters: the hand that casts (an attack point: a window from Weak Point III), the head.
            Add(new[] { CastingHand(), Head() }, NPCID.DarkCaster, NPCID.GoblinSorcerer, NPCID.FireImp, NPCID.GoblinSummoner,
                NPCID.Necromancer, NPCID.NecromancerArmored, NPCID.RaggedCaster, NPCID.RaggedCasterOpenCoat,
                NPCID.DiabolistRed, NPCID.DiabolistWhite, NPCID.DD2DarkMageT1, NPCID.DD2DarkMageT3);
            Add(new[] { S(WeakVerb.Interrupt, 0f, -0.1f, 18f, window: true) }, NPCID.ChaosElemental, NPCID.GiantCursedSkull, NPCID.NebulaBrain, NPCID.StardustJellyfishBig, NPCID.DesertDjinn);
            Add(new[] { S(WeakVerb.Interrupt, 0.2f, -0.6f, 16f, window: true) }, NPCID.Medusa);
            Add(new[] { S(WeakVerb.Interrupt, 0.5f, 0f, 16f, window: true) }, NPCID.MartianEngineer);
            Add(new[] { S(WeakVerb.Interrupt, 0.6f, -0.4f, 16f, window: true) }, NPCID.DD2DrakinT2, NPCID.DD2DrakinT3);

            // Shooters: the weapon.
            Add(new[] { Weapon(), Head() }, NPCID.SkeletonArcher, NPCID.GoblinArcher, NPCID.PirateDeadeye, NPCID.PirateCaptain,
                NPCID.SkeletonSniper, NPCID.TacticalSkeleton, NPCID.SkeletonCommando, NPCID.RayGunner, NPCID.BrainScrambler,
                NPCID.NebulaSoldier, NPCID.StardustSoldier, NPCID.SolarSpearman, NPCID.DD2JavelinstT1, NPCID.DD2JavelinstT2, NPCID.DD2JavelinstT3);
            Add(new[] { Weapon(0.6f, 0f) }, NPCID.RedDevil, NPCID.Demon, NPCID.VoodooDemon, NPCID.Corruptor, NPCID.DrManFly, NPCID.Yeti, NPCID.SnowBalla);
            Add(new[] { Weapon(-0.6f, 0.5f) }, NPCID.Hornet, NPCID.HornetFatty, NPCID.HornetHoney, NPCID.HornetLeafy, NPCID.HornetSpikey, NPCID.HornetStingy, NPCID.MossHornet);
            Add(new[] { Weapon(0f, 0f) }, NPCID.Clinger, NPCID.AngryNimbus, NPCID.PirateShipCannon, NPCID.MartianTurret, NPCID.MartianSaucerCannon, NPCID.MartianSaucerTurret, NPCID.Probe, NPCID.VortexHornetQueen);
            Add(new[] { Weapon(0.4f, -0.5f) }, NPCID.Gastropod, NPCID.Eyezor, NPCID.ScutlixRider, NPCID.SolarDrakomireRider);
            Add(new[] { Weapon(0f, -0.6f) }, NPCID.Nailhead);
            Add(new[] { Weapon(0f, -0.85f) }, NPCID.Everscream);
            Add(new[] { Weapon(0.4f, -0.6f), S(WeakVerb.Shatter, 0f, 0f, 20f, tier: 2) }, NPCID.IceGolem);

            // Armour: the back (only from behind), the head from Plantera.
            Add(new[] { Back(), Head() }, NPCID.PossessedArmor, NPCID.ArmoredSkeleton, NPCID.ArmoredViking,
                NPCID.BlueArmoredBones, NPCID.BlueArmoredBonesMace, NPCID.BlueArmoredBonesNoPants, NPCID.BlueArmoredBonesSword,
                NPCID.RustyArmoredBonesAxe, NPCID.RustyArmoredBonesFlail, NPCID.RustyArmoredBonesSword, NPCID.RustyArmoredBonesSwordNoArmor,
                NPCID.HellArmoredBones, NPCID.HellArmoredBonesMace, NPCID.HellArmoredBonesSpikeShield, NPCID.HellArmoredBonesSword);

            // Shells and cores: shatter.
            Add(new[] { S(WeakVerb.Shatter, 0f, -0.3f, 20f), Head(0.7f, 0f) }, NPCID.GiantTortoise, NPCID.IceTortoise);
            Add(new[] { Core() }, NPCID.EnchantedSword, NPCID.CrimsonAxe, NPCID.CursedHammer, NPCID.DeadlySphere, NPCID.SolarSolenian, NPCID.SolarSroller);

            // Mimics: the lid, only mid-leap.
            Add(new[] { S(WeakVerb.Interrupt, 0f, -0.5f, 20f, SpotWhen.Airborne) }, NPCID.Mimic, NPCID.IceMimic, NPCID.PresentMimic,
                NPCID.BigMimicCorruption, NPCID.BigMimicCrimson, NPCID.BigMimicHallow, NPCID.BigMimicJungle);

            // Chargers: the horn, the jaws.
            Add(new[] { S(WeakVerb.Interrupt, 0.8f, -0.5f, 16f) }, NPCID.Unicorn);
            Add(new[] { S(WeakVerb.Interrupt, 0f, 0f, 18f) }, NPCID.AngryTrapper);

            // Legs.
            Add(new[] { Legs() }, NPCID.BoneLee, NPCID.Butcher, NPCID.HeadlessHorseman, NPCID.Scutlix, NPCID.DesertBeast, NPCID.NebulaBeast, NPCID.SolarDrakomire);
            Add(new[] { S(WeakVerb.Cripple, 0f, 0f, 16f) }, NPCID.SolarCorite);
            Add(new[] { Legs(20f), Head(0.2f, -0.7f) }, NPCID.DD2OgreT2, NPCID.DD2OgreT3);

            // Glands: they rupture on their neighbours.
            Add(new[] { Gland(BuffID.Ichor) }, NPCID.IchorSticker);
            Add(new[] { Gland(BuffID.Frostburn, 0f) }, NPCID.IceElemental);
            Add(new[] { Gland(0, 0f) }, NPCID.MartianDrone, NPCID.StardustSpiderBig, NPCID.DD2LightningBugT3);
            Add(new[] { Gland(BuffID.OnFire, 0f) }, NPCID.DD2GoblinBomberT1, NPCID.DD2GoblinBomberT2, NPCID.DD2GoblinBomberT3);

            // Heads alone (Weak Point II).
            Add(new[] { Head() }, NPCID.Wraith, NPCID.Reaper, NPCID.Psycho);
            Add(new[] { Head(0.5f, -0.5f) }, NPCID.Lihzahrd, NPCID.LihzahrdCrawler);

            // --- WEAK POINT II's layered foes ---------------------------------------------------

            // The Paladin: the shield in front -- break it and the head shows behind it -- and the
            // arm that throws the hammer.
            Add(new[] { S(WeakVerb.Shatter, 0.7f, 0f, 20f), Head(0f, -0.7f, revealedBy: 0), S(WeakVerb.Disarm, -0.5f, -0.4f, 16f, tier: 2) }, NPCID.Paladin);

            // Event leaders.
            Add(new[] { S(WeakVerb.Disarm, 0.5f, -0.5f, 18f), S(WeakVerb.Shatter, 0f, 0f, 24f, tier: 2) }, NPCID.SantaNK1);
            Add(new[] { S(WeakVerb.Cripple, 0f, 0.6f, 20f), S(WeakVerb.Shatter, 0f, -0.3f, 20f, tier: 2) }, NPCID.MartianWalker);
            Add(new[] { S(WeakVerb.Interrupt, 0f, 0f, 24f, window: true) }, NPCID.IceQueen);
            Add(new[] { S(WeakVerb.Interrupt, 0.3f, -0.2f, 24f, window: true) }, NPCID.MourningWood);
            Add(new[] { S(WeakVerb.Interrupt, 0f, -0.3f, 22f, window: true), Head(0f, -0.7f) }, NPCID.Pumpking);
            Add(new[] { S(WeakVerb.Cripple, 0f, 0f, 18f) }, NPCID.PumpkingBlade);
            Add(new[] { S(WeakVerb.Shatter, 0f, 0f, 26f), S(WeakVerb.Expose, 0f, -0.3f, 18f) }, NPCID.MartianSaucerCore);

            // --- BOSSES (hand-picked; Interrupt on a boss cuts its volley, once every 20 s a part) --

            Add(new[] { S(WeakVerb.Interrupt, 0f, -0.75f, 20f, window: true), S(WeakVerb.Shatter, 0f, 0.1f, 24f) }, NPCID.KingSlime);
            Add(new[] { S(WeakVerb.Shatter, 0.6f, 0f, 24f) }, NPCID.EyeofCthulhu);
            Add(new[] { S(WeakVerb.Shatter, 0f, 0f, 30f) }, NPCID.BrainofCthulhu);
            Add(new[] { S(WeakVerb.Interrupt, -0.7f, 0.4f, 22f, window: true), Head(0.6f, -0.2f) }, NPCID.QueenBee);
            Add(new[] { S(WeakVerb.Shatter, 0f, 0f, 26f) }, NPCID.SkeletronHead);
            Add(new[] { S(WeakVerb.Cripple, 0f, 0f, 18f) }, NPCID.SkeletronHand);
            Add(new[] { S(WeakVerb.Interrupt, 0.35f, -0.75f, 20f, window: true), S(WeakVerb.Cripple, 0f, 0.7f, 22f) }, NPCID.Deerclops);
            Add(new[] { S(WeakVerb.Shatter, 0f, 0f, 30f) }, NPCID.WallofFlesh);
            Add(new[] { S(WeakVerb.Interrupt, 0f, 0f, 26f, window: true) }, NPCID.WallofFleshEye);
            Add(new[] { S(WeakVerb.Interrupt, 0f, -0.7f, 20f, window: true), S(WeakVerb.Shatter, 0f, 0.2f, 26f) }, NPCID.QueenSlimeBoss);
            Add(new[] { S(WeakVerb.Interrupt, 0.7f, 0f, 20f, window: true), S(WeakVerb.Shatter, -0.4f, 0f, 18f) }, NPCID.Retinazer, NPCID.Spazmatism);
            Add(new[] { S(WeakVerb.Cripple, 0f, 0f, 22f) }, NPCID.TheDestroyer);
            Add(new[] { S(WeakVerb.Interrupt, 0f, 0f, 18f, window: true) }, NPCID.TheDestroyerBody);
            Add(new[] { S(WeakVerb.Shatter, 0f, 0f, 26f) }, NPCID.SkeletronPrime);
            Add(new[] { S(WeakVerb.Interrupt, 0f, 0f, 20f, window: true) }, NPCID.PrimeCannon, NPCID.PrimeLaser);
            Add(new[] { S(WeakVerb.Cripple, 0f, 0f, 20f) }, NPCID.PrimeSaw, NPCID.PrimeVice);
            Add(new[] { S(WeakVerb.Interrupt, 0.65f, 0f, 24f, window: true), S(WeakVerb.Expose, -0.3f, 0f, 20f) }, NPCID.Plantera);
            Add(new[] { S(WeakVerb.Cripple, 0f, 0f, 18f) }, NPCID.PlanterasHook);
            Add(new[] { S(WeakVerb.Shatter, 0f, 0.1f, 30f) }, NPCID.Golem);
            Add(new[] { S(WeakVerb.Interrupt, 0f, -0.1f, 22f, window: true) }, NPCID.GolemHead, NPCID.GolemHeadFree);
            Add(new[] { S(WeakVerb.Cripple, 0f, 0f, 18f) }, NPCID.GolemFistLeft, NPCID.GolemFistRight);
            Add(new[] { S(WeakVerb.Interrupt, 0.2f, 0f, 26f, window: true), S(WeakVerb.Expose, 0.6f, -0.1f, 18f) }, NPCID.DukeFishron);
            Add(new[] { S(WeakVerb.Interrupt, 0f, -0.15f, 24f, window: true), Head(0f, -0.6f) }, NPCID.HallowBoss);
            Add(new[] { S(WeakVerb.Interrupt, 0.5f, 0.1f, 20f, window: true), Head(0f, -0.6f) }, NPCID.CultistBoss);
            Add(new[] { S(WeakVerb.Interrupt, 0f, -0.35f, 24f, window: true) }, NPCID.MoonLordHead);
            Add(new[] { S(WeakVerb.Interrupt, 0f, 0f, 22f, window: true) }, NPCID.MoonLordHand, NPCID.MoonLordFreeEye);
            Add(new[] { S(WeakVerb.Shatter, 0f, 0f, 30f), S(WeakVerb.Expose, 0f, -0.3f, 20f) }, NPCID.MoonLordCore);
            Add(new[] { S(WeakVerb.Interrupt, 0.8f, -0.2f, 24f, window: true) }, NPCID.DD2Betsy);

            foreach (int type in new[] { NPCID.EyeofCthulhu, NPCID.Retinazer, NPCID.Spazmatism, NPCID.Plantera, NPCID.DukeFishron })
            {
                facesTarget.Add(type);
            }

            // The Cultist's clones show nothing -- the real one is the one with points.
            noSpots.Add(NPCID.CultistBossClone);
            noSpots.Add(NPCID.TheDestroyerTail);
            noSpots.Add(NPCID.PlanterasTentacle);
            noSpots.Add(NPCID.MoonLordLeechBlob);

            foreach (int type in new[] { NPCID.TheDestroyerBody, NPCID.TheDestroyerTail, NPCID.PrimeCannon, NPCID.PrimeLaser,
                NPCID.PrimeSaw, NPCID.PrimeVice, NPCID.PlanterasHook, NPCID.GolemHead, NPCID.GolemHeadFree, NPCID.GolemFistLeft,
                NPCID.GolemFistRight, NPCID.MoonLordHead, NPCID.MoonLordHand, NPCID.MoonLordCore, NPCID.MoonLordFreeEye,
                NPCID.WallofFleshEye, NPCID.SkeletronHand, NPCID.MartianSaucerCore, NPCID.MartianSaucerCannon, NPCID.MartianSaucerTurret,
                NPCID.PumpkingBlade })
            {
                bossParts.Add(type);
            }
        }

        // Does this foe have any point that can ever be shot (the drawing and the key skip the rest)?
        public static bool HasAny(NPC npc) => For(npc).Length > 0;

        // A point's place in the world: the foe's centre plus the spot's fractions of its half-size,
        // turned the way it faces (or toward its target).
        public static Microsoft.Xna.Framework.Vector2 WorldPosition(NPC npc, in WeakSpot spot)
        {
            float halfW = npc.width * 0.5f;
            float halfH = npc.height * 0.5f;

            if (FacesTarget(npc) && npc.target >= 0 && npc.target < Main.maxPlayers && Main.player[npc.target].active)
            {
                Microsoft.Xna.Framework.Vector2 forward = Main.player[npc.target].Center - npc.Center;
                forward = forward.LengthSquared() < 1f ? Microsoft.Xna.Framework.Vector2.UnitX : Microsoft.Xna.Framework.Vector2.Normalize(forward);
                Microsoft.Xna.Framework.Vector2 down = new Microsoft.Xna.Framework.Vector2(-forward.Y, forward.X);
                float half = System.Math.Max(halfW, halfH);

                return npc.Center + forward * (spot.X * half) + down * (spot.Y * half);
            }

            int facing = npc.direction == 0 ? 1 : npc.direction;
            return npc.Center + new Microsoft.Xna.Framework.Vector2(spot.X * halfW * facing, spot.Y * halfH);
        }
    }
}
