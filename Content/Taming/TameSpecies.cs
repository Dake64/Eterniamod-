using Microsoft.Xna.Framework;

using Terraria;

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

        // Minion slots: 0.5 small, 1 normal, 2 large.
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
