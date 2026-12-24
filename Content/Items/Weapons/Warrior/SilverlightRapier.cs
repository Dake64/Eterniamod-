using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Silver tier -- FAST identity. A light rapier: little damage per hit, but the
    // quickest swing of its tier and a very high Bleed chance, so it keeps the wound
    // open (and feeds the Swordsman's Crimson Trail) faster than anything here.
    public class SilverlightRapier : ModItem, IBleedWeapon, IHeldSwing
    {
        // ---- the held swing (D-069): it swings by hand (HeldSwing), down, up, then the FINISHER,
        // FLECHE, a needle of light shot on from the point.
        // What the combo adds is counted in tests/SwordDpsSourceSmokeTest.ps1 (FinisherDamage,
        // FinisherTime, FinisherExtra).
        public float FinisherDamage => 1.2f;

        public float FinisherTime => 1.4f;

        // What the finisher's own strike adds to ONE foe, as a share of the blade's damage.
        public const float FinisherExtra = 0.4f;

        public Color SwingColor => new Color(250, 215, 230);

        public void Finisher(Player player, Projectile swing, Vector2 point, int damage) =>
            HeldFinisher.Spawn<Fleche>(player, swing, point, (int)(damage * FinisherExtra + 0.5f));

        public int BleedChance => 24;

        public Color SlashColor => new Color(235, 95, 120);

        public float SlashScale => 0.75f;

        public SlashStyle Style => SlashStyle.Lance;

        // Lance multiplies this by 1.7 at spawn (CrimsonSlash.ConfigureForStyle), so the needle
        // still runs at ~12 px/tick: the quickest of the three starters, no longer the 25 it was.
        public float SlashSpeed => 7f;

        public override void SetDefaults()
        {
            // the sprite's own frame: a held swing (HeldSwing) reaches as far as the blade is drawn
            Item.width = 52;
            Item.height = 52;
            Item.damage = 10;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 16;
            Item.useAnimation = 16;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 2.5f;
            Item.value = Item.buyPrice(silver: 40);
            Item.rare = ItemRarityID.White;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaSilver", 10)
                .AddIngredient(ItemID.Wood, 4)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
