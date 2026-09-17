using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;
using Eternia.Content.Projectiles;
using Eternia.Content.UI;

namespace Eternia.Content.Players
{
    // The Peleador's REMATE: the Skill key spends the whole Combo to OPEN A GATE (FighterGates)
    // -- a state whose power and length scale with the chain spent, in which every punch
    // rebuilds the chain faster, so the gate closes on a full chain and the loop goes round
    // again -- and throws the GANCHO (FighterRemateProjectile) at the cursor as the opening
    // blow: a huge fist that hits the first foe it meets for 30 + 10 x Combo and launches it.
    //
    // Why a state and not a blow (owner, 2026-09-16): the chain IS the Peleador's damage
    // (Combo Instinct, Limit Breaker), so a finisher that empties it took as much as it gave.
    // A gate gives back more than holding the chain would, and the chain refills inside it.
    // And it is a different verb from the Swordsman's execution: a transformation, not a
    // zone wipe.
    //
    // 2026-09-13, the Fighter pass: a failed press SAYS why (a silent key reads as "the key
    // is broken"), and the armour ladder / deep Combo nodes reach it through the Acc* hooks.
    public class FighterSkillPlayer : ModPlayer
    {
        public const int MinCombo = 8;

        // The rest between gates, once one has closed.
        private const int Cooldown = 90;

        // How far the opening Gancho flies, in pixels (14 tiles).
        public const float BaseRadius = 220f;

        // A launcher: vanilla knockback lifts the target by three quarters of this and pushes
        // it along by all of it, scaled by its knockback resistance -- bosses do not move.
        public const float LaunchKnockback = 12f;

        // --- Equipment hooks (reset every frame; armour re-applies them) --------------------
        //   * AccRemateDamageMult    -- multiplies the gancho's damage (Titanfist set);
        //   * AccRemateRefundFraction -- share of the Combo spent that comes straight back
        //                               (Ironchain set), so the chain restarts warm;
        //   * AccRemateRadiusBonus   -- extra reach in pixels;
        //   * AccGateDurationMult    -- the gate lasts longer (Titanfist set; the Open Stance
        //                               node multiplies on top, at OpenGate);
        //   * AccGatePowerMult       -- the gate's per-Combo power (nothing pulls it yet; the
        //                               Inner Gate node multiplies on top, in PostUpdateEquips).
        public float AccRemateDamageMult = 1f;
        public float AccRemateRefundFraction;
        public float AccRemateRadiusBonus;
        public float AccGateDurationMult = 1f;
        public float AccGatePowerMult = 1f;

        // --- The open gate ------------------------------------------------------------------
        public int GateTier;
        public int GateTicksLeft;
        public int GateDuration;
        public int GateSpent;

        public bool GateOpen => GateTier > 0 && GateTicksLeft > 0;

