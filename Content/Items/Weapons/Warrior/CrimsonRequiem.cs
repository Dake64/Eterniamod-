using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Moves;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Solar Eclipse tier -- IT COMES APART (D-077, 2026-12-24; Projectiles.Warrior.Moves.PetalStorm): two
    // cuts and a third that tolls; held, the right click dissolves the blade into a storm of petals of
    // blood that follows the cursor, and letting go tolls the bell where it is and calls it back. Its
    // marks (SwordIdentityGlobalItem: the fifth detonates) are laid by the cuts and by the storm alike.
    // Reforged from a Broken Hero Sword: the Swordsman's answer to the Terra Blade.
    // tests/SwordDpsSourceSmokeTest.ps1 counts the round and the storm, marks included.
    public class CrimsonRequiem : ModItem, IBleedWeapon, IHeldMoves
    {
        public const int Strokes = 3;

        // The two cuts, the third and its bell, as shares of the damage and the use time.
        public const float CutDamage = 0.8f;
        public const float TollCutDamage = 0.8f;
        public const float TollTime = 1.4f;
        public const float TollShare = 0.4f;

        // The storm: a strike every so many ticks, of the damage; how wide it is and how far it goes
        // (pixels); the ticks a mere click keeps it out.
        public const float StormDamage = 0.5f;
        public const int StormTicks = 12;
        public const float StormWide = 46f;
        public const float StormRange = 400f;
        public const int LeastStorm = 34;

        public Color SwingColor => new Color(240, 55, 85);

        private MoveCombo round;
        private float pace = 1f;

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanShoot(Player player) => player.altFunctionUse != 2;

        // The pace is taken as the use begins.
        public override float UseSpeedMultiplier(Player player)
        {
            if (player.whoAmI == Main.myPlayer && player.itemAnimation <= 0)
            {
                pace = player.altFunctionUse != 2 && round.Peek(Strokes) == PetalStorm.Toll ? TollTime : 1f;
            }

            return 1f / pace;
        }

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right)
        {
            if (right)
            {
                HeldMove.Spawn<PetalStorm>(player, item, aim, (int)(damage * StormDamage + 0.5f), knockback, PetalStorm.Storm);
                return;
            }

            int step = round.Take(Strokes, player.itemAnimationMax);
            HeldMove.Spawn<PetalStorm>(player, item, aim, (int)(damage * (step == PetalStorm.Toll ? TollCutDamage : CutDamage) + 0.5f), knockback, step);
        }

        public int BleedChance => 18;

        public Color SlashColor => new Color(150, 210, 115);

        public float SlashScale => 1.2f;

        public SlashStyle Style => SlashStyle.Mark;

        public override void SetDefaults()
        {
            // the sprite's own frame: the hand (HeldMove) is placed on it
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
                .AddIngredient<HallowedBloodletter>(1)
                .AddIngredient(ItemID.BrokenHeroSword, 1)
                .AddIngredient(ItemID.HallowedBar, 6)
                .AddIngredient(ItemID.ChlorophyteBar, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
