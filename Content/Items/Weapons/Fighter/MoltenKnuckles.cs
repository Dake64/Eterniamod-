using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // Hellstone tier (Underworld).
    //
    // Signature -- HEAT: On Fire! (4 s); every punch on a burning foe heats the knuckles,
    // +5 % damage a stack up to +25 %. They cool two seconds after the last hit, so the
    // heat belongs to whoever never stops.
    public class MoltenKnuckles : ModItem, IFistWeapon
    {
        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 38;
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
                .AddIngredient(ItemID.HellstoneBar, 12)
                .AddIngredient(ItemID.Wood, 5)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
