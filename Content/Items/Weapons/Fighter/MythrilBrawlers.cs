using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // First Hardmode fist weapon (Hardmode ore).
    //
    // Signature -- ICICLES: Frostburn (4 s), and a punch on a frostburned foe calls an
    // icicle down on it, one hit in two (60 % damage). The only fist that rains.
    public class MythrilBrawlers : ModItem, IFistWeapon
    {
        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 38;
            Item.damage = 42;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 13;
            Item.useAnimation = 13;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = false;
            Item.knockBack = 2.5f;
            Item.value = Item.sellPrice(gold: 4);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot =
                ModContent.ProjectileType
                    <Eternia.Content.Projectiles.FighterPunchProjectile>();
            Item.shootSpeed = 14f;
        }

        // The punch trails its effect (frost).
        public int PunchDust => DustID.IceTorch;

        public void OnPunchHit(Player owner, NPC target, Projectile punch, NPC.HitInfo hit)
        {
            bool wasFrostburned = target.HasBuff(BuffID.Frostburn);

            FistEffects.Inflict(target, BuffID.Frostburn, 240); // 4s

            if (!wasFrostburned || owner.whoAmI != Main.myPlayer || !Main.rand.NextBool(2))
            {
                return;
            }

            Vector2 from = target.Center + new Vector2(Main.rand.Next(-24, 25), -200f);

            Projectile.NewProjectile(
                owner.GetSource_OnHit(target),
                from,
                new Vector2(0f, 14f),
                ProjectileID.FrostBoltSword,
                punch.damage * 3 / 5,
                2f,
                owner.whoAmI);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaMythril", 12)
                .AddIngredient(ItemID.Wood, 5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
