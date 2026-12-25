using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Globals
{
    // THE ELEMENT LEFT ON A FOE by the Elemental Sage Scepter (D-077, 2026-12-24): it stays a few seconds, and the
    // next element to strike uses it up in a reaction. The striker's client keeps it, for its own spells
    // and its own eyes; what comes of it is a projectile, and that one travels.
    public class ElementalReactionNPC : GlobalNPC
    {
        private int element = -1;
        private uint until;

        public override bool InstancePerEntity => true;

        private bool Marked => element >= 0 && Main.GameUpdateCount < until;

        // An element strikes: the other one it met there (and used up), or -1 -- and then it stays itself.
        public int Meets(int struck)
        {
            if (Marked && element != struck)
            {
                int with = element;
                element = -1;
                return with;
            }

            element = struck;
            until = Main.GameUpdateCount + ElementalSageScepter.MarkTicks;
            return -1;
        }

        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (Marked)
            {
                Vector2 at = npc.Top - new Vector2(0f, 16f + 2f * (float)System.Math.Sin(Main.GameUpdateCount * 0.08f));
                SpellArt.Sign(at, 7f, element, 1f);
            }
        }
    }
}
