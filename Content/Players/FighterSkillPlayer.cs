using Microsoft.Xna.Framework;

using ETERNIA;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;
using Eternia.Content.Projectiles;
using Eternia.Content.UI;

namespace Eternia.Content.Players
{
    // The Peleador's REMATE: at MAX Combo the Skill key SACRIFICES the whole chain -- however
    // long the cap is -- to OPEN A GATE (FighterGates), and throws the GANCHO
    // (FighterRemateProjectile) at the cursor as the opening blow. Inside the gate every punch
    // rebuilds the chain faster; reach max again and sacrifice again, and the NEXT gate opens
    // ON TOP of the first, which stays. Breath, then Pulse, then Blood; Bone once Plantera has
    // fallen, Dusk once the Moon Lord has. The gates hold as long as the clock the first
    // sacrifice set, a second more for every gate opened on top; when it runs out they all
    // close together, and the rest between chains begins (FighterGates: the 2026-10-03
    // balance).
    //
    // Owner, 2026-09-17, on the first version (which picked the gate by the size of ONE
    // sacrifice, 8/16/24/32/40): "lo que queria hacer es que cuando llegaras a tope de tu
    // combo lo sacrifiques no importa cuanto sea y te de un buffo, entonces cuando sea la
    // segunda vez el primer buffo se te conserva y se te agrega otro". Rock Lee opens the
    // gates one after another; so does the Peleador now.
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
        // The rest between chains of gates, once they have closed: ten seconds, eight with Ring
        // General -- the Hawk's Eye rests ten too. (A second and a half until 2026-10-03: with
        // the gates always open, the rest was never felt.)
        private const int Cooldown = 600;

        // How far the opening Gancho flies, in pixels (14 tiles).
        public const float BaseRadius = 220f;

        // A launcher: vanilla knockback lifts the target by three quarters of this and pushes
        // it along by all of it, scaled by its knockback resistance -- bosses do not move.
        public const float LaunchKnockback = 12f;

        // --- Equipment hooks (reset every frame; armour re-applies them) --------------------
        //   * AccRemateDamageMult    -- multiplies the gancho's damage (Titanfist set);
        //   * AccRemateRefundFraction -- share of the Combo sacrificed that comes straight back
        //                               (Ironchain set), so the chain restarts warm;
        //   * AccRemateRadiusBonus   -- extra reach in pixels;
        //   * AccGateDurationMult    -- the gate lasts longer (Titanfist set; the Open Stance
        //                               node multiplies on top, at OpenGate);
        //   * AccGatePowerMult       -- the gate's power (Titanfist set; the Inner Gate node
        //                               multiplies on top, in PostUpdateEquips).
        public float AccRemateDamageMult = 1f;
        public float AccRemateRefundFraction;
        public float AccRemateRadiusBonus;
        public float AccGateDurationMult = 1f;
        public float AccGatePowerMult = 1f;

        // --- The open gates -----------------------------------------------------------------
        //   GateTier      how many gates are open (1..5): the highest one, carrying the rest;
        //   GateSpent     the Combo sacrificed into them so far (capped), which sets the power;
        //   GateTicksLeft the timer the LAST sacrifice set (or left, if it was longer);
        //   GateDuration  what that timer was set to, for the readout's meter.
        public int GateTier;
        public int GateTicksLeft;
        public int GateDuration;
        public int GateSpent;

        public bool GateOpen => GateTier > 0 && GateTicksLeft > 0;

        // What the open gates give this frame (set in PostUpdateEquips; the readout shows it).
        public float GateDamageBonus;
        public float GateAttackSpeedBonus;
        public float GateMoveSpeedBonus;

