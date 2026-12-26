using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Moves;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Mechanical bosses tier -- THREE SOULS (D-077, 2026-12-24; Projectiles.Warrior.Moves.SoulStance), those
    // of the machines it is forged from: Might, wide heavy cuts; Sight, long thrusts; Fright, two
    // blades spinning. The right click passes to the next with a Prism Star. It keeps the soul it was
    // left with. Forged from Hallowed Bars and the three souls; a dependable bleed.
    // tests/SwordDpsSourceSmokeTest.ps1 counts each soul and the pass.
    public class HallowedBloodletter : ModItem, IBleedWeapon, IHeldMoves
    {
        // Each soul's stroke, as shares of the damage and the use time; Fright's strikes twice.
        public const float MightDamage = 1.35f;
        public const float MightTime = 1.3f;
        public const float SightDamage = 1.1f;
        public const float SightTime = 0.85f;
        public const float FrightDamage = 0.9f;
        public const float FrightTime = 1.2f;
        public const int FrightTurns = 2;

        // Passing to the next soul: its cut, and the star it bursts in.
        public const float PassDamage = 0.8f;
        public const float PassTime = 1.2f;
        public const float StarShare = 0.4f;

        // How much further than the steel the light of Might and the beam of Sight reach.
        public const float MightReach = 18f;
        public const float SightReach = 44f;

        public Color SwingColor => new Color(255, 190, 225);

        // The soul it fights with (the owner's client).
        private int soul;
        private bool other;

        public override bool AltFunctionUse(Player player) => true;

        // Only Might throws its slash: Sight reaches by itself, and Fright is all around.
        public override bool CanShoot(Player player) => player.altFunctionUse != 2 && soul == SoulStance.Might;

        public override float UseSpeedMultiplier(Player player) => 1f / (player.altFunctionUse == 2 ? PassTime
            : soul == SoulStance.Might ? MightTime : soul == SoulStance.Sight ? SightTime : FrightTime);

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right)
        {
            if (right)
            {
                soul = (soul + 1) % 3;
                HeldMove.Spawn<SoulStance>(player, item, aim, (int)(damage * PassDamage + 0.5f), knockback, 20f + soul);
                return;
            }

            float share = soul == SoulStance.Might ? MightDamage : soul == SoulStance.Sight ? SightDamage : FrightDamage;
            HeldMove.Spawn<SoulStance>(player, item, aim, (int)(damage * share + 0.5f), knockback, soul + (other ? 10f : 0f));
            other = !other;
        }

        public int BleedChance => 16;

        public Color SlashColor => new Color(175, 70, 130);

        public float SlashScale => 1.15f;

        public SlashStyle Style => SlashStyle.Shatter;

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
            Item.knockBack = 4f;
            Item.value = Item.buyPrice(gold: 6);
            Item.rare = ItemRarityID.Lime;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<QuicksilverFang>(1)
                .AddIngredient(ItemID.HallowedBar, 10)
                .AddIngredient(ItemID.SoulofMight, 5)
                .AddIngredient(ItemID.SoulofSight, 5)
                .AddIngredient(ItemID.SoulofFright, 5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
