using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.Globals;
using Eternia.Content.Projectiles.Ranger.Bows;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Dropped by Ice Mimics. Chills everything it hits; a Perfect Shot briefly freezes normal
    // enemies solid -- superb battlefield control.
    public class Frostpiercer : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(18f, 26f);
        public override Vector2 HeldMuzzle => new Vector2(22f, 26f);

        // Its own arrow (D-065); it converts its ammo: its signature is its arrow.
        public override int Round => ModContent.ProjectileType<RimeArrow>();

        public override bool ConvertsAmmo => true;

        public override void SetDefaults()
        {
            SetBowDefaults(32, 16, ItemRarityID.Pink, shootSpeed: 13f);
            Item.width = 28;
            Item.height = 52;
        }

        public override void OnArrowHit(
            Projectile arrow, NPC target, Player player,
            bool perfect, NPC.HitInfo hit, int damageDone)
        {
            // The mod's own cold (ElementalStatusGlobalNPC): the chill takes 40% of a foe's
            // movement (bosses 15%), the freeze all of it. Until 2026-12-06 they were vanilla's
            // Chilled and Frozen, PLAYER debuffs that did nothing to a foe.
            ElementalStatusGlobalNPC.Chill(target, deep: false, 180);
            target.AddBuff(BuffID.Frostburn, 240);

            // Perfect Shot: freeze a non-boss enemy in place for a moment.
            if (perfect && !target.boss)
            {
                ElementalStatusGlobalNPC.Freeze(target, 90);
            }
        }
    }
}
