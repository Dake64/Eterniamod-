using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Eternia.Content.Projectiles.Ranger.Bows;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Found in Sky Island chests (see ArcherChestLoot). Its arrows punch through one enemy and
    // keep accelerating as they fly -- deadly against lined-up foes.
    public class WindWhisper : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(20f, 22f);
        public override Vector2 HeldMuzzle => new Vector2(24f, 22f);

        // Its own arrow (D-065); it keeps the arrow's effect: the ammo's arrow wears it.
        public override int Round => ModContent.ProjectileType<WhisperArrow>();

        public override void SetDefaults()
        {
            SetBowDefaults(9, 20, ItemRarityID.Green, shootSpeed: 12f);
            Item.width = 28;
            Item.height = 44;
        }

        public override void OnArrowSpawn(Projectile arrow, Player player, bool perfect)
        {
            if (arrow.penetrate != -1)
            {
                arrow.penetrate += 1;
            }
        }

        public override void UpdateArrow(Projectile arrow, Player player)
        {
            // Accelerate up to ~1.8x launch speed.
            if (arrow.velocity.Length() < 26f)
            {
                arrow.velocity *= 1.03f;
            }
        }
    }
}
