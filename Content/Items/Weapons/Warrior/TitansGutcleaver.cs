using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Moves;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Golem tier -- THE TITAN'S FALL (D-077, 2026-12-24; Projectiles.Warrior.Moves.TitanDrop): on the ground
    // it chops, breaking the ground ahead, and heaves back up, throwing what it lifts. The right click
    // leaps and comes straight down behind the blade: the higher the fall, the harder and the wider it
    // lands, and it does not hurt the swordsman (TitanDropPlayer). A titanic cleaver forged with Beetle
    // Husks: slow, with a low bleed chance; its shockwave is still its on-hit (SwordIdentityGlobalItem).
    // tests/SwordDpsSourceSmokeTest.ps1 counts the chop and heave, and leaping and falling over and over.
    public class TitansGutcleaver : ModItem, IBleedWeapon, IHeldMoves
    {
        // The chop and the heave, and the quake of runes, as shares of the damage.
        public const float StrokeDamage = 0.9f;
        public const float QuakeShare = 0.35f;

        // The leap (pixels a tick) and the fall: from this much, more for each tile fallen, to a most.
        public const float LeapSpeed = 12f;
        public const float FallFrom = 1.2f;
        public const float FallPerTile = 0.12f;
        public const float MostFall = 3.6f;
        public const float MostCrater = 150f;
        public const int LongestFall = 180;

        public static float FallDamage(float tiles) => System.Math.Min(MostFall, FallFrom + FallPerTile * tiles);

        public Color SwingColor => new Color(255, 190, 90);

        private bool heave;

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanShoot(Player player) => player.altFunctionUse != 2;

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right)
        {
            if (right)
            {
                heave = false;
                HeldMove.Spawn<TitanDrop>(player, item, aim, damage, knockback, TitanDrop.Leap);
                return;
            }

            HeldMove.Spawn<TitanDrop>(player, item, aim, (int)(damage * StrokeDamage + 0.5f), knockback, heave ? 1f : 0f);
            heave = !heave;
        }

        public int BleedChance => 12;

        public Color SlashColor => new Color(215, 155, 65);

        public float SlashScale => 1.7f;

        public SlashStyle Style => SlashStyle.Quake;

        public override void SetDefaults()
        {
            // the sprite's own frame: the hand (HeldMove) is placed on it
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
                .AddIngredient<SanguineCleaver>(1)
                .AddIngredient(ItemID.BeetleHusk, 8)
                .AddIngredient(ItemID.ChlorophyteBar, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
