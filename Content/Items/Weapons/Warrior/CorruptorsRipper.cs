using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Corruption / Crimson (Eater of Worlds / Brain of Cthulhu) tier -- FAST
    // identity. A jagged evil blade: modest damage, quick swings and a high Bleed
    // chance. Crafts from either world-evil's bar + scale so both worlds get it.
    public class CorruptorsRipper : ModItem, IBleedWeapon, IHeldSwing
    {
        // ---- the held swing (D-069): it swings by hand (HeldSwing), down, up, then the FINISHER,
        // CURSED MAW, three jets of cursed fire in a fan.
        // What the combo adds is counted in tests/SwordDpsSourceSmokeTest.ps1 (FinisherDamage,
        // FinisherTime, FinisherExtra).
        public float FinisherDamage => 1.3f;

        public float FinisherTime => 1.4f;

        // What the finisher's own strike adds to ONE foe, as a share of the blade's damage.
        public const float FinisherExtra = 0.35f;

        public Color SwingColor => new Color(175, 255, 90);

        public void Finisher(Player player, Projectile swing, Vector2 point, int damage) =>
            HeldFinisher.Spawn<CursedMaw>(player, swing, point, (int)(damage * FinisherExtra + 0.5f));

        public int BleedChance => 22;

        public Color SlashColor => new Color(175, 55, 120);

        public float SlashScale => 0.9f;

        public SlashStyle Style => SlashStyle.Serpent;

        public override void SetDefaults()
        {
            // the sprite's own frame: a held swing (HeldSwing) reaches as far as the blade is drawn
            Item.width = 64;
            Item.height = 64;
            Item.damage = 16;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 3f;
            Item.value = Item.buyPrice(silver: 90);
            Item.rare = ItemRarityID.Blue;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaEvilBar", 10)
                .AddRecipeGroup("EterniaEvilScale", 5)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
