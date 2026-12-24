using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Golem tier -- HEAVY identity. A titanic cleaver forged with Beetle Husks:
    // crushing, slow hits and a low bleed chance. Peak Crimson Trail banking for the
    // Swordsman's biggest executions.
    public class TitansGutcleaver : ModItem, IBleedWeapon, IHeldSwing
    {
        // ---- the held swing (D-069): it swings by hand (HeldSwing), down, up, then the FINISHER,
        // RUNE QUAKE, four runes stamped ahead that break open at once.
        // Not in the sword DPS test (no vanilla DPS pair at its tier): its combo adds nothing to one
        // foe's damage a second -- FinisherDamage + FinisherExtra = FinisherTime -- only its shape.
        public float FinisherDamage => 0.9f;

        public float FinisherTime => 1.4f;

        // What the finisher's own strike adds to ONE foe, as a share of the blade's damage.
        public const float FinisherExtra = 0.5f;

        public Color SwingColor => new Color(255, 190, 90);

        public void Finisher(Player player, Projectile swing, Vector2 point, int damage) =>
            HeldFinisher.Spawn<RuneQuake>(player, swing, point, (int)(damage * FinisherExtra + 0.5f));

        public int BleedChance => 12;

        public Color SlashColor => new Color(215, 155, 65);

        public float SlashScale => 1.7f;

        public SlashStyle Style => SlashStyle.Quake;

        public override void SetDefaults()
        {
            // the sprite's own frame: a held swing (HeldSwing) reaches as far as the blade is drawn
            Item.width = 80;
            Item.height = 80;
            Item.damage = 84;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 32;
            Item.useAnimation = 32;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 7f;
            Item.value = Item.buyPrice(gold: 10);
            Item.rare = ItemRarityID.Yellow;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.BeetleHusk, 8)
                .AddIngredient(ItemID.ChlorophyteBar, 12)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
