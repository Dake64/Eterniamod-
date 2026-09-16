using Eternia.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // Hardmode event tier (Solar Eclipse -> Broken Hero Sword).
    //
    // Signature -- ECLIPSE: Ichor (5 s, lowers defense), and the punch's shadow jumps on to
    // the next enemy within 240 px (60 % damage). The only fist that hits two at once.
    public class NightfallGauntlets : ModItem, IFistWeapon
    {
        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;
            Item.damage = 64;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 13;
            Item.useAnimation = 13;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = false;
            Item.knockBack = 2.5f;
            Item.value = Item.sellPrice(gold: 8);
            Item.rare = ItemRarityID.Yellow;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot =
                ModContent.ProjectileType
                    <Eternia.Content.Projectiles.FighterPunchProjectile>();
            Item.shootSpeed = 14f;
        }

        // The punch trails its effect (ichor).
        public int PunchDust => DustID.Ichor;

        public void OnPunchHit(Player owner, NPC target, Projectile punch, NPC.HitInfo hit)
        {
            FistEffects.Inflict(target, BuffID.Ichor, 300); // 5s

            // A shadow never casts another shadow.
            if (punch.ai[1] != FighterPunchProjectile.KindHand)
            {
                return;
            }

            NPC next = FistEffects.NearestOtherEnemy(target, target.Center, 240f);

            if (next != null)
            {
                FistEffects.Echo(owner, target.Center, next.Center, FighterPunchProjectile.KindShadow, punch.damage * 3 / 5, punch.knockBack);
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.BrokenHeroSword, 1)
                .AddIngredient(ItemID.HallowedBar, 12)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
