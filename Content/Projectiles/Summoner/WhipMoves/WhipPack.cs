using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;

using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Summoner.WhipMoves
{
    // YOUR CREATURES, as a whip finds them (D-077, 2026-12-25): any minion of yours that is free to move -- a tamed
    // beast, a legionnaire, a drone, vanilla's own -- and not one stuck to your suit, or in pieces (a worm's body).
    // A creature travels as its identity, the same number on every client (its place in the list is not).
    public static class WhipPack
    {
        public static bool Able(Projectile creature, int owner)
        {
            if (!creature.active || creature.owner != owner || !creature.minion || creature.minionSlots <= 0f || creature.sentry)
            {
                return false;
            }

            if (creature.type >= ProjectileID.StardustDragon1 && creature.type <= ProjectileID.StardustDragon4)
            {
                return false;
            }

            return creature.ModProjectile is not DroneMinion drone || drone.DockTicks <= 0 && drone.RebootTicks <= 0;
        }

        // Those within this reach of a point, the nearest first, and no more than so many.
        public static void Near(int owner, Vector2 at, float reach, int most, List<Projectile> into)
        {
            into.Clear();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile creature = Main.projectile[i];

                if (!Able(creature, owner))
                {
                    continue;
                }

                float far = Vector2.DistanceSquared(creature.Center, at);

                if (far > reach * reach)
                {
                    continue;
                }

                int place = into.Count;

                while (place > 0 && Vector2.DistanceSquared(into[place - 1].Center, at) > far)
                {
                    place--;
                }

                into.Insert(place, creature);

                if (into.Count > most)
                {
                    into.RemoveAt(most);
                }
            }
        }

        // Whom they go for: the foe you marked, if it is near enough, or the nearest to that point.
        public static NPC Quarry(Player owner, Vector2 near, float reach)
        {
            if (owner.HasMinionAttackTargetNPC)
            {
                NPC marked = Main.npc[owner.MinionAttackTargetNPC];

                if (marked.CanBeChasedBy() && Vector2.Distance(marked.Center, near) < reach)
                {
                    return marked;
                }
            }

            return StaffSpell.NearestTo(near, reach);
        }

        public static Projectile Of(int owner, float identity)
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                if (Main.projectile[i].identity == (int)identity && Able(Main.projectile[i], owner))
                {
                    return Main.projectile[i];
                }
            }

            return null;
        }
    }
}
