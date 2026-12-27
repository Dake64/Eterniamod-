using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.NPCs.Mythic;

namespace Eternia.Content.Taming
{
    // One creature the Beast Tamer can tame (D-053, docs/beast-tamer-taming.md). What you tame
    // is what you get: the tamed creature is drawn with the game's own sprite of the very NPC you
    // subdued (TextureAssets.Npc at runtime; no Re-Logic art enters the repo) and moves the way
    // its family does. Plain data: the registry lists them all.
    public class TameSpecies
    {
        // The save key. NEVER rename one: a saved Stable refers to its creatures by this id.
        public string Id;

        public string DisplayName;

        // The wild NPC types that can be subdued as this species.
        public int[] SourceNPCs;

        // When set, every tame of this species looks like this NPC (a Wall Creeper caught on a
        // wall is drawn as the walking one). 0 = it looks like the very NPC you tamed.
        public int LookOverride;

        public TameFamily Family;
        public TameDiet Diet;

        // Minion slots, by its size: SummonSize (0.5 small, 1 normal, 2 large, 3 huge).
        public float Slots = 1f;

        // Before quality and level (D-053 section 8; the balance step fixes the numbers).
        public int BaseDamage;
        public float Knockback = 2f;

        // Normal meals that fill the taming bar; a perfect meal fills it alone.
        public int FoodNeeded = 2;

        // Hardmode mythic creatures (step 5): only the Beast Tamer can tame them.
        public bool TamerOnly;

        // Its ceiling for its stage (D-053 rule 5): a bat never hits like a griffin, so the world
        // moving on means taming what is new. The creatures from before the Wall stop at 10.
        public int MaxLevel = 10;

        // Top speed (a walker's run speed) and, for flyers, how heavily it turns.
        public float Speed = 9f;
        public float Inertia = 12f;

        // A walker that only moves by hopping (slimes).
        public bool Hops;

        // The move cycle in the vanilla sheet: first frame, how many, ticks per frame. A walker
        // at rest shows IdleFrame (-1 = keep cycling) and, in the air, AirFrame (-1 = cycle).
        public int AnimStart;
        public int AnimFrames = 1;
        public int AnimTicks = 6;
        public int IdleFrame = -1;
        public int AirFrame = -1;

        public TameRotation Rotation = TameRotation.Upright;

        // Slimes: the sheet is grey and the game tints it with the slime's own colour.
        public bool Translucent;

        // A vanilla debuff its hits apply (0 = none), and the mod's chill (Ice Bat).
        public int HitBuff;
        public int HitBuffTicks;
        public bool Chills;

        // The PRIMAL FORM's colour (step 4): its glowing outline, the tint and the aura. A slime
        // glows in its own colour instead (the sample's, as it is drawn).
        public Color AuraColor = new Color(255, 150, 40);

        // --- Hardmode (step 5) ---

        // A creature that SHOOTS as it fights, whatever its family (the Manticore's spikes, the
        // Hydra's venom, the Star Dragon's breath; the Hornet is a Shooter and keeps its own
        // stingers). 0 = it only bites. A shot carries ShotDamage of the creature's damage.
        public int Shot;
        public int ShotTicks = 60;
        public float ShotSpeed = 11f;
        public float ShotDamage = 0.5f;

        // A lobbed shot (the Hydra's venom falls): this much is added upward to its aim.
        public float ShotLift;

        // In its PRIMAL FORM a shooting creature fires a fan of PrimalShots across PrimalSpread
        // radians (a full turn or more = a ring all round it), every PrimalShotTicks -- each shot a
        // plain one (ShotDamage of its damage; step 9).
        public int PrimalShots = 1;
        public float PrimalSpread;
        public int PrimalShotTicks = 40;

        // The Griffin: its PRIMAL swoop ends in a SKYFALL, a shockwave where it strikes.
        public bool Skyfall;

        // The Phoenix: the first blow that would make it faint, each time it is called, burns it
        // up and it is REBORN with part of its life instead (TamingRules.RebornLife).
        public bool Reborn;

        // The great beasts of the mod (D-090) have two sheets of their own: the SMALL one follows you, and in its PRIMAL
        // FORM the creature is the wild one again, whole (null: a vanilla creature, that only grows and glows).
        public BeastSheet Small;
        public BeastSheet Wild;

        public bool IsSource(int npcType)
        {
            foreach (int source in SourceNPCs)
            {
                if (source == npcType)
                {
                    return true;
                }
            }

            return false;
        }

        // The NPC a fresh tame of this creature will look like: its own netID (a green slime
        // stays green), unless the species forces one look.
        public int LookFor(NPC npc) => LookOverride != 0 ? LookOverride : npc.netID;

        public int DefaultLook => LookOverride != 0 ? LookOverride : SourceNPCs[0];
    }
}
