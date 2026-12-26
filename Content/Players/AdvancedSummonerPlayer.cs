using Eternia.Content.Projectiles.Summoner.WhipMoves;
using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

using ETERNIA;
using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Particles;
using Eternia.Content.Passives;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Projectiles;
using Eternia.Content.Souls;

namespace Eternia.Content.Players
{
    // The Advanced Summoner: THE SUMMONER IMPROVED (D-052, 2026-12-06; docs/advanced-summoner-ascension.md).
    // More slots than any other Summoner, and a skill that improves its summons -- every summon,
    // vanilla's too:
    //   COMMAND fills while your summons hit (AscensionRules.FillPerTick: twenty seconds with every
    //   slot filled, twice as fast on the foe you marked with the whip or the staff), and drains
    //   slowly once they stop. Full, the class Skill key opens the ASCENSION: your summons grow and
    //   glow (AscensionGlobalProjectile), hit 20% harder (x1.2; x1.3 from the Moon Lord), and every
    //   hit throws an ECHO (AscensionEcho) at the nearest other foe. From Plantera the echo leaps to
    //   two foes; from the Moon Lord it carries twice as much and, as the Ascension ends, every summon
    //   bursts upon the nearest foe. Then the key rests (15/12/10 s by tier) and the bar stays empty.
    // The Fusion branch (step 2) turns all of it, node by node (ApplyBranch), and adds its four
    // slots; its summit, ETERNAL HOST, lets kills prolong the Ascension.
    // It replaced the OVERCLOCK (+2 slots and whip speed for five seconds) and the LEGION bonus
    // (damage for a full roster). Hits are the owner's: the echoes are its projectiles, the
    // Ascension's start (and what kills add to it) travels to every client so the summons glow on
    // every screen.
    public class AdvancedSummonerPlayer : ModPlayer
    {
        public float Command;

        public const float MaxCommand = AscensionRules.MaxCommand;

        // Ticks of Ascension left (on every client: the owner runs it, the others are told).
        public int AscensionTicks;
        public int AscensionDuration;

        public bool Ascended => AscensionTicks > 0;

        // What the HUD shows: the army is fighting, and on the marked foe (and how much that pays).
        public bool Fighting => fightingTicks > 0;
        public bool OnMarked => markedTicks > 0;
        public float MarkedMult => markedMult;

        // Fading Glory: the seconds after the Ascension in which the summons still hit harder.
        public int GloryTicks => gloryTicks;

        private int fightingTicks;
        private int markedTicks;
        private int calmTicks;
        private int gloryTicks;

        // ETERNAL HOST: what the kills already added to this Ascension.
        private int hostAdded;

        // One echo per summon every few ticks, at most: what each projectile slot last echoed.
        private readonly uint[] lastEcho = new uint[Main.maxProjectiles + 1];

        // The nearest foes an echo found (nearest first), with their squared distances.
        private readonly int[] echoTargets = new int[AscensionRules.MaxEchoTargets];
        private readonly float[] echoDistances = new float[AscensionRules.MaxEchoTargets];

        // --- Gear, armour and tonic hooks (reset every frame; they re-apply them) -------------
        public float AccCommandRateMult = 1f;
        public float AccEchoShare;           // added to the echo's 30%
        public int AccAscensionBonusTicks;   // the Ascension lasts this much longer
        public float AccMarkedBonus;         // added to the marked foe's fill (x2; the Herald set)
        public int AccAscensionArmorPen;     // in the Ascension the summons ignore this much more defense (the Ascendant set)
        public int AccRestCutTicks;          // the key rests this much less (the Warlord's Banner)
        public float AccAscensionDamage;     // added to the Ascension's summon damage (the Covenant of the Host)

        // --- The Fusion branch, read every frame (ApplyBranch; the numbers are AscensionRules') ---
        private float rateMult = 1f;                         // Rallying Cry
        private float markedMult = AscensionRules.MarkedMult; // Herald's Mark
        private int branchSlots;                             // the four Host nodes
        private bool judgment;
        private int haloTicks;                               // Bright Halo
        private bool deepEcho;
        private bool farEcho;
        private bool shortVigil;
        private bool exaltation;
        private bool fadingGlory;
        private bool ripplingEcho;
        private bool echoingLash;
        private bool unbrokenCommand;
        private bool ascendCalled; // the Fusion Whip has called this full bar (CallAscend)
        private bool choir;
        private bool endlessChorus;
        private bool firstLight;
        private bool eternalHost;

