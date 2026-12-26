using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Fighter.Moves;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // Hellstone tier (Underworld).
    //
    // Signature -- HEAT: On Fire! (4 s); every punch on a burning foe heats the knuckles,
    // +5 % damage a stack up to +25 %. They cool two seconds after the last hit, so the
    // heat belongs to whoever never stops.
    //
    // RAIN OF BLOWS (D-077, 2026-12-24): held, both fists rain on whatever stands in RainReach, a blow
    // every BlowTime of a punch for BlowDamage of one, and each that lands heats them, up to MostHeat.
    // Let go, and the heat leaves in one uppercut (UpperDamage). A quick click is a plain punch
    // (Projectiles.Fighter.Moves.EmberRush).
    public class MoltenKnuckles : ModItem, IFistWeapon
    {
        public const float RainReach = 104f;
        public const float BlowTime = 0.43f;
        public const float BlowDamage = 0.42f;
        public const int MostHeat = 10;
        public const int LeastHeat = 3;         // below it there is no uppercut
        public const int UpperTicks = 20;
        public const float UpperReach = 104f;

        public static float UpperDamage(int heat) => 0.4f + 0.2f * heat;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs((int)(UpperDamage(MostHeat) * 100f + 0.5f));

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            FistMove.Spawn<EmberRush>(player, Item, velocity, damage, knockback);
            return false;
        }

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 36;
            Item.damage = 20;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 14;
            Item.useAnimation = 14;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = false;
            Item.knockBack = 2.5f;
            Item.value = Item.buyPrice(gold: 1);
            Item.rare = ItemRarityID.Orange;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot =
                ModContent.ProjectileType
                    <Eternia.Content.Projectiles.FighterPunchProjectile>();
            Item.shootSpeed = 14f;
        }

        // The punch trails its effect (fire).
        public int PunchDust => DustID.Torch;

        private int heat;       // 0..5 stacks
        private int heatTimer;  // ticks left before the knuckles cool

        public override void UpdateInventory(Player player)
        {
            if (heat > 0 && --heatTimer <= 0)
            {
                heat = 0;
            }
        }

        public void ModifyPunchHit(Player owner, NPC target, Projectile punch, ref NPC.HitModifiers modifiers)
        {
            if (heat > 0)
            {
                modifiers.SourceDamage *= 1f + 0.05f * heat;
            }
        }

        public void OnPunchHit(Player owner, NPC target, Projectile punch, NPC.HitInfo hit)
        {
            bool wasBurning = target.HasBuff(BuffID.OnFire);

            FistEffects.Inflict(target, BuffID.OnFire, 240); // 4s

            if (wasBurning)
            {
                heat = System.Math.Min(heat + 1, 5);
                heatTimer = 120;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<IronKnuckles>(1)
                .AddIngredient(ItemID.HellstoneBar, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
