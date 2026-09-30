using Microsoft.Xna.Framework;

using ETERNIA;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Particles;
using Eternia.Content.Passives;
using Eternia.Content.Progression;
using Eternia.Content.Souls;
using Eternia.Content.UI;

namespace Eternia.Content.Players
{
    // The Cursed Mage runs on Cursed Energy instead of mana, in two phases:
    //   Before the promotion (a Mage who took Dark Ritual): only Cursed Energy exists, with a
    //     FIXED regen. Curse weapons spend it; you learn to manage a non-mana resource. No
    //     Corruption.
    //   Hardmode (promoted Cursed Mage): dark spells build Corruption (0-200). More
    //     Corruption = faster energy regen (and none without it) + more magic damage/speed, but
    //     less defense, less max life and more damage taken -- and a Cursed Collapse at the top.
    //     The skill key's Cursed Burst detonates what you cast: an explosion by the points
    //     spent, the temporary Corruption reset, energy refunded, the key resting.
    //
    // The numbers and the words live in CursedCorruption. The Acc* hooks are how the tree, the
    // sets and the accessories reach the loop (the Guardian's pattern): reset every frame,
    // re-applied by whatever is worn or unlocked, read by the mechanic.
    //
    // A failed press SAYS why (a silent key reads as "the key is broken"): on cooldown, not
    // enough Corruption.
    public class CursedMagePlayer : ModPlayer
    {
        // =========================================
        // CURSED ENERGY
        // =========================================

        // THE CURSE'S FIRST NODE TURNS YOUR MANA INTO IT (2026-09-30). The owner: "me gustaria
        // que el primer nodo del arbol de pasivas te desbloquie la energia maldita (tu mana cambia
        // de color a un color morado de corrupcion, y en vez de estrellas con gotas)". It was a
        // pool of 100 beside the mana that any Mage had from the start. Now Dark Ritual makes the
        // MANA the Cursed Energy: the same pool and max, the potions that fill it, drawn as purple
        // drops where the stars were (CursedEnergyOverlay) -- and filled only by the curse's own
        // rate, never by mana's regeneration (PostUpdateMiscEffects). Every spell draws from it.
        // The promoted Cursed Mage always holds it; a Mage promoted to another path keeps a mana
        // of its own, and its curse spells go quiet. Without it no curse spell casts.
        public const string UnlockNode = "Dark Ritual";

        public bool EnergyUnlocked =>
            IsActiveMage() && CursePathOpen() && (IsActiveCursedMage() || HasCurse(UnlockNode));

        public int CursedEnergy => EnergyUnlocked ? Player.statMana : 0;

        public int MaxCursedEnergy => Player.statManaMax2;

        public const int MinimumCastEnergy = 3;
        public const int PreHardmodeRegen = 3;

        // Mana's regeneration waits while its delay runs; the curse keeps it waiting.
        public const float HeldRegenDelay = 60f;

        // Whether this Soul could still become a Cursed Mage: not promoted yet, or promoted to it.
        private bool CursePathOpen()
        {
            string subclass = Player.GetModPlayer<SubclassPlayer>().CurrentSubclass;

            return subclass == "Cursed Mage" ||
                !ClassPromotionRules.IsPromotionForSoul(SoulId.Mage, subclass);
        }

        // Why a curse spell will not cast, for its tooltip; empty once the Energy is yours.
        public string EnergyLockText()
        {
            if (EnergyUnlocked)
            {
                return string.Empty;
            }

            return IsActiveMage() && CursePathOpen()
                ? $"Needs Cursed Energy: {UnlockNode}, the Curse branch's first node, turns your mana into it"
                : "Needs Cursed Energy: only a Mage on the Curse path holds it";
        }

        // The moment it turns: said once, over you, when the node is taken (never at load).
        private bool? energyWasUnlocked;

        // =========================================
        // CORRUPTION (Hardmode only)
        // =========================================

        public int BaseCorruption;       // from equipped curse accessories and sets
        public int TemporaryCorruption;  // from casting dark spells

