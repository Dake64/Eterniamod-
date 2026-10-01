using System.Collections.Generic;
using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Players;
using Eternia.Content.Progression;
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
            Item.damage = 28;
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

            // Your element's bolt. Wind and Earth fell through to the FIRE bolt until 2026-09-24;
            // they fire the arsenal's bolt with their own element now. Water fires the ice bolt
            // (Ice's until 2026-10-01). (The mastery comes from casting --
            // ElementalistPlayer.OnConsumeMana -- not from here.)
            int element = elementalist.Element;

            // Awakened (the Elementalist's infusion, 2026-10-01): two bolts a cast, three quarters
            // each.
            bool awakened = elementalist.Infused;
            int shots = awakened ? 2 : 1;
            int dealt = awakened ? System.Math.Max(1, (int)(damage * ElementalSignature.AwakenedDualShare)) : damage;

            for (int i = 0; i < shots; i++)
            {
                Vector2 aim = awakened ? velocity.RotatedBy(MathHelper.ToRadians(i == 0 ? -5f : 5f)) : velocity;

                if (element == ElementalAttunement.Wind || element == ElementalAttunement.Earth)
                {
                    Projectile.NewProjectile(
                        source,
                        position,
                        aim,
                        ModContent.ProjectileType<ElementalArsenalBolt>(),
                        dealt,
                        knockback,
                        player.whoAmI,
                        element,
                        ElementalSignature.None,
                        awakened ? 1f : 0f);

                    continue;
                }

                int projectileType = element == ElementalAttunement.Water
                    ? ModContent.ProjectileType<IceBoltProjectile>()
                    : ModContent.ProjectileType<FireBoltProjectile>();

                Projectile.NewProjectile(
                    source,
                    position,
                    aim,
                    projectileType,
                    dealt,
                    knockback,
                    player.whoAmI);
            }

            return false;
        }
    }
}
