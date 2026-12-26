using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Fighter;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // Hardmode event tier (Solar Eclipse -> Broken Hero Sword).
    //
    // Signature -- ECLIPSE: Ichor (5 s, lowers defense), and the punch's shadow jumps on to
    // the next enemy within 240 px (60 % damage). The only fist that hits two at once.
    //
    // YOUR SHADOW FIGHTS (D-077, 2026-12-24): it stands on the far side of the foe and throws every punch
    // that landed again, ShadowDelay ticks later, for ShadowShare of it (Projectiles.Fighter.NightDouble).
    public class NightfallGauntlets : ModItem, IFistWeapon
    {
        public const uint ShadowDelay = 12;
        public const float ShadowShare = 0.2f;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs((int)(ShadowShare * 100f + 0.5f));

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 36;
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

            if (target.life > 0)
            {
                NightDouble.Repeat(owner, target, (int)(punch.damage * ShadowShare + 0.5f));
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
                .AddIngredient<HallowedKnuckles>(1)
                .AddIngredient(ItemID.BrokenHeroSword, 1)
                .AddIngredient(ItemID.HallowedBar, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
