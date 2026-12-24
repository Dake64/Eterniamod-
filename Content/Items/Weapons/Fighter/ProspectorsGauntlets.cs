using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Fighter;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // Gold-tier fist weapon: heavier knuckles, still fast. Builds the Combo counter.
    // Obtention (2nd pass): NOT craftable -- a prospector's find. Seeded into
    // underground chests (FighterChestLoot) with an Undead Miner trickle
    // (FighterDropsGlobalNPC) so it means exploring the caverns.
    //
    // Signature -- GOLD FEVER: a hit leaves the foe Midas-touched (5 s): it drops more
    // coins when it dies. The only fist that pays.
    //
    // RICOCHET (D-077, 2026-12-23): the right click tosses a coin, up to three in the air, each hanging
    // for a moment where the cursor was; punch one and the blow goes from coin to coin into the nearest
    // foe, wherever it is, with CoinShare more damage for each coin. Tossing takes the time it pays for
    // (CoinTime): with every coin used it comes to less than a tenth over plain punches -- its worth is the
    // aim it does not need and the reach (tests/WeaponMovesSourceSmokeTest.ps1).
    public class ProspectorsGauntlets : ModItem, IFistWeapon
    {
        public const int MostCoins = 3;

        // What each coin adds to the punch, and how long a toss takes, as shares of the item's.
        public const float CoinShare = 0.65f;
        public const float CoinTime = 0.6f;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(MostCoins, (int)(CoinShare * 100f + 0.5f));

        // The coins of one volley do not hang on top of one another.
        private static readonly Vector2[] Apart = { Vector2.Zero, new Vector2(38f, -30f), new Vector2(-30f, -46f) };

        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player) =>
            player.altFunctionUse != 2 || player.ownedProjectileCounts[ModContent.ProjectileType<ProspectorCoin>()] < MostCoins;

        public override float UseSpeedMultiplier(Player player) => player.altFunctionUse == 2 ? 1f / CoinTime : 1f;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse != 2)
            {
                return true;
            }

            // tossed to where the cursor is, twenty tiles off at most
            Vector2 aim = Main.MouseWorld - player.MountedCenter;

            if (aim.Length() > 320f)
            {
                aim = Vector2.Normalize(aim) * 320f;
            }

            Vector2 apart = Apart[System.Math.Min(player.ownedProjectileCounts[ModContent.ProjectileType<ProspectorCoin>()], Apart.Length - 1)];
            Vector2 at = player.MountedCenter + aim + new Vector2(apart.X * player.direction, apart.Y);

            Projectile.NewProjectile(source, player.MountedCenter, ProspectorCoin.Toss(player.MountedCenter, at),
                ModContent.ProjectileType<ProspectorCoin>(), damage, knockback, player.whoAmI);
            SoundEngine.PlaySound(SoundID.CoinPickup with { Pitch = 0.5f, Volume = 0.6f }, player.Center);
            return false;
        }

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 36;
            Item.damage = 15;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 14;
            Item.useAnimation = 14;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = false;
            Item.knockBack = 3f;
            Item.value = Item.buyPrice(silver: 60);
            Item.rare = ItemRarityID.Blue;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot =
                ModContent.ProjectileType
                    <Eternia.Content.Projectiles.FighterPunchProjectile>();
            Item.shootSpeed = 14f;
        }

        // The punch trails coin sparkle.
        public int PunchDust => DustID.GoldCoin;

        public void OnPunchHit(Player owner, NPC target, Projectile punch, NPC.HitInfo hit)
        {
            FistEffects.Inflict(target, BuffID.Midas, 300); // 5s: more coins on death
        }

        // No recipe: obtained from underground chests / Undead Miner (see obtention).
    }
}
