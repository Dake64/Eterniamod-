using System.Collections.Generic;
using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Players;
using Eternia.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Magic
{
    public class ElementalApprenticeStaff : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;
            Item.damage = 34;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 5;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 3f;
            Item.noMelee = true;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item20;
            Item.shoot = ModContent.ProjectileType<FireBoltProjectile>();
            Item.shootSpeed = 10f;
        }

        public override bool CanUseItem(Player player)
        {
            return SubclassLockHelper.PlayerHasSubclass(
                player,
                "Elementalist");
        }

        public override void ModifyTooltips(
            List<TooltipLine> tooltips)
        {
            SubclassLockHelper.AddTooltip(
                Mod,
                tooltips,
                "Elementalist");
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
            var elementalist =
                player.GetModPlayer<ElementalistPlayer>();

            // The active element's bolt. Wind and Earth fell through to the FIRE bolt until
            // 2026-09-24; they fire the arsenal's bolt with their own element now. (The mastery
            // comes from casting -- ElementalistPlayer.OnConsumeMana -- not from here.)
            int element = elementalist.CurrentElement;

            if (element == 3 || element == 4)
            {
                Projectile.NewProjectile(
                    source,
                    position,
                    velocity,
                    ModContent.ProjectileType<ElementalArsenalBolt>(),
                    damage,
                    knockback,
                    player.whoAmI,
                    element);

                return false;
            }

            int projectileType = element switch
            {
                1 => ModContent.ProjectileType<IceBoltProjectile>(),
                2 => ModContent.ProjectileType<LightningBoltProjectile>(),
                _ => ModContent.ProjectileType<FireBoltProjectile>(),
            };

            Projectile.NewProjectile(
                source,
                position,
                velocity,
                projectileType,
                damage,
                knockback,
                player.whoAmI);

            return false;
        }
    }
}
