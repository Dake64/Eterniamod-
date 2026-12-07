using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Taming;

namespace Eternia.Content.Globals
{
    // A shot a tamed creature fires (the Hornet's stingers; D-053). Vanilla's projectile does not
    // know who fired it, so it remembers its creature when it spawns, and its hits do what the
    // creature's own blow does (TamedCreatureMinion.CreatureStruck): the Hornet's poison -- which
    // in step 1 never landed, since a shooter strikes nothing with its body -- and experience
    // for the creature that shot it (step 2).
    //
    // OnSpawn runs where the shot is made, its owner's client: the only one that keeps a Stable.
    public class TamedShotGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        // The species and the Stable id of the creature that fired it; -1 = not a tamed shot.
        private int speciesIndex = -1;
        private int creatureId;

        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) =>
            entity.type == ProjectileID.HornetStinger;

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (source is EntitySource_Parent parent && parent.Entity is Projectile shooter &&
                shooter.ModProjectile is TamedCreatureMinion creature)
            {
                speciesIndex = creature.SpeciesIndex;
                creatureId = creature.CreatureId;
            }
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (speciesIndex >= 0)
            {
                TamedCreatureMinion.CreatureStruck(
                    projectile.owner, creatureId, TameSpeciesRegistry.Get(speciesIndex), target, damageDone);
            }
        }
    }
}
