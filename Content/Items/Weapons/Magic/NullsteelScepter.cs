using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // The Nullsteel rung of the Mage ladder: a ball of dense soul-metal on a spring you cannot see. It strikes as
    // hard as you swing it.
    public class NullsteelScepter : ModItem, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): drawn in the hand by Projectiles.Held.HeldWeapon, it
        // thrusts as it casts and opens a rune circle at its head (tools/weapons/MageScepters.js draws it).
        // (held level like a gun: the hand on its dark hilt, the sphere from its claws)
        public Vector2 HeldGrip => new Vector2(12f, 18f);
        public Vector2 HeldMuzzle => new Vector2(46f, 17f);
        public float HeldKickback => -4f;
        public bool HeldFlash => false;
        public Color HeldCircle(Player player) => new Color(155, 67, 239);

        // THE NULL SPHERE (D-077, 2026-12-24): held, a ball of soul metal hangs from the cursor by a spring and strikes
        // by its speed; let go, it falls in on itself (Projectiles.Mage.NullSphere). Shares of the hit.
        public const float Reach = 520f;
        public const float SlowShare = 0.5f;
        public const float FastShare = 1.55f;
        public const float FastAt = 20f;            // pixels a tick
        public const float CollapseShare = 1f;
        public const float CollapseRadius = 92f;

        public static float ShareAt(float speed) => MathHelper.Lerp(SlowShare, FastShare, MathHelper.Clamp((speed - 2f) / (FastAt - 2f), 0f, 1f));

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var cast = new StaffCast(player, source, position, velocity, damage, knockback);
            cast.Send<NullSphere>(cast.Head(44f), velocity);
            return false;
        }

        // (its head is empty while the sphere is out)
        public int HeldFrame(Player player) => StaffSpell.Find<NullSphere>(player) != null ? 1 : 0;

        public override void SetDefaults()
        {
            Item.width = 60;
            Item.height = 34;
            Item.damage = 44;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 8;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 3f;
            Item.value = Item.sellPrice(gold: 6);
            Item.rare = ItemRarityID.Lime;
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;
            Item.crit = 8;
            Item.shoot = ModContent.ProjectileType<NullSphere>();
            Item.channel = true;
            Item.shootSpeed = 11f;
        }

        public override void AddRecipes() =>
            CreateRecipe().AddIngredient<ReveniteScepter>(1).AddIngredient<NullsteelBar>(10).AddTile(TileID.MythrilAnvil).Register();
    }
}
