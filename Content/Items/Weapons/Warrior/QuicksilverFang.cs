using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Mythril / Orichalcum tier -- FAST identity. Blinding swings and one of the
    // highest bleed chances in the game; low per-hit but relentless uptime.
    public class QuicksilverFang : ModItem, IBleedWeapon, IHeldSwing
    {
        // ---- the held swing (D-069): it swings by hand (HeldSwing), down, up, then the FINISHER,
        // MIRROR CUT, a mercury mirror of the swing coming back up.
        // What the combo adds is counted in tests/SwordDpsSourceSmokeTest.ps1 (FinisherDamage,
        // FinisherTime, FinisherExtra).
        public float FinisherDamage => 0.9f;

        public float FinisherTime => 1.4f;

        // What the finisher's own strike adds to ONE foe, as a share of the blade's damage.
        public const float FinisherExtra = 0.5f;

        public Color SwingColor => new Color(220, 230, 245);

        public void Finisher(Player player, Projectile swing, Vector2 point, int damage) =>
            HeldFinisher.Spawn<MirrorCut>(player, swing, point, (int)(damage * FinisherExtra + 0.5f),
                Vector2.Distance(player.RotatedRelativePoint(player.MountedCenter), point));

        public int BleedChance => 24;

        public Color SlashColor => new Color(200, 145, 155);

        public float SlashScale => 0.8f;

        public SlashStyle Style => SlashStyle.Cross;

        public override void SetDefaults()
        {
            // the sprite's own frame: a held swing (HeldSwing) reaches as far as the blade is drawn
            Item.width = 56;
            Item.height = 56;
            Item.damage = 32;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 2.5f;
            Item.value = Item.buyPrice(gold: 3);
            Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaMythril", 12)
                .AddIngredient(ItemID.Wood, 4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