        // The Fusion keystone's name, from the registry (so the tree and the effect never disagree).
        private static readonly string EternalHostNode = PassiveRegistry.KeystoneName("Fusion");

        public override void ResetEffects()
        {
            AccCommandRateMult = 1f;
            AccEchoShare = 0f;
            AccAscensionBonusTicks = 0;
            AccMarkedBonus = 0f;
            AccAscensionArmorPen = 0;
            AccRestCutTicks = 0;
            AccAscensionDamage = 0f;
        }

        // THE FUSION BRANCH: each node's turn of the bar or the Ascension (their plain Summoner share
        // is in EterniaStatsPlayer; their numbers in AscensionRules).
        private void ApplyBranch()
        {
            bool on = IsActiveAdvancedSummoner();

            rateMult = on && HasFusion("Rallying Cry") ? AscensionRules.RallyingCryRate : 1f;
            markedMult = (on && HasFusion("Herald's Mark") ? AscensionRules.HeraldsMarkMult : AscensionRules.MarkedMult)
                + (on ? AccMarkedBonus : 0f);   // the Herald set adds on top of the node (UpdateArmorSet runs before this)
            branchSlots = !on ? 0 : AscensionRules.BranchSlot *
                ((HasFusion("Swelling Ranks") ? 1 : 0) + (HasFusion("Gathering Host") ? 1 : 0) +
                 (HasFusion("Rising Host") ? 1 : 0) + (HasFusion("Countless Host") ? 1 : 0));
            judgment = on && HasFusion("Judgment");
            haloTicks = on && HasFusion("Bright Halo") ? AscensionRules.BrightHaloTicks : 0;
            deepEcho = on && HasFusion("Deep Echo");
            farEcho = on && HasFusion("Far Echo");
            shortVigil = on && HasFusion("Short Vigil");
            exaltation = on && HasFusion("Exaltation");
            fadingGlory = on && HasFusion("Fading Glory");
            ripplingEcho = on && HasFusion("Rippling Echo");
            echoingLash = on && HasFusion("Echoing Lash");
            unbrokenCommand = on && HasFusion("Unbroken Command");
            choir = on && HasFusion("Choir of Echoes");
            endlessChorus = on && HasFusion("Endless Chorus");
            firstLight = on && HasFusion("First Light");
            eternalHost = on && HasFusion(EternalHostNode);
        }

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
            {
                RemoteTick();
                return;
            }

            // Cleared here (late), not in ResetEffects, which runs before the Soul re-activates.
            if (!IsActiveAdvancedSummoner())
            {
                Command = 0f;
                AscensionTicks = 0;
                fightingTicks = 0;
                markedTicks = 0;
                gloryTicks = 0;
                return;
            }

            if (fightingTicks > 0)
            {
                fightingTicks--;
            }

            if (markedTicks > 0)
            {
                markedTicks--;
            }

            if (gloryTicks > 0)
            {
                gloryTicks--;
            }

            if (Ascended)
            {
                AscensionTicks--;
                AscendedTick();

                if (AscensionTicks == 0)
                {
                    EndAscension();
                }

                return;
            }

            // The key rests after an Ascension, and the bar does not fill meanwhile.
            if (!Player.GetModPlayer<SkillPlayer>().CanUseSkill())
            {
                return;
            }

            if (Fighting)
            {
                calmTicks = 0;

                float rate = AccCommandRateMult * rateMult;

                Command += AscensionRules.FillPerTick(Player.slotsMinions, Player.maxMinions, true, OnMarked, rate, markedMult);

                if (Command > MaxCommand)
                {
                    Command = MaxCommand;
                }
            }
            // Unbroken Command: the bar no longer drains when the fighting stops.
            else if (!unbrokenCommand && Command > 0f && ++calmTicks > AscensionRules.CalmDelayTicks)
            {
                Command -= AscensionRules.CalmDrainPerTick;

                if (Command < 0f)
                {
                    Command = 0f;
                }
            }

            CallAscend();
        }