        public override void ResetEffects()
        {
            GateDamageBonus = 0f;
            GateAttackSpeedBonus = 0f;
            GateMoveSpeedBonus = 0f;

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

            // The rest between chains: only once every gate has closed. With a gate open the
            // key is never on cooldown -- the next sacrifice is the point.
            if (!GateOpen && !skill.CanUseSkill())
            {
                Announce("ON COOLDOWN", new Color(170, 170, 175));
                SoundEngine.PlaySound(SoundID.MenuTick, Player.position);
                return;
            }

            // The sacrifice is the whole chain AT ITS CAP, whatever the cap is.
            if (!fighter.AtMaxCombo)
            {
                Announce($"COMBO {fighter.Combo}/{fighter.EffectiveMaxCombo}", new Color(255, 170, 60));
                SoundEngine.PlaySound(SoundID.MenuClose, Player.position);
                return;
            }

            // --- Commit: the chain is sacrificed, a gate opens (or the last one burns on), the
            // gancho flies ---

            int spent = fighter.Combo;

            // Relentless (deep Combo node): the chain is never spent to zero -- ten stay.
            int kept =
                fighter.HasActivePassive("Relentless") ? System.Math.Min(10, spent) : 0;

            // The set's refund: a share of what was spent comes straight back.
            kept += (int)((spent - kept) * AccRemateRefundFraction);

            fighter.Combo = kept;
            fighter.RestartWindow();

            int highest = FighterGates.HighestFor(MechanicTier.Current());

            if (!GateOpen)
            {
                OpenGate(1, spent);
                Announce($"{FighterGates.NameOf(1).ToUpper()} - x{spent}!", FighterGates.ColorOf(1));
            }
            else if (GateTier < highest)
            {
                // The next gate opens on top of the ones already open, which stay.
                OpenGate(GateTier + 1, spent);
                Announce($"{FighterGates.NameOf(GateTier).ToUpper()} - x{spent}!", FighterGates.ColorOf(GateTier));
            }
            else
            {
                // At the world's last gate a sacrifice STOKES it: the power grows (to the cap),
                // no new gate and no more time -- until 2026-10-03 the stoke set the clock again,
                // and the gates never closed. (Plantera and the Moon Lord add the next ones.)
                OpenGate(GateTier, spent);
                Announce($"{FighterGates.NameOf(GateTier).ToUpper()} BURNS ON - x{spent}!", FighterGates.ColorOf(GateTier));
            }

            // Where the fist goes: at the cursor. A press with the cursor on the player throws
            // the way the player faces. Nothing in the path? The gate is the prize; the fist
            // flies its reach and is gone.
            Vector2 direction =
                (Main.MouseWorld - Player.Center).SafeNormalize(Vector2.UnitX * Player.direction);

            Throw(spent, Radius(), direction);

            // Second Wind (deep Combo node): 1% of max life per 10 Combo sacrificed, five at most.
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

        // THE OPENING: `gate` becomes the highest open gate and `spent` joins the power. Owner,
        // 2026-09-17: "cada vez que abras una puerta tenga animacion y que exagere la animacion
        // depende que puerta estas abriendo de menor a mayor". Everything below scales with the
        // gate: rings of dust (one per gate, wider and faster), a pillar of rising sparks that
        // lasts longer per gate (PostUpdate, openingTicks), a sound that deepens per gate and a
        // roar from the fourth up; the screen side -- the wash, the camera punch, the numeral
        // and the name -- is GateOpeningUI. Opening gates one after another, the ceremony
        // climbs by itself.
        private void OpenGate(int gate, int spent)
        {
            var fighter = Player.GetModPlayer<FighterPlayer>();

            // YOUR FIGHT (the card under the damage meter): one more gate opened this fight.
            Player.GetModPlayer<FightReportPlayer>().RecordGate();

            // A fresh chain of gates starts its power from zero; the next gates add to it.
            bool fresh = !GateOpen;
            bool climb = !fresh && gate > GateTier;

            GateTier = gate;
            GateSpent = System.Math.Min((fresh ? 0 : GateSpent) + spent, FighterGates.SpentCap);

            // Open Stance (deep Combo node): the gate stays open a quarter longer, on top of
            // whatever the armour adds through the hook.
            float durationMult =
                AccGateDurationMult * (fighter.HasActivePassive("Open Stance") ? 1.25f : 1f);

            // The clock: the FIRST sacrifice sets it, every gate opened on top adds a second
            // (both through the duration hooks), a stoke adds no time. (Until 2026-10-03 every
            // sacrifice set it again, never shorter than what was left.)
            if (fresh)
            {
                GateTicksLeft = FighterGates.DurationTicks(spent, durationMult);
                GateDuration = GateTicksLeft;
            }
            else if (climb)
            {
                GateTicksLeft += (int)(FighterGates.ClimbTicks * durationMult);
                GateDuration = System.Math.Max(GateDuration, GateTicksLeft);
            }
            openingTicks = GateOpeningUI.TicksFor(gate);

            // Gate of Bone opens: the debuffs already on the body are shaken off.
            if (gate >= 4)
            {
                FighterGates.BoneShakeOff(Player);
            }

            Ceremony(gate);

            if (Player.whoAmI == Main.myPlayer)
            {
                GateOpeningUI.Fire(gate, spent, Player.Center);
                SkillRite.Perform(Player, RiteKind.Gate, gate);

                // The other clients open the same gate on their copy of you (0.4, MP sync):
                // the flame, the rings and the pillar were the owner's screen alone.
                if (Main.netMode == NetmodeID.MultiplayerClient)
                {
                    SendGate(Mod, Player.whoAmI, gate, GateSpent, GateTicksLeft, ignoreClient: -1);
                }
            }
        }

        // Death closes every gate at once, with no ceremony and no closing Gancho: the timer
        // would otherwise wait through the respawn (PostUpdate does not run while dead) and the
        // flame would come back with you. Kill runs on every client, so the remote copies too.
        public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
        {
            GateTier = 0;
            GateTicksLeft = 0;
            GateSpent = 0;
            openingTicks = 0;
        }

        // --- Multiplayer: the gate on every screen (0.4) --------------------------------------
        // ProcessTriggers runs on the owner's client alone, so a gate opened there stayed there:
        // every other client's copy of the Peleador kept GateTier 0 and showed nothing. The
        // owner sends the gate it opened (tier, the Combo spent, the timer as it left it); the
        // server relays; every other copy sets the same state and runs the same ceremony, and
        // then counts the same timer down on its own (CloseGate's Gancho stays the owner's).
        public static void SendGate(Mod mod, int who, int gate, int spent, int ticksLeft, int ignoreClient)
        {
            ModPacket packet = mod.GetPacket();
            packet.Write((byte)EterniaMessageType.GateOpened);
            packet.Write((byte)who);
            packet.Write((byte)gate);
            packet.Write((short)System.Math.Clamp(spent, 0, short.MaxValue));
            packet.Write((short)System.Math.Clamp(ticksLeft, 0, short.MaxValue));
            packet.Send(-1, ignoreClient);
        }

        public void ReceiveGate(int gate, int spent, int ticksLeft)
        {
            if (Player.whoAmI == Main.myPlayer || gate < 1 || gate > FighterGates.Count || ticksLeft <= 0)
            {
                return;
            }

            GateTier = gate;
            GateSpent = System.Math.Min(spent, FighterGates.SpentCap);
            GateTicksLeft = ticksLeft;
            GateDuration = ticksLeft;
            openingTicks = GateOpeningUI.TicksFor(gate);

            Ceremony(gate);
        }

        // The world side of the opening, on every client: the sounds and the rings thrown
        // outward. (The screen side -- the wash, the words -- is GateOpeningUI, the owner's.)
        private void Ceremony(int gate)
        {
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

        // The gates' power: set HERE, before the frame's item use (a stat written in PostUpdate
        // reaches the tooltip and never a punch -- see FighterPlayer).
        public override void PostUpdateEquips()
        {
            if (!GateOpen)
            {
                return;
            }

            // Inner Gate (deep Combo node): the gates are a quarter stronger, on top of whatever
            // the armour adds through the hook.
            float powerMult =
                AccGatePowerMult
                * (Player.GetModPlayer<FighterPlayer>().HasActivePassive("Inner Gate") ? 1.25f : 1f);

            // The world's tiers: the damage and attack speed burn stronger once Plantera and the
            // Moon Lord have fallen (FighterGates.TierPower); the move speed does not.
            float tierPower = FighterGates.TierPower(MechanicTier.Current());

            // The power: per Combo sacrificed AND a step per open gate (FighterGates).
            GateDamageBonus = FighterGates.DamageBonus(GateTier, GateSpent, powerMult * tierPower);
            GateAttackSpeedBonus = FighterGates.AttackSpeedBonus(GateTier, GateSpent, powerMult * tierPower);
            GateMoveSpeedBonus = FighterGates.MoveSpeedBonus(GateTier, GateSpent, powerMult);

            Player.GetDamage(DamageClass.Melee) += GateDamageBonus;
            Player.GetAttackSpeed(DamageClass.Melee) += GateAttackSpeedBonus;
            Player.moveSpeed += GateMoveSpeedBonus;

            // THE TRANSFORMATION (owner, 2026-09-17: "no siento que sea un verdadero powerup"):
            // the body shows the gates. Vanilla's armour-effect layers, one more per gate --
            // a faint shadow, then afterimages when you move, then the pulsing outline, then
            // the dash ghosts, then the forbidden glow -- all reset each frame like the stats.
            Player.armorEffectDrawShadowSubtle = true;

            if (GateTier >= 2)
            {
                Player.armorEffectDrawShadow = true;
            }

            if (GateTier >= 3)
            {
                Player.armorEffectDrawOutlines = true;
            }

            if (GateTier >= 4)
            {
                Player.armorEffectDrawShadowEOCShield = true;
            }

            if (GateTier >= 5)
            {
                Player.armorEffectDrawOutlinesForbidden = true;
            }

            // Gate of Bone: the body no longer gives -- not to a push, not to a debuff. (It used
            // to add damage reduction, which Rope-a-Dope and the keystone already give.)
            if (GateTier >= 4)
            {
                Player.noKnockback = true;
                FighterGates.BoneImmunity(Player);
            }
        }

        public override void PostUpdate()
        {
            UpdateOpening();

            if (!GateOpen)
            {
                GateTier = 0;
                GateSpent = 0;
                return;
            }

            // Only the promoted Peleador holds a gate; lose the Soul and they all close at once.
            if (!Player.GetModPlayer<FighterPlayer>().IsActiveFighter())
            {
                GateTier = 0;
                GateTicksLeft = 0;
                GateSpent = 0;
                return;
            }

            GateTicksLeft--;

            // The aura: a flame off the body, one tongue more per gate, in the gate's colour,
            // and the light to match. (It was one mote every few frames -- a candle, not a
            // transformation.)
            Color color = FighterGates.ColorOf(GateTier);

            for (int i = 0; i < GateTier; i++)
            {
                Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.GoldFlame);
                d.noGravity = true;
                d.color = color;
                d.velocity = new Vector2(Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-4f, -1.5f) - 0.5f * GateTier);
                d.scale = 1.2f + 0.2f * GateTier;
            }

            Lighting.AddLight(Player.Center, color.ToVector3() * (0.5f + 0.25f * GateTier));

            if (GateTicksLeft == 0)
            {
                CloseGate();
            }
        }

        // The timer ran out: every gate closes together and the rest between chains begins --
        // ten seconds, two less with Ring General (deep Combo node). Gate of
        // Dusk: the last gate closes with a Gancho of its own, worth the chain rebuilt inside
        // it, at the nearest foe in reach -- and the chain is NOT spent for it.
        private void CloseGate()
        {
            int gate = GateTier;
            GateTier = 0;
            GateSpent = 0;

            var fighter = Player.GetModPlayer<FighterPlayer>();

            Player.GetModPlayer<SkillPlayer>().SetCooldown(
                fighter.HasActivePassive("Ring General") ? Cooldown - 120 : Cooldown);

            if (gate < 5)
            {
                return;
            }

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
