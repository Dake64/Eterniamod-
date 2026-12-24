using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Endgame (Moon Lord / Luminite) tier -- FAST identity, the capstone bleeder.
    // Luminite-forged: lightning-fast swings and the highest bleed chance in the
    // line, so the wound never closes and Crimson Trail floods in.
    public class Exsanguinator : ModItem, IBleedWeapon, IHeldSwing
    {
        // ---- the held swing (D-069): it swings by hand (HeldSwing), down, up, then the FINISHER,
        // SPECTRAL NEEDLE, left in the nearest foe, bursting a moment later.
        // Not in the sword DPS test (no vanilla DPS pair at its tier): its combo adds nothing to one
        // foe's damage a second -- FinisherDamage + FinisherExtra = FinisherTime -- only its shape.
        public float FinisherDamage => 0.8f;

        public float FinisherTime => 1.4f;

        // What the finisher's own strike adds to ONE foe, as a share of the blade's damage.
        public const float FinisherExtra = 0.6f;

        public Color SwingColor => new Color(115, 250, 225);

        public void Finisher(Player player, Projectile swing, Vector2 point, int damage)
        {
            int target = 0;
            float best = 96f * 96f;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                float d = Vector2.DistanceSquared(npc.Center, point);

                if (npc.CanBeChasedBy() && d < best)
                {
                    best = d;
                    target = i + 1;
                }
            }

            HeldFinisher.Spawn<SpectralNeedle>(player, swing, point, (int)(damage * FinisherExtra + 0.5f), target);
        }

        public int BleedChance => 24;

        public Color SlashColor => new Color(120, 240, 220);

        public float SlashScale => 0.9f;

        public SlashStyle Style => SlashStyle.Phantom;

        public override void SetDefaults()
        {
            // the sprite's own frame: a held swing (HeldSwing) reaches as far as the blade is drawn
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
                .AddIngredient(ItemID.LunarBar, 16)
                .AddIngredient(ItemID.FragmentSolar, 10)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
