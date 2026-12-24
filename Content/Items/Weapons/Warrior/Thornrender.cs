using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Queen Bee tier -- the bleed SPECIALIST. Moderate-slow swings but the highest
    // bleed chance of the pre-hardmode arsenal, built to keep the wound open on a
    // single target. Gated behind Queen Bee via her Bee Wax.
    public class Thornrender : ModItem, IBleedWeapon, IHeldSwing
    {
        // ---- the held swing (D-069): it swings by hand (HeldSwing), down, up, then the FINISHER,
        // BRIAR LINE, thorns bursting from the ground ahead.
        // What the combo adds is counted in tests/SwordDpsSourceSmokeTest.ps1 (FinisherDamage,
        // FinisherTime, FinisherExtra).
        public float FinisherDamage => 1.3f;

        public float FinisherTime => 1.4f;

        // What the finisher's own strike adds to ONE foe, as a share of the blade's damage.
        public const float FinisherExtra = 0.4f;

        public Color SwingColor => new Color(150, 210, 80);

        public void Finisher(Player player, Projectile swing, Vector2 point, int damage) =>
            HeldFinisher.Spawn<BriarLine>(player, swing, point, (int)(damage * FinisherExtra + 0.5f));

        // Signature bleed chance (percent); tuned further by Bleed affinity.
        public int BleedChance => 20;

        public Color SlashColor => new Color(150, 95, 45);

        public float SlashScale => 1.05f;

        public SlashStyle Style => SlashStyle.Seeding;

        public override void SetDefaults()
        {
            // the sprite's own frame: a held swing (HeldSwing) reaches as far as the blade is drawn
            Item.width = 68;
            Item.height = 68;
            Item.damage = 24;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 23;
            Item.useAnimation = 23;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 3f;
            Item.value = Item.buyPrice(silver: 110);
            Item.rare = ItemRarityID.Blue;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.BeeWax, 12)
                .AddIngredient(ItemID.Stinger, 8)
                .AddIngredient(ItemID.JungleSpores, 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