        public const int MaxCorruption = CursedCorruption.Max;
        public const int BurstMinCorruption = CursedCorruption.BurstMin;

        // What you wear counts up to half the scale; the top half is only ever cast.
        public int WornCorruption =>
            IsActiveCursedMage()
                ? System.Math.Min(CursedCorruption.GearCap, BaseCorruption)
                : 0;

        // Corruption only exists once promoted; pre-Hardmode it is always 0.
        public int TotalCorruption =>
            IsActiveCursedMage()
                ? System.Math.Min(MaxCorruption, WornCorruption + TemporaryCorruption)
                : 0;

        // --- Equipment hooks (reset every frame; the tree, sets and accessories re-apply them) --
        //   * AccCorruptionGain   -- every cast builds this much more Corruption (0.2 = a fifth);
        //   * AccEnergyRegen      -- Cursed Energy a second, for any Mage (pre-hardmode too);
        //   * AccEnergyDiscount   -- curse spells cost this much less energy (never under one);
        //   * AccCurseDamage      -- curse spells hit this much harder, for any Mage;
        //   * AccBurstDamage      -- the Burst hits this much harder;
        //   * AccBurstRadius      -- the Burst's ring reaches this much further;
        //   * AccBurstRefund      -- energy the Burst hands back, on top of its own;
        //   * AccCollapseHeadroom -- points the Collapse line moves up;
        //   * AccCollapseDrainMult -- the Collapse drains at this fraction.
        public float AccCorruptionGain;
        public int AccEnergyRegen;
        public int AccEnergyDiscount;
        public float AccCurseDamage;
        public float AccBurstDamage;
        public float AccBurstRadius;
        public int AccBurstRefund;
        public int AccCollapseHeadroom;
        public float AccCollapseDrainMult = 1f;

        // The fraction of a point each cast leaves over, so a hook of a fifth is a fifth.
        private float corruptionRemainder;

        public int CollapseLine =>
            CursedCorruption.CollapseLine(HasCurse("Malediction"), AccCollapseHeadroom);

        // Over the line: the curse is draining you. Only the owner knows its own Temporary
        // Corruption, so only the owner's copy ever collapses.
        public bool Collapsing =>
            IsActiveCursedMage() && TotalCorruption >= CollapseLine;

        // What the Collapse takes a second, as the drain takes it (the equipment can slow it).
        public int CollapseDrainPerSecond =>
            (int)(CursedCorruption.CollapseLifeRegen * AccCollapseDrainMult) / 2;

        // =========================================
        // RESET EFFECTS
        // =========================================

        public override void ResetEffects()
        {
            BaseCorruption = 0; // re-added by equipped curse accessories

            AccCorruptionGain = 0f;
            AccEnergyRegen = 0;
            AccEnergyDiscount = 0;
            AccCurseDamage = 0f;
            AccBurstDamage = 0f;
            AccBurstRadius = 0f;
            AccBurstRefund = 0;
            AccCollapseHeadroom = 0;
            AccCollapseDrainMult = 1f;
        }

        // =========================================
        // POST UPDATE
        // =========================================

        public override void PostUpdate()
        {
            if (Player.whoAmI == Main.myPlayer)
            {
                MarkTheTurn();
            }

            // Cursed Energy only exists for Mages.
            if (!IsActiveMage())
            {
                TemporaryCorruption = 0;
                return;
            }

            bool cursedMage = IsActiveCursedMage();

            HandleEnergyRegen(cursedMage);

            // Pre-Hardmode: no Corruption, no Burst -- just the energy rhythm.
            if (!cursedMage)
            {
                TemporaryCorruption = 0;
                return;
            }

            // Temporary corruption slowly bleeds off (Lingering Hex, a deep Curse node: half as
            // fast).
            int decayTicks = HasCurse("Lingering Hex") ? CursedCorruption.DecayTicks * 2 : CursedCorruption.DecayTicks;

            if (TemporaryCorruption > 0 &&
                Main.GameUpdateCount % decayTicks == 0)
            {
                TemporaryCorruption--;
            }

            if (Player.whoAmI == Main.myPlayer)
            {
                BodyTick();
            }
        }

