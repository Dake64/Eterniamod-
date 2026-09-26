using Microsoft.Xna.Framework;

using ETERNIA;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Passives;
using Eternia.Content.Progression;
using Eternia.Content.Souls;
using Eternia.Content.UI;

namespace Eternia.Content.Players
{
    // THE INFINITY MAGE: the Mage, perfected (owner, 2026-09-19: "una version mejorada del mago
    // que ya existe"), and since 2026-09-26 the master of its own ARSENAL: the Infinity weapons,
    // vanilla's, and every magic weapon that is not another subclass's (InfinityOverflow.IsArsenal).
    //
    //   * OVERFLOW builds with every cast of the arsenal (by rhythm and by weight) and
    //     settles in silence; the fuller the well, the harder the arsenal hits.
    //   * At FULL Overflow the skill key opens ARCANE OVERLOAD: the arsenal casts free, a quarter
    //     harder, and every one of its spells twice (ArcaneEchoGlobalProjectile) while the mana
    //     pours back. Plantera teaches the well to survive it in half, the Moon Lord in whole.
    //
    // Numbers and words live in InfinityOverflow. The hooks below are how the tree, the sets and
    // the accessories reach the loop (the Guardian's Acc* pattern): reset every frame, re-applied
    // by whatever is worn or unlocked, read by the mechanic.
    //
    // A failed press SAYS why (a silent key reads as "the key is broken"): on cooldown, the
    // well not full.
    public class InfinityMagePlayer : ModPlayer
    {
        // --- Equipment hooks (reset every frame; the tree, sets and accessories re-apply them) --
        //   * AccOverflowGainMult     -- the well fills faster;
        //   * AccOverflowDecayMult    -- silence settles it slower (<1);
        //   * AccBrimDamage           -- the well's weight on every spell, over the base sixth;
        //   * AccOverloadDurationMult -- the Overload runs longer;
        //   * AccOverloadPower        -- the Overload's damage, over the base quarter;
        //   * AccOverloadKeep         -- what the well keeps when the Overload opens, over the tier's share;
        //   * AccEchoDamage           -- the echo's share, over the base third.
        public float AccOverflowGainMult = 1f;
        public float AccOverflowDecayMult = 1f;
        public float AccBrimDamage;
        public float AccOverloadDurationMult = 1f;
        public float AccOverloadPower;
        public float AccOverloadKeep;
        public float AccEchoDamage;

        // --- Overflow: the resource -------------------------------------------------------
        public float Overflow;

        public bool OverflowFull => Overflow >= InfinityOverflow.Max;

        public bool Brimming => Overflow >= InfinityOverflow.Max * InfinityOverflow.BrimFraction;

        // --- The Overload ---------------------------------------------------------------
        //   OverloadTicksLeft  how long it still runs; OverloadDuration what it was set to;
        //   OverloadExtended   what Perpetuum has added to it so far (capped).
        public int OverloadTicksLeft;
        public int OverloadDuration;
        public int OverloadExtended;

        public bool Overloaded => OverloadTicksLeft > 0;

        // The echo spawns one copy per spell, not one per bolt of a spread: the tick of the last
        // echo, read by ArcaneEchoGlobalProjectile.
        public uint LastEchoTick;

        // Ticks since the last spell was paid for: the well only settles in silence.
        private int ticksSinceCast;

        public override void ResetEffects()
        {
            AccOverflowGainMult = 1f;
            AccOverflowDecayMult = 1f;
            AccBrimDamage = 0f;
            AccOverloadDurationMult = 1f;
            AccOverloadPower = 0f;
            AccOverloadKeep = 0f;
            AccEchoDamage = 0f;
        }

        // =================================================
        // OVERFLOW
        // =================================================

