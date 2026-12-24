using Microsoft.Xna.Framework;
using Eternia.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Promotion
{
    public class ArcaneFocus : SubclassLockedItem, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): a lyre held up by its sound box, thrust forward as it
        // plays, a violet rune circle at its horn (tools/weapons/Promotion.js draws it).
        public Vector2 HeldGrip => new Vector2(12f, 28f);
        public Vector2 HeldMuzzle => new Vector2(28f, 6f);
        public float HeldKickback => -4f;
        public bool HeldFlash => false;
        public Color HeldCircle(Player player) => new Color(176, 96, 255);

        protected override string RequiredSubclass => "Arcane Bard";

        protected override string TexturePath =>
            "ETERNIA/Content/Items/Weapons/Promotion/ArcaneFocus";

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 34;
            Item.damage = 30;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 5;
            Item.useTime = 22;
            Item.useAnimation = 22;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item20;
            Item.shoot = ModContent.ProjectileType<IceBoltProjectile>();
            Item.shootSpeed = 9f;
            Item.autoReuse = true;
        }
    }
}
