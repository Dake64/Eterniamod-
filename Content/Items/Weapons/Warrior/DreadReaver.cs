using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Gold / Eye of Cthulhu tier -- HEAVY identity. A slow, brutal reaver: big hits
    // but a LOW Bleed chance. It is built to bank Crimson Trail with heavy blows and
    // cash it in on techniques, rather than to keep a fast bleed going.
    public class DreadReaver : ModItem, IBleedWeapon, IHeldSwing
    {
        // ---- the held swing (D-069): it swings by hand (HeldSwing), down, up, then the FINISHER,
        // REAP, a crimson circle swept all around the reaper.
        // What the combo adds is counted in tests/SwordDpsSourceSmokeTest.ps1 (FinisherDamage,
        // FinisherTime, FinisherExtra).
        public float FinisherDamage => 1.3f;

        public float FinisherTime => 1.4f;

        // What the finisher's own strike adds to ONE foe, as a share of the blade's damage.
        public const float FinisherExtra = 0.4f;

        public Color SwingColor => new Color(225, 40, 55);

        public void Finisher(Player player, Projectile swing, Vector2 point, int damage) =>
            HeldFinisher.Spawn<Reap>(player, swing, player.MountedCenter, (int)(damage * FinisherExtra + 0.5f));

        public int BleedChance => 8;

        public Color SlashColor => new Color(135, 25, 30);

        public float SlashScale => 1.4f;

        public SlashStyle Style => SlashStyle.Growing;

        public override void SetDefaults()
        {
            // the sprite's own frame: a held swing (HeldSwing) reaches as far as the blade is drawn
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
