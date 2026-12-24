using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Moves;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // The first sword -- A FENCING DRILL (D-077, 2026-12-24; Projectiles.Warrior.Moves.DrillStroke):
    // down, up, and a third stroke that goes where the cursor is: above lifts the foe, ahead shoves it,
    // below pins it to the ground. The Cross Cut of D-069 marks the third.
    // tests/SwordDpsSourceSmokeTest.ps1 counts the round of three.
    public class TrainingBlade : ModItem, IBleedWeapon, IHeldMoves
    {
        public const int Strokes = 3;

        // The third stroke, and the crossing cuts it leaves, as shares of the damage and the use time.
        public const float ThirdDamage = 1.2f;
        public const float ThirdTime = 1.3f;
        public const float CrossShare = 0.3f;

        public Color SwingColor => new Color(230, 225, 210);

        // This use's step, and its pace (the owner's client).
        private MoveCombo round;
        private float pace = 1f;

        // The pace is taken as the use begins.
        public override float UseSpeedMultiplier(Player player)
        {
            if (player.whoAmI == Main.myPlayer && player.itemAnimation <= 0)
            {
                pace = round.Peek(Strokes) == Strokes - 1 ? ThirdTime : 1f;
            }

            return 1f / pace;
        }

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right)
        {
            int step = round.Take(Strokes, player.itemAnimationMax);
            bool third = step == Strokes - 1;

            if (third)
            {
                float slope = aim.Y / System.Math.Max(1f, aim.Length());
                step = slope < -0.55f ? DrillStroke.Lift : slope > 0.55f ? DrillStroke.Pin : DrillStroke.Shove;
            }

            HeldMove.Spawn<DrillStroke>(player, item, aim, (int)(damage * (third ? ThirdDamage : 1f) + 0.5f), knockback, step);
        }

        // Hidden base chance to inflict Bleed; tuned further by Bleed affinity.
        public int BleedChance => 10;

        public Color SlashColor => new Color(170, 55, 55);

        public float SlashScale => 0.9f;

        public SlashStyle Style => SlashStyle.Clean;

        // A practice slash drifts; the sword default (15) flew like a bullet in the owner's hands.
        public float SlashSpeed => 7f;

        public override void SetDefaults()
        {
            // the sprite's own frame: the hand (HeldMove) is placed on it
            Item.width = 52;
            Item.height = 52;
            Item.damage = 8;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 22;
            Item.useAnimation = 22;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4f;
            Item.value = Item.buyPrice(silver: 15);
            Item.rare = ItemRarityID.White;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Wood, 10)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
