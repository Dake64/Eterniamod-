using System.Collections.Generic;
using System.IO;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Bosses;

namespace Eternia.Content.NPCs.Bosses
{
    // ONE PROTOTYPE, FOUR BOSSES (D-070, 2026-12-18; docs/prototype01-forms.md). Prototype-01 takes
    // the shape of the class Soul of whoever wakes it -- it copies you -- and fights like that class:
    // its own body and phase 3 sheets, its own attacks and pattern, and whatever it draws over its
    // body (the Warrior's sword arm). What every form shares stays in PrototypeBoss: life, phases,
    // the core and its vent (the Gunslinger's window), the death and the loot.
    //
    // A form is a plain object the boss owns (one per NPC, made when the form is known). The boss
    // hands it the fight through a few hooks:
    //   * Sheet: the name its body sheets go by ("<Sheet>.png", "_Glow", "_Phase3", "_Phase3_Glow");
    //   * FillPool: the attacks it may pick, by phase -- its own (numbered from 0) and the shared
    //     core vent;
    //   * Act: one tick of one of its own attacks;
    //   * Update / Draw: its pose and what it draws over the body, every tick on every machine;
    //   * Send / Receive: what its attacks need every machine to agree on (a locked aim, a landing
    //     spot), travelling with the boss's own sync.
    //
    // Multiplayer (D-037): the server picks every attack and spawns every shot; the boss's action,
    // step and timer travel in its SendExtraAI, so every client runs the same attack the same way and
    // draws the same pose. A form never spawns a projectile on a client.
    public abstract class PrototypeForm
    {
        protected PrototypeForm(PrototypeBoss boss)
        {
            Boss = boss;
        }

        public PrototypeBoss Boss { get; }

        protected NPC NPC => Boss.NPC;

        // "Prototype01_Warrior": its sheets sit beside the boss's own in Content/NPCs/Bosses.
        public abstract string Sheet { get; }

        // The attacks it picks between, by phase: its own as FormAction(n), the shared ones as
        // PrototypeBoss.CoreVentAction.
        public abstract void FillPool(List<int> pool, int phase);

        // One tick of its own attack number n (FormAction(n) - PrototypeBoss.FormActionBase).
        public abstract void Act(int attack, Player player);

        // Where it waits between attacks and for how long (the boss's own spot when it returns false).
        public virtual bool Reposition(Player player, int phase, out Vector2 anchor, out float speed, out int hover)
        {
            anchor = Vector2.Zero;
            speed = 0f;
            hover = 0;
            return false;
        }

        // While true, it keeps facing the way it faces (a swing must not jump to the other hand
        // because the player crossed under it).
        public virtual bool HoldsFacing => false;

        // Every tick on every machine, after the boss's own AI (and while it dies): its pose.
        public virtual void Update()
        {
        }

        // The moment phase 3 begins, on every client (true when the form played its own breaking).
        public virtual bool BreakApart(Vector2 soul) => false;

        // Drawn over the body, after its lights and its core (the Warrior's sword arm, the Mage's
        // staff and tome). dying is how
        // far into its death it is (-1 while it lives).
        public virtual void Draw(SpriteBatch spriteBatch, Vector2 screenPos, Color tint, float opacity, int dying)
        {
        }

        // Its weapon's cutting line, for a strike in progress (PrototypeBladeStrike); false if it has none.
        public virtual bool Blade(out Vector2 from, out Vector2 to, out float width)
        {
            from = to = Vector2.Zero;
            width = 0f;
            return false;
        }

        // Its beam, for a beam in progress (PrototypeArcaneBeam: the Mage's): where it starts, which
        // way it points (world radians) and how far it reaches; false while it does not burn.
        public virtual bool Beam(out Vector2 from, out float angle, out float length)
        {
            from = Vector2.Zero;
            angle = 0f;
            length = 0f;
            return false;
        }

        public virtual void Send(BinaryWriter writer)
        {
        }

        public virtual void Receive(BinaryReader reader)
        {
        }

        public static int FormAction(int attack) => PrototypeBoss.FormActionBase + attack;

        // A line that warns where a blow will pass (harmless). Call it on the server only: the server
        // spawns it for everyone.
        protected void Warn(Vector2 from, float angle, float length, int ticks)
        {
            Projectile.NewProjectile(
                NPC.GetSource_FromAI(), from, Vector2.Zero,
                ModContent.ProjectileType<PrototypeWarningLine>(),
                0, ticks, Main.myPlayer, angle, length, Boss.Colour);
        }

        // The first solid ground under x, searched down from fromY (or a little under it if none).
        protected static float FindGround(float x, float fromY)
        {
            int i = (int)(x / 16f);
            int start = System.Math.Max(10, (int)(fromY / 16f));

            for (int j = start; j < start + 50 && j < Main.maxTilesY - 10; j++)
            {
                Tile tile = Framing.GetTileSafely(i, j);

                if (WorldGen.SolidTile(i, j) || (tile.HasTile && Main.tileSolidTop[tile.TileType]))
                {
                    return j * 16f;
                }
            }

            return fromY + 200f;
        }
    }
}
