using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // Jungle-biome tier.
    //
    // Signature -- BRAMBLE: Poisoned (6 s), and every fourth punch on a poisoned foe bursts
    // spores that poison everything near it. The jungle fights back around your target.
    public class ThornfistGauntlets : ModItem, IFistWeapon
    {
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 36;
            Item.damage = 17;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 13;
            Item.useAnimation = 13;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = false;
            Item.knockBack = 2f;
            Item.value = Item.buyPrice(silver: 60);
            Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot =
                ModContent.ProjectileType
                    <Eternia.Content.Projectiles.FighterPunchProjectile>();
            Item.shootSpeed = 14f;
        }

        // The punch trails its effect (poison).
        public int PunchDust => DustID.Poisoned;

        // Punches landed on a poisoned foe since the last burst.
        private int onPoisoned;

        public void OnPunchHit(Player owner, NPC target, Projectile punch, NPC.HitInfo hit)
        {
            bool wasPoisoned = target.HasBuff(BuffID.Poisoned);

            FistEffects.Inflict(target, BuffID.Poisoned, 360); // 6s

            if (!wasPoisoned || ++onPoisoned < 4)
            {
                return;
            }

            onPoisoned = 0;

            FistEffects.Burst(owner, target.Center, 70, punch.damage / 2, BuffID.Poisoned, DustID.JungleSpore);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Stinger, 12)
                .AddIngredient(ItemID.JungleSpores, 6)
                .AddIngredient(ItemID.Vine, 2)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
