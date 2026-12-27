using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Fighter;
using Eternia.Content.Projectiles.Fighter.Moves;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // Hardmode boss tier (post-Plantera/Golem: Chlorophyte + Beetle Husks).
    //
    // Signature -- CONTAGION: Venom (5 s), and a venomed foe that dies to the punch spreads
    // the plague to everything within 120 px (40 % damage, Venom). Kills breed kills.
    //
    // PRESSURE POINTS (D-077, 2026-12-24): five quick touches, TouchDamage each, and a breath. Each one
    // lights a point on the foe it reaches; the fifth closes the figure, and Fuse ticks later it bursts
    // for BurstDamage (Projectiles.Fighter.Moves.NerveTouch, Projectiles.Fighter.PressurePoints). With
    // nobody in reach the five are thrown, and light nothing.
    public class PlaguebringerFists : ModItem, IFistWeapon
    {
        public const float TouchReach = 96f;
        public const float TouchSpeed = 1.625f;     // how much faster than a punch
        public const float BreathSpeed = 0.4f;      // the fifth one, and the breath after it
        public const float TouchDamage = 0.4f;
        public const float ThrownDamage = 0.9f;
        public const int Fuse = 150;
        public const float BurstDamage = 3.9f;
        public const float SplashShare = 0.3f;      // of the burst, for whoever stands near

        private MoveCombo touches;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs((int)(BurstDamage * 100f + 0.5f));

        public override float UseSpeedMultiplier(Player player) => touches.Peek(PressurePoints.Points) == PressurePoints.Points - 1 ? BreathSpeed : TouchSpeed;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int touch = touches.Take(PressurePoints.Points, player.itemAnimationMax);

            if (FistEffects.Within(player, velocity, TouchReach) is NPC foe)
            {
                int move = FistMove.Spawn<NerveTouch>(player, Item, velocity, (int)(damage * TouchDamage + 0.5f), knockback * 0.2f, touch, 9);

                if (move < Main.maxProjectiles)
                {
                    ((NerveTouch)Main.projectile[move].ModProjectile).Take(foe.whoAmI);
                }

                return false;
            }

            Projectile.NewProjectile(source, position, velocity, type, (int)(damage * ThrownDamage + 0.5f), knockback, player.whoAmI);
            return false;
        }

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 36;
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
                .AddIngredient<ThornfistGauntlets>(1)
                .AddIngredient(ItemID.ChlorophyteWarhammer, 1)
                .AddIngredient(ItemID.BeetleHusk, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
