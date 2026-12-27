using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Moves;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Chlorophyte tier -- IT IS THROWN (D-077, 2026-12-24; Projectiles.Warrior.Moves.SpinningHemoblade): it
    // spins out to the cursor and saws there for as long as the button is held, following it, and flies
    // home when it is let go. Every BitesToBloom bites it sheds five petals that hunt. It never cuts
    // from the hand, and throws no slash. A very high bleed chance.
    // tests/SwordDpsSourceSmokeTest.ps1 counts it held on a foe, petals included.
    public class ChlorophyteHemoblade : ModItem, IBleedWeapon, IHeldMoves
    {
        // A bite of the spinning blade every so many ticks, and each petal it sheds, of the damage.
        public const float BiteDamage = 0.68f;
        public const int BiteTicks = 10;
        public const float PetalShare = 0.12f;
        public const int BitesToBloom = 5;

        // How far it goes (pixels), and the ticks a mere click keeps it out.
        public const float Range = 384f;
        public const int LeastFlight = 16;

        public Color SwingColor => new Color(125, 235, 105);

        public override bool CanShoot(Player player) => false;

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right) =>
            HeldMove.Spawn<SpinningHemoblade>(player, item, aim, (int)(damage * BiteDamage + 0.5f), knockback);

        public int BleedChance => 22;

        public Color SlashColor => new Color(125, 205, 115);

        public float SlashScale => 0.85f;

        public SlashStyle Style => SlashStyle.Homing;

        public override void SetDefaults()
        {
            // the sprite's own frame: the hand (HeldMove) is placed on it
            Item.width = 68;
            Item.height = 68;
            Item.damage = 64;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 15;
            Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 3f;
            Item.value = Item.buyPrice(gold: 7);
            Item.rare = ItemRarityID.Lime;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Thornrender>(1)
                .AddIngredient(ItemID.ChlorophyteSaber, 1)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
