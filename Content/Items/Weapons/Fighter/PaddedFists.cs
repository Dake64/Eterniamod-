using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Fighter.Moves;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // Start-tier fist weapon. Any Warrior can use it (fists are not subclass-locked);
    // it throws the short-range punch and builds the Combo counter, teaching the
    // Peleador's stay-point-blank playstyle before the subclass exists in hardmode.
    //
    // Signature -- FLURRY: every third punch that lands throws a free jab back at the
    // target (half damage). The wraps teach the rhythm: keep punching.
    //
    // EIGHT LIMBS (D-077, 2026-12-24): fist, ELBOW, KNEE. The fist is thrown, at any distance; the elbow
    // is whipped across at arm's length and hits everyone there; the knee flies in from a few steps away
    // and lifts the foe. A limb whose turn comes with nobody in its reach is a fist instead, so nothing
    // is lost from afar (Projectiles.Fighter.Moves.LimbStrike).
    public class PaddedFists : ModItem, IFistWeapon
    {
        // Each limb's reach (pixels) and its share of the fist's damage.
        public const float ElbowReach = 58f;
        public const float ElbowDamage = 1.1f;
        public const float KneeReach = 104f;
        public const float KneeDamage = 1.3f;
        public const float KneeSpeed = 7f;

        private MoveCombo limbs;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int limb = limbs.Take(3, player.itemAnimationMax);

            if (limb == 1 && FistEffects.Within(player, velocity, ElbowReach) != null)
            {
                FistMove.Spawn<LimbStrike>(player, Item, velocity, (int)(damage * ElbowDamage + 0.5f), knockback, LimbStrike.Elbow);
                return false;
            }

            // (a knee goes forward, not up)
            if (limb == 2 && System.Math.Abs(velocity.Y) <= System.Math.Abs(velocity.X) * 1.5f && FistEffects.Within(player, velocity, KneeReach) != null)
            {
                FistMove.Spawn<LimbStrike>(player, Item, velocity, (int)(damage * KneeDamage + 0.5f), knockback, LimbStrike.Knee);
                return false;
            }

            return true;
        }

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 36;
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
