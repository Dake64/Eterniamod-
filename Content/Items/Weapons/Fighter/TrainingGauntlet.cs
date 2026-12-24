using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Fighter.Moves;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // The Peleador's promotion reward: a trainer's glove, Fighter-locked (a hardmode
    // reward), slower than the ore fists and stronger than any of them at that moment.
    //
    // Signature -- FOOTWORK: every punch that lands puts a spring in your step (Swiftness,
    // 1.5 s). The glove teaches the other half of the style: keep moving.
    //
    // BOXING (D-077, 2026-12-24): one, two -- a thrown punch with each hand -- and a HOOK round the side
    // when someone is in its reach. The right click SLIPS: SlipTicks in which nothing touches the boxer,
    // and the next punch is a COUNTER, CounterDamage of a punch, or AnswerDamage if something was dodged.
    // Slipping at nothing costs more than it gives (Projectiles.Fighter.Moves.BoxerStep).
    public class TrainingGauntlet : ModItem, IFistWeapon
    {
        public const float HookReach = 78f;
        public const float HookDamage = 1.25f;

        public const int SlipTicks = 13;
        public const float SlipSpeed = 5f;
        public const int SlipRest = 50;         // from one slip to the next
        public const int CounterTicks = 45;     // how long the counter waits
        public const float CounterReach = 100f;
        public const float CounterDamage = 1.5f;
        public const float AnswerDamage = 2.6f;

        private MoveCombo combo;
        private uint nextSlip;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs((int)(AnswerDamage * 100f + 0.5f));

        public override bool AltFunctionUse(Player player) => true;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                nextSlip = Main.GameUpdateCount + SlipRest;
                combo.Reset();
                FistMove.Spawn<BoxerStep>(player, Item, velocity, damage, knockback, BoxerStep.Slip);
                return false;
            }

            int counter = player.GetModPlayer<FistMovePlayer>().TakeCounter();

            if (counter > 0)
            {
                int blow = (int)(damage * (counter == 2 ? AnswerDamage : CounterDamage) + 0.5f);

                if (FistEffects.Within(player, velocity, CounterReach + 20f) != null)
                {
                    FistMove.Spawn<BoxerStep>(player, Item, velocity, blow, knockback * 1.5f, counter == 2 ? BoxerStep.Answer : BoxerStep.Counter);
                    return false;
                }

                // nobody that near: the counter is thrown
                Projectile.NewProjectile(source, position, velocity * 1.4f, type, blow, knockback, player.whoAmI);
                return false;
            }

            if (combo.Take(3, player.itemAnimationMax) == 2 && FistEffects.Within(player, velocity, HookReach) != null)
            {
                FistMove.Spawn<BoxerStep>(player, Item, velocity, (int)(damage * HookDamage + 0.5f), knockback * 1.3f, BoxerStep.Hook);
                return false;
            }

            return true;
        }

        public override void SetDefaults()
        {
            Item.damage = 34;
            Item.DamageType = DamageClass.Melee;

            Item.width = 40;
            Item.height = 36;

            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Shoot;

            Item.knockBack = 3f;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.noMelee = true;
            Item.noUseGraphic = false;

            Item.shoot =
                ModContent.ProjectileType
                    <Eternia.Content.Projectiles.FighterPunchProjectile>();

            Item.shootSpeed = 14f;
        }

        public void OnPunchHit(Player owner, NPC target, Projectile punch, NPC.HitInfo hit)
        {
            owner.AddBuff(BuffID.Swiftness, 90);
        }

        public override bool CanUseItem(Player player)
        {
            return SubclassLockHelper.PlayerHasSubclass(
                player,
                "Fighter") && (player.altFunctionUse != 2 || Main.GameUpdateCount >= nextSlip);
        }

        public override void ModifyTooltips(
            List<TooltipLine> tooltips)
        {
            SubclassLockHelper.AddTooltip(
                Mod,
                tooltips,
                "Fighter");
        }
    }
}
