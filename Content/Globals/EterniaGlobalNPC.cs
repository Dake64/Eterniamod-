using System.Collections.Generic;
using System.IO;
using ETERNIA;
using Eternia.Content.Players;
using Eternia.Content.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Eternia.Content.Globals
{
    public class EterniaGlobalNPC : GlobalNPC
    {
        private static readonly EnemyRarityProfile[] NormalProfiles =
        {
            new EnemyRarityProfile(0.001f, EnemyRarity.Nightmare, 5f, 2.6f, 2.6f, 25f, 1.5f, 40, 61),
            new EnemyRarityProfile(0.004f, EnemyRarity.Ancient, 4.2f, 2.4f, 2.4f, 15f, 1.4f, 32, 51),
            new EnemyRarityProfile(0.012f, EnemyRarity.Mythic, 3.6f, 2.2f, 2.2f, 9f, 1.3f, 24, 41),
            new EnemyRarityProfile(0.03f, EnemyRarity.Legendary, 3f, 2f, 2f, 5f, 1.22f, 18, 31),
            new EnemyRarityProfile(0.07f, EnemyRarity.SuperRare, 2f, 1.55f, 1.5f, 3f, 1.15f, 12, 21),
            new EnemyRarityProfile(0.15f, EnemyRarity.Rare, 1.55f, 1.25f, 1.25f, 2f, 1.08f, 6, 14),
            new EnemyRarityProfile(0.32f, EnemyRarity.Uncommon, 1.22f, 1.1f, 1.1f, 1.35f, 1.04f, 3, 8),
            new EnemyRarityProfile(1f, EnemyRarity.Common, 1f, 1f, 1f, 1f, 1f, 1, 5)
        };

        // Boss rarity odds. These used to be far MORE generous than the normal-enemy table
        // (only 32% Common, and 45% of bosses rolled SuperRare or better) -- backwards, since a
        // boss is a deliberate encounter you re-summon. Now a boss is usually Common and a high
        // rarity is a real event.
        //   Common 58% | Rare 20% | SuperRare 11% | Legendary 6% | Mythic 3% | Ancient 1.5% | Nightmare 0.5%
        private static readonly EnemyRarityProfile[] BossProfiles =
        {
            new EnemyRarityProfile(0.005f, EnemyRarity.Nightmare, 3.2f, 2f, 2f, 25f, 1.6f, 80, 101),
            new EnemyRarityProfile(0.02f, EnemyRarity.Ancient, 2.8f, 1.8f, 1.8f, 15f, 1.5f, 68, 86),
            new EnemyRarityProfile(0.05f, EnemyRarity.Mythic, 2.4f, 1.6f, 1.6f, 9f, 1.4f, 58, 71),
            new EnemyRarityProfile(0.11f, EnemyRarity.Legendary, 2f, 1.5f, 1.5f, 5f, 1.28f, 50, 71),
            new EnemyRarityProfile(0.22f, EnemyRarity.SuperRare, 1.5f, 1.3f, 1.3f, 3f, 1.18f, 40, 51),
            new EnemyRarityProfile(0.42f, EnemyRarity.Rare, 1.2f, 1.1f, 1.1f, 2f, 1.1f, 30, 41),
            new EnemyRarityProfile(1f, EnemyRarity.Common, 1f, 1f, 1f, 1f, 1f, 20, 31)
        };

        public override bool InstancePerEntity => true;

        public enum EnemyRarity
        {
            Common,
            Uncommon,
            Rare,
            SuperRare,
            Legendary,
            Mythic,
            Ancient,
            Nightmare
        }

        public EnemyRarity rarity = EnemyRarity.Common;

        public int enemyLevel = 1;

        public float lifeMultiplier = 1f;
        public float damageMultiplier = 1f;
        public float defenseMultiplier = 1f;
        public float expMultiplier = 1f;
        public float scaleMultiplier = 1f;

        private bool applied;

        // One announcement per boss instance, however many times its rarity is synced.
        private bool announced;

        public override void SetDefaults(NPC npc)
        {
            if (ShouldIgnore(npc))
            {
                return;
            }

            // Only the server (or singleplayer) rolls rarity. Multiplayer clients
            // receive it via ReceiveExtraAI so every client sees the same enemy. The Codex's
            // bare dummy (RarityStatsFor) rolls nothing either.
            if (Main.netMode == NetmodeID.MultiplayerClient || SuppressRarityRoll)
            {
                return;
            }

            ApplyRarityProfile(
                npc,
                RollRarityProfile(npc));

            applied = true;
        }

        // Announce from OnSpawn, NEVER from SetDefaults: tModLoader also runs SetDefaults on the
        // SAMPLE instance it builds for every NPC type (bestiary/ContentSamples), and those are
        // not in the world. Announcing there fired the banner for a boss that had not spawned --
        // "RARE" on screen with nothing around. OnSpawn only runs for a real world entry.
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            AnnounceNotableBoss(npc);
        }

        public override void SendExtraAI(
            NPC npc,
            BitWriter bitWriter,
            BinaryWriter binaryWriter)
        {
            binaryWriter.Write((byte)rarity);
            binaryWriter.Write(enemyLevel);
            binaryWriter.Write(lifeMultiplier);
            binaryWriter.Write(scaleMultiplier);

            // Damage and defence must ride along too. Vanilla's NPC sync assumes these are
            // deterministic from SetDefaults, but this mod skips SetDefaults on clients, so
            // without sending them an elite dealt only BASE contact damage and had only BASE
            // defence in multiplayer -- the whole damage/defence half of the rarity system was
            // inert online while working in singleplayer.
            binaryWriter.Write(damageMultiplier);
            binaryWriter.Write(defenseMultiplier);
        }

        public override void ReceiveExtraAI(
            NPC npc,
            BitReader bitReader,
            BinaryReader binaryReader)
        {
            rarity = (EnemyRarity)binaryReader.ReadByte();
            enemyLevel = binaryReader.ReadInt32();
            lifeMultiplier = binaryReader.ReadSingle();
            scaleMultiplier = binaryReader.ReadSingle();
            damageMultiplier = binaryReader.ReadSingle();
            defenseMultiplier = binaryReader.ReadSingle();

            // Re-apply the scaling once on the client so the enemy matches the server. Guarded
            // so repeated syncs don't compound it. The formulas mirror ApplyRarityProfile
            // exactly; the client's npc.damage/defense are still the vanilla base here, so
            // multiplying them reproduces the server's elite values.
            if (!applied)
            {
                npc.lifeMax =
                    (int)(npc.lifeMax * lifeMultiplier) + enemyLevel * 5;
                npc.damage =
                    (int)(npc.damage * damageMultiplier) + enemyLevel / 2;
                npc.defense =
                    (int)(npc.defense * defenseMultiplier) + enemyLevel / 3;
                npc.scale *= scaleMultiplier;
                applied = true;
            }

            // A multiplayer client only learns the rarity here, so this is the earliest it can
            // announce one.
            AnnounceNotableBoss(npc);
        }

        // A boss's rarity is the most interesting thing about the fight you are walking into,
        // and the little tag over its head is easy to miss at the exact moment it spawns.
        private void AnnounceNotableBoss(NPC npc)
        {
            if (announced
                || !npc.boss
                || rarity == EnemyRarity.Common
                || Main.netMode == NetmodeID.Server
                || Main.dedServ
                || Main.gameMenu
                || !npc.active)
            {
                return;
            }

            // The decisive check: a real world NPC occupies its own slot in Main.npc. A sample
            // or prototype instance does not, so this rejects anything that never spawned.
            if (npc.whoAmI < 0
                || npc.whoAmI >= Main.maxNPCs
                || Main.npc[npc.whoAmI] != npc)
            {
                return;
            }

            announced = true;

            // A Prototype has an entrance of its own (D-071), with its name at a fixed tick: its rarity
            // lands at that very tick, and writes the name itself.
            int nameAt = npc.ModNPC is NPCs.Bosses.PrototypeBoss prototype ? prototype.TicksToTitle : 0;

            Content.UI.BossRarityBannerUI.Show(
                npc,
                (int)rarity,
                GetRarityText(rarity),
                enemyLevel,
                OneBossIn(rarity),
                nameAt);
        }

        // One boss in how many is this rare: what the screen says under its name, read from the table
        // that rolls it.
        public static int OneBossIn(EnemyRarity enemyRarity)
        {
            float below = 0f;

            foreach (EnemyRarityProfile profile in BossProfiles)
            {
                if (profile.Rarity == enemyRarity)
                {
                    return System.Math.Max(1, (int)System.Math.Round(1f / (profile.MaxRoll - below)));
                }

                below = profile.MaxRoll;
            }

            return 1;
        }

        // --- How it looks ---------------------------------------------------------------------
        // Each rarity has its own way of moving (Rarities.RarityAura, D-081): this only says WHERE
        // the body is on the screen and which frame of its sprite is showing.

        private bool seen;

        // Where vanilla draws it: Main.DrawNPCDirect stands the frame on the foot of the hitbox, four
        // pixels down, plus Main.NPCAddHeight. The old aura was centred on the hitbox instead, so on
        // anything whose sprite is taller than its box it glowed a few pixels off the body.
        private bool TryBody(NPC npc, Vector2 screenPos, out RarityAura.RareBody body)
        {
            body = default;

            if (rarity == EnemyRarity.Common || npc.IsABestiaryIconDummy)
            {
                return false;
            }

            float opacity = npc.Opacity;
            Silhouette shape = null;

            // The Prototypes draw themselves in pieces: their own sheet is not what is on screen.
            if (npc.ModNPC is NPCs.Bosses.PrototypeBoss prototype)
            {
                opacity *= prototype.BodyOpacity;
            }
            else
            {
                shape = Silhouette.Of(TextureAssets.Npc[npc.type].Value, npc.frame, out bool later);

                if (later)
                {
                    return false;
                }
            }

            Vector2 origin = npc.frame.Size() / 2f;
            Vector2 foot = new Vector2(npc.Center.X, npc.position.Y + npc.height + 4f + npc.gfxOffY + Main.NPCAddHeight(npc));

            body = new RarityAura.RareBody
            {
                Pivot = (shape == null ? npc.Center : foot - new Vector2(0f, origin.Y * npc.scale)) - screenPos,
                Origin = origin,
                Rotation = npc.rotation,
                Scale = npc.scale,
                Effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                Shape = shape,
                Half = npc.Size / 2f,
                Opacity = opacity,
                Seed = npc.whoAmI * 13 + npc.type,
                Drift = npc.velocity,
                Quiet = IsSegment(npc),
            };

            return true;
        }

        // A piece of a worm: its life is the head's, and so is the plate.
        private static bool IsSegment(NPC npc) => npc.realLife >= 0 && npc.realLife != npc.whoAmI;

        public override bool PreDraw(
            NPC npc,
            SpriteBatch spriteBatch,
            Vector2 screenPos,
            Color drawColor)
        {
            if (TryBody(npc, screenPos, out RarityAura.RareBody body))
            {
                GreetFirstSight(npc, screenPos);
                RarityAura.DrawBehind(spriteBatch, body, (int)rarity, Main.GlobalTimeWrappedHourly);
            }

            return true;
        }

        // One in thirty is Legendary or better: the first time it is well inside the screen, it says
        // so. A boss has its own screen (BossRarityBannerUI).
        private void GreetFirstSight(NPC npc, Vector2 screenPos)
        {
            if (seen || npc.boss || rarity < EnemyRarity.Legendary || IsSegment(npc) || Main.gamePaused)
            {
                return;
            }

            Vector2 at = npc.Center - screenPos;

            if (at.X < 60f || at.Y < 60f || at.X > Main.screenWidth - 60f || at.Y > Main.screenHeight - 60f)
            {
                return;
            }

            seen = true;
            RarityAura.Burst(npc.Center, (int)rarity, System.Math.Max(npc.width, npc.height) / 2f);
            SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.4f - 0.25f * ((int)rarity - (int)EnemyRarity.Legendary), Volume = 0.55f }, npc.Center);
        }

        public override void DrawEffects(
            NPC npc,
            ref Color drawColor)
        {
            if (rarity == EnemyRarity.Common)
            {
                return;
            }

            float intensity = GetRarityIntensity(rarity);
            Color color = GetRarityColor(rarity);

            float pulse =
                0.6f + 0.4f * (float)System.Math.Sin(
                    Main.GlobalTimeWrappedHourly * (2f + intensity * 3f));

            float lightScale = (0.4f + intensity * 0.7f) * pulse;
            Color lightColor = color;

            // A boss is not dyed by its own aura. At Legendary this light hit ~1.2 -- brighter
            // than a torch and pure orange-red -- so a Deerclops was lit orange from antler to
            // hoof and read as a fire elemental, not as Deerclops with a glow. Bosses get a
            // capped, half-whitened light: it still marks the rarity on the ground around them.
            if (npc.boss)
            {
                lightScale = System.Math.Min(lightScale, 0.6f);
                lightColor = Color.Lerp(color, Color.White, 0.5f);
            }

            Lighting.AddLight(
                npc.Center,
                lightColor.R / 255f * lightScale,
                lightColor.G / 255f * lightScale,
                lightColor.B / 255f * lightScale);
        }

        public override void PostDraw(
            NPC npc,
            SpriteBatch spriteBatch,
            Vector2 screenPos,
            Color drawColor)
        {
            if (!npc.active ||
                npc.life <= 0 ||
                ShouldIgnore(npc))
            {
                return;
            }

            if (TryBody(npc, screenPos, out RarityAura.RareBody body))
            {
                RarityAura.DrawInFront(spriteBatch, body, (int)rarity, Main.GlobalTimeWrappedHourly);
            }

            if (!npc.IsABestiaryIconDummy && !IsSegment(npc))
            {
                DrawEnemyBadge(
                    npc,
                    spriteBatch,
                    screenPos);
            }
        }

        // --- Who did the damage ---------------------------------------------------------------
        // Vanilla only remembers WHO touched an NPC (playerInteraction), never how much. The EXP
        // is split by damage share (owner, 2026-09-13: "la exp se reparte en base a quien hizo
        // mas dano"), so every strike is tallied where the authority applies it: HitEffect runs
        // inside StrikeNPC on the server (for a net strike the DamageNPC handler has already
        // marked the sender as lastInteraction) and in singleplayer. A multiplayer client also
        // runs HitEffect for its own prediction and for relayed strikes; it tallies nothing.
        // Allocated on the first hit, so the thousand NPC slots that never get hit cost nothing.
        private float[] damageByPlayer;

        public void RecordDamage(NPC npc, int player, float amount)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient ||
                amount <= 0f ||
                player < 0 ||
                player >= Main.maxPlayers)
            {
                return;
            }

            damageByPlayer ??= new float[Main.maxPlayers];
            damageByPlayer[player] += amount;

            // A boss fight also feeds the damage meter (Systems.BossDamageMeter), which is what
            // the players see; it ignores anything that is not a fight NPC.
            Systems.BossDamageMeter.RecordFightDamage(npc, player, amount);
        }

        public override void HitEffect(NPC npc, NPC.HitInfo hit)
        {
            // A rare one falls as what it was, on every screen that sees it.
            if (npc.life <= 0 && rarity != EnemyRarity.Common && !Main.dedServ && !IsSegment(npc))
            {
                RarityAura.Burst(npc.Center, (int)rarity, System.Math.Max(npc.width, npc.height) / 2f);
            }

            if (Main.netMode == NetmodeID.MultiplayerClient || ShouldIgnore(npc))
            {
                return;
            }

            // Life has already been reduced: only the damage that mattered counts, not overkill.
            int effective = npc.life < 0 ? hit.Damage + npc.life : hit.Damage;

            RecordDamage(npc, npc.lastInteraction, System.Math.Max(1, effective));
        }

        // Each active player's slice of the total, by damage share. When nothing was tallied (a
        // kill by the world, or a save from before the tally existed) the last player to touch
        // the NPC gets it all, which is what happened before.
        private IEnumerable<(int player, int share)> SplitExperience(NPC npc, int exp)
        {
            float total = 0f;

            if (damageByPlayer != null)
            {
                for (int i = 0; i < Main.maxPlayers; i++)
                {
                    if (Main.player[i].active)
                    {
                        total += damageByPlayer[i];
                    }
                }
            }

            if (total <= 0f)
            {
                int killer = npc.lastInteraction;

                if (killer >= 0 && killer < Main.maxPlayers && Main.player[killer].active)
                {
                    yield return (killer, exp);
                }
                else if (Main.netMode != NetmodeID.Server)
                {
                    yield return (Main.myPlayer, exp);
                }

                yield break;
            }

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                if (!Main.player[i].active || damageByPlayer[i] <= 0f)
                {
                    continue;
                }

                int share =
                    (int)System.Math.Round(exp * (damageByPlayer[i] / total));

                yield return (i, System.Math.Max(1, share));
            }
        }

        public override void OnKill(NPC npc)
        {
            if (npc.CountsAsACritter ||
                npc.friendly ||
                npc.townNPC)
            {
                return;
            }

            // NPC death is server-authoritative; multiplayer clients do nothing.
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            int exp =
                npc.boss
                    ? (int)((1000 + enemyLevel * 20) * expMultiplier)
                    : (int)(((npc.lifeMax / 10f) + enemyLevel * 2) * expMultiplier);

            if (exp < 5)
            {
                exp = 5;
            }

            foreach ((int player, int share) in SplitExperience(npc, exp))
            {
                if (Main.netMode == NetmodeID.Server)
                {
                    // Send each participant their slice; that client applies it and shows
                    // the level-up feedback locally.
                    ModPacket packet = Mod.GetPacket();
                    packet.Write((byte)EterniaMessageType.AddExperience);
                    packet.Write(share);
                    packet.Send(player);
                    continue;
                }

                // Singleplayer: award directly.
                if (!Main.player[player].GetModPlayer<EterniaLevelPlayer>().AddExperience(share))
                {
                    continue;
                }

                CombatText.NewText(
                    npc.getRect(),
                    Color.Gold,
                    $"+{share} EXP");
            }
        }

        // How far along the world is, as a multiplier on a boss's rolled level.
        // Pre-Hardmode bosses stay low-level; the ceiling only opens up as the world does.
        private static float BossLevelProgressionScale()
        {
            if (NPC.downedMoonlord)
            {
                return 1f;
            }

            return Main.hardMode ? 0.6f : 0.2f;
        }

        // The world's progression as a LEVEL FLOOR for ordinary enemies. Rarity alone used to
        // set a mob's level, so a hardmode zombie was still Lv.1-4 and the level tag meant
        // nothing past the Wall of Flesh. Owner, 2026-09-13: "cuando se pase a hardmode todos los
        // mobs enemigos tambien suban de nivel y ya no salgan de niveles bajos". Added ON TOP of
        // the rarity roll, so the rarity spread survives (a hardmode Common is Lv.21-24, a
        // hardmode Nightmare Lv.60-80) and each later milestone lifts the floor again. Bosses
        // keep their own curve (BossLevelProgressionScale); this only touches non-boss spawns.
        // Pre-hardmode stays at 0: that balance was tuned by hand and nobody asked to move it.
        private static int WorldLevelOffset()
        {
            if (NPC.downedMoonlord)
            {
                return 60;
            }

            if (NPC.downedGolemBoss)
            {
                return 50;
            }

            if (NPC.downedPlantBoss)
            {
                return 40;
            }

            if (NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3)
            {
                return 30;
            }

            return Main.hardMode ? 20 : 0;
        }

        private static bool ShouldIgnore(NPC npc)
        {
            return npc.CountsAsACritter ||
                npc.friendly ||
                npc.townNPC ||
                npc.lifeMax <= 5;
        }

        private static EnemyRarityProfile RollRarityProfile(NPC npc)
        {
            EnemyRarityProfile[] profiles =
                npc.boss
                    ? BossProfiles
                    : NormalProfiles;

            float roll =
                Main.rand.NextFloat();

            for (int i = 0; i < profiles.Length; i++)
            {
                if (roll <= profiles[i].MaxRoll)
                {
                    return profiles[i];
                }
            }

            return profiles[profiles.Length - 1];
        }

        private void ApplyRarityProfile(
            NPC npc,
            EnemyRarityProfile profile)
        {
            rarity = profile.Rarity;
            lifeMultiplier = profile.LifeMultiplier;
            damageMultiplier = profile.DamageMultiplier;
            defenseMultiplier = profile.DefenseMultiplier;
            expMultiplier = profile.ExpMultiplier;
            scaleMultiplier = profile.ScaleMultiplier;
            enemyLevel =
                Main.rand.Next(
                    profile.MinLevel,
                    profile.MaxLevelExclusive);

            // A boss's level must reflect WHERE YOU ARE, not only its rarity. Bosses roll level
            // 20-100, so a Legendary King Slime -- the FIRST boss -- came out level ~60, which
            // alone added ~+20 defense. Terraria subtracts defense/2 from EVERY hit, so early gear
            // was floored to 1 damage and the fight was mathematically unwinnable. Scaling the
            // level by world progression keeps an early boss early while the rarity multipliers
            // still make it an elite fight.
            if (npc.boss)
            {
                enemyLevel =
                    System.Math.Max(1, (int)(enemyLevel * BossLevelProgressionScale()));
            }
            else
            {
                // An ordinary mob starts where the world is, then the rarity roll spreads it.
                enemyLevel += WorldLevelOffset();
            }

            npc.lifeMax =
                (int)(npc.lifeMax * lifeMultiplier) +
                enemyLevel * 5;

            npc.damage =
                (int)(npc.damage * damageMultiplier) +
                enemyLevel / 2;

            npc.defense =
                (int)(npc.defense * defenseMultiplier) +
                enemyLevel / 3;

            npc.scale *= scaleMultiplier;
            npc.life = npc.lifeMax;
        }

        private void DrawEnemyBadge(
            NPC npc,
            SpriteBatch spriteBatch,
            Vector2 screenPos)
        {
            // Common non-boss enemies get only a tiny level tag to avoid clutter.
            if (rarity == EnemyRarity.Common && !npc.boss)
            {
                string levelText = RarityBadge.LevelText(enemyLevel);
                float levelScale = 0.5f;

                Vector2 size =
                    FontAssets.MouseText.Value.MeasureString(levelText) * levelScale;

                Vector2 tagPos =
                    new Vector2(
                        npc.Center.X - screenPos.X - size.X / 2f,
                        npc.position.Y - screenPos.Y - 24f);

                Utils.DrawBorderString(
                    spriteBatch,
                    levelText,
                    tagPos,
                    Color.LightGray * 0.9f,
                    levelScale);

                return;
            }

            float opacity = npc.ModNPC is NPCs.Bosses.PrototypeBoss prototype ? prototype.BodyOpacity : 1f;

            if (opacity <= 0f)
            {
                return;
            }

            RarityBadge.Draw(
                spriteBatch,
                new Vector2(npc.Center.X - screenPos.X, npc.position.Y - screenPos.Y - 14f + npc.gfxOffY),
                GetRarityText(rarity),
                (int)rarity,
                enemyLevel,
                Main.GlobalTimeWrappedHourly,
                opacity);
        }

        public static string GetRarityText(EnemyRarity enemyRarity)
        {
            return enemyRarity switch
            {
                EnemyRarity.Uncommon => "Uncommon",
                EnemyRarity.Rare => "Rare",
                EnemyRarity.SuperRare => "Super Rare",
                EnemyRarity.Legendary => "Legendary",
                EnemyRarity.Mythic => "Mythic",
                EnemyRarity.Ancient => "Ancient",
                EnemyRarity.Nightmare => "Nightmare",
                _ => "Common"
            };
        }

        // =================================================
        // THE CODEX'S RARITY TABLE
        // =================================================

        // What a boss IS at each rarity -- life, defense, damage and level -- for the Boss Codex
        // (owner, 2026-09-18: "en el codex muestres mas informacion de los bosses, dividido en
        // rarezas, donde muestre su vida, su defensa, su dano"). One row per boss rarity, from
        // the same table and the same formulas ApplyRarityProfile uses when the boss spawns
        // (base x multiplier + level x 5 / 2 / 3, the level range scaled by the world's
        // progression), on the base stats of a fresh NPC of that type under the world's
        // difficulty. The odds are the profile table's roll bands.
        public readonly struct RarityStatRow
        {
            public readonly EnemyRarity Rarity;
            public readonly float Odds;
            public readonly int LifeMin, LifeMax, DamageMin, DamageMax, DefenseMin, DefenseMax, LevelMin, LevelMax;

            public RarityStatRow(EnemyRarity rarity, float odds, int lifeMin, int lifeMax, int damageMin, int damageMax, int defenseMin, int defenseMax, int levelMin, int levelMax)
            {
                Rarity = rarity; Odds = odds;
                LifeMin = lifeMin; LifeMax = lifeMax; DamageMin = damageMin; DamageMax = damageMax;
                DefenseMin = defenseMin; DefenseMax = defenseMax; LevelMin = levelMin; LevelMax = levelMax;
            }
        }

        // While set, SetDefaults rolls nothing: the Codex builds a bare NPC of the boss's type to
        // read its base stats under the world's difficulty, and a roll on that dummy would put
        // a random rarity into the table.
        public static bool SuppressRarityRoll;

        public static List<RarityStatRow> RarityStatsFor(int npcType)
        {
            var rows = new List<RarityStatRow>();

            if (npcType <= 0 || npcType >= NPCLoader.NPCCount)
            {
                return rows;
            }

            int baseLife, baseDamage, baseDefense;

            SuppressRarityRoll = true;

            try
            {
                NPC dummy = new NPC();
                dummy.SetDefaults(npcType);
                baseLife = dummy.lifeMax;
                baseDamage = dummy.damage;
                baseDefense = dummy.defense;
            }
            finally
            {
                SuppressRarityRoll = false;
            }

            float levelScale = BossLevelProgressionScale();

            // The table runs from the rarest band to Common; the Codex reads it Common-first.
            for (int i = BossProfiles.Length - 1; i >= 0; i--)
            {
                EnemyRarityProfile profile = BossProfiles[i];

                // The band this rarity owns of the roll: its ceiling minus the rarer ones'.
                float rarerCeiling = i + 1 < BossProfiles.Length ? BossProfiles[i + 1].MaxRoll : 0f;
                float odds = profile.MaxRoll - rarerCeiling;

                int levelMin = System.Math.Max(1, (int)(profile.MinLevel * levelScale));
                int levelMax = System.Math.Max(1, (int)((profile.MaxLevelExclusive - 1) * levelScale));

                rows.Add(new RarityStatRow(
                    profile.Rarity,
                    odds,
                    (int)(baseLife * profile.LifeMultiplier) + levelMin * 5,
                    (int)(baseLife * profile.LifeMultiplier) + levelMax * 5,
                    (int)(baseDamage * profile.DamageMultiplier) + levelMin / 2,
                    (int)(baseDamage * profile.DamageMultiplier) + levelMax / 2,
                    (int)(baseDefense * profile.DefenseMultiplier) + levelMin / 3,
                    (int)(baseDefense * profile.DefenseMultiplier) + levelMax / 3,
                    levelMin,
                    levelMax));
            }

            return rows;
        }

        public static Color GetRarityColor(EnemyRarity enemyRarity)
        {
            return enemyRarity switch
            {
                EnemyRarity.Uncommon => Color.LightBlue,
                EnemyRarity.Rare => Color.LightGreen,
                EnemyRarity.SuperRare => Color.Gold,
                EnemyRarity.Legendary => Color.OrangeRed,
                EnemyRarity.Mythic => new Color(200, 70, 255),
                EnemyRarity.Ancient => new Color(60, 230, 210),
                EnemyRarity.Nightmare => new Color(210, 24, 44),
                _ => Color.LightGray
            };
        }

        public static float GetRarityIntensity(EnemyRarity enemyRarity)
        {
            return enemyRarity switch
            {
                EnemyRarity.Uncommon => 0.35f,
                EnemyRarity.Rare => 0.55f,
                EnemyRarity.SuperRare => 0.8f,
                EnemyRarity.Legendary => 1.15f,
                EnemyRarity.Mythic => 1.45f,
                EnemyRarity.Ancient => 1.8f,
                EnemyRarity.Nightmare => 2.2f,
                _ => 0f
            };
        }

        private readonly struct EnemyRarityProfile
        {
            public EnemyRarityProfile(
                float maxRoll,
                EnemyRarity rarity,
                float lifeMultiplier,
                float damageMultiplier,
                float defenseMultiplier,
                float expMultiplier,
                float scaleMultiplier,
                int minLevel,
                int maxLevelExclusive)
            {
                MaxRoll = maxRoll;
                Rarity = rarity;
                LifeMultiplier = lifeMultiplier;
                DamageMultiplier = damageMultiplier;
                DefenseMultiplier = defenseMultiplier;
                ExpMultiplier = expMultiplier;
                ScaleMultiplier = scaleMultiplier;
                MinLevel = minLevel;
                MaxLevelExclusive = maxLevelExclusive;
            }

            public float MaxRoll { get; }

            public EnemyRarity Rarity { get; }

            public float LifeMultiplier { get; }

            public float DamageMultiplier { get; }

            public float DefenseMultiplier { get; }

            public float ExpMultiplier { get; }

            public float ScaleMultiplier { get; }

            public int MinLevel { get; }

            public int MaxLevelExclusive { get; }
        }
    }
}