        // Every cast of the Infinity ARSENAL overfills the well: by rhythm (the base) and by weight
        // (its cost). Only the arsenal's since 2026-09-26 (InfinityOverflow.IsArsenal): any other
        // spell is just a spell, and the well settles while you cast it. Read here, when the mana
        // is actually paid, not when the key is pressed -- a cast refused for want of mana feeds
        // nothing. Sealed while the Overload runs (the mana loops through the Overload itself);
        // Perpetuum prolongs the Overload instead.
        public override void OnConsumeMana(Item item, int manaConsumed)
        {
            if (!IsActiveInfinityMage() || item == null || item.mana <= 0
                || !InfinityOverflow.IsArsenal(item))
            {
                return;
            }

            ticksSinceCast = 0;

            if (Overloaded)
            {
                // PERPETUUM (the Infinity keystone): every spell prolongs the Overload nine
                // ticks, three seconds at most.
                if (HasInfinityPassive(PassiveRegistry.KeystoneName("Infinity"))
                    && OverloadExtended < InfinityOverflow.KeystoneExtendCap)
                {
                    OverloadTicksLeft += InfinityOverflow.KeystoneExtendTicks;
                    OverloadExtended += InfinityOverflow.KeystoneExtendTicks;
                }

                return;
            }

            AddOverflow(InfinityOverflow.GainForCast(item.mana));
        }

        // A weapon's signature feeding the well directly (the Starlit Wand's tithe, the Arcane
        // Siphon's drink). Sealed under the Overload, like a cast; the tree's and the hooks'
        // multipliers apply, like a cast.
        public void FeedOverflow(float amount)
        {
            if (!IsActiveInfinityMage() || Overloaded)
            {
                return;
            }

            AddOverflow(amount);
        }

