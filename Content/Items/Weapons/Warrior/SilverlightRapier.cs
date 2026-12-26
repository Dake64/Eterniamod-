using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Moves;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Silver tier -- IT NEVER CUTS (D-077, 2026-12-24; Projectiles.Warrior.Moves.SilverStitch): three
    // straight thrusts and a lunge that shoots a needle of light on. The right click passes through the
    // foe to stand behind it, untouchable for as long as it takes, once every PassTicks. A very high
    // Bleed chance: it opens the wound faster than anything here.
    // tests/SwordDpsSourceSmokeTest.ps1 counts the round of four and the pass.
    public class SilverlightRapier : ModItem, IBleedWeapon, IHeldMoves
    {
        public const int Stitches = 4;

        // A thrust, the lunge (and its needle) and the pass, as shares of the damage and the use time.
        public const float ThrustDamage = 0.8f;
        public const float ThrustTime = 0.8f;
        public const float LungeDamage = 1.3f;
        public const float LungeTime = 1.4f;
        public const float NeedleShare = 0.3f;
        public const float PassDamage = 1.5f;
        public const float PassTime = 1.5f;

        // Ticks from one pass to the next, and how many of them nothing can touch the swordsman.
        public const int PassTicks = 90;
        public const int PassSafe = 14;

        public Color SwingColor => new Color(250, 215, 230);

        private MoveCombo round;
        private float pace = 1f;
        private uint passAt;

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player) =>
            player.altFunctionUse != 2 || player.whoAmI != Main.myPlayer || Main.GameUpdateCount >= passAt;

        // The pass throws no slash.
        public override bool CanShoot(Player player) => player.altFunctionUse != 2;

        // The pace is taken as the use begins.
        public override float UseSpeedMultiplier(Player player)
        {
            if (player.whoAmI == Main.myPlayer && player.itemAnimation <= 0)
            {
                pace = player.altFunctionUse == 2 ? PassTime : round.Peek(Stitches) == SilverStitch.Lunge ? LungeTime : ThrustTime;
            }

            return 1f / pace;
        }

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right)
        {
            if (right)
            {
                passAt = Main.GameUpdateCount + PassTicks;
                player.SetImmuneTimeForAllTypes(System.Math.Max(player.immuneTime, PassSafe));
                HeldMove.Spawn<SilverStitch>(player, item, aim, (int)(damage * PassDamage + 0.5f), knockback, SilverStitch.Pass);
                return;
            }

            int step = round.Take(Stitches, player.itemAnimationMax);
            HeldMove.Spawn<SilverStitch>(player, item, aim, (int)(damage * (step == SilverStitch.Lunge ? LungeDamage : ThrustDamage) + 0.5f), knockback, step);
        }

        public int BleedChance => 24;

        public Color SlashColor => new Color(235, 95, 120);

        public float SlashScale => 0.75f;

        public SlashStyle Style => SlashStyle.Lance;

        // Lance multiplies this by 1.7 at spawn (CrimsonSlash.ConfigureForStyle), so the needle
        // still runs at ~12 px/tick: the quickest of the three starters, no longer the 25 it was.
        public float SlashSpeed => 7f;

        public override void SetDefaults()
        {
            // the sprite's own frame: the hand (HeldMove) is placed on it
            Item.width = 52;
            Item.height = 52;
            Item.damage = 10;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 16;
            Item.useAnimation = 16;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 2.5f;
            Item.value = Item.buyPrice(silver: 40);
            Item.rare = ItemRarityID.White;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<TrainingBlade>(1)
                .AddRecipeGroup("EterniaSilver", 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
