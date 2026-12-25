using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Globals;
using Eternia.Content.Projectiles.Ranger.BowMoves;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Dropped by Ice Mimics. Chills everything it hits; a Perfect Shot briefly freezes normal
    // enemies solid. THE BLOCK (D-077, 2026-12-24): the ice climbs a foe with each arrow, the fourth closes it in a
    // block, and the one after breaks it on them and on everybody round
    // (Projectiles.Ranger.BowMoves.IceBlock).
    public class Frostpiercer : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(26f, 34f);
        public override Vector2 HeldMuzzle => new Vector2(34f, 34f);

        // Its own arrow (D-065); it converts its ammo: its signature is its arrow.
        public override int Round => ModContent.ProjectileType<RimeArrow>();

        public override bool ConvertsAmmo => true;

        public const int IceArrows = 4;
        public const int IceTicks = 270;
        public const int FreezeTicks = 90;
        public const float BreakShare = 1f;
        public const int Shards = 8;
        public const float ShardShare = 0.45f;

        public override void SetDefaults()
        {
            SetBowDefaults(26, 16, ItemRarityID.Pink, shootSpeed: 13f);
            Item.width = 54;
            Item.height = 70;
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

            if (player.whoAmI != Main.myPlayer)
            {
                return;
            }

            if (StuckSpell.In<IceBlock>(player, target) is not IceBlock block)
            {
                StuckSpell.Stick<IceBlock>(arrow, target);
            }
            else if (block.Whole)
            {
                block.Shatter(arrow.damage);
            }
            else
            {
                block.Climb(target);
            }
        }
    }
}
