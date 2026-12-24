using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Moves;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Queen Bee tier -- IT SOWS (D-077, 2026-12-24; Projectiles.Warrior.Moves.BriarCut): each cut leaves a
    // thorn in the foe (PlantedThorn), up to MostThorns; the right click makes every thorn, in every
    // foe, bloom at once, with a briar from the ground ahead. The bleed SPECIALIST of the pre-hardmode
    // arsenal. Gated behind Queen Bee via her Bee Wax.
    // tests/SwordDpsSourceSmokeTest.ps1 counts cutting alone and the round of six thorns and a bloom.
    public class Thornrender : ModItem, IBleedWeapon, IHeldMoves
    {
        // A cut; a thorn when it blooms; the bloom's own briar: shares of the damage. The bloom's time.
        public const float CutDamage = 0.85f;
        public const float ThornShare = 0.5f;
        public const float BriarShare = 0.4f;
        public const float BloomTime = 1.3f;

        public const int MostThorns = 6;
        public const int ThornTicks = 900;          // a thorn stays this long after the last cut

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(MostThorns);

        public Color SwingColor => new Color(150, 210, 80);

        private bool up;

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanShoot(Player player) => player.altFunctionUse != 2;

        public override float UseSpeedMultiplier(Player player) => player.altFunctionUse == 2 ? 1f / BloomTime : 1f;

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right)
        {
            if (right)
            {
                HeldMove.Spawn<BriarCut>(player, item, aim, damage, knockback, BriarCut.Bloom);
                return;
            }

            HeldMove.Spawn<BriarCut>(player, item, aim, (int)(damage * CutDamage + 0.5f), knockback, up ? 1f : 0f);
            up = !up;
        }

        // Signature bleed chance (percent); tuned further by Bleed affinity.
        public int BleedChance => 20;

        public Color SlashColor => new Color(150, 95, 45);

        public float SlashScale => 1.05f;

        public SlashStyle Style => SlashStyle.Seeding;

        public override void SetDefaults()
        {
            // the sprite's own frame: the hand (HeldMove) is placed on it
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