        // The Fusion Whip -- the promotion's own whip -- calls "ASCEND" with a chime once each time
        // the bar is full, while it is in hand (D-052, step 5); the other whips stay quiet. Owner
        // only: PostUpdate returns early for a remote copy.
        private void CallAscend()
        {
            if (!AscensionRules.Ready(Command))
            {
                ascendCalled = false;
                return;
            }

            if (ascendCalled || Player.HeldItem.ModItem is not FusionWhip)
            {
                return;
            }

            ascendCalled = true;
            SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.25f, Volume = 0.8f }, Player.Center);
            CombatText.NewText(Player.Hitbox, AscensionColor, "ASCEND", true);
        }

        // As the Ascension ends: the Last Light (from the Moon Lord; First Light: at every tier, at
        // half before it), Fading Glory's afterglow, and ETERNAL HOST's quarter of a bar.
        private void EndAscension()
        {
            int tier = MechanicTier.Current();

            if (AscensionRules.NovaAtEnd(tier, firstLight))
            {
                LastLight(AscensionRules.NovaShareFor(tier, firstLight));
            }

            if (fadingGlory)
            {
                gloryTicks = AscensionRules.FadingGloryTicks;
            }

            if (eternalHost)
            {
                Command = AscensionRules.EternalHostCommand;
            }
        }

        public override void PostUpdateEquips()
        {
            ApplyBranch();

            if (!IsActiveAdvancedSummoner())
            {
                return;
            }

            // Swelling Ranks, Gathering Host, Rising Host and Countless Host: the subclass's own four
            // slots (its promotion gives the fifth, SubclassEffectsPlayer).
            Player.maxMinions += branchSlots;

            if (Ascended)
            {
                // A multiplier, not one more additive bonus: it must not thin as the gear grows (step 6).
                Player.GetDamage(DamageClass.Summon) *= 1f + AscensionRules.AscensionBonusFor(MechanicTier.Current(), exaltation) + AccAscensionDamage;
                Player.GetArmorPenetration(DamageClass.Summon) += AccAscensionArmorPen;   // the Ascendant set
            }
            else if (gloryTicks > 0)
            {
                Player.GetDamage(DamageClass.Summon) += AscensionRules.FadingGloryBonus;
            }
        }

        // Any summon's hit -- a minion, a sentry, their shots -- but never a whip's (the whip marks)
        // and never an echo's (it strikes by itself and does not come back here).
        public static bool IsSummonHit(Projectile proj)
        {
            // what a whip sends besides its lash marks too, and is no summon either (D-077)
            if (ProjectileID.Sets.IsAWhip[proj.type] || proj.ModProjectile is WhipSpell or HeldWhip)
            {
                return false;
            }

            return proj.minion || proj.sentry ||
                ProjectileID.Sets.MinionShot[proj.type] || ProjectileID.Sets.SentryShot[proj.type] ||
                proj.DamageType.CountsAsClass(DamageClass.Summon);
        }

        private bool IsMarked(NPC target) =>
            Player.HasMinionAttackTargetNPC && target.whoAmI == Player.MinionAttackTargetNPC;

        // Judgment: in the Ascension, the foe you marked takes 10% more from your summons.
        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (judgment && Ascended && Player.whoAmI == Main.myPlayer && IsSummonHit(proj) && IsMarked(target))
            {
                modifiers.SourceDamage *= 1f + AscensionRules.JudgmentBonus;
            }
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Player.whoAmI != Main.myPlayer || !IsActiveAdvancedSummoner())
            {
                return;
            }

            // Echoing Lash: in the Ascension the whip's hits echo too (they never fill Command: the
            // whip marks).
            if (ProjectileID.Sets.IsAWhip[proj.type])
            {
                if (Ascended && echoingLash)
                {
                    Echo(proj, target, hit);
                }

                return;
            }

            if (!IsSummonHit(proj))
            {
                return;
            }

            fightingTicks = AscensionRules.FightingTicks;

            if (IsMarked(target))
            {
                markedTicks = AscensionRules.FightingTicks;
            }

            if (Ascended)
            {
                Echo(proj, target, hit);
                OnAscensionKill(target);
            }
        }

        // THE ECHO: 30% of the hit leaps to the nearest foes around the one struck (one, two from
        // Plantera, one more with Choir of Echoes), or strikes the struck foe again when it stands
        // alone.
        private void Echo(Projectile proj, NPC target, NPC.HitInfo hit)
        {
            uint now = Main.GameUpdateCount;

            if (now - lastEcho[proj.whoAmI] < AscensionRules.EchoCooldownFor(endlessChorus))
            {
                return;
            }

            lastEcho[proj.whoAmI] = now;

            int tier = MechanicTier.Current();
            float extra = AscensionRules.EchoBaseExtra(deepEcho) + AccEchoShare;
            int damage = AscensionRules.EchoDamage(hit.SourceDamage, tier, extra);
            int flags = ripplingEcho ? AscensionEcho.RippleFlag : 0;

            int others = FindNearest(target.Center, target.whoAmI, AscensionRules.EchoReachFor(farEcho));
            int echoes = AscensionRules.EchoesFor(tier, others, choir);

            if (others == 0)
            {
                if (target.active && target.life > 0)
                {
                    SpawnEcho(target.Center, target.whoAmI, damage, flags);
                }

                return;
            }

            for (int i = 0; i < echoes; i++)
            {
                SpawnEcho(target.Center, echoTargets[i], damage, flags);
            }
        }

        // The foes nearest `from` within `reach` (never `except`), nearest first, into echoTargets;
        // returns how many it found (at most AscensionRules.MaxEchoTargets).
        private int FindNearest(Vector2 from, int except, float reach)
        {
            int count = 0;
            float reachSq = reach * reach;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (i == except || !npc.CanBeChasedBy())
                {
                    continue;
                }

                float d = Vector2.DistanceSquared(npc.Center, from);

                if (d >= reachSq)
                {
                    continue;
                }

                int pos;

                if (count < echoTargets.Length)
                {
                    pos = count++;
                }
                else if (d < echoDistances[count - 1])
                {
                    pos = count - 1;
                }
                else
                {
                    continue;
                }

                while (pos > 0 && echoDistances[pos - 1] > d)
                {
                    echoTargets[pos] = echoTargets[pos - 1];
                    echoDistances[pos] = echoDistances[pos - 1];
                    pos--;
                }

                echoTargets[pos] = i;
                echoDistances[pos] = d;
            }

            return count;
        }

        private void SpawnEcho(Vector2 from, int targetIndex, int damage, int flags)
        {
            bool nova = (flags & AscensionEcho.NovaFlag) != 0;
            Vector2 kick = Main.rand.NextVector2CircularEdge(1f, 1f) * (nova ? 4f : 6f);

            Projectile.NewProjectile(
                Player.GetSource_Misc("Ascension"), from, kick,
                ModContent.ProjectileType<AscensionEcho>(), damage, 0f, Player.whoAmI,
                targetIndex, flags);
        }

        // An echo of this player's killed its foe (AscensionEcho, on the owner's client).
        public void OnEchoKill(NPC dead, int damage, bool ripple)
        {
            if (Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            OnAscensionKill(dead);

            // Rippling Echo: an echo that kills leaps once more (the leap itself does not ripple).
            if (ripple && FindNearest(dead.Center, dead.whoAmI, AscensionRules.EchoReachFor(farEcho)) > 0)
            {
                SpawnEcho(dead.Center, echoTargets[0], damage, 0);
            }
        }

        // ETERNAL HOST: every foe the summons kill during the Ascension prolongs it half a second,
        // three seconds more at most; the rest still comes after it, whole.
        private void OnAscensionKill(NPC target)
        {
            if (!eternalHost || !Ascended || target.life > 0 || target.friendly || target.lifeMax <= 5)
            {
                return;
            }

            int add = AscensionRules.HostExtension(hostAdded);

            if (add <= 0)
            {
                return;
            }

            hostAdded += add;
            AscensionTicks += add;
            AscensionDuration += add;

            var skill = Player.GetModPlayer<SkillPlayer>();
            skill.SetCooldown(skill.SkillCooldown + add);

            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                SendAscension(Mod, Player.whoAmI, AscensionTicks, ignoreClient: -1);
            }
        }

        // THE LAST LIGHT (from the Moon Lord; with First Light at every tier, at half before it): as
        // the Ascension ends, every summon bursts upon the foe nearest it -- `share` of that summon's
        // hit each, a dozen at most.
        private void LastLight(float share)
        {
            int bursts = 0;
            float reachSq = AscensionRules.NovaReach * AscensionRules.NovaReach;

            for (int p = 0; p < Main.maxProjectiles && bursts < AscensionRules.MaxNovas; p++)
            {
                Projectile summon = Main.projectile[p];

                if (!summon.active || summon.owner != Player.whoAmI || !summon.minion || summon.damage <= 0)
                {
                    continue;
                }

                int nearest = -1;
                float best = reachSq;

                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC npc = Main.npc[i];

                    if (!npc.CanBeChasedBy())
                    {
                        continue;
                    }

                    float d = Vector2.DistanceSquared(npc.Center, summon.Center);

                    if (d < best)
                    {
                        best = d;
                        nearest = i;
                    }
                }

                if (nearest < 0)
                {
                    continue;
                }

                SpawnEcho(summon.Center, nearest, AscensionRules.NovaDamage(summon.damage, share), AscensionEcho.NovaFlag);
                bursts++;
            }
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (!IsActiveAdvancedSummoner() || !EterniaKeybinds.SkillKey.JustPressed || Ascended)
            {
                return;
            }

            var skill = Player.GetModPlayer<SkillPlayer>();

            if (!AscensionRules.Ready(Command) || !skill.CanUseSkill())
            {
                return;
            }

            // Bright Halo and the gear make it last longer.
            int ticks = AscensionRules.DurationFor(MechanicTier.Current())
                + AccAscensionBonusTicks
                + haloTicks;

            Command = 0f;
            hostAdded = 0;
            gloryTicks = 0;
            skill.SetCooldown(ticks + AscensionRules.RestFor(MechanicTier.Current(), shortVigil, AccRestCutTicks));
            Begin(ticks);
            SkillRite.Perform(Player, RiteKind.Ascension);

            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                SendAscension(Mod, Player.whoAmI, ticks, ignoreClient: -1);
            }
        }

        private void Begin(int ticks)
        {
            AscensionTicks = ticks;
            AscensionDuration = ticks;

            if (Main.dedServ)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.Item44 with { Volume = 0.9f, Pitch = -0.2f }, Player.Center);
            SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.6f, Pitch = 0.3f }, Player.Center);
            CombatText.NewText(Player.Hitbox, AscensionColor, "ASCENSION!", true);
            ParticleBursts.Flash(Player.Center, AscensionColor, 1, 4, 16);
            ParticleBursts.Ring(Player.Center, AscensionColor, 8f, 140f, 26, 2);
            ParticleBursts.Motes(Player.Center, AscensionColor, 18, 60f, 50);
        }

        // While ascended: a light and rising motes around the summoner, on every screen.
        private void AscendedTick()
        {
            if (Main.dedServ)
            {
                return;
            }

            Lighting.AddLight(Player.Center, AscensionColor.ToVector3() * 0.5f);

            if (Main.rand.NextBool(4))
            {
                Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.PurpleTorch, 0f, -1.5f, 100, default, 1.2f);
                d.noGravity = true;
            }
        }

        // A remote copy: the Ascension it was told about runs down, with its light.
        private void RemoteTick()
        {
            if (AscensionTicks > 0)
            {
                AscensionTicks--;
                AscendedTick();
            }
        }

        public static readonly Color AscensionColor = new Color(200, 140, 255);

        public static void SendAscension(Mod mod, int who, int ticks, int ignoreClient)
        {
            ModPacket packet = mod.GetPacket();
            packet.Write((byte)EterniaMessageType.Ascension);
            packet.Write((byte)who);
            packet.Write(ticks);
            packet.Send(-1, ignoreClient);
        }

        // Another player's Ascension: it starts (with its fanfare), or -- already running -- it was
        // prolonged by ETERNAL HOST and only its time changes.
        public void ReceiveAscension(int ticks)
        {
            if (Player.whoAmI == Main.myPlayer || ticks <= 0)
            {
                return;
            }

            if (Ascended)
            {
                AscensionTicks = ticks;
                AscensionDuration = Math.Max(AscensionDuration, ticks);
                return;
            }

            Begin(ticks);
        }

        private bool HasFusion(string node)
        {
            var soul = Player.GetModPlayer<EterniaPlayer>();
            var stats = Player.GetModPlayer<EterniaStatsPlayer>();

            return stats.HasActivePassive(soul.ActiveSoul, node);
        }

        public bool IsActiveAdvancedSummoner()
        {
            var soul =
                Player.GetModPlayer<EterniaPlayer>();

            return soul.HasClassSoulNow &&
                soul.EffectiveSoul == SoulId.Summoner &&
                Player.GetModPlayer<SubclassPlayer>().CurrentSubclass ==
                    "Advanced Summoner";
        }
    }
}
