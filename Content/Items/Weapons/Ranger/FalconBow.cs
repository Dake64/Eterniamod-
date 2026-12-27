using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.BowMoves;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Crafted from evil-biome ore. THE FALCON (D-077, 2026-12-24): every third arrow is one. It stoops on the
    // foe nearest your cursor, 30% harder, with 15% more crit, and then wheels over you with the others,
    // three at most; whistle (the right click) and they all stoop at once (Projectiles.Ranger.BowMoves.Falcon).
    //
    // Counted where the arrow is loosed (2026-10-02). The counter used to tick in
    // ModifyWeaponDamage, which the game also asks for every tooltip and every damage readout:
    // the rhythm drifted while you hovered the bow, and the third arrow was rarely the third.
    public class FalconBow : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(24f, 36f);
        public override Vector2 HeldMuzzle => new Vector2(32f, 36f);

        // Its own arrow (D-065); it keeps the arrow's effect: the ammo's arrow wears it.
        public override int Round => ModContent.ProjectileType<FalconArrow>();

        public const int Every = 3;
        public const float Bonus = 0.30f;
        public const int BonusCrit = 15;
        public const int Flock = 3;
        public const float WhistleShare = 0.9f;
        public const int WheelTicks = 900;
        private const float Reach = 620f;

        private int shotCounter;

        protected override float SecondUsePace => 0.8f;

        protected override bool SecondUse(Player player) => AnyWheeling(player);

        public override void SetDefaults()
        {
            SetBowDefaults(10, 24, ItemRarityID.Green, shootSpeed: 12f);
            Item.width = 52;
            Item.height = 74;
        }

        private static bool AnyWheeling(Player player)
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                if (Main.projectile[i].active && Main.projectile[i].owner == player.whoAmI && Main.projectile[i].ModProjectile is Falcon { Wheeling: true })
                {
                    return true;
                }
            }

            return false;
        }

        protected override bool Gesture(in StaffCast cast, int arrow)
        {
            Player player = cast.Player;
            NPC prey = StaffSpell.NearestTo(cast.Cursor(900f), Reach);

            if (cast.Right)
            {
                SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.7f, Pitch = 0.8f }, player.Center);

                for (int i = 0; i < Main.maxProjectiles && prey != null; i++)
                {
                    if (Main.projectile[i].active && Main.projectile[i].owner == player.whoAmI && Main.projectile[i].ModProjectile is Falcon { Wheeling: true } falcon)
                    {
                        falcon.Stoop(prey, (int)(cast.Damage * WhistleShare + 0.5f));
                    }
                }

                return true;
            }

            // (nobody to stoop on: an arrow, and the count waits)
            if (prey == null || ++shotCounter % Every != 0)
            {
                return false;
            }

            int place = StaffSpell.Count<Falcon>(player);

            if (place >= Flock && StaffSpell.Find<Falcon>(player) is Projectile oldest)
            {
                oldest.ai[1] = 2f;
                oldest.timeLeft = 50;
                oldest.netUpdate = true;
            }

            Projectile made = cast.Cast<Falcon>(cast.From, cast.Aim.RotatedBy(-0.5f * player.direction) * 11f, 1f + Bonus, prey.whoAmI + 1f, 0f, shotCounter / Every % Flock);

            if (made != null)
            {
                made.CritChance += BonusCrit;
            }

            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HuntersBranch>(1)
                .AddRecipeGroup("EterniaGoldBow", 1)
                .AddRecipeGroup("EterniaEvilBar", 5)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
