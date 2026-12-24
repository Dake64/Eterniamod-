using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Gold tier -- BALANCED all-rounder. Solid damage and a dependable bleed chance
    // with no glaring weakness; the default pick when you do not want to commit to a
    // fast bleeder or a heavy hitter.
    public class HuntersWarblade : ModItem, IBleedWeapon, IHeldSwing
    {
        // ---- the held swing (D-069): it swings by hand (HeldSwing), down, up, then the FINISHER,
        // GUT HOOK, three claw marks that drag the prey back.
        // What the combo adds is counted in tests/SwordDpsSourceSmokeTest.ps1 (FinisherDamage,
        // FinisherTime, FinisherExtra).
        public float FinisherDamage => 1.3f;

        public float FinisherTime => 1.4f;

        // What the finisher's own strike adds to ONE foe, as a share of the blade's damage.
        public const float FinisherExtra = 0.35f;

        public Color SwingColor => new Color(215, 60, 60);

        public void Finisher(Player player, Projectile swing, Vector2 point, int damage) =>
            HeldFinisher.Spawn<GutHook>(player, swing, point, (int)(damage * FinisherExtra + 0.5f));

        // Signature bleed chance (percent); tuned further by Bleed affinity.
        public int BleedChance => 14;

        public Color SlashColor => new Color(195, 45, 55);

        public float SlashScale => 1.0f;

        public SlashStyle Style => SlashStyle.Lunge;

        public override void SetDefaults()
        {
            // the sprite's own frame: a held swing (HeldSwing) reaches as far as the blade is drawn
            Item.width = 52;
            Item.height = 52;
            Item.damage = 15;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 21;
            Item.useAnimation = 21;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4f;
            Item.value = Item.buyPrice(silver: 55);
            Item.rare = ItemRarityID.Blue;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaGold", 12)
                .AddIngredient(ItemID.Wood, 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
