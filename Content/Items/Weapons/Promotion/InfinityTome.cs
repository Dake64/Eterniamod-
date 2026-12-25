using System.Collections.Generic;
using Microsoft.Xna.Framework;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Infinity;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Promotion
{
    // The Infinity Mage's promotion tome: cheap and quick, the book that teaches the well (every
    // cast fills it by rhythm).
    //
    // TALISMANS (D-077, 2026-12-24): its pages fly out and stick to the foe, inked with the sign of the well, up
    // to six on one; the right button burns them all, one after another, and the sixth closes the seal
    // (Projectiles.Infinity.Talisman). It threw the arsenal's bolt as a page until then.
    public class InfinityTome : SubclassLockedItem, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): an open book, held level, thrusting as it casts, a rune
        // circle in mana's blue at its edge (tools/weapons/InfinityArsenal.js draws it).
        public Vector2 HeldGrip => HeldStaff.Grip(Item, false);
        public Vector2 HeldMuzzle => HeldStaff.Head(Item, false);
        public float HeldKickback => -5f;
        public bool HeldFlash => false;
        public Color HeldCircle(Player player) => new Color(90, 168, 255);

        // Shares of the hit.
        public const int MostPages = 6;
        public const int PageTicks = 600;
        public const float BurnShare = 0.6f;
        public const float SealShare = 1.4f;        // the whole seal's own burst, on top
        public const float BurnRadius = 44f;

        // (its strip of charms is paid out, fold by fold, with every two that are stuck)
        public int HeldFrame(Player player) => System.Math.Min(3, (Talisman.Stuck(player).Count + 1) / 2);

        protected override string RequiredSubclass => "Infinity Mage";

        // Its own book (the lemniscate on blue); it borrowed the Cursed Apprentice Tome's art until the
        // Infinity Mage pass (2026-09-23).
        protected override string TexturePath =>
            "ETERNIA/Content/Items/Weapons/Promotion/InfinityTome";

        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 48;
            Item.height = 38;
            Item.damage = 38;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 8;
            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item9;
            Item.shoot = ModContent.ProjectileType<Talisman>();
            Item.shootSpeed = 13f;
            Item.autoReuse = true;
        }

        // Burning the pages costs nothing: they were paid for.
        public override bool AltFunctionUse(Player player) => Talisman.Stuck(player).Count > 0;

        public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
        {
            if (player.altFunctionUse == 2)
            {
                mult = 0f;
            }
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var cast = new StaffCast(player, source, position, velocity, damage, knockback);

            if (cast.Right)
            {
                Talisman.BurnAll(player);
                return false;
            }

            cast.Cast<Talisman>(cast.Head(24f), velocity.RotatedByRandom(0.05f));
            return false;
        }

        // Part of the arsenal: its pages fill the well (InfinityOverflow.IsArsenal).
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            base.ModifyTooltips(tooltips);
            tooltips.Add(new TooltipLine(Mod, "EterniaInfinityArsenal", InfinityOverflow.ArsenalText)
            {
                OverrideColor = InfinityOverflow.OverflowColor
            });
            tooltips.Add(new TooltipLine(Mod, "EterniaInfinitySignature", $"SIGNATURE - Talismans: each page sticks to the foe, {MostPages} at most; right click burns them all for no mana, one after another, and the {MostPages}th closes a seal that bursts")
            {
                OverrideColor = InfinityOverflow.OverflowColor
            });
        }
    }
}
