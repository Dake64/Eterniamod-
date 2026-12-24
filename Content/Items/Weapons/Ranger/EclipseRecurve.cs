using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.Globals;
using Eternia.Content.Projectiles.Ranger.Bows;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Dropped during a Solar Eclipse. Its arrows pierce, and every enemy they pass through makes
    // the shot hit harder -- devastating in dense events.
    public class EclipseRecurve : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(20f, 28f);
        public override Vector2 HeldMuzzle => new Vector2(26f, 28f);

        // Its own arrow (D-065); it converts its ammo: its signature is its arrow.
        public override int Round => ModContent.ProjectileType<EclipseArrow>();

        public override bool ConvertsAmmo => true;

        public override void SetDefaults()
        {
            SetBowDefaults(145, 13, ItemRarityID.Yellow, shootSpeed: 14f);
            Item.width = 36;
            Item.height = 56;
        }

        public override void OnArrowSpawn(Projectile arrow, Player player, bool perfect)
        {
            if (arrow.penetrate != -1)
            {
                arrow.penetrate += 4;
            }
        }

        public override void ModifyArrowHit(
            Projectile arrow, NPC target, Player player, ref NPC.HitModifiers modifiers)
        {
            int pierced = arrow.GetGlobalProjectile<ArcherBowGlobalProjectile>().pierceHits;

            // +15% per enemy already pierced.
            modifiers.SourceDamage *= 1f + 0.15f * pierced;
        }
    }
}