        public override void ResetEffects()
        {
            AccRemateDamageMult = 1f;
            AccRemateRefundFraction = 0f;
            AccRemateRadiusBonus = 0f;
            AccGateDurationMult = 1f;
            AccGatePowerMult = 1f;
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

            if (GateOpen)
            {
                Announce($"{FighterGates.NameOf(GateTier).ToUpper()} IS OPEN", FighterGates.ColorOf(GateTier));
                SoundEngine.PlaySound(SoundID.MenuTick, Player.position);
                return;
            }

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

            // --- Commit: the chain is spent, a gate opens, the gancho flies ---

            int spent = fighter.Combo;

            // Relentless (deep Combo node): the chain is never spent to zero -- ten stay.
            int kept =
                fighter.HasActivePassive("Relentless") ? System.Math.Min(10, spent) : 0;

            // The set's refund: a share of what was spent comes straight back.
            kept += (int)((spent - kept) * AccRemateRefundFraction);

            fighter.Combo = kept;
            fighter.RestartWindow();

            int gate = FighterGates.GateFor(spent, MechanicTier.Current());

            OpenGate(gate, spent);

            // Where the fist goes: at the cursor. A press with the cursor on the player throws
            // the way the player faces. Nothing in the path? The gate is the prize; the fist
            // flies its reach and is gone.
            Vector2 direction =
                (Main.MouseWorld - Player.Center).SafeNormalize(Vector2.UnitX * Player.direction);

            Throw(spent, Radius(), direction);

            // The rest between gates: the gate's own length, then a beat and a half. Ring
            // General (deep Combo node): half a second less of that beat.
            skill.SetCooldown(
                GateDuration + (fighter.HasActivePassive("Ring General") ? Cooldown - 30 : Cooldown));

            Announce($"{FighterGates.NameOf(gate).ToUpper()} - x{spent}!", FighterGates.ColorOf(gate));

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

        // THE OPENING. Owner, 2026-09-17: "cada vez que abras una puerta tenga animacion y que
        // exagere la animacion depende que puerta estas abriendo de menor a mayor". Everything
        // below scales with the gate: rings of dust (one per gate, wider and faster), a pillar
        // of rising sparks that lasts longer per gate (PostUpdate, openingTicks), a sound that
        // deepens per gate and a roar from the fourth up; the screen side -- the wash, the
        // camera punch, the numeral and the name -- is GateOpeningUI.
        private void OpenGate(int gate, int spent)
        {
            var fighter = Player.GetModPlayer<FighterPlayer>();

            GateTier = gate;
            GateSpent = System.Math.Min(spent, FighterGates.SpentCap);
            // Open Stance (deep Combo node): the gate stays open a quarter longer, on top of
            // whatever the armour adds through the hook.
            float durationMult =
                AccGateDurationMult * (fighter.HasActivePassive("Open Stance") ? 1.25f : 1f);

            GateDuration = FighterGates.DurationTicks(spent, durationMult);
            GateTicksLeft = GateDuration;
            openingTicks = GateOpeningUI.TicksFor(gate);

            SoundEngine.PlaySound(
                SoundID.Item74 with { Volume = 0.6f + 0.1f * gate, Pitch = 0.2f - 0.12f * gate },
                Player.position);

            if (gate >= 2)
            {
                SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.5f + 0.1f * gate }, Player.position);
            }

            if (gate >= 4)
            {
                SoundEngine.PlaySound(SoundID.Roar with { Volume = 0.4f + 0.2f * (gate - 4) }, Player.position);
            }

            Color color = FighterGates.ColorOf(gate);

            // Rings: one per gate, each wider than the last, thrown outward faster per gate.
            for (int ring = 1; ring <= gate; ring++)
            {
                int count = 12 + 6 * gate;

                for (int i = 0; i < count; i++)
                {
                    Vector2 direction = (MathHelper.TwoPi * i / count).ToRotationVector2();

                    Dust d = Dust.NewDustPerfect(
                        Player.Center + direction * (10f * ring),
                        DustID.GoldFlame,
                        direction * (2f + gate + ring),
                        0,
                        color,
                        1.2f + 0.2f * gate);

                    d.noGravity = true;
                }
            }

            if (Player.whoAmI == Main.myPlayer)
            {
                GateOpeningUI.Fire(gate, spent, Player.Center);
            }
        }

        // The pillar: while the opening runs, sparks rise off the player -- more of them, higher
        // and longer the higher the gate.
        private int openingTicks;

        private void UpdateOpening()
        {
            if (openingTicks <= 0)
            {
                return;
            }

            openingTicks--;

            if (GateTier < 3)
            {
                return;
            }

            Color color = FighterGates.ColorOf(GateTier);

            for (int i = 0; i < GateTier - 1; i++)
            {
                Dust d = Dust.NewDustPerfect(
                    Player.Center + new Vector2(Main.rand.NextFloat(-14f, 14f), Main.rand.NextFloat(-10f, 20f)),
                    DustID.GoldFlame,
                    new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), -4f - 1.5f * GateTier),
                    0,
                    color,
                    1.4f + 0.2f * GateTier);

