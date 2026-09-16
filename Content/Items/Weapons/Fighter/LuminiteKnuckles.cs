using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // Luminite tier (post-Moon Lord).
    //
    // Signature -- GRAVITY: the knockback runs TOWARD you, so a hit drags the foe into
    // point-blank, where the punch does its full damage; once it is there it barely moves.
    // The only fist that brings the fight to you.
    public class LuminiteKnuckles : ModItem, IFistWeapon
    {
        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 42;
            Item.damage = 98;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 13;
            Item.useAnimation = 13;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = false;
            Item.knockBack = 3f;
            Item.value = Item.sellPrice(gold: 20);
            Item.rare = ItemRarityID.Red;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot =
                ModContent.ProjectileType
                    <Eternia.Content.Projectiles.FighterPunchProjectile>();
            Item.shootSpeed = 14f;
        }

        // The punch trails lunar charge.
        public int PunchDust => DustID.Electric;

        public void ModifyPunchHit(Player owner, NPC target, Projectile punch, ref NPC.HitModifiers modifiers)
        {
            float distance = System.Math.Abs(target.Center.X - owner.Center.X);

            if (distance <= 48f)
            {
                modifiers.Knockback *= 0.25f;
                return;
            }

            modifiers.HitDirectionOverride = target.Center.X < owner.Center.X ? 1 : -1;
            modifiers.Knockback *= 1.5f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 12)
                .AddIngredient(ItemID.FragmentSolar, 5)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
