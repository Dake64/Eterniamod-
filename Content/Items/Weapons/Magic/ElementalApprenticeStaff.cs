using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // The Elementalist's promotion staff (the Wall of Flesh's reward; only an Elementalist casts
    // it). RALLY: a ball of your element, in its own form, that comes back to be batted (Mage.RallyOrb); every
    // strike fills your Elemental Link by 1, never while the infusion runs. 66 damage since 2026-10-01: at 28
    // it was 0.38x the Cursed Flames, the vanilla weapon of its stage.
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
        public Color HeldCircle(Player player) => HeldStaff.NearestBolt(player, ModContent.ProjectileType<RallyOrb>(), p => ElementalAttunement.ColorOf((int)p.ai[0]), new Color(255, 230, 160));

        // (what floats in its crescent is your element)
        public int HeldFrame(Player player) => player.GetModPlayer<ElementalistPlayer>().Element;

        // THE RALLY (D-077, 2026-12-24): the ball comes back from whatever it strikes; cast with it within reach
        // and the staff bats it, harder each time; the third time it bursts (Mage.RallyOrb).
        public const int MostBats = 3;
        public const float BatBonus = 0.2f;
        public const float BatReach = 120f;

        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 52;
            Item.height = 52;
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
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<RallyOrb>();
            Item.shootSpeed = 12f;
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
                ElementalSignature.AwakenedTextOf(ElementalSignature.Apprentice));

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

            // The balls on their way back, within reach: batted, all of them, instead of a new one.
            Vector2 aim = velocity.SafeNormalize(Vector2.UnitX * player.direction);
            float speed = velocity.Length();
            bool batted = false;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                if (RallyOrb.InReach(Main.projectile[i], player))
                {
                    ((RallyOrb)Main.projectile[i].ModProjectile).Bat((Main.MouseWorld - Main.projectile[i].Center).SafeNormalize(aim), speed);
                    batted = true;
                }
            }

            if (batted)
            {
                return false;
            }

            // Your element's ball. (The Link and the mastery come from casting -- ElementalistPlayer.OnConsumeMana
            // -- and the Apprentice's own Link from its strikes.) Awakened (the Elementalist's infusion,
            // 2026-10-01): two a cast, each a share of the hit.
            bool awakened = elementalist.Infused;
            var cast = new StaffCast(player, source, position, velocity, damage, knockback, elementalist.Element, awakened);

            for (int i = 0; i < (awakened ? 2 : 1); i++)
            {
                cast.Send<RallyOrb>(cast.Head(), awakened ? velocity.RotatedBy(MathHelper.ToRadians(i == 0 ? -7f : 7f)) : velocity, awakened ? ElementalSignature.AwakenedDualShare : 1f);
            }

            return false;
        }
    }
}
