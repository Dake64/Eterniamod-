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
    // The Elementalist's promotion staff (the Wall of Flesh's reward; only an Elementalist casts
    // it). It fires your element -- in your element's own form -- and APPRENTICE: every bolt that
    // strikes fills your Elemental Link by 1, never while the infusion runs. It fired the fire bolt
    // or the ice bolt (the Eternal's wand's) until 2026-10-01, at 28 damage: 0.38x the Cursed
    // Flames, the vanilla weapon of its stage. 66 now, 0.9x.
    public class ElementalApprenticeStaff : ModItem, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): drawn in the hand by Projectiles.Held.HeldWeapon, it
        // thrusts as it casts and opens a rune circle at its head (tools/weapons/ElementalArsenal.js draws it).
        // (its circle takes the colour of the element just cast)
        public Vector2 HeldGrip => HeldStaff.Grip(Item, true);
        public Vector2 HeldMuzzle => HeldStaff.Head(Item, true);
        public bool HeldDiagonal => true;
        public float HeldKickback => -5f;
        public bool HeldFlash => false;
        public Color HeldCircle(Player player) => HeldStaff.NearestBolt(player, ModContent.ProjectileType<ElementalArsenalBolt>(), p => ElementalAttunement.ColorOf((int)p.ai[0]), new Color(255, 230, 160));

        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 48;
            Item.height = 48;
            Item.damage = 66;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 8;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 3f;
            Item.noMelee = true;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item20;
            Item.shoot = ModContent.ProjectileType<ElementalArsenalBolt>();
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
            ElementalStaff.AddArsenalLines(Mod, tooltips, -1, ElementalSignature.Apprentice,
                $"two bolts at once, {(int)(ElementalSignature.AwakenedDualShare * 100)}% each");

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

            // Your element's bolt, in its form. Wind and Earth fell through to the FIRE bolt until
            // 2026-09-24. (The Link and the mastery come from casting --
            // ElementalistPlayer.OnConsumeMana -- and the Apprentice's own Link from its strikes.)
            int element = elementalist.Element;

            // Awakened (the Elementalist's infusion, 2026-10-01): two bolts a cast, three quarters
            // each.
            bool awakened = elementalist.Infused;
            int shots = awakened ? 2 : 1;
            int dealt = awakened ? System.Math.Max(1, (int)(damage * ElementalSignature.AwakenedDualShare)) : damage;

            for (int i = 0; i < shots; i++)
            {
                Vector2 aim = awakened ? velocity.RotatedBy(MathHelper.ToRadians(i == 0 ? -5f : 5f)) : velocity;

                Projectile.NewProjectile(
                    source,
                    position,
                    aim,
                    ModContent.ProjectileType<ElementalArsenalBolt>(),
                    dealt,
                    knockback,
                    player.whoAmI,
                    element,
                    ElementalSignature.Apprentice,
                    awakened ? 1f : 0f);
            }

            return false;
        }
    }
}
