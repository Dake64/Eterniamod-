using Terraria;
using Terraria.ID;
using Microsoft.Xna.Framework;
using Eternia.Content.Progression;
using Eternia.Content.Souls;
using Terraria.ModLoader;

namespace Eternia.Content.Players
{
    public class StunnerPlayer : ModPlayer
    {
        // =================================================
        // CHARGE
        // =================================================

        public int Charge;

        public int MaxCharge = 300;

        public bool FullyCharged;

        // =================================================
        // RESET
        // =================================================

        // =================================================
        // POST UPDATE
        // =================================================

        public override void PostUpdate()
        {
            // Cleared here (late), not in ResetEffects, which runs before the Soul re-activates.
            if (!IsActiveStunner())
            {
                Charge = 0;
                FullyCharged = false;
                return;
            }

            // =============================================
            // BUILD CHARGE
            // =============================================

            if (Player.HeldItem.damage > 0
                && Player.HeldItem.DamageType
                    .CountsAsClass(DamageClass.Melee))
            {
                if (Charge < MaxCharge)
                {
                    Charge++;
                }
                else
                {
                    Charge = MaxCharge;

                    FullyCharged = true;
                }
            }
            else
            {
                Charge = 0;

                FullyCharged = false;
            }

            // =============================================
            // FULL CHARGE EFFECT
            // =============================================

            if (FullyCharged
                && Main.rand.NextBool(3))
            {
                Dust.NewDust(
                    Player.position,
                    Player.width,
                    Player.height,
                    DustID.Torch
                );
            }
        }

        // =================================================
        // MODIFY HIT
        // =================================================

        public override void ModifyHitNPCWithItem(
            Item item,
            NPC target,
            ref NPC.HitModifiers modifiers)
        {
            if (!IsActiveStunner())
            {
                return;
            }

            // =============================================
            // DAMAGE BONUS
            // =============================================

            float chargePercent =
                (float)Charge / MaxCharge;

            modifiers.SourceDamage +=
                chargePercent * 1.2f;

            if (FullyCharged &&
                HasActivePassive("Tyrant Smash"))
            {
                modifiers.SourceDamage += 0.20f;
            }

            // =============================================
            // ARMOR BREAK
            // =============================================

            modifiers.DefenseEffectiveness
                *= 1f - (chargePercent * 0.5f);
        }

        // A held sword (IHeldSwing, D-069) strikes through its HeldSwing projectile: that blow is
        // still the sword's, so it charges and staggers exactly as a swing by hand did.
        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (proj.ModProjectile is Projectiles.Held.HeldSwing or Projectiles.Held.HeldMove)
            {
                ModifyHitNPCWithItem(Player.HeldItem, target, ref modifiers);
            }
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (proj.ModProjectile is Projectiles.Held.HeldSwing or Projectiles.Held.HeldMove)
            {
                OnHitNPCWithItem(Player.HeldItem, target, hit, damageDone);
            }
        }
        // =================================================
        // ON HIT
        // =================================================

        public override void OnHitNPCWithItem(
            Item item,
            NPC target,
            NPC.HitInfo hit,
            int damageDone)
        {
            if (!IsActiveStunner())
            {
                return;
            }

            // =============================================
            // FULL CHARGE EFFECT
            // =============================================

            if (FullyCharged)
            {
                int tier = MechanicTier.Current();

                int stunDuration =
                    HasActivePassive("Concussion")
                        ? 180
                        : 120;

                // The stagger sinks deeper as the world hardens:
                //   DEEPENED  (Plantera)  the stun lasts half again as long, and spreads to
                //                         everything crowding the target -- one charged blow
                //                         freezes a whole pack, not a single enemy.
                //   PERFECTED (Moon Lord) it lasts twice as long and reaches further.
                if (tier >= MechanicTier.Deepened)
                {
                    stunDuration = tier >= MechanicTier.Perfected
                        ? stunDuration * 2
                        : stunDuration * 3 / 2;

                    float splashRange = tier >= MechanicTier.Perfected ? 260f : 160f;

                    foreach (NPC other in Main.npc)
                    {
                        if (!other.active
                            || other.friendly
                            || other.whoAmI == target.whoAmI
                            || Vector2.Distance(other.Center, target.Center) > splashRange)
                        {
                            continue;
                        }

                        other.GetGlobalNPC<
                                Eternia.Content.NPCs.StunnedNPC>()
                            .stunTimer = stunDuration;
                    }
                }

                // =========================================
                // SLOW EFFECT
                // =========================================

                target.GetGlobalNPC<
                        Eternia.Content.NPCs.StunnedNPC>()
                    .stunTimer = stunDuration;

                // =========================================
                // VISUAL FX
                // =========================================

                for (int i = 0; i < 20; i++)
                {
                    Dust.NewDust(
                        target.position,
                        target.width,
                        target.height,
                        DustID.Smoke
                    );
                }
            }

            // =============================================
            // RESET CHARGE
            // =============================================

            Charge = 0;

            FullyCharged = false;
        }

        private bool HasActivePassive(string passiveName)
        {
            var soul =
                Player.GetModPlayer<EterniaPlayer>();

            return Player.GetModPlayer<EterniaStatsPlayer>()
                .HasActivePassive(
                    soul.ActiveSoul,
                    passiveName);
        }

        public bool IsActiveStunner()
        {
            var soul =
                Player.GetModPlayer<EterniaPlayer>();

            return soul.HasClassSoulNow &&
                soul.EffectiveSoul == SoulId.Warrior &&
                Player.GetModPlayer<SubclassPlayer>().CurrentSubclass ==
                    "Stunner";
        }
    }
}
