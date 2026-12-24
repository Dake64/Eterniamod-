using System.Collections.Generic;
using Microsoft.Xna.Framework;

using Eternia.Content.Progression;
using Eternia.Content.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Promotion
{
    // The Infinity Mage's promotion tome: cheap and quick, the book that teaches the well (every
    // cast fills it by rhythm). It fires a PAGE of the well -- the Infinity arsenal's ManaBolt in
    // its own look -- since 2026-09-25: until then it fired the Elementalist's fire bolt, which only
    // burns for an Elementalist, so in the Infinity Mage's hands it was a fireball that did nothing
    // a fireball does.
    public class InfinityTome : SubclassLockedItem, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): a tome, held level like the Water Bolt, thrusting as it
        // casts, a rune circle in mana's blue at its fore-edge (tools/weapons/Promotion.js draws it).
        public Vector2 HeldGrip => HeldStaff.Grip(Item, false);
        public Vector2 HeldMuzzle => HeldStaff.Head(Item, false);
        public float HeldKickback => -5f;
        public bool HeldFlash => false;
        public Color HeldCircle(Player player) => new Color(90, 168, 255);

        protected override string RequiredSubclass => "Infinity Mage";

        // Its own book (the lemniscate on blue, tools/gen_items.ps1); it borrowed the Cursed
        // Apprentice Tome's art until the Infinity Mage pass (2026-09-23).
        protected override string TexturePath =>
            "ETERNIA/Content/Items/Weapons/Promotion/InfinityTome";

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 34;
            Item.damage = 26;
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
            Item.shoot = ModContent.ProjectileType<ManaBolt>();
            Item.shootSpeed = 10f;
            Item.autoReuse = true;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, ManaBolt.Page);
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
        }
    }
}
