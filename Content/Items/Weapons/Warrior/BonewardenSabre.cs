using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Dungeon tier -- FAST identity. A wicked bone sabre: quick swings and a high
    // Bleed chance, crafted from the bones the Dungeon's skeletons drop. (A real
    // Dungeon-chest drop is a candidate for the second obtention pass.)
    public class BonewardenSabre : ModItem, IBleedWeapon, IHeldSwing
    {
        // ---- the held swing (D-069): it swings by hand (HeldSwing), down, up, then the FINISHER,
        // BONE JAWS, two rows of teeth snapping shut.
        // What the combo adds is counted in tests/SwordDpsSourceSmokeTest.ps1 (FinisherDamage,
        // FinisherTime, FinisherExtra).
        public float FinisherDamage => 1.3f;

        public float FinisherTime => 1.4f;

        // What the finisher's own strike adds to ONE foe, as a share of the blade's damage.
        public const float FinisherExtra = 0.45f;

        public Color SwingColor => new Color(240, 110, 80);

        public void Finisher(Player player, Projectile swing, Vector2 point, int damage) =>
            HeldFinisher.Spawn<BoneJaws>(player, swing, point, (int)(damage * FinisherExtra + 0.5f));

        public int BleedChance => 20;

        public Color SlashColor => new Color(215, 185, 165);

        public float SlashScale => 0.9f;

        public SlashStyle Style => SlashStyle.Quick;

        public override void SetDefaults()
        {
            // the sprite's own frame: a held swing (HeldSwing) reaches as far as the blade is drawn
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
        }

        // No recipe: this is DUNGEON LOOT. It seeds into Dungeon chests at world gen
        // (SwordsmanChestLoot) and also trickles from the Dungeon's undead
        // (SwordsmanDropsGlobalNPC) so existing worlds can still find it. That gates
        // it behind actually exploring the Dungeon instead of a soft Bone gate.
    }
}