        // =========================================
        // ENERGY REGEN
        // =========================================

        // Paid where the Energy lives: the mana is the owner's, and vanilla carries it to the others.
        private void HandleEnergyRegen(bool cursedMage)
        {
            if (Main.GameUpdateCount % 60 != 0 || Player.whoAmI != Main.myPlayer || !EnergyUnlocked)
            {
                return;
            }

            int regen;

            if (!cursedMage)
            {
                // Before the promotion there is no Corruption yet: a fixed regen to learn on.
                regen = PreHardmodeRegen;
            }
            else
            {
                // Hardmode: the more Corruption, the faster the regen -- and with none, none at all,
                // not even the bonuses below (2026-09-30, the owner: "depende que tanta corrupcion
                // tengas es que tanta energia maldita te va generando, no te genera por si sola").
                // It had a floor of 1 a second plus every flat bonus at zero. The way back from
                // empty is what you wear (worn Corruption never drains), a mana potion, or a hit.
                int c = TotalCorruption;

                if (c <= 0)
                {
                    return;
                }

                regen =
                    c >= 151 ? 12 :
                    c >= 101 ? 8 :
                    c >= 76 ? 6 :
                    c >= 51 ? 4 :
                    c >= 26 ? 2 :
                    1;

                // Curse tree: Dark Ritual and Unholy Vigor speed the regen further.
                if (HasCurse("Dark Ritual"))
                {
                    regen += 1;
                }

                if (HasCurse("Unholy Vigor"))
                {
                    regen += 2;
                }
            }

            // The equipment's energy (the Cursed Talisman and its family) reaches any Mage.
            regen += AccEnergyRegen;

            regen += Player.GetModPlayer<MilestonePlayer>().Milestones;

            GainEnergy(regen);
        }

        // The curse's mana regenerates at the curse's rate alone: vanilla's regeneration (and all
        // it listens to -- the Mana Regeneration Band and Potion, the Arcane Crystal, every regen
        // bonus) waits on its delay, and that delay is held up here, the last hook before
        // Player.UpdateManaRegen reads it.
        public override void PostUpdateMiscEffects()
        {
            if (!EnergyUnlocked)
            {
                return;
            }

            if (Player.manaRegenDelay < HeldRegenDelay)
            {
                Player.manaRegenDelay = HeldRegenDelay;
            }
        }

        // Said once when Dark Ritual turns the mana (the drops take the stars' place the same
        // frame); the first frame in a world only records, so loading a save says nothing.
        private void MarkTheTurn()
        {
            bool now = EnergyUnlocked;

            if (energyWasUnlocked == false && now)
            {
                Announce("CURSED ENERGY", CursedCorruption.EnergyColor);
                SoundEngine.PlaySound(SoundID.Item103 with { Volume = 0.7f, Pitch = 0.2f }, Player.Center);

                for (int i = 0; i < 20; i++)
                {
                    Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.Shadowflame);
                    d.noGravity = true;
                    d.velocity = Main.rand.NextVector2Circular(3f, 3f) - new Vector2(0f, 1.5f);
                }
            }

            energyWasUnlocked = now;
        }

        public override void OnEnterWorld()
        {
            energyWasUnlocked = null;
        }

        // =========================================
        // CORRUPTION EFFECTS (reward + risk): STATS
        // =========================================

        // Set HERE, before the frame's cast. They were written in PostUpdate until 2026-09-18,
        // which runs after the frame's item use, with ResetEffects wiping every stat before
        // the next one -- so the Corruption's damage and cast speed reached the weapon tooltip
        // and never a bolt, and the defense and life costs were taken a frame late (the same
        // fault the Fighter's Combo had; see FighterPlayer.PostUpdateEquips). The Collapse is
        // a drain, not a stat: it lives in UpdateBadLifeRegen.
        public override void PostUpdateEquips()
        {
            if (!IsActiveCursedMage())
            {
                return;
            }

            HandleCorruptionEffects();
        }

