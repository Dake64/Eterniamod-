using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Solar Eclipse tier -- BALANCED. Reforged from a Broken Hero Sword into a
    // bleed-hungry blade; strong all-round damage and a solid bleed. The Swordsman's
    // answer to the Terra Blade.
    public class CrimsonRequiem : ModItem, IBleedWeapon, IHeldSwing
    {
        // ---- the held swing (D-069): it swings by hand (HeldSwing), down, up, then the FINISHER,
        // REQUIEM TOLL, a crimson ring closing in and bursting.
        // Not in the sword DPS test (no vanilla DPS pair at its tier): its combo adds nothing to one
        // foe's damage a second -- FinisherDamage + FinisherExtra = FinisherTime -- only its shape.
        public float FinisherDamage => 0.9f;

        public float FinisherTime => 1.4f;

        // What the finisher's own strike adds to ONE foe, as a share of the blade's damage.
        public const float FinisherExtra = 0.5f;

        public Color SwingColor => new Color(240, 55, 85);

        public void Finisher(Player player, Projectile swing, Vector2 point, int damage) =>
            HeldFinisher.Spawn<RequiemToll>(player, swing, point, (int)(damage * FinisherExtra + 0.5f));

        public int BleedChance => 18;

        public Color SlashColor => new Color(150, 210, 115);

        public float SlashScale => 1.2f;

        public SlashStyle Style => SlashStyle.Mark;

        public override void SetDefaults()
        {
            // the sprite's own frame: a held swing (HeldSwing) reaches as far as the blade is drawn
            Item.width = 72;
            Item.height = 72;
            Item.damage = 92;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 22;
            Item.useAnimation = 22;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 5f;
            Item.value = Item.buyPrice(gold: 14);
            Item.rare = ItemRarityID.Yellow;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.BrokenHeroSword, 1)
                .AddIngredient(ItemID.HallowedBar, 12)
                .AddIngredient(ItemID.ChlorophyteBar, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
