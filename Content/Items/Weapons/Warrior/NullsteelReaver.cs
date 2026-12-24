using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // The Nullsteel rung of the sword ladder -- the top of Eternia's ore weapons. A heavy bleed
    // blade; the dense metal barely rings, but it opens deep wounds.
    public class NullsteelReaver : ModItem, IBleedWeapon, IHeldSwing
    {
        // ---- the held swing (D-069): it swings by hand (HeldSwing), down, up, then the FINISHER,
        // VOID RIFT, a tear that pulls foes in, then snaps shut.
        // What the combo adds is counted in tests/SwordDpsSourceSmokeTest.ps1 (FinisherDamage,
        // FinisherTime, FinisherExtra).
        public float FinisherDamage => 1.3f;

        public float FinisherTime => 1.4f;

        // What the finisher's own strike adds to ONE foe, as a share of the blade's damage.
        public const float FinisherExtra = 0.45f;

        public Color SwingColor => new Color(165, 105, 250);

        public void Finisher(Player player, Projectile swing, Vector2 point, int damage) =>
            HeldFinisher.Spawn<VoidRift>(player, swing, point, (int)(damage * FinisherExtra + 0.5f));

        public int BleedChance => 30;

        public Color SlashColor => new Color(120, 140, 175);

        public float SlashScale => 1.1f;

        public SlashStyle Style => SlashStyle.Return;

        public override void SetDefaults()
        {
            // the sprite's own frame: a held swing (HeldSwing) reaches as far as the blade is drawn
            Item.width = 60;
            Item.height = 60;
            Item.damage = 62;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6f;
            Item.value = Item.sellPrice(gold: 6);
            Item.rare = ItemRarityID.Lime;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.crit = 8;
        }

        public override void AddRecipes() =>
            CreateRecipe().AddIngredient<NullsteelBar>(14).AddTile(TileID.MythrilAnvil).Register();
    }
}