        private void AddOverflow(float amount)
        {
            if (amount <= 0f || OverflowFull)
            {
                return;
            }

            // Spellweaver and Wellspring (deep Infinity nodes): the well fills faster, on top
            // of whatever the equipment adds through the hook.
            float gain = AccOverflowGainMult;

            if (HasInfinityPassive("Spellweaver")) gain *= 1.15f;
            if (HasInfinityPassive("Wellspring")) gain *= 1.15f;

            bool wasFull = OverflowFull;

            Overflow = System.Math.Min(InfinityOverflow.Max, Overflow + amount * gain);

            // Full: a chime once, so the well filling is heard as well as seen.
            if (!wasFull && OverflowFull && Player.whoAmI == Main.myPlayer)
            {
                SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.5f, Pitch = 0.4f }, Player.position);
            }
        }

        public override void PostUpdate()
        {
            // Cleared here (late), not in ResetEffects, which runs before the Soul re-activates.
            if (!IsActiveInfinityMage())
            {
                Overflow = 0f;
                OverloadTicksLeft = 0;
                OverloadExtended = 0;
                return;
            }

            if (Overloaded)
            {
                // Someone else's Infinity Mage: the owner decides when the Overload ends.
                if (Player.whoAmI != Main.myPlayer)
                {
                    RemoteTick();
                    return;
                }

                OverloadTicksLeft--;

                Lighting.AddLight(Player.Center, InfinityOverflow.OverloadColor.ToVector3() * 0.6f);

                if (Main.rand.NextBool(2))
                {
                    Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.BlueTorch);
                    d.noGravity = true;
                    d.velocity = new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), Main.rand.NextFloat(-2.5f, -0.8f));
                    d.scale = 1.2f;
                }

                if (OverloadTicksLeft == 0)
                {
                    EndOverload();
                }

                return;
            }

            // Silence settles the well: after the grace, and never while you keep casting. Deep
            // Reservoir (deep Infinity node): a fifth slower, on top of the equipment's hook.
            if (ticksSinceCast < InfinityOverflow.DecayGraceTicks)
            {
                ticksSinceCast++;
            }
            else if (Overflow > 0f)
            {
                float decay = InfinityOverflow.DecayPerTick * AccOverflowDecayMult;

                if (HasInfinityPassive("Deep Reservoir"))
                {
                    decay *= 0.8f;
                }

                Overflow = System.Math.Max(0f, Overflow - decay);
            }

            if (Brimming)
            {
                Lighting.AddLight(Player.Center, InfinityOverflow.OverflowColor.ToVector3() * 0.25f);
            }
        }

        // =================================================
        // THE WELL'S WEIGHT, THE OVERLOAD'S BODY
        // =================================================

        // Set here, before the frame's movement and item use, like every stat (never in
        // PostUpdate: a stat written there lands a frame late and only reaches the tooltip).
        public override void PostUpdateEquips()
        {
            if (!IsActiveInfinityMage())
            {
                return;
            }

            // The fuller the well, the harder the arsenal hits: a sixth at the brim, plus the hook.
            // Only with the arsenal in hand (WellWeightBonus): never another subclass's weapon.
            Player.GetDamage(DamageClass.Magic) += WellWeightBonus();

            // Arcane Momentum and Surging Well (deep Infinity nodes): the well at the brim
            // regenerates you; the well half full and up hits a tenth harder -- with the arsenal.
            if (Brimming && HasInfinityPassive("Arcane Momentum"))
            {
                Player.manaRegenBonus += 5;
            }

            if (WieldingArsenal && Overflow >= InfinityOverflow.Max * 0.5f && HasInfinityPassive("Surging Well"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.10f;
            }

            // The body shows the brim: a faint shadow.
            if (Brimming)
            {
                Player.armorEffectDrawShadowSubtle = true;
            }

            if (!Overloaded)
            {
                return;
            }

            // ARCANE OVERLOAD: the arsenal casts free and a quarter harder (plus the hook and
            // Overcharge, a deep Infinity node); the mana pours back whatever you hold.
            if (WieldingArsenal)
            {
                Player.manaCost = 0f;
                Player.GetDamage(DamageClass.Magic) += OverloadDamageBonus();
            }

            Player.manaRegenBonus += InfinityOverflow.OverloadManaRegen;

            // THE TRANSFORMATION: the body shows the Overload -- afterimages when you move and the
            // pulsing outline; Perfected, the dash ghosts on top. All reset each frame like the stats.
            Player.armorEffectDrawShadow = true;
            Player.armorEffectDrawOutlines = true;

            if (MechanicTier.Current() >= MechanicTier.Perfected)
            {
                Player.armorEffectDrawShadowEOCShield = true;
            }
        }

        // The arsenal in hand (InfinityOverflow.IsArsenal): the well's weight and the Overload reach nothing else.
        public bool WieldingArsenal => InfinityOverflow.IsArsenal(Player.HeldItem);

        // The well's weight on the spell in hand, for the stats and the sheet: a sixth at the
        // brim plus the hook, with the arsenal; nothing on any other weapon.
        public float WellWeightBonus()
        {
            if (!WieldingArsenal)
            {
                return 0f;
            }

            return InfinityOverflow.WeightBonus(Overflow, InfinityOverflow.BrimDamage + AccBrimDamage);
        }

        // The Overload's damage share as the stats see it, for the sheet and the readout: open,
        // with the arsenal in hand.
        public float OverloadDamageBonus()
        {
            if (!Overloaded || !WieldingArsenal)
            {
                return 0f;
            }

            return InfinityOverflow.OverloadDamage + AccOverloadPower + (HasInfinityPassive("Overcharge") ? 0.10f : 0f);
        }

        // The echo's share of the spell's damage: a third, plus the hook, plus Twin Cast (a deep
        // Infinity node).
        public float EchoFraction()
        {
            return InfinityOverflow.EchoDamage + AccEchoDamage + (HasInfinityPassive("Twin Cast") ? 0.15f : 0f);
        }

        // =================================================
        // THE KEY: ARCANE OVERLOAD
        // =================================================

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (!IsActiveInfinityMage())
            {
                return;
            }

            if (!EterniaKeybinds.SkillKey.JustPressed)
            {
                return;
            }

            // Running: nothing to press for -- the loop is already open.
            if (Overloaded)
            {
                Announce($"OVERLOAD {OverloadTicksLeft / 60f:0.0} s", InfinityOverflow.OverloadColor);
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

            if (!OverflowFull)
            {
                Announce($"OVERFLOW {(int)Overflow}/{(int)InfinityOverflow.Max}", InfinityOverflow.OverflowColor);
                SoundEngine.PlaySound(SoundID.MenuClose, Player.position);
                return;
            }

            Overload();
        }

        // THE OPENING: the well is spent (what the tier and the hooks let it keep survives), the
        // Overload begins. The world side is here -- the crack, the ring of blue fire thrown
        // outward, the word; the screen side (the wash, the camera punch, the word over the
        // player) is InfinityOverflowUI.
        private void Overload()
        {
            int tier = MechanicTier.Current();

            Player.GetModPlayer<SkillPlayer>().SetCooldown(InfinityOverflow.CooldownFor(tier));

            // The loop tightens as the world hardens:
            //   AWAKENED  (Muro)      Overload burns the whole well and locks for 10s.
            //   DEEPENED  (Plantera)  half the well survives the cast and the lock halves, so
            //                         Overload stops being a once-a-fight button.
            //   PERFECTED (Moon Lord) the well is untouched and it runs half again as long --
            //                         the mana truly loops.
            // Residual Charge (deep Infinity node) and the hook add to what survives.
            float keep = MathHelper.Clamp(
                InfinityOverflow.KeepFor(tier) + AccOverloadKeep + (HasInfinityPassive("Residual Charge") ? 0.25f : 0f),
                0f,
                1f);

            Overflow *= keep;

            int duration = (int)(InfinityOverflow.DurationFor(tier) * AccOverloadDurationMult);

            // Long Burn (deep Infinity node): a quarter longer.
            if (HasInfinityPassive("Long Burn"))
            {
                duration += InfinityOverflow.OverloadTicks / 4;
            }

            OverloadState(duration);
            OverloadCeremony();

            if (Player.whoAmI == Main.myPlayer)
            {
                InfinityOverflowUI.FireOverload(tier, Player.Center);

                // The other clients open the same Overload on their copy of you (MP sync).
                if (Main.netMode == NetmodeID.MultiplayerClient)
                {
                    SendOverload(Mod, Player.whoAmI, duration, ignoreClient: -1);
                }
            }
        }

        // The Overload itself: the timer set, the extension cleared.
        private void OverloadState(int duration)
        {
            OverloadDuration = duration;
            OverloadTicksLeft = duration;
            OverloadExtended = 0;
            remoteGrace = 0;
        }

        // The world side of the opening, on every client: the crack, the ring of blue fire
        // thrown outward, the word.
        private void OverloadCeremony()
        {
            SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.9f, Pitch = -0.2f }, Player.position);
            SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.6f, Pitch = 0.2f }, Player.position);

            Color color = InfinityOverflow.OverloadColor;

            // The ring of blue fire thrown outward, a flash at its heart and sparks flying off:
            // Eternia's own particles (Content/Particles), on the art-pixel grid like the sprites.
            ParticleBursts.Flash(Player.Center, color, 1, 4, 16);
            ParticleBursts.Ring(Player.Center, color, 12f, 190f, 28, 2);
            ParticleBursts.Sparks(Player.Center, color, 30, 13f, 30);

            for (int i = 0; i < 20; i++)
            {
                Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.BlueTorch);
                d.noGravity = true;
                d.velocity = Main.rand.NextVector2Circular(3f, 3f);
                d.scale = 1.3f;
            }

            Announce("ARCANE OVERLOAD", color);
        }

        // The Overload closes (the owner's clock ran out): Perpetuum refills the well to at
        // least half; a last puff of blue.
        private void EndOverload()
        {
            OverloadTicksLeft = 0;
            OverloadExtended = 0;

            if (HasInfinityPassive(PassiveRegistry.KeystoneName("Infinity")))
            {
                Overflow = System.Math.Max(Overflow, InfinityOverflow.Max * InfinityOverflow.KeystoneRefill);
            }

            // Second Wind (deep Infinity node): the closing Overload hands back a hundred mana.
            if (HasInfinityPassive("Second Wind"))
            {
                int mana = System.Math.Min(100, Player.statManaMax2 - Player.statMana);

                if (mana > 0)
                {
                    Player.statMana += mana;
                    Player.ManaEffect(mana);
                }
            }

            for (int i = 0; i < 16; i++)
            {
                Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.BlueTorch);
                d.noGravity = true;
                d.velocity = new Vector2(Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-3f, -1f));
            }

            // What is left of the loop drifts up as motes of light.
            ParticleBursts.Motes(Player.Center, InfinityOverflow.OverloadColor, 14, 14f, 36);

            Announce("OVERLOAD ENDS", EterniaUI.MutedText);
        }

        // Death closes the loop where it stands: no Overload waiting through the respawn, no
        // well full at the spawn point. Kill runs on every client, so the remote copies clear too.
        public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
        {
            Overflow = 0f;
            OverloadTicksLeft = 0;
            OverloadExtended = 0;
            remoteGrace = 0;
        }

        // --- Multiplayer: the Overload on every screen ---------------------------------------
        // The key is read on the owner's client alone, so the Overload lived there alone: every
        // other client's copy of the Infinity Mage was never Overloaded -- no outline, no blue
        // fire, no word. The owner sends the opening (with the timer); the server relays; every
        // other copy opens and runs the same ceremony. A remote copy never decides on its own:
        // it counts the timer down for the look, holds at the end until the owner's word arrives
        // (a grace of two seconds against the wire), and casts no echo (the projectiles it sees
        // are the owner's, already synced).
        private const int RemoteGraceTicks = 120;
        private int remoteGrace;

        public static void SendOverload(Mod mod, int who, int duration, int ignoreClient)
        {
            ModPacket packet = mod.GetPacket();
            packet.Write((byte)EterniaMessageType.Overload);
            packet.Write((byte)who);
            packet.Write(duration);
            packet.Send(-1, ignoreClient);
        }

        public void ReceiveOverload(int duration)
        {
            if (Player.whoAmI == Main.myPlayer || duration <= 0)
            {
                return;
            }

            OverloadState(duration);
            OverloadCeremony();
        }

        // A remote copy's tick while Overloaded: the light and the sparks, the timer down to its
        // last tick, then the grace; past it, the Overload ends quietly (the word was lost, or
        // the owner is gone).
        private void RemoteTick()
        {
            Lighting.AddLight(Player.Center, InfinityOverflow.OverloadColor.ToVector3() * 0.6f);

            if (Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.BlueTorch);
                d.noGravity = true;
                d.velocity = new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), Main.rand.NextFloat(-2.5f, -0.8f));
                d.scale = 1.2f;
            }

            if (OverloadTicksLeft > 1)
            {
                OverloadTicksLeft--;
                return;
            }

            if (++remoteGrace >= RemoteGraceTicks)
            {
                OverloadTicksLeft = 0;
                OverloadExtended = 0;
                remoteGrace = 0;
            }
        }

        public bool HasInfinityPassive(string node)
        {
            var stats = Player.GetModPlayer<EterniaStatsPlayer>();
            var soul = Player.GetModPlayer<EterniaPlayer>();

            return stats.HasActivePassive(soul.ActiveSoul, node);
        }

        public bool IsActiveInfinityMage()
        {
            var soul =
                Player.GetModPlayer<EterniaPlayer>();

            return soul.HasClassSoulNow &&
                soul.EffectiveSoul == SoulId.Mage &&
                Player.GetModPlayer<SubclassPlayer>().CurrentSubclass ==
                    "Infinity Mage";
        }

        // Dramatic = bigger, bolder combat text that flies up over the player -- impossible
        // to miss mid-fight, unlike the tiny default combat text.
        private void Announce(string text, Color color)
        {
            CombatText.NewText(Player.Hitbox, color, text, true);
        }
    }
}
