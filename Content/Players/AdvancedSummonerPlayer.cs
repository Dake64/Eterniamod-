using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

using ETERNIA;
using Eternia.Content.Particles;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Souls;

namespace Eternia.Content.Players
{
    // The Advanced Summoner: THE SUMMONER IMPROVED (D-052, 2026-12-06; docs/advanced-summoner-ascension.md).
    // More slots than any other Summoner, and a skill that improves its summons -- every summon,
    // vanilla's too:
    //   COMMAND fills while your summons hit (AscensionRules.FillPerTick: ten seconds with every slot
    //   filled, twice as fast on the foe you marked with the whip or the staff), and drains slowly
    //   once they stop. Full, the class Skill key opens the ASCENSION: your summons grow and glow
    //   (AscensionGlobalProjectile), hit 20% harder, and every hit throws an ECHO (AscensionEcho) at
    //   the nearest other foe. From Plantera the echo leaps to two foes; from the Moon Lord, as it
    //   ends, every summon bursts upon the nearest foe. Then the key rests and the bar stays empty.
    // It replaced the OVERCLOCK (+2 slots and whip speed for five seconds) and the LEGION bonus
    // (damage for a full roster). Hits are the owner's: the echoes are its projectiles, the
    // Ascension's start travels to every client so the summons glow on every screen.
    public class AdvancedSummonerPlayer : ModPlayer
    {
        public float Command;

        public const float MaxCommand = AscensionRules.MaxCommand;

        // Ticks of Ascension left (on every client: the owner runs it, the others are told).
        public int AscensionTicks;
        public int AscensionDuration;

        public bool Ascended => AscensionTicks > 0;

        // What the HUD shows: the army is fighting, and on the marked foe.
        public bool Fighting => fightingTicks > 0;
        public bool OnMarked => markedTicks > 0;

        private int fightingTicks;
        private int markedTicks;
        private int calmTicks;

        // One echo per summon every few ticks, at most: what each projectile slot last echoed.
        private readonly uint[] lastEcho = new uint[Main.maxProjectiles + 1];

        // --- Gear, armour and tonic hooks (reset every frame; they re-apply them) -------------
        public float AccCommandRateMult = 1f;
        public float AccEchoShare;           // added to the echo's 30%
        public int AccAscensionBonusTicks;   // the Ascension lasts this much longer