        private void HandleCorruptionEffects()
        {
            int c = TotalCorruption;

            if (c <= 0)
            {
                return;
            }

            // Reward: magic damage and cast speed scale with Corruption (the Curse tree
            // deepens the reward; Black Sacrament and the Pact of Ruin add theirs).
            float castPer = CursedCorruption.CastSpeedPerPoint + (HasCurse("Doom Bringer") ? 0.0005f : 0f);

            Player.GetDamage(DamageClass.Magic) += CorruptionDamageBonus(); // +25% at 100 (+more)
            Player.GetAttackSpeed(DamageClass.Magic) += c * castPer;        // +10% at 100 (+more)

            // Risk: less defense, less max life, and more damage taken (the Curse tree
            // softens the defensive/vitality penalties).
            Player.statDefense -= DefensePenalty(c);   // -5 at 100 (halved with Withering Curse)
            Player.statLifeMax2 -= LifePenalty(c);     // -20 at 100 (less with Soul Rot)
            Player.endurance -= c * CursedCorruption.EndurancePerPoint * (HasCurse("Profane Ward") ? 0.5f : 1f); // -15% at 100

            // The body shows the load: a shadow past the halfway mark.
            if (c >= CursedCorruption.GearCap)
            {
                Player.armorEffectDrawShadowSubtle = true;
            }
        }

        public int DefensePenalty(int c)
        {
            int penalty = c / CursedCorruption.PointsPerDefense;

            return HasCurse("Withering Curse") ? penalty / 2 : penalty;
        }

        public int LifePenalty(int c)
        {
            return HasCurse("Soul Rot") ? c / 8 : c / CursedCorruption.PointsPerLife;
        }

        // The Corruption's magic damage as the stats see it -- the stats, the readout and the sheet
        // all read this one: per point (half again with Cursed Blood), +10% from 100 with Black
        // Sacrament, and PACT OF RUIN's +30% over the Collapse line.
        public float CorruptionDamageBonus()
        {
            int c = TotalCorruption;

            if (c <= 0)
            {
                return 0f;
            }

            float bonus = c * (CursedCorruption.DamagePerPoint + (HasCurse("Cursed Blood") ? 0.00125f : 0f));

            if (c >= CursedCorruption.GearCap && HasCurse("Black Sacrament"))
            {
                bonus += 0.10f;
            }

            if (Collapsing && HasPact())
            {
                bonus += CursedCorruption.PactDamage;
            }

            return bonus;
        }

        // PACT OF RUIN, the Curse keystone: over the Collapse line the drain feeds your spells.
        public bool HasPact()
        {
            return HasCurse(PassiveRegistry.KeystoneName("Curse"));
        }

        // =========================================
        // CURSED COLLAPSE (the drain)
        // =========================================

        // At the extreme, Corruption bleeds you out unless you discharge it with a Cursed Burst
        // in time; Malediction buys more headroom. A drain, like a burning debuff: through any
        // defense, with no invincibility frames. It was a Player.Hurt every half second -- twelve
        // damage that defense cut to one, handing out the mercy frames of a real hit, so a Cursed
        // Mage held at the top was nearly untouchable.
        public override void UpdateBadLifeRegen()
        {
            if (!Collapsing || Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            if (Player.lifeRegen > 0)
            {
                Player.lifeRegen = 0;
            }

            Player.lifeRegenTime = 0;
            Player.lifeRegen -= (int)(CursedCorruption.CollapseLifeRegen * AccCollapseDrainMult);
        }

        // A drain that kills reads as the Collapse, not as a generic burn: vanilla ends a life
        // that regen took with ByOther 8 (a burn), 9 (poison) or 10 (electrified).
        public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource)
        {
            if (Collapsing &&
                damageSource.SourceNPCIndex < 0 &&
                damageSource.SourcePlayerIndex < 0 &&
                damageSource.SourceOtherIndex >= 8 &&
                damageSource.SourceOtherIndex <= 10)
            {
                damageSource = PlayerDeathReason.ByCustomReason(
                    NetworkText.FromLiteral($"{Player.name} was consumed by corruption."));
            }

            return true;
        }

