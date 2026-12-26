using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Moves;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Mythril / Orichalcum tier -- LIQUID METAL (D-077, 2026-12-23): the blade is mercury and takes the
    // shape the distance to the cursor asks for (Projectiles.Warrior.Moves.MercuryBlade):
    //   DAGGER  under five tiles   the quickest stabs in the arsenal, one foe at a time
    //   SWORD   up to eleven       a wide cut, down and up in turn, that throws the two fangs
    //   SPEAR   beyond             gathers, then shoots out as far as the cursor (seventeen tiles at
    //                              most), through everything on the line
    // The nearer, the more it deals a second; the further, the harder each blow. Until 2026-12-23 it had
    // the combo of every sword, with the Mirror Cut for a finisher.
    // tests/SwordDpsSourceSmokeTest.ps1 counts each shape (its Damage and Time, the fangs with the sword).
    public class QuicksilverFang : ModItem, IBleedWeapon, IHeldMoves
    {
        public const int Dagger = 0, Sword = 1, Spear = 2;

        // Up to where each shape is taken (pixels from the shoulder to the cursor).
        public const float DaggerRange = 80f;
        public const float SwordRange = 176f;

        // How far each blade reaches from the hand; the spear goes to the cursor.
        public const float DaggerReach = 46f;
        public const float SwordReach = 86f;
        public const float SpearReach = 272f;

        // A blow of each shape, and how long it takes, as shares of the item's damage and use time.
        public const float DaggerDamage = 1.0f;
        public const float DaggerTime = 0.62f;
        public const float SwordDamage = 1.0f;
        public const float SwordTime = 1.0f;
        public const float SpearDamage = 2.2f;
        public const float SpearTime = 1.5f;

        public Color SwingColor => new Color(220, 230, 245);

        // This use's shape, the reach of the last one, and which way the next cut goes (the owner's client).
        private int shape = Sword;
        private float lastReach = SwordReach;
        private bool up;

        public static int ShapeOf(float reach) => reach <= DaggerReach + 1f ? Dagger : reach <= SwordReach + 1f ? Sword : Spear;

        private static int ShapeAt(Player player)
        {
            float distance = Vector2.Distance(Main.MouseWorld, player.MountedCenter);
            return distance < DaggerRange ? Dagger : distance < SwordRange ? Sword : Spear;
        }

        // The shape is taken as the use begins, and its pace with it.
        public override float UseSpeedMultiplier(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
            {
                return 1f;
            }

            if (player.itemAnimation <= 0)
            {
                shape = ShapeAt(player);
            }

            return 1f / (shape switch { Dagger => DaggerTime, Sword => SwordTime, _ => SpearTime });
        }

        // Only the sword throws the two fangs.
        public override bool CanShoot(Player player) => shape == Sword;

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right)
        {
            float reach = shape switch
            {
                Dagger => DaggerReach,
                Sword => SwordReach,
                _ => MathHelper.Clamp(aim.Length(), SwordRange - 20f, SpearReach),
            };
            float share = shape switch { Dagger => DaggerDamage, Sword => SwordDamage, _ => SpearDamage };

            HeldMove.Spawn<MercuryBlade>(player, item, aim, (int)(damage * share + 0.5f), knockback, MercuryBlade.Pack(reach, lastReach, up));
            lastReach = reach;
            up = !up;
        }

        public int BleedChance => 24;

        public Color SlashColor => new Color(200, 145, 155);

        public float SlashScale => 0.8f;

        public SlashStyle Style => SlashStyle.Cross;

        public override void SetDefaults()
        {
            // the sprite's own frame: the hand (HeldMove) is placed on it
            Item.width = 56;
            Item.height = 56;
            Item.damage = 32;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 2.5f;
            Item.value = Item.buyPrice(gold: 3);
            Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<SilverlightRapier>(1)
                .AddRecipeGroup("EterniaMythril", 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
