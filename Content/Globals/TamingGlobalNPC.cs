using System;
using System.IO;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

using ETERNIA;
using Eternia.Content.NPCs;
using Eternia.Content.NPCs.Mythic;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Summoner.WhipMoves;
using Eternia.Content.Taming;
using Eternia.Content.UI;

namespace Eternia.Content.Globals
{
    // A creature being tamed (D-053, docs/beast-tamer-taming.md section 1, rule 3). A whip strike
    // from a Summoner leaves a weakened creature SUBDUED: it falls to the ground, lies still, and a
    // taming bar appears under it with what it eats. ANY of them, whether its food is in the bag or
    // not (D-089, 2026-12-26: a Demon Eye flew on with no bar, saying only what it wanted); with
    // its food in the bag it cannot die either. Its tamer feeds it (with the
    // food in hand, click it: BeastTamingPlayer) and each meal is digested into the bar. Every hit
    // it takes costs bar and quality. Full bar: it leaves without loot and joins the tamer's
    // Stable. If the time runs out, or its tamer leaves, it wakes and fights again. No luck.
    //
    // YOUR SUMMONS DO NOT KILL WHAT YOU COULD TAME (D-093, 2026-12-27). The owner: "si mis invocaciones atacan a una bestia
    // que puedo domar la matan y no me da la opcion de tamearla". They spared it only with the whip in hand, the creature
    // marked and its food in the bag, all three. Now what they would kill falls subdued instead, whatever you hold, when you
    // carry its food or when you have none of its kind yet (Spares); and once it is down they do not touch it. So that a
    // Summoner still gets to farm: without its food only one of each kind lies there at a time, and one that got up unfed
    // (LetGo) can be killed. A wound that goes on bleeding is theirs too: the strike leaves a CLAIM on the creature, and for
    // a few seconds whatever takes it under the line makes it fall.
    //
    // YOU TAME WHAT YOU HAVE BEEN TAUGHT (D-104, 2026-12-30): a creature whose lesson you have not learned from the Beastkeeper is
    // prey like any other to your whip and your summons, and that is how you get what the lesson costs (BeastLessons).
    //
    // Multiplayer (D-037): the SERVER writes all of this. The tamer's client asks with a packet
    // (TameSubdue, TameFeed); the state rides SendExtraAI; the server tells the tamer the result
    // (TameResult). Every client runs the same fall and digestion between syncs.
    public class TamingGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) =>
            lateInstantiation && TameSpeciesRegistry.IndexOfType(entity.type) >= 0;

        public bool Subdued;
        public int Tamer = -1;
        public int Timer;

        // The taming bar (0-1) and what has been eaten but not yet digested into it.
        public float Progress;
        public float Pending;

        // 100 = never hit while down. Half of it becomes the tame's quality.
        public int Clean = 100;
        public bool PerfectMeal;

        // Patient Hunter (the Beast branch, step 6): its tamer's node, told to the server with the
        // strike. It stays down longer and eats twice as fast.
        public bool Patient;

        // It lay there, nobody fed it, and it got up: without its food in the bag it is prey like any other.
        public bool LetGo;

        // Whose it is to subdue if it goes under the line by itself (a wound, a burn), at what share of its life, until when.
        private int claimer = -1;
        private bool claimGentle;
        private bool claimPatient;
        private uint claimUntil;

        // The last blow was the game's own finishing one: what a wound that bleeds does at 0 life.
        private bool bledOut;

        // On the tamer's client alone: when it last told the server of its claim.
        private uint claimTold;

        public static TamingGlobalNPC Of(NPC npc) =>
            npc.active && npc.TryGetGlobalNPC(out TamingGlobalNPC taming) ? taming : null;

        // On this screen alone: the frame it fell in, and whether it is still in the air.
        private int fallenFrame = -1;
        private bool falling;

        // Down, it cannot die: while it is being fed, while its tamer has something to feed it, and in the
        // first moment (TamingRules.MercyTicks). Without its food it lies there and can still be killed.
        private bool Kept(NPC npc)
        {
            if (Progress > 0f || Pending > 0f || Timer > TamingRules.SubdueTicksFor(Patient) - TamingRules.MercyTicks)
            {
                return true;
            }

            TameSpecies species = TameSpeciesRegistry.ByType(npc.type);

            return species != null && Tamer >= 0 && Tamer < Main.maxPlayers && Main.player[Tamer].active &&
                TameFood.Carries(Main.player[Tamer], species.Diet);
        }

        // The subdued creature of this player under the cursor, in reach, that eats this item.
        public static NPC FindFeedTarget(Player player, int itemType)
        {
            Point mouse = Main.MouseWorld.ToPoint();
            float range = TamingRules.FeedRange * TamingRules.FeedRange;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                TamingGlobalNPC taming = Of(npc);

                if (taming == null || !taming.Subdued || taming.Tamer != player.whoAmI ||
                    Vector2.DistanceSquared(player.Center, npc.Center) > range)
                {
                    continue;
                }

                Rectangle box = npc.Hitbox;
                box.Inflate(TamingRules.FeedReach, TamingRules.FeedReach);

                TameSpecies species = TameSpeciesRegistry.ByType(npc.type);

                if (box.Contains(mouse) && species != null && TameFood.Accepts(species.Diet, itemType))
                {
                    return npc;
                }
            }

            return null;
        }

        // --- Who can subdue -------------------------------------------------------------------

        // Any Summoner tames the creatures from before the Wall; the hardmode mythic ones are the
        // Beast Tamer's (D-014, D-053 rule 4).
        public static bool CanTame(Player player, TameSpecies species)
        {
            if (!player.GetModPlayer<BeastTamingPlayer>().IsSummoner())
            {
                return false;
            }

            return !species.TamerOnly || player.GetModPlayer<BeastTamerPlayer>().IsActiveBeastTamer();
        }

        // Would your summons, or your whip, leave it alive for you (D-093)? With its food in the bag, always. Without it, only
        // a kind you do not have yet, one at a time, and once. On the tamer's own client: it keeps the Stable.
        private bool Spares(NPC npc, Player player, TameSpecies species)
        {
            var stable = player.GetModPlayer<BeastTamingPlayer>();

            if (stable.StableFull)
            {
                return false;
            }

            if (TameFood.Carries(player, species.Diet))
            {
                return true;
            }

            if (LetGo || stable.Has(species))
            {
                return false;
            }

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC other = Main.npc[i];

                if (other.active && i != npc.whoAmI && TameSpeciesRegistry.ByType(other.type) == species &&
                    Of(other) is TamingGlobalNPC down && down.Subdued && down.Tamer == player.whoAmI)
                {
                    return false;
                }
            }

            return true;
        }

        // Would this strike of the local player's subdue it? A Summoner's whip, or what a whip sends; and
        // your summons', if they spare it (D-093). Nothing subdues what you have not been taught (D-104).
        private bool StrikeCanSubdue(NPC npc, Projectile projectile, out TameSpecies species, out bool whip)
        {
            species = null;
            whip = false;

            if (Subdued || projectile.owner != Main.myPlayer)
            {
                return false;
            }

            Player player = Main.player[projectile.owner];
            species = TameSpeciesRegistry.ByType(npc.type);

            if (species == null || !CanTame(player, species))
            {
                return false;
            }

            whip = ProjectileID.Sets.IsAWhip[projectile.type] || projectile.ModProjectile is WhipSpell or HeldWhip;

            if (!player.GetModPlayer<BeastTamingPlayer>().Knows(species))
            {
                return false;
            }

            return whip || AdvancedSummonerPlayer.IsSummonHit(projectile) && Spares(npc, player, species);
        }

        // Once it is down your summons, and anyone's, leave it alone: those already on top of it do it no harm.
        public override bool? CanBeHitByProjectile(NPC npc, Projectile projectile) =>
            Subdued && AdvancedSummonerPlayer.IsSummonHit(projectile) ? false : null;

        public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (!StrikeCanSubdue(npc, projectile, out TameSpecies species, out _))
            {
                return;
            }

            Player player = Main.player[projectile.owner];

            // What it spares it never kills: it leaves the creature at 1 life at least, so a tiny bat
            // can be taken with one lash. A Summoner who only wants to kill bats keeps killing them.
            if (Spares(npc, player, species))
            {
                modifiers.SetMaxDamage(Math.Max(1, npc.life - 1));
            }
        }

        public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            if (!StrikeCanSubdue(npc, projectile, out TameSpecies species, out bool whip) || npc.life <= 0)
            {
                // It will not fall, and whoever lashes it with its food in the bag means it to.
                if (whip)
                {
                    Main.player[projectile.owner].GetModPlayer<BeastTamingPlayer>().SayUntaught(npc, species);
                }

                return;
            }

            Player player = Main.player[projectile.owner];
            var taming = player.GetModPlayer<BeastTamingPlayer>();
            var tamer = player.GetModPlayer<BeastTamerPlayer>();
            bool weak = npc.life <= npc.lifeMax * tamer.SubdueLife;

            if (!weak)
            {
                // Only to whoever carries its food: a Summoner farming bats is not told about taming
                // on every lash.
                if (whip && TameFood.Carries(player, species.Diet))
                {
                    taming.Hint(npc, "weaken it to tame!");
                }

                // what this strike opened may still take it under the line: then it falls too
                if (Spares(npc, player, species))
                {
                    TellClaim(npc, tamer);
                }

                return;
            }

            if (taming.StableFull)
            {
                taming.Hint(npc, "your stable is full");
                return;
            }

            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                StartSubdue(npc, player.whoAmI, tamer.PatientHunter);
            }
            else
            {
                AskServer(npc, tamer);
            }
        }

        // The server subdues it if it is under the line, and if not keeps the claim (ETERNIA.HandlePacket).
        private void AskServer(NPC npc, BeastTamerPlayer tamer)
        {
            ModPacket packet = Mod.GetPacket();
            packet.Write((byte)EterniaMessageType.TameSubdue);
            packet.Write((short)npc.whoAmI);
            // The Beast branch's two taming nodes: the server holds no passives (Gentle Hand, Patient
            // Hunter).
            packet.Write((byte)((tamer.SubdueLife > TamingRules.SubdueLife ? 1 : 0) | (tamer.PatientHunter ? 2 : 0)));
            packet.Send();
        }

        private void TellClaim(NPC npc, BeastTamerPlayer tamer)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Claim(npc, tamer.Player.whoAmI, tamer.SubdueLife > TamingRules.SubdueLife, tamer.PatientHunter);
            }
            else if (claimTold == 0 || Main.GameUpdateCount - claimTold > TamingRules.ClaimTicks / 4)
            {
                claimTold = Main.GameUpdateCount;
                AskServer(npc, tamer);
            }
        }

        // --- What the server (or singleplayer) decides -----------------------------------------

        // Hurt by this player's summons or whip, and to be spared: under the line within a few seconds, it falls.
        public static void Claim(NPC npc, int player, bool gentle, bool patient)
        {
            if (Of(npc) is TamingGlobalNPC taming && !taming.Subdued)
            {
                taming.claimer = player;
                taming.claimGentle = gentle;
                taming.claimPatient = patient;
                taming.claimUntil = Main.GameUpdateCount + TamingRules.ClaimTicks;
            }
        }

        private bool Claimed => claimer >= 0 && Main.GameUpdateCount < claimUntil && Main.player[claimer].active;

        public static void StartSubdue(NPC npc, int tamer, bool patient)
        {
            TamingGlobalNPC taming = Of(npc);

            if (taming == null || taming.Subdued || npc.life <= 0)
            {
                return;
            }

            taming.Subdued = true;
            taming.Tamer = tamer;
            taming.Patient = patient;
            taming.Timer = TamingRules.SubdueTicksFor(patient);
            taming.Progress = 0f;
            taming.Pending = 0f;
            taming.Clean = 100;
            taming.PerfectMeal = false;
            taming.claimer = -1;

            // what it was bleeding and burning from ends here, or it would die on the ground (and what it had yet to lose of
            // it: up to four blows more, a tick later)
            npc.GetGlobalNPC<BleedGlobalNPC>().Close();
            npc.lifeRegenCount = 0;

            for (int i = NPC.maxBuffs - 1; i >= 0; i--)
            {
                if (npc.buffType[i] > 0)
                {
                    npc.DelBuff(i);
                }
            }

            // Whatever it was doing, it stops here and drops.
            npc.velocity = new Vector2(0f, 1f);
            npc.netUpdate = true;

            if (!Main.dedServ)
            {
                OnSubduedVisual(npc);
            }
        }

        // A meal from the tamer. False when it does not eat that, or is not theirs.
        public static bool Feed(NPC npc, int player, int itemType)
        {
            TamingGlobalNPC taming = Of(npc);
            TameSpecies species = TameSpeciesRegistry.ByType(npc.type);

            if (taming == null || species == null || !taming.Subdued || taming.Tamer != player ||
                !TameFood.Accepts(species.Diet, itemType, out bool perfect))
            {
                return false;
            }

            float room = 1f - taming.Progress;

            if (perfect)
            {
                taming.PerfectMeal = true;
                taming.Pending = room;
            }
            else
            {
                taming.Pending = Math.Min(taming.Pending + 1f / species.FoodNeeded, room);
            }

            npc.netUpdate = true;
            return true;
        }

        private void Wake(NPC npc)
        {
            LetGo = Progress <= 0f && Pending <= 0f;
            Subdued = false;
            Tamer = -1;
            Progress = 0f;
            Pending = 0f;
            RestoreBody(npc);
            npc.netUpdate = true;

            if (!Main.dedServ)
            {
                CombatText.NewText(npc.Hitbox, new Color(230, 120, 90), "it woke up!");
            }
        }

        // Full bar: the creature leaves the fight WITHOUT loot and joins its tamer's Stable.
        private void Complete(NPC npc)
        {
            int speciesIndex = TameSpeciesRegistry.IndexOfType(npc.type);
            TameSpecies species = TameSpeciesRegistry.Get(speciesIndex);
            int tamer = Tamer;

            Subdued = false;

            if (species == null || tamer < 0 || tamer >= Main.maxPlayers)
            {
                return;
            }

            EterniaGlobalNPC.EnemyRarity rarity =
                npc.TryGetGlobalNPC(out EterniaGlobalNPC eternia) ? eternia.rarity : EterniaGlobalNPC.EnemyRarity.Common;

            int quality = TamingRules.Quality(Clean, PerfectMeal, rarity);
            int look = species.LookFor(npc);
            Vector2 where = npc.Center;

            npc.life = 0;
            npc.active = false;

            if (Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);

                ModPacket packet = Mod.GetPacket();
                packet.Write((byte)EterniaMessageType.TameResult);
                packet.Write((byte)speciesIndex);
                packet.Write(look);
                packet.Write((byte)quality);
                packet.WriteVector2(where);
                packet.Send(toClient: tamer);
            }
            else
            {
                Main.player[tamer].GetModPlayer<BeastTamingPlayer>()
                    .ReceiveTame(speciesIndex, look, quality, where);
            }
        }

        // --- While it is down -----------------------------------------------------------------

        public override bool PreAI(NPC npc)
        {
            if (!Subdued)
            {
                fallenFrame = -1;
                falling = false;

                if (claimer >= 0 && Main.netMode != NetmodeID.MultiplayerClient)
                {
                    if (!Claimed)
                    {
                        claimer = -1;
                    }
                    else if (npc.life <= npc.lifeMax * TamingRules.SubdueLifeFor(claimGentle))
                    {
                        StartSubdue(npc, claimer, claimPatient);
                    }
                }

                return true;
            }

            // It falls and lies still: no AI, gravity, no flying through walls.
            npc.noGravity = false;
            npc.noTileCollide = false;

            if (!Main.dedServ)
            {
                Land(npc);
            }

            // No minion goes for it (yours would cost the bar); a whip still reaches it.
            npc.chaseable = false;
            npc.velocity.X *= 0.8f;
            npc.rotation *= 0.9f;

            if (Timer > 0)
            {
                Timer--;
            }

            if (Pending > 0f)
            {
                TameSpecies species = TameSpeciesRegistry.ByType(npc.type);
                float rate = PerfectMeal || species == null
                    ? 1f / TamingRules.MealTicks
                    : 1f / (species.FoodNeeded * TamingRules.MealTicks);

                // Patient Hunter: it eats twice as fast.
                if (Patient)
                {
                    rate *= TamingRules.PatientMealSpeed;
                }

                float step = Math.Min(Pending, rate);

                Progress += step;
                Pending -= step;
            }

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                if (Progress >= 0.999f)
                {
                    Complete(npc);
                    return false;
                }

                bool tamerGone = Tamer < 0 || Tamer >= Main.maxPlayers ||
                    !Main.player[Tamer].active || Main.player[Tamer].dead;

                if (Timer <= 0 || tamerGone)
                {
                    Wake(npc);
                    return false;
                }

                // Keep the other screens' bars honest while it digests.
                if (Pending > 0f && Timer % 30 == 0)
                {
                    npc.netUpdate = true;
                }
            }

            if (!Main.dedServ && Timer % 45 == 0)
            {
                Dust dust = Dust.NewDustPerfect(
                    npc.Top + new Vector2(Main.rand.NextFloat(-8f, 8f), -4f), DustID.GoldFlame,
                    new Vector2(0f, -0.8f), 120, default, 0.9f);
                dust.noGravity = true;
            }

            return false;
        }

        // It hits the ground: a thud and its dust, once.
        private void Land(NPC npc)
        {
            if (npc.velocity.Y > 3f)
            {
                falling = true;
            }
            else if (falling && npc.velocity.Y == 0f)
            {
                falling = false;
                SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.7f, Pitch = -0.4f }, npc.Bottom);

                for (int i = 0; i < 10; i++)
                {
                    Dust.NewDustDirect(npc.BottomLeft - new Vector2(4f, 4f), npc.width + 8, 4, DustID.Smoke,
                        Main.rand.NextFloat(-2f, 2f), -0.6f, 120, default, 1.1f);
                }
            }
        }

        // And it lies still for real: no wing beats, no legs run. It keeps the frame it fell in; a great beast has one for
        // this, belly down and its eyes shut.
        public override void FindFrame(NPC npc, int frameHeight)
        {
            if (!Subdued)
            {
                return;
            }

            if (fallenFrame < 0)
            {
                fallenFrame = npc.ModNPC is MythicCreature ? BeastSheet.FallenFrame * frameHeight : npc.frame.Y;
            }

            npc.frame.Y = fallenFrame;
            npc.frameCounter = 0;
        }

        // Back to how the game made it (the AI it skipped while down set these every tick, and
        // some never do: a bat's gravity is only switched off in its defaults).
        private static void RestoreBody(NPC npc)
        {
            if (ContentSamples.NpcsByNetId.TryGetValue(npc.netID, out NPC sample))
            {
                npc.noGravity = sample.noGravity;
                npc.noTileCollide = sample.noTileCollide;
                npc.chaseable = sample.chaseable;
            }
        }

        private static void OnSubduedVisual(NPC npc)
        {
            CombatText.NewText(npc.Hitbox, new Color(255, 200, 90), "SUBDUED");

            for (int i = 0; i < 14; i++)
            {
                Dust dust = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.GoldFlame, 0f, -1.5f, 100, default, 1.2f);
                dust.noGravity = true;
            }
        }

        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot) => !Subdued;

        public override bool CanHitNPC(NPC npc, NPC target) => !Subdued;

        // Down, it cannot die: it is yours to tame or to leave (Kept: if you have what it eats).
        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (Subdued && Kept(npc))
            {
                modifiers.SetMaxDamage(Math.Max(1, npc.life - 1));
            }
        }

        public override bool CheckDead(NPC npc)
        {
            if (!Subdued)
            {
                // it bled out in the claim of who opened the wound
                if (!bledOut || !Claimed || Main.netMode == NetmodeID.MultiplayerClient)
                {
                    return true;
                }

                npc.life = Math.Max(1, npc.life);
                StartSubdue(npc, claimer, claimPatient);
                return false;
            }

            if (Kept(npc))
            {
                npc.life = Math.Max(1, npc.life);
                return false;
            }

            // A Phoenix killed on the ground is reborn from its ashes (its own CheckDead has just given it life): on
            // its feet, and angry.
            if (npc.life > 0 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Wake(npc);
            }

            return true;
        }

        // Every hit while it is down costs the bar and the quality (rule 3).
        public override void HitEffect(NPC npc, NPC.HitInfo hit)
        {
            bledOut = hit.InstantKill;

            if (!Subdued || Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            Progress = Math.Max(0f, Progress - TamingRules.HitBarLoss);
            Clean = Math.Max(0, Clean - TamingRules.HitCleanLoss);
            npc.netUpdate = true;
        }

        // --- Sync -----------------------------------------------------------------------------

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            bitWriter.WriteBit(Subdued);
            bitWriter.WriteBit(LetGo);

            if (Subdued)
            {
                bitWriter.WriteBit(PerfectMeal);
                bitWriter.WriteBit(Patient);
                binaryWriter.Write((byte)Tamer);
                binaryWriter.Write((short)Timer);
                binaryWriter.Write(Progress);
                binaryWriter.Write(Pending);
                binaryWriter.Write((byte)Clean);
            }
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            bool was = Subdued;

            Subdued = bitReader.ReadBit();
            LetGo = bitReader.ReadBit();

            if (Subdued)
            {
                PerfectMeal = bitReader.ReadBit();
                Patient = bitReader.ReadBit();
                Tamer = binaryReader.ReadByte();
                Timer = binaryReader.ReadInt16();
                Progress = binaryReader.ReadSingle();
                Pending = binaryReader.ReadSingle();
                Clean = binaryReader.ReadByte();

                if (!was)
                {
                    OnSubduedVisual(npc);
                }
            }
            else if (was)
            {
                Tamer = -1;
                Progress = 0f;
                Pending = 0f;
                RestoreBody(npc);

                if (npc.active && npc.life > 0)
                {
                    CombatText.NewText(npc.Hitbox, new Color(230, 120, 90), "it woke up!");
                }
            }
        }

        // --- The bar under it -------------------------------------------------------------------

        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (!Subdued || !npc.active)
            {
                return;
            }

            // Under the creature: the rarity badge sits above it.
            const int width = 64;
            const int height = 12;
            Vector2 anchor = npc.Bottom - screenPos + new Vector2(0f, 10f);
            var bar = new Rectangle((int)anchor.X - width / 2, (int)anchor.Y, width, height);

            Color accent = PerfectMeal ? new Color(255, 215, 90) : new Color(120, 220, 120);
            EterniaUI.DrawProgressBar(spriteBatch, bar, Progress, accent, "");

            // The time left before it wakes, a thin line beneath.
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            int left = (int)(width * Math.Clamp(Timer / (float)TamingRules.SubdueTicksFor(Patient), 0f, 1f));
            spriteBatch.Draw(pixel, new Rectangle(bar.X, bar.Bottom + 2, width, 2), Color.Black * 0.6f);
            spriteBatch.Draw(pixel, new Rectangle(bar.X, bar.Bottom + 2, left, 2), new Color(230, 120, 90));

            // The tamer is told what it eats until the first meal: "feed" with it in the bag, "bring" without.
            if (Tamer == Main.myPlayer && Progress <= 0f && Pending <= 0f)
            {
                TameSpecies species = TameSpeciesRegistry.ByType(npc.type);

                if (species != null)
                {
                    bool has = TameFood.Carries(Main.LocalPlayer, species.Diet);
                    string text = $"{(has ? "feed" : "bring")}: {TameFood.DietName(species.Diet)}";
                    Vector2 size = FontAssets.MouseText.Value.MeasureString(text) * 0.8f;
                    EterniaUI.DrawText(spriteBatch, text, new Vector2(anchor.X - size.X / 2f, bar.Bottom + 6),
                        has ? Color.White : new Color(255, 200, 90), 0.8f);
                }
            }
        }
    }
}