                d.noGravity = true;
            }
        }

        // The gate's power: set HERE, before the frame's item use (a stat written in PostUpdate
        // reaches the tooltip and never a punch -- see FighterPlayer).
        public override void PostUpdateEquips()
        {
            if (!GateOpen)
            {
                return;
            }

            // Inner Gate (deep Combo node): every Combo spent counts a quarter more, on top of
            // whatever the armour adds through the hook.
            float powerMult =
                AccGatePowerMult
                * (Player.GetModPlayer<FighterPlayer>().HasActivePassive("Inner Gate") ? 1.25f : 1f);

            float power = GateSpent * powerMult;

            Player.GetDamage(DamageClass.Melee) += FighterGates.DamagePerCombo * power;
            Player.GetAttackSpeed(DamageClass.Melee) += FighterGates.AttackSpeedPerCombo * power;
            Player.moveSpeed += FighterGates.MoveSpeedPerCombo * power;

            // Gate of Bone: the body no longer gives.
            if (GateTier >= 4)
            {
                Player.endurance += FighterGates.BoneDamageReduction;
                Player.noKnockback = true;
            }
        }

        public override void PostUpdate()
        {
            UpdateOpening();

            if (!GateOpen)
            {
                GateTier = 0;
                return;
            }

            // Only the promoted Peleador holds a gate; lose the Soul and it closes at once.
            if (!Player.GetModPlayer<FighterPlayer>().IsActiveFighter())
            {
                GateTier = 0;
                GateTicksLeft = 0;
                return;
            }

            GateTicksLeft--;

            // The aura: more of it the higher the gate, in the gate's colour.
            Color color = FighterGates.ColorOf(GateTier);

            if (Main.rand.NextBool(System.Math.Max(1, 4 - GateTier / 2)))
            {
                Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.GoldFlame);
                d.noGravity = true;
                d.color = color;
                d.velocity = new Vector2(Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-3f, -1f));
                d.scale = 1f + 0.15f * GateTier;
            }

            Lighting.AddLight(Player.Center, color.ToVector3() * (0.3f + 0.15f * GateTier));

            if (GateTicksLeft == 0)
            {
                CloseGate();
            }
        }

        // Gate of Dusk: the last gate closes with a Gancho of its own, worth the chain rebuilt
        // inside it, at the nearest foe in reach -- and the chain is NOT spent for it.
        private void CloseGate()
        {
            int gate = GateTier;
            GateTier = 0;

            if (gate < 5)
            {
                return;
            }

            var fighter = Player.GetModPlayer<FighterPlayer>();
            float radius = Radius();
            NPC nearest = null;
            float best = radius;

            foreach (NPC npc in Main.npc)
            {
                if (!IsValidTarget(npc))
                {
                    continue;
                }

                float distance = Vector2.Distance(npc.Center, Player.Center);

                if (distance < best)
                {
                    best = distance;
                    nearest = npc;
                }
            }

            if (nearest == null || fighter.Combo <= 0)
            {
                return;
            }

            Announce("DUSK FALLS", FighterGates.ColorOf(5));

            Throw(fighter.Combo, radius, (nearest.Center - Player.Center).SafeNormalize(Vector2.UnitX * Player.direction));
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

        // Throw the gancho: a fist that flies the reach and dies, hitting the first foe it meets.
        private void Throw(int combo, float reach, Vector2 direction)
        {
            int damage = (int)((30 + combo * 10) * AccRemateDamageMult);

            // Follow-Through (deep Combo node): the fist also dazes what it launches. (It was
            // its own node, Knockout, until the Gates made the Gancho the opening blow rather
            // than the prize; the two Gancho nodes are one now.)
            bool knockout =
                Player.GetModPlayer<FighterPlayer>().HasActivePassive("Follow-Through");

            Player.direction = direction.X < 0f ? -1 : 1;

            SoundEngine.PlaySound(SoundID.Item1, Player.position);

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
