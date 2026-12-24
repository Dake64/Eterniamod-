using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Fighter.Moves;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // Iron-tier fist weapon: a bit more punch, same fast rhythm. Builds the Combo
    // counter like all fists.
    //
    // Signature -- THROUGH: the punch goes through the first enemy and hits a second.
    // Cold iron does not stop for a body.
    //
    // ONE PUNCH (D-077, 2026-12-24): hold the button and the fist waits at the hip, gathering a BREATH for
    // every punch it does not throw while the feet stand still, up to three. Let go: one straight blow
    // through everyone in the row, DamageOf the breaths and as far as ReachOf them. A quick click is a
    // plain punch (Projectiles.Fighter.Moves.OnePunch).
    public class IronKnuckles : ModItem, IFistWeapon
    {
        public const int Breaths = 3;
        public const float BreathDamage = 1.25f;    // each breath, in punches
        public const float Still = 0.6f;            // pixels a tick: faster than this is not standing still

        public static float DamageOf(int breaths) => 1f + BreathDamage * breaths;

        public static float ReachOf(int breaths) => 90f + 90f * breaths;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs((int)(DamageOf(Breaths) * 100f + 0.5f));

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            FistMove.Spawn<OnePunch>(player, Item, velocity, damage, knockback);
            return false;
        }

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 36;
            Item.damage = 11;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 13;
            Item.useAnimation = 13;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = false;
            Item.knockBack = 2.5f;
            Item.value = Item.buyPrice(silver: 30);
            Item.rare = ItemRarityID.White;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot =
                ModContent.ProjectileType
                    <Eternia.Content.Projectiles.FighterPunchProjectile>();
            Item.shootSpeed = 14f;
        }

        // The punch trails iron filings.
        public int PunchDust => DustID.Iron;

        public void ConfigurePunch(Projectile punch)
        {
            punch.penetrate = 2;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("IronBar", 8)
                .AddIngredient(ItemID.Wood, 5)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
