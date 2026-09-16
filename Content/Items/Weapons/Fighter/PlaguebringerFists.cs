using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // Hardmode boss tier (post-Plantera/Golem: Chlorophyte + Beetle Husks).
    //
    // Signature -- CONTAGION: Venom (5 s), and a venomed foe that dies to the punch spreads
    // the plague to everything within 120 px (40 % damage, Venom). Kills breed kills.
    public class PlaguebringerFists : ModItem, IFistWeapon
    {
        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;
            Item.damage = 78;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 13;
            Item.useAnimation = 13;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = false;
            Item.knockBack = 3f;
            Item.value = Item.sellPrice(gold: 12);
            Item.rare = ItemRarityID.Cyan;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot =
                ModContent.ProjectileType
                    <Eternia.Content.Projectiles.FighterPunchProjectile>();
            Item.shootSpeed = 14f;
        }

        // The punch trails its effect (venom).
        public int PunchDust => DustID.Venom;

        public void OnPunchHit(Player owner, NPC target, Projectile punch, NPC.HitInfo hit)
        {
            bool wasVenomed = target.HasBuff(BuffID.Venom);

            FistEffects.Inflict(target, BuffID.Venom, 300); // 5s

            if (wasVenomed && target.life <= 0)
            {
                FistEffects.Burst(owner, target.Center, 120, punch.damage * 2 / 5, BuffID.Venom, DustID.Venom);
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 12)
                .AddIngredient(ItemID.BeetleHusk, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
