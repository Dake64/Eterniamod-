using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Chlorophyte tier -- FAST identity. A living, whirring blade: quick swings and
    // a very high bleed chance that keeps the wound flowing between technique bursts.
    public class ChlorophyteHemoblade : ModItem, IBleedWeapon, IHeldSwing
    {
        // ---- the held swing (D-069): it swings by hand (HeldSwing), down, up, then the FINISHER,
        // BLOOM, five blood-veined petals that hunt (a fifth each).
        // Not in the sword DPS test (no vanilla DPS pair at its tier): its combo adds nothing to one
        // foe's damage a second -- FinisherDamage + FinisherExtra = FinisherTime -- only its shape.
        public float FinisherDamage => 1f;

        public float FinisherTime => 1.4f;

        // What the finisher's own strike adds to ONE foe, as a share of the blade's damage.
        public const float FinisherExtra = 0.4f;

        public Color SwingColor => new Color(125, 235, 105);

        public void Finisher(Player player, Projectile swing, Vector2 point, int damage)
        {
            for (int i = 0; i < LeafPetal.Petals; i++)
            {
                HeldFinisher.Spawn<LeafPetal>(player, swing, point, (int)(damage * FinisherExtra / LeafPetal.Petals + 0.5f), i);
            }
        }

        public int BleedChance => 22;

        public Color SlashColor => new Color(125, 205, 115);

        public float SlashScale => 0.85f;

        public SlashStyle Style => SlashStyle.Homing;

        public override void SetDefaults()
        {
            // the sprite's own frame: a held swing (HeldSwing) reaches as far as the blade is drawn
            Item.width = 68;
            Item.height = 68;
            Item.damage = 64;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 15;
            Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 3f;
            Item.value = Item.buyPrice(gold: 7);
            Item.rare = ItemRarityID.Lime;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 16)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
