using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // Hardmode biome tier (Hallow, post-mech).
    //
    // Signature -- RADIANCE: +12 % crit, and a critical punch bursts into light that hits
    // everything around the target (60 % damage). The only fist whose crits explode.
    //
    // Around it, not on it (2026-10-03, the Fighter's balance): the burst used to strike the
    // foe the punch had just hit as well, so every crit hit a boss twice -- on one foe it
    // out-punched the Nightfall Gauntlets, the fist after it. Like the Gate of Pulse and the
    // Nightfall's shadow, it now leaves that foe out.
    public class HallowedKnuckles : ModItem, IFistWeapon
    {
        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 38;
            Item.damage = 54;
            Item.crit = 12;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 13;
            Item.useAnimation = 13;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = false;
            Item.knockBack = 2.5f;
            Item.value = Item.sellPrice(gold: 6);
            Item.rare = ItemRarityID.Lime;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot =
                ModContent.ProjectileType
                    <Eternia.Content.Projectiles.FighterPunchProjectile>();
            Item.shootSpeed = 14f;
        }

        // The punch trails light.
        public int PunchDust => DustID.Enchanted_Gold;

        public void OnPunchHit(Player owner, NPC target, Projectile punch, NPC.HitInfo hit)
        {
            if (hit.Crit)
            {
                FistEffects.Burst(owner, target.Center, 100, punch.damage * 3 / 5, 0, DustID.Enchanted_Gold, target);
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HallowedBar, 12)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
