using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.NPCs;
using Eternia.Content.Projectiles.Fighter.Moves;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // Final pre-Hardmode fist weapon.
    // Obtention (2nd pass): NOT craftable -- a drop from the evil-biome boss (Brain of
    // Cthulhu / Eater of Worlds), see FighterDropsGlobalNPC.
    //
    // Signature -- FEAST: one hit in three sips 2 life; on a foe below half health every
    // hit does; a kill feeds you 10. The only fist that heals.
    //
    // THE GRAB (D-077, 2026-12-24): the right click takes a small foe in both hands (GrippedNPC.Fits),
    // feeds on it every ChewEvery ticks and, let go, throws it at the cursor: it breaks on whoever it
    // meets, and both take ThrowDamage. What cannot be lifted -- a boss -- is bitten, three mouthfuls that
    // give MouthfulLife each, once every BiteRest ticks (Projectiles.Fighter.Moves.BeastGrip).
    public class BloodfeastGauntlets : ModItem, IFistWeapon
    {
        public const float GrabReach = 92f;
        public const int HoldTicks = 48;
        public const int ChewEvery = 12;
        public const float ChewDamage = 0.75f;
        public const float ThrowSpeed = 15f;
        public const float ThrowDamage = 1.6f;

        public const int BiteTicks = 26;
        public const int MouthfulTicks = 8;
        public const float MouthfulDamage = 0.7f;
        public const int MouthfulLife = 3;
        public const int BiteRest = 300;

        private uint nextBite;

        public override bool AltFunctionUse(Player player) => true;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse != 2)
            {
                return true;
            }

            NPC foe = FistEffects.Within(player, velocity, GrabReach, 1.3f);
            bool lifts = foe != null && GrippedNPC.Fits(foe);

            // too big to lift, and the teeth still busy with the last mouthful: a plain punch
            if (foe != null && !lifts && Main.GameUpdateCount < nextBite)
            {
                return true;
            }

            if (foe != null && !lifts)
            {
                nextBite = Main.GameUpdateCount + BiteRest;
            }

            int own = foe == null ? BeastGrip.Miss : lifts ? BeastGrip.Hold : BeastGrip.Bite;
            int ticks = foe == null ? player.itemAnimationMax : lifts ? HoldTicks : BiteTicks;
            int move = FistMove.Spawn<BeastGrip>(player, Item, velocity, damage, knockback, own, ticks);
            player.itemAnimation = player.itemTime = ticks;

            if (foe != null && move < Main.maxProjectiles)
            {
                ((BeastGrip)Main.projectile[move].ModProjectile).Take(foe.whoAmI);
            }

            return false;
        }

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 36;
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

        public static void Feed(Player owner, int amount)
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
