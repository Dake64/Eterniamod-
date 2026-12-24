using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Eternia.Content.Projectiles.Ranger.Bows;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Sold by the Merchant after the Eye of Cthulhu (ArcherObtentionGlobalNPC). A longbow that
    // rewards distance -- your introduction to positioning: from 15 tiles away its arrows hit
    // harder, up to 20% at 40.
    public class WoodlandLongbow : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(14f, 24f);
        public override Vector2 HeldMuzzle => new Vector2(18f, 24f);

        // Its own arrow (D-065); it keeps the arrow's effect: the ammo's arrow wears it.
        public override int Round => ModContent.ProjectileType<WoodlandArrow>();

        public const float FarBonus = 0.20f;

        public override void SetDefaults()
        {
            SetBowDefaults(9, 24, ItemRarityID.Blue, shootSpeed: 12f, knockBack: 3f);
            Item.width = 24;
            Item.height = 48;
        }

        // Extra damage against distant enemies (available to any wielder, not just a Perfect Shot).
        public override void ModifyArrowHit(
            Projectile arrow, NPC target, Player player, ref NPC.HitModifiers modifiers)
        {
            float blocks = Vector2.Distance(player.Center, target.Center) / 16f;

            if (blocks > 15f)
            {
                float bonus = MathHelper.Clamp((blocks - 15f) / 25f, 0f, 1f) * FarBonus;
                modifiers.SourceDamage *= 1f + bonus;
            }
        }
    }
}
