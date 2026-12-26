using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.BowMoves;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // The Archer's ultimate weapon. Every third Perfect Shot looses a Constellation Arrow: it
    // strikes every foe in its path once, ignores half their defense, hits up to twice as hard the
    // farther it flies and bursts on impact. THE ONE SHOT (D-077, 2026-12-24): held drawn the bow grows out of
    // itself in light, and whole, it cuts the sky from side to side (Projectiles.Ranger.BowMoves.HorizonCut).
    // (Placeholder obtention: crafted from Luminite until the Eternia final boss exists.)
    //
    // It loosed one on EVERY Perfect Shot when a Perfect Shot came once a full bar, and the arrow
    // struck a boss again every 8 ticks while it passed through it. Since 2026-10-02 every arrow
    // inside the Hawk's Eye is a Perfect Shot: one in three, and one strike a foe.
    public class EternalHorizon : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(28f, 40f);
        public override Vector2 HeldMuzzle => new Vector2(36f, 40f);

        // Its own arrow (D-065); it converts its ammo: its signature is its arrow.
        public override int Round => ModContent.ProjectileType<EternityArrow>();

        public override bool ConvertsAmmo => true;

        public const int ConstellationEvery = 3;
        public const float DrawUses = 6f;
        public const float HeldGrowth = 0.95f;
        public const float CutShare = 10f;
        public const float CutReach = 1500f;
        public const float CutWide = 46f;

        private int perfectShots;

        public override int HeldFrame(Player player) => BowDraw.Frame<HorizonDraw>(player, Main.itemAnimations[Type]?.FrameCount ?? 1);

        public override void SetDefaults()
        {
            SetBowDefaults(147, 14, ItemRarityID.Red, shootSpeed: 16f, knockBack: 4f);
            Item.width = 68;
            Item.height = 82;
            Item.channel = true;
            Item.UseSound = null;
        }

        protected override bool Gesture(in StaffCast cast, int arrow)
        {
            BowDraw.Begin<HorizonDraw>(cast, arrow);
            return true;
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
                .AddIngredient<CelestialHorizon>(1)
                .AddIngredient(ItemID.LunarBar, 12)
                .AddIngredient(ItemID.FragmentSolar, 8)
                .AddIngredient(ItemID.FragmentStardust, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
