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
    // A curse weapon of its own (not a CurseWeapon: it is subclass-locked, the promotion's reward),
    // so it says so -- ICurseWeapon keeps the flask up while it is held and counts it among the curse
    // spells that may draw on Cursed Energy (CurseArsenal).
    public class CursedApprenticeTome : ModItem, ICurseWeapon, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): drawn in the hand by Projectiles.Held.HeldWeapon, it
        // thrusts as it casts and opens a rune circle at its head (tools/weapons/CurseArsenal.js draws it).
        // (a tome: held level, like the Water Bolt)
        public Vector2 HeldGrip => HeldStaff.Grip(Item, false);
        public Vector2 HeldMuzzle => HeldStaff.Head(Item, false);
        public float HeldKickback => -4f;
        public bool HeldFlash => false;
        public Color HeldCircle(Player player) => new Color(192, 96, 255);

        public int EnergyCost => CursedMagePlayer.MinimumCastEnergy;

        public override void SetDefaults()
        {
            Item.damage = 28;
            Item.DamageType = DamageClass.Magic;
            Item.width = 32;
            Item.height = 34;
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

            // A cast spends Energy and nothing else: what you wear carries the Corruption
            // (2026-09-30; it built a point a cast).
            if (!cursed.ConsumeEnergy(
                cursed.EnergyCostOf(CursedMagePlayer.MinimumCastEnergy)))
            {
                return false;
            }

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
