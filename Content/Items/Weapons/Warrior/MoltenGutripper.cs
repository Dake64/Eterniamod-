using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior;
using Eternia.Content.Projectiles.Warrior.Moves;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Hell-tier bleed sword closing out pre-hardmode -- FORGED IN THE HAND (D-077, 2026-12-24;
    // Projectiles.Warrior.Moves.HeatedCut): a click cuts; held, it is raised and heats, red, orange and
    // white; let go white and it splits the ground (MoltenFissure: two eruptions, Hellfire). Past
    // that it cools: the timing hits, not the wait. The heavy hitter of the Warrior sword line.
    // tests/SwordDpsSourceSmokeTest.ps1 counts the clicks and letting go at the first tick of each heat.
    public class MoltenGutripper : ModItem, IBleedWeapon, IHeldMoves
    {
        // Signature bleed chance (percent); tuned further by Bleed affinity.
        public int BleedChance => 16;

        public Color SlashColor => new Color(240, 95, 35);

        public float SlashScale => 1.4f;

        public SlashStyle Style => SlashStyle.Ember;

        public enum Glow { Red, Orange, White, Cooled }

        // Ticks held to each heat (under HeatFrom it was only a click), and what the blow is worth then.
        public const int HeatFrom = 8;
        public const int OrangeAt = 20;
        public const int WhiteAt = 45;
        public const int ColdAt = 75;
        public const float RedDamage = 1.1f;
        public const float OrangeDamage = 1.8f;
        public const float WhiteDamage = 3.6f;
        public const float CooledDamage = 1.6f;

        // What the fissure adds to a white blow, of the blade's damage: two eruptions.
        public const float FissureShare = 0.25f;

        public static Glow GlowAt(int heat) => heat >= ColdAt ? Glow.Cooled : heat >= WhiteAt ? Glow.White : heat >= OrangeAt ? Glow.Orange : Glow.Red;

        public static float HeatDamage(int heat) => GlowAt(heat) switch
        {
            Glow.Red => RedDamage,
            Glow.Orange => OrangeDamage,
            Glow.White => WhiteDamage,
            _ => CooledDamage,
        };

        public Color SwingColor => new Color(255, 120, 40);

        private bool up;

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right)
        {
            HeldMove.Spawn<HeatedCut>(player, item, aim, damage, knockback, up ? 1f : 0f);
            up = !up;
        }

        // A white blow splits the ground under its point (the owner's client).
        public static void Split(Player player, Projectile move, Vector2 point)
        {
            Vector2 ground = MoltenFissureGround(point);
            int fissureDamage = System.Math.Max(1, (int)(move.damage * FissureShare));
            Projectile.NewProjectile(move.GetSource_FromThis(), ground - new Vector2(0f, 20f), Vector2.Zero,
                ModContent.ProjectileType<MoltenFissure>(), fissureDamage, 2f, player.whoAmI);
        }

        // The ground under the point (the top of the first solid tile within ten tiles down), or the
        // point itself when the blow lands on nothing.
        private static Vector2 MoltenFissureGround(Vector2 point)
        {
            Point tile = point.ToTileCoordinates();

            for (int i = 0; i < 10; i++)
            {
                int y = tile.Y + i;

                if (WorldGen.InWorld(tile.X, y) && WorldGen.SolidTile(tile.X, y))
                {
                    return new Vector2(point.X, y * 16f);
                }
            }

            return point;
        }

        public override void SetDefaults()
        {
            Item.width = 80;
            Item.height = 80;
            Item.damage = 25;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 5f;
            Item.value = Item.buyPrice(silver: 200);
            Item.rare = ItemRarityID.Orange;
            Item.autoReuse = true;

            // its swing is its shot (HeldSwing), which plays the sound and hits
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.UseSound = null;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HuntersWarblade>(1)
                .AddIngredient(ItemID.FieryGreatsword, 1)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