        public override void ResetEffects()
        {
            AccCommandRateMult = 1f;
            AccEchoShare = 0f;
            AccAscensionBonusTicks = 0;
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

            if (Ascended)
            {
                AscensionTicks--;
                AscendedTick();

                if (AscensionTicks == 0 && AscensionRules.NovaAtEnd(MechanicTier.Current()))
                {
                    LastLight();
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

                // Perfect Fusion (until the branch is rewritten, step 2): Command fills faster.
                float rate = AccCommandRateMult * (HasFusion("Perfect Fusion") ? 1.5f : 1f);

                Command += AscensionRules.FillPerTick(Player.slotsMinions, Player.maxMinions, true, OnMarked, rate);

                if (Command > MaxCommand)
                {
                    Command = MaxCommand;
                }
            }
            else if (Command > 0f && ++calmTicks > AscensionRules.CalmDelayTicks)
            {
                Command -= AscensionRules.CalmDrainPerTick;

                if (Command < 0f)
                {
                    Command = 0f;
                }
            }
        }

        public override void PostUpdateEquips()
        {
            if (!IsActiveAdvancedSummoner() || !Ascended)
            {
                return;
            }

            Player.GetDamage(DamageClass.Summon) += AscensionRules.DamageBonus;

            // Transcendent Fusion (until step 2): the Ascension hits harder still.
            if (HasFusion("Transcendent Fusion"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.20f;
            }
        }

        // Any summon's hit -- a minion, a sentry, their shots -- but never a whip's (the whip marks)
        // and never an echo's (it strikes by itself and does not come back here).
        public static bool IsSummonHit(Projectile proj)
        {
            if (ProjectileID.Sets.IsAWhip[proj.type])
            {
                return false;
            }

            return proj.minion || proj.sentry ||
                ProjectileID.Sets.MinionShot[proj.type] || ProjectileID.Sets.SentryShot[proj.type] ||
                proj.DamageType.CountsAsClass(DamageClass.Summon);
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Player.whoAmI != Main.myPlayer || !IsActiveAdvancedSummoner() || !IsSummonHit(proj))
            {
                return;
            }

            fightingTicks = AscensionRules.FightingTicks;

            if (Player.HasMinionAttackTargetNPC && target.whoAmI == Player.MinionAttackTargetNPC)
            {
                markedTicks = AscensionRules.FightingTicks;
            }

            if (Ascended)
            {
                Echo(proj, target, hit);
            }
        }

        // THE ECHO: a third of the hit leaps to the nearest foes around the one struck (one, two from
        // Plantera), or strikes the struck foe again when it stands alone.
        private void Echo(Projectile proj, NPC target, NPC.HitInfo hit)
        {
            uint now = Main.GameUpdateCount;

            if (now - lastEcho[proj.whoAmI] < AscensionRules.EchoCooldownTicks)
            {
                return;
            }

            lastEcho[proj.whoAmI] = now;

            int tier = MechanicTier.Current();
            float extra = AccEchoShare + (HasFusion("Ultimate Fusion") ? 0.10f : 0f);
            int damage = AscensionRules.EchoDamage(hit.SourceDamage, extra);

            int first = -1;
            int second = -1;
            float firstDist = AscensionRules.EchoReach * AscensionRules.EchoReach;
            float secondDist = firstDist;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (i == target.whoAmI || !npc.CanBeChasedBy())
                {
                    continue;
                }

                float d = Vector2.DistanceSquared(npc.Center, target.Center);

                if (d < firstDist)
                {
                    second = first;
                    secondDist = firstDist;
                    first = i;
                    firstDist = d;
                }
                else if (d < secondDist)
                {
                    second = i;
                    secondDist = d;
                }
            }

            int others = (first >= 0 ? 1 : 0) + (second >= 0 ? 1 : 0);
            int echoes = AscensionRules.EchoesFor(tier, others);

            if (others == 0)
            {
                SpawnEcho(target.Center, target.whoAmI, damage, nova: false);
                return;
            }

            SpawnEcho(target.Center, first, damage, nova: false);

            if (echoes > 1 && second >= 0)
            {
                SpawnEcho(target.Center, second, damage, nova: false);
            }
        }

        private void SpawnEcho(Vector2 from, int targetIndex, int damage, bool nova)
        {
            Vector2 kick = Main.rand.NextVector2CircularEdge(1f, 1f) * (nova ? 4f : 6f);

            Projectile.NewProjectile(
                Player.GetSource_Misc("Ascension"), from, kick,
                ModContent.ProjectileType<AscensionEcho>(), damage, 0f, Player.whoAmI,
                targetIndex, nova ? 1f : 0f);
        }

        // THE LAST LIGHT (from the Moon Lord): as the Ascension ends, every summon bursts upon the
        // foe nearest it -- a full hit of that summon each, a dozen at most.
        private void LastLight()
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

                SpawnEcho(summon.Center, nearest, AscensionRules.NovaDamage(summon.damage), nova: true);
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

            // Overdrive (until step 2): the Ascension lasts three seconds longer.
            int ticks = AscensionRules.DurationFor(MechanicTier.Current())
                + AccAscensionBonusTicks
                + (HasFusion("Overdrive") ? 180 : 0);

            Command = 0f;
            skill.SetCooldown(ticks + AscensionRules.RestTicks);
            Begin(ticks);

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

        public void ReceiveAscension(int ticks)
        {
            if (Player.whoAmI == Main.myPlayer || ticks <= 0)
            {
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
