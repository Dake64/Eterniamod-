using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Moves;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Dungeon tier -- THE SPINE (D-077, 2026-12-23): the sabre comes apart into its vertebrae, strung on
    // a cord of old blood, and lashes out fifteen tiles, over or under the walls in its way
    // (Projectiles.Warrior.Moves.VertebraLash). A tap cracks it once; held, it stays stretched, its
    // point after the cursor, gnawing whatever it touches. It throws no slash: its reach is its own.
    // The tap deals more a second, the hold holds a line. Until 2026-12-23 it had the combo of every
    // sword, with the Bone Jaws for a finisher.
    // tests/SwordDpsSourceSmokeTest.ps1 counts both (LashDamage over LashTime; HoldDamage every HoldTicks).
    public class BonewardenSabre : ModItem, IBleedWeapon, IHeldMoves
    {
        // How far its point goes from the hand.
        public const float LashReach = 240f;

        // The crack, and how long the lash takes, as shares of the item's damage and use time.
        public const float LashDamage = 1.7f;
        public const float LashTime = 1.25f;

        // Held stretched: a bite of this share of the damage every so many ticks.
        public const float HoldDamage = 0.9f;
        public const int HoldTicks = 12;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs((int)(LashReach / 16f));

        public Color SwingColor => new Color(240, 110, 80);

        public override float UseSpeedMultiplier(Player player) => 1f / LashTime;

        public override bool CanShoot(Player player) => false;

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right) =>
            HeldMove.Spawn<VertebraLash>(player, item, aim, (int)(damage * LashDamage + 0.5f), knockback);

        public int BleedChance => 20;

        public Color SlashColor => new Color(215, 185, 165);

        public float SlashScale => 0.9f;

        public SlashStyle Style => SlashStyle.Quick;

        public override void SetDefaults()
        {
            // the sprite's own frame: the hand (HeldMove) is placed on it
            Item.width = 68;
            Item.height = 68;
            Item.damage = 19;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 16;
            Item.useAnimation = 16;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 3f;
            Item.value = Item.buyPrice(silver: 95);
            Item.rare = ItemRarityID.Blue;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.channel = true;      // held, the spine stays stretched
        }

        // No recipe: this is DUNGEON LOOT. It seeds into Dungeon chests at world gen
        // (SwordsmanChestLoot) and also trickles from the Dungeon's undead
        // (SwordsmanDropsGlobalNPC) so existing worlds can still find it. That gates
        // it behind actually exploring the Dungeon instead of a soft Bone gate.
    }
}
