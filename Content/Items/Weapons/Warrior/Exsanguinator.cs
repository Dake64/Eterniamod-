using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Moves;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Endgame (Moon Lord / Luminite) tier -- DRAW AND INJECT (D-077, 2026-12-23): it is a syringe
    // (Projectiles.Warrior.Moves.SyringeThrust). Each thrust that lands draws a third of a barrel of
    // blood, three at most; the right click puts it all back at once, and the foe bursts from inside a
    // moment later. The blood is in THIS syringe and is spilt when another weapon is taken up. Until
    // 2026-12-23 it had the combo of every sword, with the Spectral Needle for a finisher.
    // tests/SwordDpsSourceSmokeTest.ps1 counts the whole round: three thrusts and a full injection, which
    // is a tenth better than thrusting alone (D-018: spending gives more than holding); a barrel a third
    // full is worse, so it pays to wait.
    public class Exsanguinator : ModItem, IBleedWeapon, IHeldMoves
    {
        public const int BarrelThirds = 3;

        // A thrust, and the injection's own stab, as shares of the item's damage and use time.
        public const float ThrustDamage = 1.0f;
        public const float ThrustTime = 1.0f;
        public const float InjectDamage = 0.6f;
        public const float InjectTime = 1.6f;

        // What bursts inside the foe for each third of the barrel.
        public const float BurstPerThird = 0.5f;

        public Color SwingColor => new Color(115, 250, 225);

        // The thirds of blood drawn (the owner's client).
        public int Blood { get; private set; }

        private uint lastHeld;

        public void Draw() => Blood = System.Math.Min(BarrelThirds, Blood + 1);

        public void Empty() => Blood = 0;

        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }

        public override void HoldItem(Player player)
        {
            if (Main.GameUpdateCount - lastHeld > 60)
            {
                Blood = 0;
            }

            lastHeld = Main.GameUpdateCount;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player) => player.altFunctionUse != 2 || player.whoAmI != Main.myPlayer || Blood > 0;

        public override float UseSpeedMultiplier(Player player) => 1f / (player.altFunctionUse == 2 ? InjectTime : ThrustTime);

        // The injection throws no slash.
        public override bool CanShoot(Player player) => player.altFunctionUse != 2;

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right) =>
            HeldMove.Spawn<SyringeThrust>(player, item, aim, (int)(damage * (right ? InjectDamage : ThrustDamage) + 0.5f), knockback,
                Blood + (right ? 10 : 0));

        public int BleedChance => 24;

        public Color SlashColor => new Color(120, 240, 220);

        public float SlashScale => 0.9f;

        public SlashStyle Style => SlashStyle.Phantom;

        public override void SetDefaults()
        {
            // the sprite's own frame: the hand (HeldMove) is placed on it
            Item.width = 68;
            Item.height = 68;
            Item.damage = 112;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 14;
            Item.useAnimation = 14;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 3.5f;
            Item.value = Item.buyPrice(gold: 24);
            Item.rare = ItemRarityID.Red;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<CrimsonRequiem>(1)
                .AddIngredient(ItemID.LunarBar, 12)
                .AddIngredient(ItemID.FragmentSolar, 10)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
