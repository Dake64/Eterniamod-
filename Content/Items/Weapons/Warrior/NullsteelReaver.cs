using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Moves;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // The Nullsteel rung of the sword ladder, the top of Eternia's ore weapons -- IT CUTS WHERE IT IS NOT
    // (D-077, 2026-12-24; Projectiles.Warrior.Moves.RiftCut): with the cursor near, a heavy bleed blade;
    // with the cursor far, the blade goes into a tear at the hand and comes out of another there, as
    // far as FarReach, wherever the swordsman can see. Each third cut leaves the tear open (VoidRift).
    // tests/SwordDpsSourceSmokeTest.ps1 counts the round near and far.
    public class NullsteelReaver : ModItem, IBleedWeapon, IHeldMoves
    {
        public const int Strokes = 3;

        // The third cut and the rift it leaves, as shares of the damage and the use time.
        public const float ThirdDamage = 0.9f;
        public const float ThirdTime = 1.3f;
        public const float RiftShare = 0.45f;

        // Through the tear: how far the cursor must be, how far it reaches (pixels), and what it costs.
        public const float FarFrom = 110f;
        public const float FarReach = 352f;
        public const float FarTime = 1.1f;

        public Color SwingColor => new Color(165, 105, 250);

        private MoveCombo round;
        private float pace = 1f;
        private bool far;

        // The pace, and near or far, are taken as the use begins.
        public override float UseSpeedMultiplier(Player player)
        {
            if (player.whoAmI == Main.myPlayer && player.itemAnimation <= 0)
            {
                far = Vector2.DistanceSquared(Main.MouseWorld, player.MountedCenter) > FarFrom * FarFrom;
                pace = (round.Peek(Strokes) == Strokes - 1 ? ThirdTime : 1f) * (far ? FarTime : 1f);
            }

            return 1f / pace;
        }

        // Through the tear it throws no slash: it is already there.
        public override bool CanShoot(Player player) => !far;

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right)
        {
            int step = round.Take(Strokes, player.itemAnimationMax);
            HeldMove.Spawn<RiftCut>(player, item, aim, (int)(damage * (step == Strokes - 1 ? ThirdDamage : 1f) + 0.5f), knockback,
                step + (far ? 10f : 0f), far ? Tear(player, aim) : Vector2.Zero);
        }

        // Where the far tear opens, from the swordsman: short of the cursor, so the cut goes over it, no
        // further than FarReach, and never where they cannot see.
        private static Vector2 Tear(Player player, Vector2 aim)
        {
            float length = System.Math.Min(aim.Length() - 34f, FarReach);
            Vector2 way = aim.SafeNormalize(Vector2.UnitX);

            while (length > 24f && !Collision.CanHitLine(player.MountedCenter, 1, 1, player.MountedCenter + way * length, 1, 1))
            {
                length -= 16f;
            }

            return way * System.Math.Max(24f, length);
        }

        public int BleedChance => 30;

        public Color SlashColor => new Color(120, 140, 175);

        public float SlashScale => 1.1f;

        public SlashStyle Style => SlashStyle.Return;

        public override void SetDefaults()
        {
            // the sprite's own frame: the hand (HeldMove) is placed on it
            Item.width = 60;
            Item.height = 60;
            Item.damage = 62;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6f;
            Item.value = Item.sellPrice(gold: 6);
            Item.rare = ItemRarityID.Lime;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.crit = 8;
        }

        public override void AddRecipes() =>
            CreateRecipe().AddIngredient<ReveniteCleaver>(1).AddIngredient<NullsteelBar>(10).AddTile(TileID.MythrilAnvil).Register();
    }
}
