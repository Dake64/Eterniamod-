using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Warrior;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Adamantite / Titanium tier -- HEAVY identity. A massive, slow cleaver: huge
    // per-hit damage but a low bleed chance. Left click is the normal wide crescent; RIGHT click
    // CHANNELS a blood charge (SanguineCharge) that releases one brutal, scaled guillotine cut --
    // the "guillotine of blood" its name promises. Big blows and Crimson Trail banking.
    public class SanguineCleaver : ModItem, IBleedWeapon, IHeldSwing
    {
        // ---- the held swing (D-069): it swings by hand (HeldSwing), down, up, then the FINISHER,
        // BLOOD WAVE, a wave of blood rolling on along the floor.
        // What the combo adds is counted in tests/SwordDpsSourceSmokeTest.ps1 (FinisherDamage,
        // FinisherTime, FinisherExtra).
        public float FinisherDamage => 1.3f;

        public float FinisherTime => 1.4f;

        // What the finisher's own strike adds to ONE foe, as a share of the blade's damage.
        public const float FinisherExtra = 0.45f;

        public Color SwingColor => new Color(235, 40, 55);

        public void Finisher(Player player, Projectile swing, Vector2 point, int damage) =>
            HeldFinisher.Spawn<BloodWave>(player, swing, point, (int)(damage * FinisherExtra + 0.5f));

        public int BleedChance => 10;

        public Color SlashColor => new Color(115, 18, 24);

        public float SlashScale => 1.6f;

        public SlashStyle Style => SlashStyle.Wide;

        public override void SetDefaults()
        {
            // the sprite's own frame: a held swing (HeldSwing) reaches as far as the blade is drawn
            Item.width = 80;
            Item.height = 80;
            Item.damage = 48;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6.5f;
            Item.value = Item.buyPrice(gold: 4);
            Item.rare = ItemRarityID.LightPurple;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        // Right click charges the guillotine.
        public override bool AltFunctionUse(Player player) => true;

        // Left click = normal wide swing. Right click = a channelled charge: switch the item to a
        // held "shoot" pose and mark it as a channel item so player.channel stays true while the
        // button is down (the charge projectile reads that).
        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                Item.channel = true;
                Item.useStyle = ItemUseStyleID.Shoot;
                Item.UseSound = null; // the charge/release has its own feel; no swing sound
                Item.noUseGraphic = false; // held out while it charges (no HeldSwing on the right click)
            }
            else
            {
                Item.channel = false;
                Item.useStyle = ItemUseStyleID.Swing;
                Item.UseSound = null;      // the left click is a held swing (D-069): HeldSwing sounds and draws it
                Item.noUseGraphic = true;
            }

            return true;
        }

        public override bool Shoot(
            Player player,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int type,
            int damage,
            float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                // Spawn the held charge once per channel; suppress the normal slash.
                if (player.whoAmI == Main.myPlayer &&
                    player.ownedProjectileCounts[ModContent.ProjectileType<SanguineCharge>()] == 0)
                {
                    Projectile.NewProjectile(
                        source, player.MountedCenter, Vector2.Zero,
                        ModContent.ProjectileType<SanguineCharge>(),
                        0, 0f, player.whoAmI);
                }

                return false;
            }

            // Left click: let the normal CrimsonSlash fire (item.shoot).
            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaAdamantite", 14)
                .AddIngredient(ItemID.Wood, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
