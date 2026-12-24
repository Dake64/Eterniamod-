using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Dropped by Duke Fishron. Each arrow looses a spectral dragon that streaks straight ahead,
    // striking every foe in its path once for 60% of the arrow -- lines of enemies feel it most.
    // (Until 2026-10-02 the dragon struck a boss again every 10 ticks while it crossed it: twice
    // on anything wide.)
    public class DragonboneBow : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(18f, 30f);
        public override Vector2 HeldMuzzle => new Vector2(22f, 30f);

        // Its own arrow (D-065); it converts its ammo: its signature is its arrow.
        public override int Round => ModContent.ProjectileType<DragonboneArrow>();

        public override bool ConvertsAmmo => true;

        public const float DragonShare = 0.6f;

        public override void SetDefaults()
        {
            SetBowDefaults(107, 15, ItemRarityID.Yellow, shootSpeed: 14f, knockBack: 3.5f);
            Item.width = 34;
            Item.height = 60;
        }

        public override void OnArrowSpawn(Projectile arrow, Player player, bool perfect)
        {
            if (player.whoAmI != Main.myPlayer)
            {
                return;
            }

            Projectile.NewProjectile(
                player.GetSource_ItemUse(player.HeldItem),
                arrow.Center,
                arrow.velocity,
                ModContent.ProjectileType<SpectralDragon>(),
                (int)(arrow.damage * DragonShare),
                arrow.knockBack,
                player.whoAmI);
        }
    }
}
