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
    public class CursedApprenticeTome : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 28;
            Item.DamageType = DamageClass.Magic;
            Item.width = 32;
            Item.height = 32;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<CursedBoltProjectile>();
            Item.shootSpeed = 10f;
        }

        public override bool CanUseItem(Player player)
        {
            if (!SubclassLockHelper.PlayerHasSubclass(
                player,
                "Cursed Mage"))
            {
                return false;
            }

            var cursed =
                player.GetModPlayer<CursedMagePlayer>();

            return cursed.CursedEnergy >=
                cursed.EnergyCostOf(CursedMagePlayer.MinimumCastEnergy);
        }

        // The price, as every curse weapon prints it (CurseWeapon.ModifyTooltips): Item.mana is
        // 0, so nothing else would show what a cast costs.
        public override void ModifyTooltips(
            List<TooltipLine> tooltips)
        {
            var cursed = Main.LocalPlayer.GetModPlayer<CursedMagePlayer>();

            int at = tooltips.FindLastIndex(t => t.Mod == "Terraria" && (t.Name == "Knockback" || t.Name == "Speed" || t.Name == "CritChance" || t.Name == "Damage"));

            tooltips.InsertRange(at >= 0 ? at + 1 : tooltips.Count, new List<TooltipLine>
            {
                new TooltipLine(Mod, "CurseCost", $"Costs {cursed.EnergyCostOf(CursedMagePlayer.MinimumCastEnergy)} Cursed Energy, 2 back on a hit") { OverrideColor = CurseWeapon.CurseCostColor },
                new TooltipLine(Mod, "CurseCorruption", "Cursed Mage: builds 1 Corruption a cast") { OverrideColor = CurseWeapon.CurseCostColor },
            });

            SubclassLockHelper.AddTooltip(
                Mod,
                tooltips,
                "Cursed Mage");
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
            var cursed =
                player.GetModPlayer<CursedMagePlayer>();

            if (!cursed.ConsumeEnergy(
                cursed.EnergyCostOf(CursedMagePlayer.MinimumCastEnergy)))
            {
                return false;
            }

            cursed.AddTemporaryCorruption(1);

            Projectile.NewProjectile(
                source,
                position,
                velocity,
                type,
                damage,
                knockback,
                player.whoAmI);

            return false;
        }

        // No recipe on purpose: this is the Cursed Mage's PROMOTION reward, and
        // promotion only happens in hardmode. It used to be craftable from a Book +
        // Fallen Star, which handed you a hardmode-tier weapon in the first minutes.
    }
}
