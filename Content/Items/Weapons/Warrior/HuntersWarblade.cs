using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Moves;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Gold tier -- A TRICK WEAPON (D-077, 2026-12-24; Projectiles.Warrior.Moves.TrickBlade): folded, a
    // quick short cleaver; unfolded, its blade on the end of a pole, slow and heavy, the only form that
    // throws its slash. The right click changes it, and the change strikes too: the Gut Hook of D-069.
    // It hunts wounded prey (SwordIdentityGlobalItem). The form stays until it is changed again.
    // tests/SwordDpsSourceSmokeTest.ps1 counts each form and changing over and over.
    public class HuntersWarblade : ModItem, IBleedWeapon, IHeldMoves
    {
        // How far the pole carries the blade.
        public const float PoleReach = 48f;

        // A cut of each form, and the change (with its hook), as shares of the damage and the use time.
        public const float ShortDamage = 0.85f;
        public const float ShortTime = 0.7f;
        public const float LongDamage = 1.5f;
        public const float LongTime = 1.5f;
        public const float ChangeDamage = 1.1f;
        public const float ChangeTime = 1.1f;
        public const float HookShare = 0.35f;

        public Color SwingColor => new Color(215, 60, 60);

        // Unfolded? (the owner's client; it stays as it was left)
        private bool unfolded;
        private bool up;

        public override bool AltFunctionUse(Player player) => true;

        public override float UseSpeedMultiplier(Player player) =>
            1f / (player.altFunctionUse == 2 ? ChangeTime : unfolded ? LongTime : ShortTime);

        // Only the long blade throws its slash.
        public override bool CanShoot(Player player) => player.altFunctionUse != 2 && unfolded;

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right)
        {
            if (right)
            {
                unfolded = !unfolded;
                up = unfolded;
                HeldMove.Spawn<TrickBlade>(player, item, aim, (int)(damage * ChangeDamage + 0.5f), knockback, 20f + (unfolded ? 10f : 0f));
                return;
            }

            HeldMove.Spawn<TrickBlade>(player, item, aim, (int)(damage * (unfolded ? LongDamage : ShortDamage) + 0.5f), knockback,
                (unfolded ? 10f : 0f) + (up ? 1f : 0f));
            up = !up;
        }

        // Signature bleed chance (percent); tuned further by Bleed affinity.
        public int BleedChance => 14;

        public Color SlashColor => new Color(195, 45, 55);

        public float SlashScale => 1.0f;

        public SlashStyle Style => SlashStyle.Lunge;

        public override void SetDefaults()
        {
            // the sprite's own frame: the hand (HeldMove) is placed on it
            Item.width = 52;
            Item.height = 52;
            Item.damage = 15;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 21;
            Item.useAnimation = 21;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4f;
            Item.value = Item.buyPrice(silver: 55);
            Item.rare = ItemRarityID.Blue;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<SerratedIronBlade>(1)
                .AddRecipeGroup("EterniaGold", 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
