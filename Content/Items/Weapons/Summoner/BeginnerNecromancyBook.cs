using System.Collections.Generic;
using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Necromancer;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Summoner
{
    public class BeginnerNecromancyBook : ModItem, IHeldWeapon
    {
        // Held by its own look (D-069): the open book held out level, as the Grimoires are.
        public Vector2 HeldGrip => new Vector2(Item.width * 0.25f, Item.height * 0.85f);

        public Vector2 HeldMuzzle => new Vector2(Item.width * 0.5f, Item.height * 0.4f);

        public bool HeldFlash => false;

        public float HeldKickback => -3f;

        public Color HeldCircle(Player player) => new Color(160, 255, 128);

        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 36;
            Item.damage = 26;
            Item.DamageType = DamageClass.Magic; // the Necromancer is a Mage subclass
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.noMelee = true;
            Item.mana = 10;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item44;
            Item.shoot = ModContent.ProjectileType<SkeletonMinion>();
            Item.shootSpeed = 0f;
        }

        public override bool CanUseItem(Player player)
        {
            if (!SubclassLockHelper.PlayerHasSubclass(
                player,
                "Necromancer"))
            {
                return false;
            }

            var necro =
                player.GetModPlayer<NecromancerPlayer>();

            // No slot cap: you can raise more undead as long as there is still life left
            // to reserve.
            return necro.ReservedLifeFraction < 0.9f;
        }

        public override void ModifyTooltips(
            List<TooltipLine> tooltips)
        {
            SubclassLockHelper.AddTooltip(
                Mod,
                tooltips,
                "Necromancer");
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
            var necro =
                player.GetModPlayer<NecromancerPlayer>();

            if (necro.ReservedLifeFraction >= 0.9f)
            {
                return false;
            }

            Projectile.NewProjectile(
                source,
                player.Center,
                Vector2.Zero,
                type,
                damage,
                knockback,
                player.whoAmI);

            return false;
        }

        // No recipe on purpose: this is the Necromancer's PROMOTION reward, and
        // promotion only happens in hardmode. It used to be craftable from a Book +
        // 15 Bones, which handed you a hardmode-tier weapon before the dungeon.
    }
}
