using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Fighter.Moves;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // Jungle-biome tier.
    //
    // Signature -- BRAMBLE: Poisoned (6 s), and every fourth punch on a poisoned foe bursts
    // spores that poison everything near it. The jungle fights back around your target.
    //
    // CLAWS THAT CLIMB (D-077, 2026-12-24): the right click leaps at the cursor and hangs from the first
    // foe in the way, tearing it every TearEvery ticks for TearShare of a punch, its body harmless to who
    // is on it; jumping lets go with a kick. All of it comes to what punching would have dealt in that
    // time: what it gives is where you are (Projectiles.Fighter.Moves.ThornClimb).
    public class ThornfistGauntlets : ModItem, IFistWeapon
    {
        public const float LeapSpeed = 13f;
        public const int LeapTicks = 18;
        public const int LeapRest = 100;        // from one leap to the next
        public const int ClimbTicks = 66;
        public const int TearEvery = 9;
        public const float TearShare = 0.7f;
        public const int KickTicks = 18;
        public const float KickDamage = 1.6f;

        private uint nextLeap;

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player) => player.altFunctionUse != 2 || (Main.GameUpdateCount >= nextLeap && !player.mount.Active);

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse != 2)
            {
                return true;
            }

            nextLeap = Main.GameUpdateCount + LeapRest;
            FistMove.Spawn<ThornClimb>(player, Item, velocity, damage, knockback, ticks: LeapTicks);
            return false;
        }

        public override void SetDefaults()
        {
            Item.width = 40;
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
