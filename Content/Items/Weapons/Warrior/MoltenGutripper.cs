using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Warrior;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Hell-tier bleed sword closing out pre-hardmode: the heavy hitter. Slow, big
    // per-hit damage plus a strong bleed -- the finisher of the Warrior sword line.
    //
    // SWUNG BY HAND (D-069, 2026-12-16, the first of the redrawn arsenal): down, up, and an
    // overhead FINISHER that splits the ground where it lands (MoltenFissure: two eruptions of
    // a quarter of the blade's damage each, Hellfire). The finisher is 40% harder and 40% slower;
    // what the combo adds is counted in tests/SwordDpsSourceSmokeTest.ps1 (FinisherDamage,
    // FinisherTime, FinisherExtra).
    public class MoltenGutripper : ModItem, IBleedWeapon, IHeldSwing
    {
        // Signature bleed chance (percent); tuned further by Bleed affinity.
        public int BleedChance => 16;

        public Color SlashColor => new Color(240, 95, 35);

        public float SlashScale => 1.4f;

        public SlashStyle Style => SlashStyle.Ember;

        public float FinisherDamage => 1.4f;

        public float FinisherTime => 1.4f;

        // What the fissure adds to the finisher, as a share of the blade's damage: two eruptions.
        public const float FinisherExtra = 0.5f;

        public const float FissureShare = FinisherExtra / 2f;

        public Color SwingColor => new Color(255, 120, 40);

        public void Finisher(Player player, Projectile swing, Vector2 point, int damage)
        {
            Vector2 ground = MoltenFissureGround(point);
            int fissureDamage = System.Math.Max(1, (int)(damage * FissureShare));
            Projectile.NewProjectile(swing.GetSource_FromThis(), ground - new Vector2(0f, 20f), Vector2.Zero,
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
                .AddIngredient(ItemID.HellstoneBar, 12)
                .AddIngredient(ItemID.Wood, 5)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
