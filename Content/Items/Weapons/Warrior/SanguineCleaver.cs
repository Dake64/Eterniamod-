using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Warrior;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Moves;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Adamantite / Titanium tier -- THE GUILLOTINE (D-077, 2026-12-24;
    // Projectiles.Warrior.Moves.ShoulderCleave): a massive, slow cleaver with a low bleed chance. The left
    // click is a wide cut; the right click, held, rests it on the shoulder and winds the body up in
    // three steps, and letting go brings it all down with a wave of blood along the floor -- from the
    // third step, with the guillotine itself (SanguineGuillotine). It replaces the channelled charge of
    // before (SanguineCharge), which stood still in the hand.
    // tests/SwordDpsSourceSmokeTest.ps1 counts the cuts and each of the three steps.
    public class SanguineCleaver : ModItem, IBleedWeapon, IHeldMoves
    {
        // Ticks on the shoulder to each step, and what the blow is worth then.
        public const int Step1 = 24;
        public const int Step2 = 48;
        public const int Step3 = 78;
        public const float Step1Damage = 1.9f;
        public const float Step2Damage = 3.7f;
        public const float Step3Damage = 5.2f;

        // The wave along the floor, and each of the guillotine's two bites, of the damage.
        public const float WaveShare = 0.45f;
        public const float GuillotineShare = 0.9f;

        public static int StepAt(int wound) => wound >= Step3 ? 3 : wound >= Step2 ? 2 : wound >= Step1 ? 1 : 0;

        public static float StepDamage(int step) => step >= 3 ? Step3Damage : step == 2 ? Step2Damage : Step1Damage;

        public Color SwingColor => new Color(235, 40, 55);

        private bool back;

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right)
        {
            HeldMove.Spawn<ShoulderCleave>(player, item, aim, damage, knockback, right ? ShoulderCleave.Shoulder0 : back ? 1f : 0f);

            if (!right)
            {
                back = !back;
            }
        }

        public int BleedChance => 10;

        public Color SlashColor => new Color(115, 18, 24);

        public float SlashScale => 1.6f;

        public SlashStyle Style => SlashStyle.Wide;

        public override void SetDefaults()
        {
            // the sprite's own frame: the hand (HeldMove) is placed on it
            Item.width = 80;
            Item.height = 80;
            Item.damage = 48;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6.5f;
            Item.value = Item.buyPrice(gold: 4);
            Item.rare = ItemRarityID.LightPurple;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        // The right click winds it up on the shoulder, and throws no slash.
        public override bool AltFunctionUse(Player player) => true;

        public override bool CanShoot(Player player) => player.altFunctionUse != 2;

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<MoltenGutripper>(1)
                .AddRecipeGroup("EterniaAdamantite", 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
