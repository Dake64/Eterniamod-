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
    // Corruption / Crimson (Eater of Worlds / Brain of Cthulhu) tier -- HELD BACKWARD (D-077, 2026-12-24;
    // Projectiles.Warrior.Moves.BackhandCut): low, close and fast, a rising cut and a stab that spits
    // cursed fire. The right click leaves its maw in the ground (CorruptMaw), a trap; MostMaws at once.
    // Crafts from either world-evil's bar + scale so both worlds get it.
    // tests/SwordDpsSourceSmokeTest.ps1 counts the two strokes and setting maws under a foe.
    public class CorruptorsRipper : ModItem, IBleedWeapon, IHeldMoves
    {
        // The two strokes and the stab's fire, as shares of the damage and the use time.
        public const float CutDamage = 0.9f;
        public const float CutTime = 0.85f;
        public const float StabDamage = 1.0f;
        public const float StabTime = 1.05f;
        public const float FireShare = 0.3f;

        // Setting a maw takes this long; it bites this hard, and waits this many ticks.
        public const float MawDamage = 2.2f;
        public const float MawTime = 1.5f;
        public const int MostMaws = 2;
        public const int MawTicks = 900;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(MostMaws);

        public Color SwingColor => new Color(175, 255, 90);

        private MoveCombo round;
        private float pace = 1f;

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanShoot(Player player) => player.altFunctionUse != 2;

        // The pace is taken as the use begins.
        public override float UseSpeedMultiplier(Player player)
        {
            if (player.whoAmI == Main.myPlayer && player.itemAnimation <= 0)
            {
                pace = player.altFunctionUse == 2 ? MawTime : round.Peek(2) == 0 ? CutTime : StabTime;
            }

            return 1f / pace;
        }

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right)
        {
            int kind = right ? BackhandCut.Plant : round.Take(2, player.itemAnimationMax);
            HeldMove.Spawn<BackhandCut>(player, item, aim, (int)(damage * (kind == 0 ? CutDamage : kind == 1 ? StabDamage : 1f) + 0.5f), knockback, kind);
        }

        public int BleedChance => 22;

        public Color SlashColor => new Color(175, 55, 120);

        public float SlashScale => 0.9f;

        public SlashStyle Style => SlashStyle.Serpent;

        public override void SetDefaults()
        {
            // the sprite's own frame: the hand (HeldMove) is placed on it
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
                .AddIngredient<SerratedIronBlade>(1)
                .AddRecipeGroup("EterniaEvilSword", 1)
                .AddRecipeGroup("EterniaEvilScale", 5)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
