using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // The Archer's ultimate weapon. Every third Perfect Shot looses a Constellation Arrow: it
    // strikes every foe in its path once, ignores half their defense, hits up to twice as hard the
    // farther it flies and bursts on impact. The absolute mastery of precision and distance.
    // (Placeholder obtention: crafted from Luminite until the Eternia final boss exists.)
    //
    // It loosed one on EVERY Perfect Shot when a Perfect Shot came once a full bar, and the arrow
    // struck a boss again every 8 ticks while it passed through it. Since 2026-10-02 every arrow
    // inside the Hawk's Eye is a Perfect Shot: one in three, and one strike a foe.
    public class EternalHorizon : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(20f, 32f);
        public override Vector2 HeldMuzzle => new Vector2(26f, 32f);

        // Its own arrow (D-065); it converts its ammo: its signature is its arrow.
        public override int Round => ModContent.ProjectileType<EternityArrow>();

        public override bool ConvertsAmmo => true;

        public const int ConstellationEvery = 3;

        private int perfectShots;

        public override void SetDefaults()
        {
            SetBowDefaults(147, 14, ItemRarityID.Red, shootSpeed: 16f, knockBack: 4f);
            Item.width = 38;
            Item.height = 64;
        }

        public override void OnArrowSpawn(Projectile arrow, Player player, bool perfect)
        {
            if (!perfect || player.whoAmI != Main.myPlayer || ++perfectShots % ConstellationEvery != 0)
            {
                return;
            }

            Projectile.NewProjectile(
                player.GetSource_ItemUse(player.HeldItem),
                arrow.Center,
                arrow.velocity,
                ModContent.ProjectileType<ConstellationArrow>(),
                arrow.damage,
                arrow.knockBack,
                player.whoAmI);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 16)
                .AddIngredient(ItemID.FragmentSolar, 10)
                .AddIngredient(ItemID.FragmentStardust, 10)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