        // Death empties what you cast: no Collapse waiting through the respawn.
        public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
        {
            TemporaryCorruption = 0;
            corruptionRemainder = 0f;
        }

        // =========================================
        // THE KEY: CURSED BURST
        // =========================================

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (!IsActiveCursedMage())
            {
                return;
            }

            if (!EterniaKeybinds.SkillKey.JustPressed)
            {
                return;
            }

            // --- Failed presses: big text + a distinct sound, so you always learn WHY ---

            if (!Player.GetModPlayer<SkillPlayer>().CanUseSkill())
            {
                Announce("ON COOLDOWN", new Color(170, 170, 175));
                SoundEngine.PlaySound(SoundID.MenuTick, Player.position);
                return;
            }

            if (TotalCorruption < BurstMinCorruption)
            {
                Announce($"CORRUPTION {TotalCorruption}/{BurstMinCorruption}", CursedCorruption.CorruptionColor);
                SoundEngine.PlaySound(SoundID.MenuClose, Player.position);
                return;
            }

            ActivateBurst();
        }

        // =========================================
        // CURSED BURST (spend the corruption -> explosion)
        // =========================================

        public void ActivateBurst()
        {
            int corruption = TotalCorruption;

            if (corruption < BurstMinCorruption)
            {
                return;
            }

            int tier = MechanicTier.Current();
            bool fromOverTheLine = Collapsing;

            // The more Corruption spent, the bigger the blast. The held curse weapon can
            // amplify it (the Necronomicon); Blight and Cataclysmic Pact (Curse tree) make it
            // bigger; the curse learns to detonate cleaner and wider:
            //   DEEPENED  (Plantera)  half again the blast, and it reaches noticeably further.
            //   PERFECTED (Moon Lord) double the blast over a far wider ring, so discharging a
            //                         dangerous Corruption load clears the room that caused it.
            float burstMult =
                (Player.HeldItem?.ModItem is ICurseWeapon cw ? cw.BurstMultiplier : 1f)
                * CursedCorruption.BurstDamageMult(tier)
                * (1f + AccBurstDamage + (HasCurse("Cataclysmic Pact") ? 0.20f : 0f));

            if (HasCurse("Blight"))
            {
                burstMult *= 1.5f;
            }

            // PACT OF RUIN (the Curse keystone): detonated from over the Collapse line, twice.
            if (fromOverTheLine && HasPact())
            {
                burstMult *= CursedCorruption.PactBurstMult;
            }

            int damage = CursedCorruption.BurstDamage(corruption, burstMult);

            // Widening Doom (deep Curse node): a fifth further, on top of the hook.
            float radius = CursedCorruption.BurstRadius(corruption, tier)
                * (1f + AccBurstRadius + (HasCurse("Widening Doom") ? 0.20f : 0f));

            // Sovereign of Ruin (the branch's last node): Cursed Inferno on top of the Shadowflame.
            bool sovereign = HasCurse("Sovereign of Ruin");

            Player.GetModPlayer<SkillPlayer>().SetCooldown(BurstRest(tier));

            if (Player.whoAmI == Main.myPlayer)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC npc = Main.npc[i];

                    if (!npc.active || npc.friendly || npc.dontTakeDamage || npc.CountsAsACritter)
                    {
                        continue;
                    }

                    if (Vector2.Distance(Player.Center, npc.Center) > radius)
                    {
                        continue;
                    }

                    npc.SimpleStrikeNPC(damage, npc.Center.X < Player.Center.X ? -1 : 1, false, 0f, DamageClass.Magic);
                    npc.AddBuff(BuffID.ShadowFlame, CursedCorruption.BurstShadowflameTicks);

                    if (sovereign)
                    {
                        npc.AddBuff(BuffID.CursedInferno, CursedCorruption.BurstShadowflameTicks);
                    }
                }
            }

            // Discharge: reset the temporary Corruption (Residual Malice, a deep Curse node, keeps
            // a quarter of it) and refund some energy (Malediction and Sovereign of Ruin refund more).
            TemporaryCorruption = HasCurse("Residual Malice") ? TemporaryCorruption / 4 : 0;
            corruptionRemainder = 0f;
            GainEnergy(
                (HasCurse("Malediction") ? CursedCorruption.MaledictionRefund : CursedCorruption.BurstRefund)
                + (sovereign ? CursedCorruption.SovereignRefund : 0)
                + AccBurstRefund);

            BurstCeremony(corruption, radius);

            if (Player.whoAmI == Main.myPlayer)
            {
                CursedCorruptionUI.FireBurst(tier, Player.Center, corruption);

                // The other clients see the same detonation on their copy of you (MP sync).
                if (Main.netMode == NetmodeID.MultiplayerClient)
                {
                    SendBurst(Mod, Player.whoAmI, corruption, radius, ignoreClient: -1);
                }
            }
        }

        // How long the key rests after a Burst: the tier's rest, two seconds less with Dark
        // Reprieve (a deep Curse node), never under a second.
        public int BurstRest(int tier)
        {
            int rest = CursedCorruption.CooldownFor(tier) - (HasCurse("Dark Reprieve") ? CursedCorruption.ReprieveTicks : 0);

            return System.Math.Max(60, rest);
        }

        // Grave Tithe (deep Curse node): a magic kill hands back Cursed Energy. Kills land on the
        // client that owns the weapon, so the energy moves where it lives.
        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            GraveTithe(target, hit);
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            GraveTithe(target, hit);
        }

        private void GraveTithe(NPC target, NPC.HitInfo hit)
        {
            if (target.life > 0 || target.friendly || target.CountsAsACritter ||
                !hit.DamageType.CountsAsClass(DamageClass.Magic))
            {
                return;
            }

            if (IsActiveCursedMage() && HasCurse("Grave Tithe"))
            {
                GainEnergy(CursedCorruption.TitheEnergy);
            }
        }

        // The world side of the Burst, on every client: the crack, the ring thrown out to the
        // blast's edge (you SEE how far it reached), the shadowflame, the word.
        private void BurstCeremony(int corruption, float radius)
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.9f, Pitch = -0.4f }, Player.Center);
            SoundEngine.PlaySound(SoundID.Item103 with { Volume = 0.8f, Pitch = -0.2f }, Player.Center);

            Color color = CursedCorruption.CorruptionColor;
            float load = MathHelper.Clamp(corruption / (float)MaxCorruption, 0f, 1f);

            // Eternia's own particles (Content/Particles), on the art-pixel grid like the sprites.
            ParticleBursts.Flash(Player.Center, color, 1, 3 + (int)(3 * load), 18);
            ParticleBursts.Ring(Player.Center, color, 16f, radius, 30, 2);
            ParticleBursts.Ring(Player.Center, CursedCorruption.CollapseColor, 8f, radius * 0.55f, 22, 1);
            ParticleBursts.Sparks(Player.Center, color, 16 + corruption / 6, 12f, 32);
            ParticleBursts.Puff(Player.Center, new Color(70, 36, 92), 8, 50);

            for (int i = 0; i < 30; i++)
            {
                Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.Shadowflame);
                d.noGravity = true;
                d.velocity = Main.rand.NextVector2Circular(6f, 6f);
                d.scale = 1.4f;
            }

            Announce("CURSED BURST", color);
        }

        // The owner's body carries the load: shadowflame rising past the halfway mark, and the
        // curse visibly eating you over the Collapse line.
        private void BodyTick()
        {
            int c = TotalCorruption;

            if (c <= 0)
            {
                return;
            }

            if (Collapsing)
            {
                Lighting.AddLight(Player.Center, CursedCorruption.CollapseColor.ToVector3() * 0.5f);

                if (Main.rand.NextBool(3))
                {
                    Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.Blood);
                    d.velocity = new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), Main.rand.NextFloat(0.5f, 1.5f));
                }
            }

            if (c >= CursedCorruption.GearCap && Main.rand.NextBool(4))
            {
                Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.Shadowflame);
                d.noGravity = true;
                d.velocity = new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), Main.rand.NextFloat(-2f, -0.6f));
            }
        }

        // --- Multiplayer: the Burst on every screen -------------------------------------------
        // The key is read on the owner's client alone, and the key used to be read in PostUpdate
        // for EVERY copy of a Cursed Mage: pressing it on your client detonated the burst's look
        // on every remote Cursed Mage in a curse outfit. Now the owner detonates, strikes and
        // sends the load and the reach; the server relays; every other copy plays the same
        // ceremony. A remote copy never strikes (the strikes are the owner's, already synced).
        public static void SendBurst(Mod mod, int who, int corruption, float radius, int ignoreClient)
        {
            ModPacket packet = mod.GetPacket();
            packet.Write((byte)EterniaMessageType.CursedBurst);
            packet.Write((byte)who);
            packet.Write((short)corruption);
            packet.Write(radius);
            packet.Send(-1, ignoreClient);
        }

        public void ReceiveBurst(int corruption, float radius)
        {
            if (Player.whoAmI == Main.myPlayer || corruption <= 0)
            {
                return;
            }

            BurstCeremony(corruption, radius);
        }

        // Whether a Curse tree node is invested. Used to shape the corruption mechanic
        // (regen, penalties, burst) -- the node's flat magic stat stays in
        // EterniaStatsPlayer.
        public bool HasCurse(string node)
        {
            var soul = Player.GetModPlayer<EterniaPlayer>();
            var stats = Player.GetModPlayer<EterniaStatsPlayer>();

            return stats.HasActivePassive(soul.ActiveSoul, node);
        }

        // =========================================
        // ENERGY API
        // =========================================

        // Into the mana, up to its max; nothing for a Soul that holds no Cursed Energy.
        public void GainEnergy(int amount)
        {
            if (amount <= 0 || !EnergyUnlocked)
            {
                return;
            }

            Player.statMana = System.Math.Min(Player.statManaMax2, Player.statMana + amount);
        }

        // What a curse spell of `cost` really costs: the equipment's discount, never under one.
        public int EnergyCostOf(int cost)
        {
            return System.Math.Max(1, cost - AccEnergyDiscount);
        }

        // Only a Soul whose mana Dark Ritual turned can spend it (curse weapons work pre-Hardmode
        // too, from that node on).
        public bool ConsumeEnergy(int amount)
        {
            if (!EnergyUnlocked || Player.statMana < amount)
            {
                return false;
            }

            Player.statMana -= amount;

            return true;
        }

        // A dark spell's Corruption, with the hook's share (the fraction carried to the next cast).
        public void AddTemporaryCorruption(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            // Hex Weaver (deep Curse node): 15% more per cast, on top of the hook.
            corruptionRemainder += amount * (1f + AccCorruptionGain + (HasCurse("Hex Weaver") ? 0.15f : 0f));

            int whole = (int)corruptionRemainder;
            corruptionRemainder -= whole;

            TemporaryCorruption += whole;

            if (TemporaryCorruption > MaxCorruption)
            {
                TemporaryCorruption = MaxCorruption;
            }
        }

        // =========================================
        // GATES
        // =========================================

        public bool IsActiveMage()
        {
            var soul = Player.GetModPlayer<EterniaPlayer>();

            return soul.HasClassSoulNow &&
                soul.EffectiveSoul == SoulId.Mage;
        }

        public bool IsActiveCursedMage()
        {
            var soul = Player.GetModPlayer<EterniaPlayer>();

            return soul.HasClassSoulNow &&
                soul.EffectiveSoul == SoulId.Mage &&
                Player.GetModPlayer<SubclassPlayer>().CurrentSubclass ==
                "Cursed Mage";
        }

        // Dramatic = bigger, bolder combat text that flies up over the player -- impossible
        // to miss mid-fight, unlike the tiny default combat text.
        private void Announce(string text, Color color)
        {
            CombatText.NewText(Player.Hitbox, color, text, true);
        }
    }
}
