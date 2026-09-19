using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Progression;
using Eternia.Content.Souls;

namespace Eternia.Content.Players
{
    public class BerserkerPlayer : ModPlayer
    {
        // =================================================
        // RAGE
        // =================================================

        public int Rage;

        public int RageTimer;

        public bool Overrage;

        // =================================================
        // CONSTANTS
        // =================================================

        // Milestones deepen the mechanic: a bigger rage pool (more Overrage uptime
        // and more rage-scaled damage).
        private int MaxRage =>
            100 + Player.GetModPlayer<MilestonePlayer>().Milestones * 10;

        private const int RageDuration = 180;

        // =================================================
        // RESET EFFECTS
        // =================================================

        // =================================================
        // POST UPDATE EQUIPS: what the Rage DOES to your stats
        // =================================================

        // Set HERE, before the frame's swing. These lived in PostUpdate until 2026-09-18, and
        // PostUpdate runs after the frame's item use, with ResetEffects wiping every stat before
        // the next one -- so the Rage's damage, speed and the Overrage bonuses reached the
        // weapon tooltip and never a swing (the same fault the Fighter's Combo had; see
        // FighterPlayer.PostUpdateEquips). The defense cost, the same: it was taken after the
        // blows of the frame had already been taken. PostUpdateEquips runs before the swing,
        // and the tooltip reads the same stat.
        public override void PostUpdateEquips()
        {
            if (!IsActiveBerserker())
            {
                return;
            }

            // DAMAGE BONUS, ATTACK SPEED, DEFENSE REDUCTION: per point of Rage.
            Player.GetDamage(DamageClass.Melee) += Rage * 0.004f;
            Player.GetAttackSpeed(DamageClass.Melee) += Rage * 0.003f;
            Player.statDefense -= Rage / 10;

            // LOW HP BONUS
            float lifePercent = (float)Player.statLife / Player.statLifeMax2;

            if (lifePercent <= 0.35f)
            {
                Player.GetDamage(DamageClass.Melee) += 0.20f;
            }

            // OVERRAGE: from the Rage itself, not last frame's flag, so the bonus lands on the
            // very swing that reaches the top.
            if (Rage >= MaxRage)
            {
                Player.GetDamage(DamageClass.Melee) += 0.35f;
                Player.GetAttackSpeed(DamageClass.Melee) += 0.20f;
                Player.moveSpeed += 0.25f;
            }
        }

        // =================================================
        // POST UPDATE: the Rage's rhythm (decay, the flag, the drain, the fire)
        // =================================================

        public override void PostUpdate()
        {
            // Cleared here (late), not in ResetEffects, which runs before the Soul re-activates.
            if (!IsActiveBerserker())
            {
                Rage = 0;
                RageTimer = 0;
                Overrage = false;
                return;
            }

            // =============================================
            // RAGE DECAY
            // =============================================

            if (Rage > 0)
            {
                RageTimer--;

                if (RageTimer <= 0)
                {
                    Rage--;

                    RageTimer = 20;

                    if (Rage < 0)
                    {
                        Rage = 0;
                    }
                }
            }

            // =============================================
            // MID RAGE FX
            // =============================================

            if (Rage >= 30
                && Main.rand.NextBool(6))
            {
                Dust.NewDust(
                    Player.position,
                    Player.width,
                    Player.height,
                    DustID.Blood
                );
            }

            // =============================================
            // HIGH RAGE FX
            // =============================================

            if (Rage >= 70
                && Main.rand.NextBool(3))
            {
                Dust.NewDust(
                    Player.position,
                    Player.width,
                    Player.height,
                    DustID.Torch
                );
            }

            // =============================================
            // OVERRAGE MODE
            // =============================================

            if (Rage >= MaxRage)
            {
                Overrage = true;
            }
            else
            {
                Overrage = false;
            }

            // =============================================
            // OVERRAGE EFFECTS (the stats are in PostUpdateEquips)
            // =============================================

            if (Overrage)
            {
                // LIFE DRAIN
                //
                // Bleeding yourself is the price of Overrage, and the price falls as the
                // world hardens:
                //   AWAKENED  (Muro)      1 life every half second.
                //   DEEPENED  (Plantera)  half that -- Overrage lasts twice as long.
                //   PERFECTED (Moon Lord) the rage sustains itself. No drain at all, so
                //                         Overrage stops being a countdown to your own death.

                int tier = MechanicTier.Current();

                if (tier < MechanicTier.Perfected)
                {
                    bool drainTick = tier >= MechanicTier.Deepened
                        ? Main.GameUpdateCount % 60 == 0
                        : Main.GameUpdateCount % 30 == 0;

                    if (drainTick)
                    {
                        Player.statLife--;

                        if (Player.statLife <= 1)
                        {
                            Player.statLife = 1;
                        }
                    }
                }

                // VISUAL FX

                if (Main.rand.NextBool(2))
                {
                    Dust.NewDust(
                        Player.position,
                        Player.width,
                        Player.height,
                        DustID.Torch
                    );
                }

                if (Main.rand.NextBool(3))
                {
                    Dust.NewDust(
                        Player.position,
                        Player.width,
                        Player.height,
                        DustID.Blood
                    );
                }
            }
        }

        // =================================================
        // ON HIT NPC WITH ITEM
        // =================================================

        public override void OnHitNPCWithItem(
            Item item,
            NPC target,
            NPC.HitInfo hit,
            int damageDone)
        {
            if (!IsActiveBerserker())
            {
                return;
            }

            // =============================================
            // RAGE FROM DAMAGE
            // =============================================

            int rageGain =
                damageDone / 20;

            if (rageGain < 1)
            {
                rageGain = 1;
            }

            AddRage(rageGain);

            // =============================================
            // BLOOD HEAL
            // =============================================

            if (Main.rand.NextBool(8))
            {
                Player.statLife += 1;

                Player.HealEffect(1);
            }
        }

        // =================================================
        // ON HIT PROJECTILE
        // =================================================

        public override void OnHitNPCWithProj(
            Projectile proj,
            NPC target,
            NPC.HitInfo hit,
            int damageDone)
        {
            if (!IsActiveBerserker())
            {
                return;
            }

            // =============================================
            // ONLY MELEE PROJECTILES
            // =============================================

            if (!proj.DamageType.CountsAsClass(
                DamageClass.Melee))
            {
                return;
            }

            // =============================================
            // RAGE FROM DAMAGE
            // =============================================

            int rageGain =
                damageDone / 20;

            if (rageGain < 1)
            {
                rageGain = 1;
            }

            AddRage(rageGain);
        }

        // =================================================
        // ON HURT
        // =================================================

        public override void OnHurt(
            Player.HurtInfo info)
        {
            if (!IsActiveBerserker())
            {
                return;
            }

            // =============================================
            // GAIN RAGE WHEN HIT
            // =============================================

            AddRage(info.Damage / 5);
        }

        // =================================================
        // ADD RAGE
        // =================================================

        public void AddRage(int amount)
        {
            Rage += amount;

            if (Rage > MaxRage)
            {
                Rage = MaxRage;
            }

            RageTimer = RageDuration;
        }

        public bool IsActiveBerserker()
        {
            var soul =
                Player.GetModPlayer<EterniaPlayer>();

            return soul.HasClassSoulNow &&
                soul.EffectiveSoul == SoulId.Warrior &&
                Player.GetModPlayer<SubclassPlayer>().CurrentSubclass ==
                "Berserker";
        }
    }
}
