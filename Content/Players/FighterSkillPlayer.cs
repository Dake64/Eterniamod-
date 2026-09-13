using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Players
{
    // The Peleador's REMATE (finisher): the payoff for building Combo. The Skill key
    // spends the whole Combo on a devastating point-blank shockwave whose damage
    // scales with the Combo consumed. This is the biggest burst in the kit and the
    // reason to chase max Combo when you are not holding Frenzy.
    //
    // 2026-09-13, the Fighter pass: a failed press now SAYS why (the Swordsman's execution
    // always did; the Remate used to return in silence, which reads as "the key is broken"),
    // and the armour ladder / deep Combo nodes reach it through the Acc* hooks below.
    public class FighterSkillPlayer : ModPlayer
    {
        public const int MinCombo = 8;

        private const int Cooldown = 90;

        public const float BaseRadius = 220f;

        // --- Equipment hooks (reset every frame; armour re-applies them) --------------------
        //   * AccRemateDamageMult    -- multiplies the shockwave's damage (Titanfist set);
        //   * AccRemateRefundFraction -- share of the Combo spent that comes straight back
        //                               (Ironchain set), so the chain restarts warm;
        //   * AccRemateRadiusBonus   -- extra reach in pixels.
        public float AccRemateDamageMult = 1f;
        public float AccRemateRefundFraction;
        public float AccRemateRadiusBonus;

        public override void ResetEffects()
        {
            AccRemateDamageMult = 1f;
            AccRemateRefundFraction = 0f;
            AccRemateRadiusBonus = 0f;
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            var fighter = Player.GetModPlayer<FighterPlayer>();

            if (!fighter.IsActiveFighter())
            {
                return;
            }

            if (!EterniaKeybinds.SkillKey.JustPressed)
            {
                return;
            }

            var skill = Player.GetModPlayer<SkillPlayer>();

            // --- Failed presses: big text + a distinct sound, so you always learn WHY ---

            if (!skill.CanUseSkill())
            {
                Announce("ON COOLDOWN", new Color(170, 170, 175));
                SoundEngine.PlaySound(SoundID.MenuTick, Player.position);
                return;
            }

            if (fighter.Combo < MinCombo)
            {
                Announce($"COMBO {fighter.Combo}/{MinCombo}", new Color(255, 170, 60));
                SoundEngine.PlaySound(SoundID.MenuClose, Player.position);
                return;
            }

            float radius = Radius();

            // Check BEFORE spending, so a mistimed press never burns the chain for nothing.
            if (CountTargetsInRange(radius) == 0)
            {
                Announce("NOTHING IN REACH", new Color(255, 170, 60));
                SoundEngine.PlaySound(SoundID.MenuClose, Player.position);
                return;
            }

            // --- Commit the finisher ---

            int spent = fighter.Combo;

            // Relentless (deep Combo node): the chain is never spent to zero -- ten stay.
            int kept =
                fighter.HasActivePassive("Relentless") ? System.Math.Min(10, spent) : 0;

            // The set's refund: a share of what was spent comes straight back.
            kept += (int)((spent - kept) * AccRemateRefundFraction);

            fighter.Combo = kept;
            fighter.ComboTimer = kept > 0 ? fighter.ComboWindowNow : 0;

            // Ring General (deep Combo node): half a second less between finishers.
            skill.SetCooldown(
                fighter.HasActivePassive("Ring General") ? Cooldown - 30 : Cooldown);

            PerformRemate(spent, radius);

            Announce($"REMATE x{spent}!", new Color(255, 190, 70));

            // Second Wind (deep Combo node): 1% of max life per 10 Combo spent, five at most.
            if (fighter.HasActivePassive("Second Wind"))
            {
                int heal =
                    (int)(Player.statLifeMax2 * 0.01f * System.Math.Min(5, spent / 10));

                if (heal > 0)
                {
                    Player.statLife = System.Math.Min(Player.statLifeMax2, Player.statLife + heal);
                    Player.HealEffect(heal);
                }
            }
        }

        public float Radius()
        {
            float radius = BaseRadius + AccRemateRadiusBonus;

            // Follow-Through (deep Combo node): the shockwave rolls half again as far.
            if (Player.GetModPlayer<FighterPlayer>().HasActivePassive("Follow-Through"))
            {
                radius *= 1.5f;
            }

            return radius;
        }

        private static bool IsValidTarget(NPC npc, Vector2 from, float radius)
        {
            return npc.active
                && !npc.friendly
                && npc.life > 0
                && !npc.dontTakeDamage
                && Vector2.Distance(npc.Center, from) <= radius;
        }

        private int CountTargetsInRange(float radius)
        {
            int count = 0;

            foreach (NPC npc in Main.npc)
            {
                if (IsValidTarget(npc, Player.Center, radius))
                {
                    count++;
                }
            }

            return count;
        }

        private void PerformRemate(int combo, float radius)
        {
            int damage = (int)((30 + combo * 10) * AccRemateDamageMult);

            bool knockout =
                Player.GetModPlayer<FighterPlayer>().HasActivePassive("Knockout");

            SoundEngine.PlaySound(SoundID.Item14, Player.position);

            foreach (NPC npc in Main.npc)
            {
                if (!IsValidTarget(npc, Player.Center, radius))
                {
                    continue;
                }

                int hitDirection =
                    npc.Center.X >= Player.Center.X ? 1 : -1;

                npc.SimpleStrikeNPC(
                    damage, hitDirection, false, 6f, DamageClass.Melee);

                // Knockout (deep Combo node): what is not a boss reels for two seconds.
                if (knockout && !npc.boss && !NPCID.Sets.ShouldBeCountedAsBoss[npc.type])
                {
                    npc.AddBuff(BuffID.Confused, 120);
                }

                for (int i = 0; i < 14; i++)
                {
                    Dust.NewDust(
                        npc.position, npc.width, npc.height, DustID.GoldFlame);
                }

                CombatText.NewText(npc.Hitbox, Color.Orange, "FINISHER!");
            }

            for (int i = 0; i < 30; i++)
            {
                Dust.NewDust(
                    Player.position, Player.width, Player.height, DustID.GoldFlame);
            }
        }

        // Dramatic = bigger, bolder combat text that flies up over the player -- impossible
        // to miss mid-fight, unlike the tiny default combat text.
        private void Announce(string text, Color color)
        {
            CombatText.NewText(Player.Hitbox, color, text, true);
        }
    }
}
