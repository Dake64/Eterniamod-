using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles;

namespace Eternia.Content.Players
{
    // The Peleador's REMATE (finisher): the payoff for building Combo. The Skill key spends
    // the whole Combo on the GANCHO -- a huge fist thrown toward the cursor, as far as the
    // reach, that hits the FIRST enemy it meets for 30 + 10 x Combo and launches it into the
    // air; whatever stands beside the impact takes half. This is the biggest blow in the kit
    // and the reason to chase max Combo when you are not holding Frenzy.
    //
    // Until 2026-09-16 it was a shockwave around the player: build a resource, press Q, hit
    // everything around you -- the Swordsman's Crimson Execution in other clothes (owner: "eso
    // no seria similar al espadachin"). The Swordsman clears a zone of what bleeds; the
    // Peleador now picks one foe and lifts it off the ground, and the direction is his.
    //
    // 2026-09-13, the Fighter pass: a failed press SAYS why (the Swordsman's execution always
    // did; the Remate used to return in silence, which reads as "the key is broken"), and the
    // armour ladder / deep Combo nodes reach it through the Acc* hooks below.
    public class FighterSkillPlayer : ModPlayer
    {
        public const int MinCombo = 8;

        private const int Cooldown = 90;

        // How far the fist flies, in pixels (14 tiles).
        public const float BaseRadius = 220f;

        // A launcher: vanilla knockback lifts the target by three quarters of this and pushes
        // it along by all of it, scaled by its knockback resistance -- bosses do not move.
        public const float LaunchKnockback = 12f;

        // --- Equipment hooks (reset every frame; armour re-applies them) --------------------
        //   * AccRemateDamageMult    -- multiplies the gancho's damage (Titanfist set);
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

            // Where the fist goes: at the cursor. A press with the cursor on the player throws
            // the way the player faces.
            Vector2 direction =
                (Main.MouseWorld - Player.Center).SafeNormalize(Vector2.UnitX * Player.direction);

            // Check BEFORE spending, so a mistimed press never burns the chain for nothing.
            if (!AnyTargetInPath(direction, radius))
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
            fighter.RestartWindow();

            // Ring General (deep Combo node): half a second less between finishers.
            skill.SetCooldown(
                fighter.HasActivePassive("Ring General") ? Cooldown - 30 : Cooldown);

            Throw(spent, radius, direction);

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

            // Follow-Through (deep Combo node): the fist flies half again as far.
            if (Player.GetModPlayer<FighterPlayer>().HasActivePassive("Follow-Through"))
            {
                radius *= 1.5f;
            }

            return radius;
        }

        private static bool IsValidTarget(NPC npc)
        {
            return npc.active
                && !npc.friendly
                && npc.life > 0
                && !npc.dontTakeDamage;
        }

        // Is there anything the fist would meet: an enemy within the reach along the direction,
        // and within the fist's width (plus its own) of that line.
        private bool AnyTargetInPath(Vector2 direction, float reach)
        {
            foreach (NPC npc in Main.npc)
            {
                if (!IsValidTarget(npc))
                {
                    continue;
                }

                Vector2 toTarget = npc.Center - Player.Center;
                float along = Vector2.Dot(toTarget, direction);
                float half = System.Math.Max(npc.width, npc.height) * 0.5f;

                if (along < 0f || along > reach + half)
                {
                    continue;
                }

                float across = (toTarget - direction * along).Length();

                if (across <= FighterRemateProjectile.HalfWidth + half)
                {
                    return true;
                }
            }

            return false;
        }

        // Throw the gancho: a fist that flies the reach and dies, hitting the first foe it meets.
        private void Throw(int combo, float reach, Vector2 direction)
        {
            int damage = (int)((30 + combo * 10) * AccRemateDamageMult);

            bool knockout =
                Player.GetModPlayer<FighterPlayer>().HasActivePassive("Knockout");

            Player.direction = direction.X < 0f ? -1 : 1;

            SoundEngine.PlaySound(SoundID.Item1, Player.position);

            for (int i = 0; i < 20; i++)
            {
                Dust.NewDust(Player.position, Player.width, Player.height, DustID.GoldFlame);
            }

            if (Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            // The reach rides in ai[2] (synced), so every client's copy flies the same distance.
            Projectile.NewProjectile(
                Player.GetSource_FromThis(),
                Player.Center,
                direction * FighterRemateProjectile.Speed,
                ModContent.ProjectileType<FighterRemateProjectile>(),
                damage,
                LaunchKnockback,
                Player.whoAmI,
                combo,
                knockout ? 1f : 0f,
                reach);
        }

        // Dramatic = bigger, bolder combat text that flies up over the player -- impossible
        // to miss mid-fight, unlike the tiny default combat text.
        private void Announce(string text, Color color)
        {
            CombatText.NewText(Player.Hitbox, color, text, true);
        }
    }
}
