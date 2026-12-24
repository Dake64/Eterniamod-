using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior;
using Eternia.Content.Projectiles.Warrior.Moves;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // The Revenite rung of the sword ladder -- IT HAS A HEART (D-077, 2026-12-24;
    // Projectiles.Warrior.Moves.BeatCut and RevenantHeart): a click on its beat is a heavier cut and
    // quickens it, up to a gallop; a click off the beat calms it. Holding the button is steady and
    // worth less. The highest bleed chance in pre-Hardmode: soul-metal wants to open wounds. The
    // alternative to the Hellstone path -- earned by mining deep instead of braving the underworld.
    // tests/SwordDpsSourceSmokeTest.ps1 counts holding and every pace of the heart, never missing.
    public class ReveniteCleaver : ModItem, IBleedWeapon, IHeldMoves
    {
        // Ticks between beats at each pace (0 to TopTier).
        public const int TopTier = 2;
        public const int SlowBeat = 36;
        public const int BeatStep = 6;

        public static int Beat(int tier) => SlowBeat - BeatStep * tier;

        // A cut on the beat, by the pace it was struck at; it is quick, so the hand is ready for the
        // next one. Every other cut of the gallop sends its pulse out (Finishers.Heartbeat, three waves together).
        public const float SlowBeatDamage = 1.95f;
        public const float BeatDamageStep = 0.36f;
        public const float BeatTime = 0.75f;
        public const float PulseShare = 0.3f;

        public static float BeatDamage(int tier) => SlowBeatDamage - BeatDamageStep * tier;

        // A cut off the beat, or with the button just held.
        public const float PlainDamage = 0.85f;

        public Color SwingColor => new Color(110, 235, 165);

        private bool up;
        private bool quick;

        // The heart is there while the cleaver is held; it listens before the use is decided.
        public override void HoldItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
            {
                return;
            }

            RevenantHeart heart = RevenantHeart.Of(player);

            if (heart == null)
            {
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Top, Vector2.Zero, ModContent.ProjectileType<RevenantHeart>(), 0, 0f, player.whoAmI);
                return;
            }

            heart.Listen(player.controlUseItem);
        }

        // The pace is taken as the use begins.
        public override float UseSpeedMultiplier(Player player)
        {
            if (player.whoAmI == Main.myPlayer && player.itemAnimation <= 0)
            {
                quick = RevenantHeart.Of(player)?.OnBeat == true;
            }

            return quick ? 1f / BeatTime : 1f;
        }

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right)
        {
            RevenantHeart heart = RevenantHeart.Of(player);
            float share = PlainDamage, own = up ? 1f : 0f;

            if (heart != null && heart.OnBeat)
            {
                int tier = heart.Take();
                share = BeatDamage(tier);
                own += tier == TopTier ? 20f : 10f;
            }

            HeldMove.Spawn<BeatCut>(player, item, aim, (int)(damage * share + 0.5f), knockback, own);
            up = !up;
        }

        // Best bleed chance available before Hardmode -- this is the weapon's identity.
        public int BleedChance => 22;

        public Color SlashColor => new Color(200, 80, 110);

        public float SlashScale => 1f;

        public SlashStyle Style => SlashStyle.Braking;

        public override void SetDefaults()
        {
            // the sprite's own frame: the hand (HeldMove) is placed on it
            Item.width = 68;
            Item.height = 68;
            Item.damage = 22;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 5f;
            Item.value = Item.sellPrice(silver: 90);
            Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.crit = 5;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ReveniteBar>(14)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
