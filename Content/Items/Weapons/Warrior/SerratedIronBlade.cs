using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Early pre-hardmode bleed sword: fast and jagged. Low per-hit but the fastest
    // swing here, so it keeps bleed up better than anything at its tier.
    public class SerratedIronBlade : ModItem, IBleedWeapon, IHeldSwing
    {
        // ---- the held swing (D-069): it swings by hand (HeldSwing), down, up, then the FINISHER,
        // SAW GRIND, a ring of teeth grinding four times (a tenth each).
        // What the combo adds is counted in tests/SwordDpsSourceSmokeTest.ps1 (FinisherDamage,
        // FinisherTime, FinisherExtra).
        public float FinisherDamage => 1f;

        public float FinisherTime => 1.4f;

        // What the finisher's own strike adds to ONE foe, as a share of the blade's damage.
        public const float FinisherExtra = 0.4f;

        public Color SwingColor => new Color(235, 95, 75);

        public void Finisher(Player player, Projectile swing, Vector2 point, int damage) =>
            HeldFinisher.Spawn<SawGrind>(player, swing, point, (int)(damage * FinisherExtra / SawGrind.Grinds + 0.5f));

        // Signature bleed chance (percent); tuned further by Bleed affinity.
        public int BleedChance => 16;

        public Color SlashColor => new Color(225, 65, 55);

        public float SlashScale => 0.8f;

        public SlashStyle Style => SlashStyle.Ripping;

        // The burst is three slashes strung out along the line (EterniaGlobalItem.Shoot); at 8
        // the saw's ragged spray stays short and readable instead of racing off screen.
        public float SlashSpeed => 8f;

        public override void SetDefaults()
        {
            // the sprite's own frame: a held swing (HeldSwing) reaches as far as the blade is drawn
            Item.width = 52;
            Item.height = 52;
            Item.damage = 9;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 19;
            Item.useAnimation = 19;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 3f;
            Item.value = Item.buyPrice(silver: 25);
            Item.rare = ItemRarityID.White;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("IronBar", 8)
                .AddIngredient(ItemID.Wood, 5)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
