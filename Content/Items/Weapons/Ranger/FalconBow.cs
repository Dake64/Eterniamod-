using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Crafted from evil-biome ore. Every third arrow strikes 30% harder, with 15% more crit --
    // rewarding a steady firing rhythm.
    //
    // Counted where the arrow is loosed (2026-10-02). The counter used to tick in
    // ModifyWeaponDamage, which the game also asks for every tooltip and every damage readout:
    // the rhythm drifted while you hovered the bow, and the third arrow was rarely the third.
    public class FalconBow : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(20f, 22f);
        public override Vector2 HeldMuzzle => new Vector2(26f, 22f);

        // Its own arrow (D-065); it keeps the arrow's effect: the ammo's arrow wears it.
        public override int Round => ModContent.ProjectileType<FalconArrow>();

        public const int Every = 3;
        public const float Bonus = 0.30f;
        public const int BonusCrit = 15;

        private int shotCounter;

        public override void SetDefaults()
        {
            SetBowDefaults(10, 24, ItemRarityID.Green, shootSpeed: 12f);
            Item.width = 30;
            Item.height = 44;
        }

        public override void OnArrowSpawn(Projectile arrow, Player player, bool perfect)
        {
            if (++shotCounter % Every == 0)
            {
                arrow.damage = (int)(arrow.damage * (1f + Bonus));
                arrow.CritChance += BonusCrit;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaEvilBar", 8)
                .AddIngredient(ItemID.Wood, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
