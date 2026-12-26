using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Moves;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Iron tier -- THE SAW (D-077, 2026-12-24; Projectiles.Warrior.Moves.SawBite). A click cuts; held, the
    // blade stays in the foe and saws, and letting go tears it out: the longer it sawed, the harder.
    // Its teeth do not mind a little armour. The wound that does not close is the cut's and the tear's
    // (SwordIdentityGlobalItem). tests/SwordDpsSourceSmokeTest.ps1 counts the clicks and every length of
    // sawing.
    public class SerratedIronBlade : ModItem, IBleedWeapon, IHeldMoves
    {
        // A tooth every so many ticks, its share of the damage and the armour it goes through.
        public const int SawTicks = 10;
        public const float SawDamage = 0.5f;
        public const int SawPierce = 6;

        // The tear: nothing until it has sawed for a moment, then more every tick, up to a most.
        public const int TearFrom = 15;
        public const float TearPerTick = 0.045f;
        public const float MostTear = 1.35f;

        public static float Tear(int sawn) => MathHelper.Clamp((sawn - TearFrom) * TearPerTick, 0f, MostTear);

        public Color SwingColor => new Color(235, 95, 75);

        private bool up;

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right)
        {
            HeldMove.Spawn<SawBite>(player, item, aim, damage, knockback, up ? 1f : 0f);
            up = !up;
        }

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
            // the sprite's own frame: the hand (HeldMove) is placed on it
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
                .AddIngredient<TrainingBlade>(1)
                .AddRecipeGroup("IronBar", 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
