using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Projectiles.Ranger.BowMoves;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Sold by the Merchant after the Eye of Cthulhu (ArcherObtentionGlobalNPC). A longbow that rewards
    // distance: from 15 tiles away its arrows hit harder, up to 20% at 40. THE HIGH SHOT (D-077,
    // 2026-12-24): the right click sends an arrow up through the leaves, and it comes down on the cursor
    // over whatever wall or roof is between (SkyArrow).
    public class WoodlandLongbow : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(24f, 34f);
        public override Vector2 HeldMuzzle => new Vector2(32f, 34f);

        // Its own arrow (D-065); it keeps the arrow's effect: the ammo's arrow wears it.
        public override int Round => ModContent.ProjectileType<WoodlandArrow>();

        public const float FarBonus = 0.20f;
        public const float HighShare = 1.4f;

        public override bool SecondShoots => true;

        protected override bool SecondUse(Player player) => true;

        public override void SetDefaults()
        {
            SetBowDefaults(9, 24, ItemRarityID.Blue, shootSpeed: 12f, knockBack: 3f);
            Item.width = 48;
            Item.height = 70;
        }

        protected override bool Gesture(in StaffCast cast, int arrow)
        {
            if (!cast.Right)
            {
                return false;
            }

            Vector2 at = cast.Cursor(1000f);
            cast.Cast<SkyArrow>(cast.From, new Vector2(cast.Player.direction * 3f, -24f), HighShare, at.X, at.Y);
            return true;
        }

        // From 15 tiles nothing, from 40 the whole bonus (for any wielder, not just a Perfect Shot).
        public static float FarScale(Player player, NPC target)
        {
            float blocks = Vector2.Distance(player.Center, target.Center) / 16f;
            return 1f + MathHelper.Clamp((blocks - 15f) / 25f, 0f, 1f) * FarBonus;
        }

        public override void ModifyArrowHit(
            Projectile arrow, NPC target, Player player, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= FarScale(player, target);
        }
    }
}
