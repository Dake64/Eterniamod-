using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // Final pre-Hardmode fist weapon.
    // Obtention (2nd pass): NOT craftable -- a drop from the evil-biome boss (Brain of
    // Cthulhu / Eater of Worlds), see FighterDropsGlobalNPC.
    //
    // Signature -- FEAST: one hit in three sips 2 life; on a foe below half health every
    // hit does; a kill feeds you 10. The only fist that heals.
    public class BloodfeastGauntlets : ModItem, IFistWeapon
    {
        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 38;
            Item.damage = 24;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 13;
            Item.useAnimation = 13;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = false;
            Item.knockBack = 2.5f;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.Orange;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot =
                ModContent.ProjectileType
                    <Eternia.Content.Projectiles.FighterPunchProjectile>();
            Item.shootSpeed = 14f;
        }

        // The punch trails its effect (blood).
        public int PunchDust => DustID.Blood;

        public void OnPunchHit(Player owner, NPC target, Projectile punch, NPC.HitInfo hit)
        {
            if (target.life <= 0)
            {
                Feed(owner, 10);
                return;
            }

            bool wounded = target.life < target.lifeMax / 2;

            if (wounded || Main.rand.NextBool(3))
            {
                Feed(owner, 2);
            }
        }

        private static void Feed(Player owner, int amount)
        {
            if (owner.statLife >= owner.statLifeMax2)
            {
                return;
            }

            amount = System.Math.Min(amount, owner.statLifeMax2 - owner.statLife);
            owner.statLife += amount;
            owner.HealEffect(amount);
        }

        // No recipe: dropped by the evil-biome boss (see FighterDropsGlobalNPC).
    }
}
