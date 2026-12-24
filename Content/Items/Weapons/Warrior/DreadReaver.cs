using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Moves;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Eye of Cthulhu tier -- THE REAPER (D-077, 2026-12-24; Projectiles.Warrior.Moves.HarvestCut): its
    // strokes go from far to near and drag what they catch toward you; the third is the harvest, all
    // around, and a foe with little life left takes RipeDamage times as much from it (never a boss).
    // tests/SwordDpsSourceSmokeTest.ps1 counts the round of three.
    public class DreadReaver : ModItem, IBleedWeapon, IHeldMoves
    {
        public const int Strokes = 3;

        // The harvest and the circle it sweeps (Finishers.Reap), as shares of the damage and the use time.
        public const float HarvestDamage = 1.1f;
        public const float HarvestTime = 1.4f;
        public const float ReapShare = 0.4f;

        // Below this share of its life a foe is ripe, and the harvest hits it this much harder.
        public const float RipeLife = 0.2f;
        public const float RipeDamage = 2f;

        public Color SwingColor => new Color(225, 40, 55);

        // This use's step, and its pace (the owner's client).
        private MoveCombo round;
        private float pace = 1f;

        // The pace is taken as the use begins.
        public override float UseSpeedMultiplier(Player player)
        {
            if (player.whoAmI == Main.myPlayer && player.itemAnimation <= 0)
            {
                pace = round.Peek(Strokes) == Strokes - 1 ? HarvestTime : 1f;
            }

            return 1f / pace;
        }

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right)
        {
            int step = round.Take(Strokes, player.itemAnimationMax);
            HeldMove.Spawn<HarvestCut>(player, item, aim, (int)(damage * (step == Strokes - 1 ? HarvestDamage : 1f) + 0.5f), knockback, step);
        }

        public int BleedChance => 8;

        public Color SlashColor => new Color(135, 25, 30);

        public float SlashScale => 1.4f;

        public SlashStyle Style => SlashStyle.Growing;

        public override void SetDefaults()
        {
            // the sprite's own frame: the hand (HeldMove) is placed on it
            Item.width = 64;
            Item.height = 64;
            Item.damage = 19;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 28;
            Item.useAnimation = 28;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6f;
            Item.value = Item.buyPrice(silver: 75);
            Item.rare = ItemRarityID.Blue;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        // No recipe: this is a DROP from the Eye of Cthulhu (see
        // SwordsmanDropsGlobalNPC), so the Eye-of-Cthulhu-tier sword is actually
        // gated behind the Eye of Cthulhu instead of a soft material gate.
    }
}
