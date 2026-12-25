using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Projectiles.Ranger.BowMoves;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Dropped by Duke Fishron. Each arrow looses a spectral dragon that streaks straight ahead,
    // striking every foe in its path once for 60% of the arrow -- lines of enemies feel it most.
    // (Until 2026-10-02 the dragon struck a boss again every 10 ticks while it crossed it: twice
    // on anything wide.) THE COIL (D-077, 2026-12-24): held drawn until the bones creak, the shot is two dragons
    // wound round it, across the screen and through its walls (Projectiles.Ranger.BowMoves.CoiledDragon).
    public class DragonboneBow : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(26f, 38f);
        public override Vector2 HeldMuzzle => new Vector2(34f, 38f);

        // Its own arrow (D-065); it converts its ammo: its signature is its arrow.
        public override int Round => ModContent.ProjectileType<DragonboneArrow>();

        public override bool ConvertsAmmo => true;

        public const float DragonShare = 0.6f;
        public const float DrawUses = 3f;
        public const float CoilShare = 2.8f;
        public const float CoilSpeed = 15f;
        public const float CoilWide = 58f;
        public const int CoilTicks = 100;

        public override int HeldFrame(Player player) => BowDraw.Frame<DragonDraw>(player, Main.itemAnimations[Type]?.FrameCount ?? 1);

        public override void SetDefaults()
        {
            SetBowDefaults(107, 15, ItemRarityID.Yellow, shootSpeed: 14f, knockBack: 3.5f);
            Item.width = 66;
            Item.height = 76;
            Item.channel = true;
            Item.UseSound = null;
        }

        protected override bool Gesture(in StaffCast cast, int arrow)
        {
            BowDraw.Begin<DragonDraw>(cast, arrow);
            return true;
        }
    }
}
