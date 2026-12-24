using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Bosses;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Moves;
using Microsoft.Xna.Framework;

namespace Eternia.Content.Items.Weapons.Boss
{
    // Prototype-02's signature drop -- IT HAS A TRIGGER (D-077, 2026-12-24;
    // Projectiles.Warrior.Moves.TriggerCut): MostCells cells of soul in the guard; the right click, as the
    // blade bites, sets one off in the wound. HitsPerCell cuts that land fill one again. The Hardmode
    // evolution of the Soulforged Sabre: each swing still throws a heavier energy crescent.
    // tests/SwordDpsSourceSmokeTest.ps1 counts the cuts with every cell well spent.
    public class SoulforgedGreatsaber : ModItem, IHeldMoves
    {
        // A cut, and a cell going off in it, as shares of the damage.
        public const float CutDamage = 0.85f;
        public const float CellDamage = 0.8f;

        public const int MostCells = 3;
        public const int HitsPerCell = 4;

        // How many ticks before and after the blade bites the trigger still catches.
        public const int Early = 6;
        public const int Late = 8;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(MostCells, HitsPerCell);

        public Color SwingColor => new Color(255, 205, 90);

        // The cells left (its owner's client).
        public int Cells { get; private set; } = MostCells;

        private int landed;
        private bool up;

        public void Spend() => Cells = System.Math.Max(0, Cells - 1);

        // A cut landed: every few fill a cell.
        public void Feed()
        {
            if (Cells < MostCells && ++landed >= HitsPerCell)
            {
                landed = 0;
                Cells++;
            }
        }

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right)
        {
            HeldMove.Spawn<TriggerCut>(player, item, aim, (int)(damage * CutDamage + 0.5f), knockback, up ? 1f : 0f);
            up = !up;
        }

        public override void SetDefaults()
        {
            Item.damage = 70;
            Item.DamageType = DamageClass.Melee;
            // the sprite's own frame: the hand (HeldMove) is placed on it
            Item.width = 80;
            Item.height = 80;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6.5f;
            Item.value = Item.sellPrice(gold: 8);
            Item.rare = ItemRarityID.Lime;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.crit = 8;

            Item.shoot = ModContent.ProjectileType<SoulGreatSlash>(); // its own gold crescent (D-065)
            Item.shootSpeed = 13f;
        }

        // The crescent flies at most once every half second, like every sword's slash
        // (SlashCadencePlayer): it used to fly on every swing at full damage, which made this
        // blade hit about three times as hard as a vanilla sword of its tier.
        public override bool CanShoot(Player player)
        {
            return player.GetModPlayer<SlashCadencePlayer>().TryFire();
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<SoulforgedSabre>()
                .AddIngredient<RefinedPrototypeCore>(8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
