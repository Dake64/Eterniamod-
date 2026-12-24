using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // The Revenite rung of the sword ladder: sits just under Molten Gutripper in raw damage, but
    // carries the highest bleed chance in pre-Hardmode. Soul-metal wants to open wounds.
    // The alternative to the Hellstone path -- earned by mining deep instead of braving the
    // underworld.
    public class ReveniteCleaver : ModItem, IBleedWeapon, IHeldSwing
    {
        // ---- the held swing (D-069): it swings by hand (HeldSwing), down, up, then the FINISHER,
        // HEARTBEAT, three pulses on the revenant's beat (a third each).
        // What the combo adds is counted in tests/SwordDpsSourceSmokeTest.ps1 (FinisherDamage,
        // FinisherTime, FinisherExtra).
        public float FinisherDamage => 1.3f;

        public float FinisherTime => 1.4f;

        // What the finisher's own strike adds to ONE foe, as a share of the blade's damage.
        public const float FinisherExtra = 0.45f;

        public Color SwingColor => new Color(110, 235, 165);

        public void Finisher(Player player, Projectile swing, Vector2 point, int damage) =>
            HeldFinisher.Spawn<Heartbeat>(player, swing, point, (int)(damage * FinisherExtra / Heartbeat.Beats + 0.5f));

        // Best bleed chance available before Hardmode -- this is the weapon's identity.
        public int BleedChance => 22;

        public Color SlashColor => new Color(200, 80, 110);

        public float SlashScale => 1f;

        public SlashStyle Style => SlashStyle.Braking;

        public override void SetDefaults()
        {
            // the sprite's own frame: a held swing (HeldSwing) reaches as far as the blade is drawn
            Item.width = 68;
            Item.height = 68;
            Item.damage = 22;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 5f;
            Item.value = Item.sellPrice(silver: 90);
            Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.crit = 5;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ReveniteBar>(14)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
