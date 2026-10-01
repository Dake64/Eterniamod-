using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Buffs;
using Eternia.Content.Progression;

namespace Eternia.Content.Globals
{
    // What the Elementalist's Water does to an NPC's movement (Ice's, until Ice became Water on
    // 2026-10-01), carried by the Elemental buffs.
    //
    // The slow takes away a share of each tick's movement AFTER the AI chose it (position, not
    // velocity): an AI that accelerates toward its top speed keeps doing so, it just covers less
    // ground -- scaling velocity instead compounds on accelerating walkers and all but stops
    // them. Frozen takes away all of it (lesser foes only; a boss is chilled instead). The AI
    // itself keeps running: a frozen caster still casts.
    public class ElementalStatusGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public bool Chilled;
        public bool DeepChilled;
        public bool Frozen;

        public override void ResetEffects(NPC npc)
        {
            Chilled = false;
            DeepChilled = false;
            Frozen = false;
        }

        public override void PostAI(NPC npc)
        {
            float slow = SlowOf(npc);

            if (slow > 0f)
            {
                npc.position -= npc.velocity * slow;
            }
        }

        // The share of its movement the NPC loses this tick.
        public float SlowOf(NPC npc)
        {
            if (Frozen && !npc.boss)
            {
                return 1f;
            }

            if (DeepChilled)
            {
                return npc.boss ? ElementalAttunement.BossDeepChillSlow : ElementalAttunement.DeepChillSlow;
            }

            if (Chilled)
            {
                return npc.boss ? ElementalAttunement.BossChillSlow : ElementalAttunement.ChillSlow;
            }

            return 0f;
        }

        // The cold shows: a blue tint, and ice when frozen.
        public override void DrawEffects(NPC npc, ref Color drawColor)
        {
            if (Frozen && !npc.boss)
            {
                drawColor = Color.Lerp(drawColor, new Color(170, 230, 255), 0.6f);

                if (Main.rand.NextBool(6))
                {
                    Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Ice);
                    d.noGravity = true;
                    d.velocity *= 0.2f;
                }
            }
            else if (Chilled || DeepChilled)
            {
                drawColor = Color.Lerp(drawColor, new Color(150, 210, 255), DeepChilled ? 0.35f : 0.2f);

                if (Main.rand.NextBool(12))
                {
                    Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.IceTorch);
                    d.noGravity = true;
                    d.velocity *= 0.3f;
                }
            }
        }

        // Apply the Water's cold on a hit: the chill (deep with Undertow), the freeze on a proc.
        // Frozen is for lesser foes; a boss hit by a freeze is chilled deep instead.
        public static void Chill(NPC target, bool deep, int ticks)
        {
            target.AddBuff(deep ? ModContent.BuffType<ElementalDeepChill>() : ModContent.BuffType<ElementalChill>(), ticks);
        }

        public static void Freeze(NPC target, int ticks)
        {
            if (target.boss)
            {
                target.AddBuff(ModContent.BuffType<ElementalDeepChill>(), ticks * 2);
                return;
            }

            target.AddBuff(ModContent.BuffType<ElementalFrozen>(), ticks);
        }
    }
}
