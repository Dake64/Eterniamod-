using Eternia.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // Start-tier fist weapon. Any Warrior can use it (fists are not subclass-locked);
    // it throws the short-range punch and builds the Combo counter, teaching the
    // Peleador's stay-point-blank playstyle before the subclass exists in hardmode.
    //
    // Signature -- FLURRY: every third punch that lands throws a free jab back at the
    // target (half damage). The wraps teach the rhythm: keep punching.
    public class PaddedFists : ModItem, IFistWeapon
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.damage = 8;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 13;
            Item.useAnimation = 13;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = false;
            Item.knockBack = 2f;
            Item.value = Item.buyPrice(silver: 10);
            Item.rare = ItemRarityID.White;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot =
                ModContent.ProjectileType
                    <Eternia.Content.Projectiles.FighterPunchProjectile>();
            Item.shootSpeed = 14f;
        }

        // The punch trails cloth dust: these are wraps, not knuckles.
        public int PunchDust => DustID.Cloud;

        // Hand punches landed since the last jab (a jab never earns another jab).
        private int landed;

        public void OnPunchHit(Player owner, NPC target, Projectile punch, NPC.HitInfo hit)
        {
            if (punch.ai[1] != FighterPunchProjectile.KindHand)
            {
                return;
            }

            if (++landed < 3)
            {
                return;
            }

            landed = 0;

            FistEffects.Echo(owner, owner.Center, target.Center, FighterPunchProjectile.KindJab, punch.damage / 2, punch.knockBack);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Wood, 12)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
