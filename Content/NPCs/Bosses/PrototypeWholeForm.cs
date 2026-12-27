using System;
using System.IO;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Bosses;

using Held = Eternia.Content.NPCs.Bosses.PrototypeWholeRig.Held;
using Pair = Eternia.Content.NPCs.Bosses.PrototypeWholeRig.Pair;

namespace Eternia.Content.NPCs.Bosses
{
    // PROTOTYPE-02, THE VESSEL MADE WHOLE (D-097, 2026-12-27; docs/prototype02-design.md). Prototype-01 takes ONE
    // class Soul, that of whoever wakes it. 02 is the same vessel repaired, and all four are in it at once, each
    // with a pair of arms and its own weapon. So its fight is the four fights of 01 come back together:
    //
    //   * Phase 1: ONE Soul at a time. You meet each again, with the attack you know it by.
    //   * Phase 2: TWO at a time. One strikes while the other closes the way.
    //   * Phase 3: three, and the CONCORD: all four, one after another, to a single blow of both swords.
    //
    // An attack here is a chord: VOICES, each the attack of one Soul on its own clock, moving its own pair of arms
    // and nothing else. The first voice of a chord also moves the body. A voice is a function of its clock alone
    // (no steps), so any two can sound together.
    //
    // Each voice burns in its Soul's colour, in the shots, in the hands and in the halo, whose fire for the
    // Soul in command turns to the top: the Warrior's embers, the Mage's blue, the Ranger's green, the
    // Summoner's rose. Its core stays gold.
    //
    // The breather is its own too: no chains hold it any more. The four Souls go quiet, every arm falls, the
    // halo goes out, and it sinks to your height with its core bare.
    //
    // Multiplayer (D-037): the server picks the chord, locks every aim (Send) and spawns every shot.
    public sealed class PrototypeWholeForm : PrototypeForm
    {
        private readonly PrototypeWholeRig rig;

        public PrototypeWholeForm(PrototypeBoss boss) : base(boss)
        {
            rig = new PrototypeWholeRig(boss);
        }

        public override PrototypeBody Skeleton => rig;
        public override string Sheet => "Prototype02";
        public override Color SoulColour => new Color(255, 205, 95);
        protected override int RitualItem => ModContent.ItemType<Items.Bosses.AwakenedSoulCore>();

        // Its feet hang a little over the ground; falling on its swords, it stops where they stand in it.
        public override float Stance => Sounding(Part.Descent) ? SwordStance : rig.FootDrop + 8f;
        private const float SwordStance = 262f;

        // ==========================================================================================
        // The voices and the chords
        // ==========================================================================================

        private enum Part
        {
            Blades, Descent, Court, Verdict,     // the Warrior's
            Runes, Orbs, Ray, Stars,             // the Mage's
            Volley, Rain,                        // the Ranger's
            Lash, Pack, Wings, Cage              // the Summoner's
        }

        private static Pair Whose(Part part) =>
            part <= Part.Verdict ? Pair.Warrior : part <= Part.Stars ? Pair.Mage : part <= Part.Rain ? Pair.Ranger : Pair.Summoner;

        private readonly struct Voice
        {
            public readonly Part Part;
            public readonly int From;

            public Voice(Part part, int from = 0)
            {
                Part = part;
                From = from;
            }
        }

        private static Voice[] Chord(params Voice[] voices) => voices;

        // One Soul each.
        public const int TwinBlades = 0;
        public const int Fan = 1;
        public const int Constellation = 2;
        public const int Scourge = 3;
        public const int Hunt = 4;
        public const int Glyphs = 5;
        public const int Hail = 6;
        public const int Plunge = 7;

        // Two.
        public const int SteelAndStars = 8;
        public const int HuntAndHail = 9;
        public const int CourtOfLight = 10;
        public const int ThornAndGlyph = 11;
        public const int WingsInTheRain = 12;
        public const int Judgement = 13;

        // Three, and all.
        public const int Triad = 14;
        public const int Tribunal = 15;
        public const int Ossuary = 16;
        public const int Concord = 17;

        private static readonly Voice[][] Chords =
        {
            Chord(new Voice(Part.Blades)),
            Chord(new Voice(Part.Volley)),
            Chord(new Voice(Part.Orbs)),
            Chord(new Voice(Part.Lash)),
            Chord(new Voice(Part.Pack), new Voice(Part.Wings, 34)),
            Chord(new Voice(Part.Runes)),
            Chord(new Voice(Part.Rain)),
            Chord(new Voice(Part.Descent)),
            Chord(new Voice(Part.Blades), new Voice(Part.Orbs, 10)),
            Chord(new Voice(Part.Volley), new Voice(Part.Pack, 12)),
            Chord(new Voice(Part.Court), new Voice(Part.Ray, 96)),
            Chord(new Voice(Part.Lash), new Voice(Part.Runes, 44)),
            Chord(new Voice(Part.Wings), new Voice(Part.Rain, 16)),
            Chord(new Voice(Part.Verdict)),
            Chord(new Voice(Part.Blades), new Voice(Part.Orbs, 10), new Voice(Part.Volley, 118)),
            Chord(new Voice(Part.Stars), new Voice(Part.Pack, 60), new Voice(Part.Verdict, 150)),
            Chord(new Voice(Part.Cage), new Voice(Part.Orbs, 70), new Voice(Part.Descent, 236)),
            Chord(new Voice(Part.Court), new Voice(Part.Wings, 70), new Voice(Part.Runes, 176), new Voice(Part.Rain, 236), new Voice(Part.Verdict, 330))
        };

        // Its phrases (D-079): each closes with the breather. Phase 1 is every Soul twice, by turns; phase 2 pairs
        // them; phase 3 closes with the Concord and its core bare.
        private static readonly int[][] First =
        {
            new[] { FormAction(TwinBlades), FormAction(Fan) },
            new[] { FormAction(Constellation), FormAction(Scourge) },
            new[] { FormAction(Hunt), FormAction(Glyphs) },
            new[] { FormAction(Hail), FormAction(Plunge) },
        };

        private static readonly int[][] Second =
        {
            new[] { FormAction(SteelAndStars), FormAction(HuntAndHail) },
            new[] { FormAction(CourtOfLight), FormAction(ThornAndGlyph) },
            new[] { FormAction(WingsInTheRain), FormAction(Judgement), PrototypeBoss.CoreVentAction },
        };

        private static readonly int[][] Third =
        {
            new[] { FormAction(Triad), FormAction(ThornAndGlyph) },
            new[] { FormAction(Tribunal), FormAction(HuntAndHail) },
            new[] { FormAction(Ossuary), PrototypeBoss.CoreVentAction },
            new[] { FormAction(Concord) },
        };

        protected override int[][] Score(int phase) => phase == 1 ? First : phase == 2 ? Second : Third;

        // It waits at middle distance, over your head: it is taller than you by far.
        public override bool Reposition(Player player, int phase, out Vector2 anchor, out float speed, out int hover)
        {
            float side = Boss.Core.X < player.Center.X ? -1f : 1f;
            anchor = player.Center + new Vector2(side * 330f, -210f);
            speed = (phase == 3 ? 11f : phase == 2 ? 9.5f : 8f) * Boss.Speed;
            hover = phase == 3 ? 28 : phase == 2 ? 38 : 50;
            return true;
        }

        // ==========================================================================================
        // What the server locks for everyone (SendExtraAI)
        // ==========================================================================================

        private readonly float[] aim = new float[4];     // each Soul's, degrees in facing space
        private Vector2 mark;                            // the Verdict's crossing
        private Vector2 plunge;                          // where the Descent lands
        private int landed;                              // the tick of its own clock it did (0: not yet)

        // The server's own: columns of stars, strips of rain.
        private int columns;
        private float columnsX;
        private float columnsTop;
        private readonly float[] stripX = new float[2];
        private readonly float[] stripTop = new float[2];

        public override void Send(BinaryWriter writer)
        {
            for (int i = 0; i < aim.Length; i++)
            {
                writer.Write(aim[i]);
            }

            writer.Write(mark.X);
            writer.Write(mark.Y);
            writer.Write(plunge.X);
            writer.Write(plunge.Y);
            writer.Write((short)landed);
        }

        public override void Receive(BinaryReader reader)
        {
            for (int i = 0; i < aim.Length; i++)
            {
                aim[i] = reader.ReadSingle();
            }

            mark = new Vector2(reader.ReadSingle(), reader.ReadSingle());
            plunge = new Vector2(reader.ReadSingle(), reader.ReadSingle());
            landed = reader.ReadInt16();
        }

        // ==========================================================================================
        // Playing a chord
        // ==========================================================================================

        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;
        private int Facing => rig.Facing;
        private float World(float degrees) => rig.World(degrees);

        // The chord it is in the middle of (null: none).
        private Voice[] Now
        {
            get
            {
                int attack = Boss.CurrentAction - PrototypeBoss.FormActionBase;
                return attack >= 0 && attack < Chords.Length && !Boss.Dying && !Boss.Turning ? Chords[attack] : null;
            }
        }

        private bool Sounding(Part part)
        {
            Voice[] now = Now;

            for (int i = 0; now != null && i < now.Length; i++)
            {
                int t = Boss.ActionTimer - now[i].From;

                if (now[i].Part == part && t >= 1 && t < Long(part))
                {
                    return true;
                }
            }

            return false;
        }

        // Whether that Soul is playing now.
        private bool Fighting(Pair pair)
        {
            Voice[] now = Now;

            for (int i = 0; now != null && i < now.Length; i++)
            {
                int t = Boss.ActionTimer - now[i].From;

                if (Whose(now[i].Part) == pair && t >= 1 && t < Long(now[i].Part))
                {
                    return true;
                }
            }

            return false;
        }

        public override void Act(int attack, Player player)
        {
            if (attack < 0 || attack >= Chords.Length)
            {
                Boss.Done();
                return;
            }

            int t = Boss.ActionTimer;
            Voice[] chord = Chords[attack];

            if (t == 1)
            {
                landed = 0;
            }

            bool over = true;
            int lead = 0;

            // The body goes with the first voice still sounding (a later one that needs it whole takes it).
            for (int i = 0; i < chord.Length; i++)
            {
                int own = t - chord[i].From;

                if (own < Long(chord[i].Part))
                {
                    over = false;
                }

                if (own >= 1 && own < Long(chord[i].Part) && (chord[i].Part == Part.Descent || chord[i].Part == Part.Verdict || t - chord[lead].From >= Long(chord[lead].Part)))
                {
                    lead = i;
                }
            }

            Steer(chord[lead].Part, t - chord[lead].From, player);

            for (int i = 0; i < chord.Length; i++)
            {
                int own = t - chord[i].From;

                if (own == 1)
                {
                    Herald(Whose(chord[i].Part));
                }

                if (own >= 1 && own < Long(chord[i].Part))
                {
                    Play(chord[i].Part, own, player);
                }
            }

            if (over)
            {
                Boss.Done();
            }
        }

        private int ByPhase(int first, int second, int third) => Boss.Phase == 3 ? third : Boss.Phase == 2 ? second : first;

        // How long each voice sounds.
        private int Long(Part part) => part switch
        {
            Part.Blades => CutAt(2) + CutTicks + 22,
            Part.Descent => landed > 0 ? landed + 34 : Rise + HangTicks + 70,
            Part.Court => 62,
            Part.Verdict => StrikeAt + 40,
            Part.Runes => Boss.Phase == 3 ? RuneAt + RuneEvery * RuneCount + 16 : RuneAt + 40,
            Part.Orbs => FirstThrow + (OrbCount - 1) * ThrowEvery + 16,
            Part.Ray => RayFrom + RayTicks + 20,
            Part.Stars => StarWaves[1] + ColumnWarning + 36,
            Part.Volley => ShotAt(ShotCount - 1) + 18,
            Part.Rain => SkyShot + (Boss.Phase == 3 ? StripWarning : 0) + StripWarning + RainTicks - 20,
            Part.Lash => CrackFrom(CrackCount - 1) + CrackAt + 22,
            Part.Pack => 44,
            Part.Wings => WingFrom + WingEvery * WingCount + 22,
            _ => CageFrom + RingEvery * RingCount
        };

        // Where the body goes while a voice leads.
        private void Steer(Part part, int t, Player player)
        {
            float side = Boss.Core.X < player.Center.X ? -1f : 1f;
            Vector2 you = player.Center;

            switch (part)
            {
                case Part.Blades:
                    // In to the reach of its swords, and a lunge with each cut.
                    if (t < CutAt(0) - 6 || (t > CutAt(0) + CutTicks && t < CutAt(1) - 6) || (t > CutAt(1) + CutTicks && t < CutAt(2) - 6))
                    {
                        Boss.Move(you + new Vector2(side * 190f, -130f), 11f * Boss.Speed, 0.5f);
                    }
                    else
                    {
                        NPC.velocity *= 0.92f;
                    }

                    break;

                case Part.Descent:
                    Plummet(t, player);
                    break;

                case Part.Lash:
                    if (t < CrackFrom(0) - 10)
                    {
                        Boss.Move(you + new Vector2(side * 300f, -150f), 10f * Boss.Speed, 0.4f);
                    }
                    else
                    {
                        NPC.velocity *= 0.92f;
                    }

                    break;

                case Part.Ray:
                    if (t < RayLock)
                    {
                        Boss.Move(you + new Vector2(side * 400f, -150f), 10f * Boss.Speed, 0.4f);
                    }
                    else
                    {
                        NPC.velocity *= 0.86f;
                    }

                    break;

                case Part.Cage:
                case Part.Court:
                case Part.Stars:
                    Boss.Move(you + new Vector2(side * 60f, -360f), 9f * Boss.Speed, 0.3f);
                    break;

                case Part.Verdict:
                    if (t < StrikeAt - 10)
                    {
                        Boss.Move(you + new Vector2(side * 300f, -260f), 9f * Boss.Speed, 0.35f);
                    }
                    else
                    {
                        NPC.velocity *= 0.86f;
                    }

                    break;

                default:
                    Boss.Move(you + new Vector2(side * 380f, -210f), 6.5f * Boss.Speed, 0.22f);
                    break;
            }
        }

        private void Play(Part part, int t, Player player)
        {
            switch (part)
            {
                case Part.Blades: PlayBlades(t, player); break;
                case Part.Descent: break;                         // (Plummet: it is the body's own fall)
                case Part.Court: PlayCourt(t, player); break;
                case Part.Verdict: PlayVerdict(t, player); break;
                case Part.Runes: PlayRunes(t, player); break;
                case Part.Orbs: PlayOrbs(t); break;
                case Part.Ray: PlayRay(t, player); break;
                case Part.Stars: PlayStars(t, player); break;
                case Part.Volley: PlayVolley(t, player); break;
                case Part.Rain: PlayRain(t, player); break;
                case Part.Lash: PlayLash(t, player); break;
                case Part.Pack: PlayPack(t, player); break;
                case Part.Wings: PlayWings(t); break;
                default: PlayCage(t, player); break;
            }
        }

        // Damage before the boss's own scale (02: 1.7) and the Expert / Master step: each what the same attack does in
        // the form of 01 it comes from.
        private const int BladeDamage = 28;
        private const int WaveDamage = 18;
        private const int RuptureDamage = 24;
        private const int CourtDamage = 22;
        private const int RiftDamage = 36;
        private const int OrbDamage = 20;
        private const int PillarDamage = 26;
        private const int BeamDamage = 30;
        private const int StarDamage = 26;
        private const int ArrowDamage = 20;
        private const int RainDamage = 18;
        private const int WhipDamage = 26;
        private const int HoundDamage = 18;
        private const int WingDamage = 18;
        private const int RibDamage = 24;

        // Every shot, spawned for everyone by the server, in the colour of the Soul whose it is.
        private void Fire(Pair pair, int type, int damage, Vector2 at, Vector2 velocity, float ai0 = 0f, float ai1 = 0f, float knock = 0f)
        {
            if (!Server)
            {
                return;
            }

            Projectile.NewProjectile(
                NPC.GetSource_FromAI(), at, velocity, type,
                PrototypeBoss.Damage((int)(damage * Boss.DamageScale)), knock, Main.myPlayer, ai0, ai1, PrototypeWholeRig.ColourOf(pair));
        }

        // A line where a blow will pass (harmless), in that Soul's colour.
        private void Mark(Pair pair, Vector2 from, float angle, float length, int ticks)
        {
            if (!Server)
            {
                return;
            }

            Projectile.NewProjectile(
                NPC.GetSource_FromAI(), from, Vector2.Zero, ModContent.ProjectileType<PrototypeWarningLine>(),
                0, ticks, Main.myPlayer, angle, length, PrototypeWholeRig.ColourOf(pair));
        }

        // The angle from a point toward another, degrees in facing space.
        private float Toward(Vector2 from, Vector2 to)
        {
            Vector2 d = to - from;
            return MathHelper.ToDegrees((float)Math.Atan2(d.Y, d.X * Facing));
        }

        // An aim follows you on every machine until its tick; then the server's stands.
        private void Follow(Pair pair, Vector2 from, Vector2 to, float low, float high, int t, int locks)
        {
            if (t < locks || (t == locks && Server))
            {
                aim[(int)pair] = MathHelper.Clamp(Toward(from, to), low, high);
            }

            if (t == locks && Server)
            {
                NPC.netUpdate = true;
            }
        }

        // A Soul takes over: a ring from both its hands.
        private void Herald(Pair pair)
        {
            SoundEngine.PlaySound(SoundID.Item4 with { Pitch = -0.5f + 0.25f * (int)pair, Volume = 0.45f }, Boss.Core);

            if (Main.dedServ)
            {
                return;
            }

            Color colour = PrototypeShotColors.Of(PrototypeWholeRig.ColourOf(pair));

            for (int which = 0; which < 2; which++)
            {
                ParticleBursts.Ring(rig.Hand(pair, which), colour, 4f, 46f, 16, 1);
                ParticleBursts.Sparks(rig.Hand(pair, which), colour, 5, 4f, 18);
            }
        }

        // What is about to strike flares: the cue, on every client.
        private static void Glint(Vector2 at, Pair pair)
        {
            SoundEngine.PlaySound(SoundID.Item9 with { Pitch = 0.4f, Volume = 0.6f }, at);

            if (!Main.dedServ)
            {
                ParticleBursts.Flash(at, Color.White, 1, 4, 14);
                ParticleBursts.Sparks(at, PrototypeShotColors.Of(PrototypeWholeRig.ColourOf(pair)), 8, 5f, 18);
            }
        }

        // ==========================================================================================
        // THE WARRIOR: two swords
        // ==========================================================================================

        private const int CutTicks = 12;
        private int WindTicks => ByPhase(28, 23, 19);

        // Three cuts: the near sword, the far one, and both across each other.
        private int CutAt(int n) => n == 0 ? 20 + WindTicks : n == 1 ? CutAt(0) + CutTicks + WindTicks * 2 / 3 : CutAt(1) + CutTicks + WindTicks;

        // A strike of one of its blades (PrototypeBladeStrike): 1 and 2 its swords, 3 the whip.
        private void Strike(Pair pair, int blade, int ticks, int damage, float knock) =>
            Fire(pair, ModContent.ProjectileType<PrototypeBladeStrike>(), damage, Boss.Core, Vector2.Zero, NPC.whoAmI, ticks + blade / 10f, knock);

        private void PlayBlades(int t, Player player)
        {
            for (int n = 0; n < 3; n++)
            {
                int at = CutAt(n);
                int from = n == 0 ? 0 : CutAt(n - 1) + CutTicks;

                if (t > from && t <= at - 5)
                {
                    Follow(Pair.Warrior, rig.Soul, player.Center, -30f, 50f, t, at - 5);
                }

                if (t == at - 9)
                {
                    Glint(rig.Sword(n == 1 ? PrototypeWholeRig.Back : PrototypeWholeRig.Front, PrototypeWholeRig.SwordTip), Pair.Warrior);
                }

                if (t != at)
                {
                    continue;
                }

                NPC.velocity = World(aim[(int)Pair.Warrior]).ToRotationVector2() * (n == 2 ? 12f : 8f) * Boss.Speed;

                if (n != 0)
                {
                    Strike(Pair.Warrior, 1, CutTicks + 3, BladeDamage, 5f);
                }

                if (n != 1)
                {
                    Strike(Pair.Warrior, 2, CutTicks + 3, BladeDamage, 5f);
                }

                SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.45f + 0.12f * n }, Boss.Core);

                // From phase 2 the last cut throws what is left of it at you: two crescents, or three.
                if (n == 2 && Boss.Phase >= 2)
                {
                    int waves = Boss.Phase;
                    Vector2 from2 = rig.Soul + World(aim[(int)Pair.Warrior]).ToRotationVector2() * 120f;
                    float middle = (player.Center - from2).ToRotation();

                    for (int i = 0; i < waves; i++)
                    {
                        float turn = 0.3f * (i - (waves - 1) / 2f);
                        Fire(Pair.Warrior, ModContent.ProjectileType<PrototypeCleaveWave>(), WaveDamage, from2, (middle + turn).ToRotationVector2() * 9f, knock: 2f);
                    }
                }
            }
        }

        private const int Rise = 34;
        private int HangTicks => ByPhase(30, 25, 21);

        // The Descent is the whole body's: up over you, a line where it will fall, and down on both swords.
        private void Plummet(int t, Player player)
        {
            if (landed > 0)
            {
                NPC.velocity *= 0.5f;
                return;
            }

            if (t < Rise)
            {
                Boss.Move(player.Center + new Vector2(0f, -430f), 16f * Boss.Speed, 0.8f);
                return;
            }

            if (t == Rise)
            {
                if (Server)
                {
                    plunge = new Vector2(player.Center.X, FindGround(player.Center.X, player.Center.Y - 32f));
                    Mark(Pair.Warrior, new Vector2(plunge.X, Boss.Core.Y), MathHelper.PiOver2, plunge.Y - Boss.Core.Y, HangTicks);
                    NPC.netUpdate = true;
                }

                Glint(rig.Sword(0, PrototypeWholeRig.SwordTip), Pair.Warrior);
            }

            if (t < Rise + HangTicks)
            {
                // Over its mark, before it falls.
                NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, MathHelper.Clamp((plunge.X - Boss.Core.X) * 0.2f, -18f, 18f), 0.4f);
                NPC.velocity.Y *= 0.6f;
                return;
            }

            if (t == Rise + HangTicks)
            {
                NPC.velocity = new Vector2(0f, 19f * Boss.Speed);
                Strike(Pair.Warrior, 1, 48, BladeDamage, 5f);
                Strike(Pair.Warrior, 2, 48, BladeDamage, 5f);
                SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.6f }, Boss.Core);
            }

            NPC.velocity.X = (plunge.X - Boss.Core.X) * 0.3f;
            NPC.velocity.Y = Math.Min(NPC.velocity.Y + 1.3f, 34f * Boss.Speed);

            if (Boss.Core.Y + SwordStance >= plunge.Y - 16f || t > Rise + HangTicks + 46)
            {
                landed = t;
                Land();
            }
        }

        private void Land()
        {
            NPC.velocity = Vector2.Zero;

            foreach (float way in new[] { -1f, 1f })
            {
                Fire(Pair.Warrior, ModContent.ProjectileType<PrototypeGroundRupture>(), RuptureDamage, plunge + new Vector2(way * 40f, 0f), new Vector2(way * 7f, 0f), way, 0f, 3f);
            }

            if (Server)
            {
                NPC.netUpdate = true;
            }

            SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.3f }, plunge);
            SoundEngine.PlaySound(SoundID.Item70 with { Pitch = -0.5f }, plunge);

            if (Main.dedServ)
            {
                return;
            }

            Color ember = PrototypeShotColors.Of(PrototypeShotColors.Warrior);
            ParticleBursts.Flash(plunge, ember, 2, 6, 16);
            ParticleBursts.Ring(plunge, ember, 12f, 230f, 24, 2);
            ParticleBursts.Sparks(plunge, ember, 30, 10f, 30);
            ParticleBursts.Puff(plunge, new Color(70, 58, 56), 12, 50);
            ShotFx.Punch(plunge, 12f, 20);

            for (int i = 0; i < 26; i++)
            {
                Dust.NewDustDirect(plunge - new Vector2(80f, 8f), 160, 16, DustID.Stone, Main.rand.NextFloat(-4f, 4f), -Main.rand.NextFloat(2f, 6f));
            }
        }

        // A ring of swords round you: they go one at a time, on their own beat (PrototypeCourtSword).
        private const int CourtAt = 26;

        private void PlayCourt(int t, Player player)
        {
            if (t != CourtAt)
            {
                return;
            }

            for (int i = 0; i < PrototypeWarriorForm.CourtSwords; i++)
            {
                Fire(Pair.Warrior, ModContent.ProjectileType<PrototypeCourtSword>(), CourtDamage, player.Center, Vector2.Zero, i, NPC.whoAmI, 4f);
            }

            SoundEngine.PlaySound(SoundID.Item113 with { Pitch = -0.5f }, Boss.Core);

            if (!Main.dedServ)
            {
                Vector2 tip = rig.Sword(PrototypeWholeRig.Front, PrototypeWholeRig.SwordTip);
                ParticleBursts.Ring(tip, PrototypeShotColors.Of(PrototypeShotColors.Warrior), 10f, 240f, 26, 2);
                ShotFx.Punch(Boss.Core, 7f, 18);
            }
        }

        // The Verdict: both swords crossed over its head, and the cross falls where you stood.
        private const int MarkAt = 14;
        private const int StrikeAt = 58;
        private const float RiftLong = 760f;
        private static readonly float[] Cross = { MathHelper.PiOver4, 3f * MathHelper.PiOver4 };

        private void PlayVerdict(int t, Player player)
        {
            if (t == 1)
            {
                SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.3f }, Boss.Core);
            }

            if (t == MarkAt)
            {
                if (Server)
                {
                    mark = player.Center;
                    NPC.netUpdate = true;

                    foreach (float angle in Cross)
                    {
                        Mark(Pair.Warrior, mark - angle.ToRotationVector2() * RiftLong, angle, 2f * RiftLong, StrikeAt - MarkAt);
                    }
                }

                SoundEngine.PlaySound(SoundID.Item113 with { Pitch = -0.4f }, Boss.Core);
            }

            if (t != StrikeAt)
            {
                return;
            }

            foreach (float angle in Cross)
            {
                Fire(Pair.Warrior, ModContent.ProjectileType<PrototypeExecutionRift>(), RiftDamage, mark, Vector2.Zero, angle, RiftLong, 6f);
            }

            SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.4f }, mark);
            SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.7f }, Boss.Core);

            if (!Main.dedServ)
            {
                ShotFx.Punch(mark, 15f, 24);
            }
        }

        // ==========================================================================================
        // THE MAGE: the staff and the tome
        // ==========================================================================================

        private const int RuneAt = 24;
        private const int RuneEvery = 12;
        private const int RuneCount = 5;
        private int RuneFuse => ByPhase(60, 50, 42);

        // The staff strikes and circles open on the ground: under you and beside you, or (phase 3) one after
        // another where you are going.
        private void PlayRunes(int t, Player player)
        {
            if (t == RuneAt - 8)
            {
                Glint(rig.Orb, Pair.Mage);
            }

            bool strikes = Boss.Phase == 3 ? t >= RuneAt && (t - RuneAt) % RuneEvery == 0 && (t - RuneAt) / RuneEvery < RuneCount : t == RuneAt;

            if (!strikes)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.Item70 with { Pitch = 0.1f, Volume = 0.6f }, Boss.Core);
            SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.2f }, player.Center);

            if (Boss.Phase == 3)
            {
                Rune(player.Center.X + player.velocity.X * 8f, player.Center.Y);
                return;
            }

            Rune(player.Center.X, player.Center.Y);
            Rune(player.Center.X - 150f, player.Center.Y);
            Rune(player.Center.X + 150f, player.Center.Y);
        }

        private void Rune(float x, float y)
        {
            if (Server)
            {
                Fire(Pair.Mage, ModContent.ProjectileType<PrototypeRuneTrap>(), PillarDamage, new Vector2(x, FindGround(x, y - 32f) - 2f), Vector2.Zero, RuneFuse);
            }
        }

        private int OrbCount => ByPhase(3, 4, 5);
        private const int FirstThrow = 50;
        private int ThrowEvery => ByPhase(18, 16, 14);

        // Orbs round the tome, thrown one by one (PrototypeArcaneOrb: ai[1] is the tick, and its place on the
        // circle in the fraction).
        private void PlayOrbs(int t)
        {
            if (t != 1)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.3f }, Boss.Core);

            for (int i = 0; i < OrbCount; i++)
            {
                Fire(Pair.Mage, ModContent.ProjectileType<PrototypeArcaneOrb>(), OrbDamage, rig.Tome, Vector2.Zero, NPC.whoAmI, FirstThrow + i * ThrowEvery + i / (float)OrbCount);
            }
        }

        public override bool Focus(out Vector2 at)
        {
            at = rig.Tome + new Vector2(0f, -10f);
            return true;
        }

        private const int RayLock = 30;
        private const float RaySweep = 32f;
        private int RayWarning => ByPhase(36, 30, 26);
        private int RayFrom => RayLock + RayWarning;
        private const int SweepTicks = 50;
        private int RayTicks => Boss.Phase == 3 ? 2 * SweepTicks : SweepTicks;
        private bool burning;

        // The staff sweeps its ray across you, down and (phase 3) up again. Two lines mark where it begins and ends.
        private void PlayRay(int t, Player player)
        {
            Vector2 from = rig.Shoulder(Pair.Mage, PrototypeWholeRig.Back);
            Follow(Pair.Mage, from, player.Center, -45f, 55f, t, RayLock);

            if (t == RayLock)
            {
                Glint(rig.Orb, Pair.Mage);
            }

            if (t == RayLock + 2)
            {
                foreach (float edge in new[] { -RaySweep, RaySweep })
                {
                    float angle = World(aim[(int)Pair.Mage] + edge);
                    Mark(Pair.Mage, from + angle.ToRotationVector2() * (RayArm + PrototypeWholeRig.StaffOrb), angle, 1000f, RayWarning - 2);
                }
            }

            if (t == RayFrom)
            {
                Fire(Pair.Mage, ModContent.ProjectileType<PrototypeArcaneBeam>(), BeamDamage, Boss.Core, Vector2.Zero, NPC.whoAmI, RayTicks + 2);
                SoundEngine.PlaySound(SoundID.Item72 with { Pitch = -0.4f }, Boss.Core);
                SoundEngine.PlaySound(SoundID.Item122 with { Pitch = -0.5f, Volume = 0.6f }, Boss.Core);
            }

            if (t > RayFrom && t < RayFrom + RayTicks && t % 12 == 0)
            {
                SoundEngine.PlaySound(SoundID.Item15 with { Pitch = -0.5f, Volume = 0.5f }, Boss.Core);
            }
        }

        private const float RayArm = 100f;

        // Which way the staff points at tick t of its Ray, degrees in facing space.
        private float RayAngle(int t)
        {
            float middle = aim[(int)Pair.Mage];
            float k = MathHelper.Clamp((t - RayFrom) / (float)SweepTicks, 0f, 2f);
            bool back = k > 1f && Boss.Phase == 3;
            k = MathHelper.SmoothStep(0f, 1f, back ? k - 1f : Math.Min(k, 1f));
            return MathHelper.Lerp(middle - RaySweep, middle + RaySweep, back ? 1f - k : k);
        }

        public override bool Beam(out Vector2 from, out float angle, out float length)
        {
            from = rig.Orb;
            angle = rig.Way(Held.Staff);
            length = PrototypeMageForm.BeamLength;
            return burning && !Boss.Dying;
        }

        private static readonly int[] StarWaves = { 24, 84 };
        private const int ColumnWarning = 48;
        private const float ColumnStep = 132f;
        private const float StarDrop = 560f;
        private const float StarSpeed = 15f;

        // Columns of light, and stars down each: stand between two.
        private void PlayStars(int t, Player player)
        {
            for (int w = 0; w < StarWaves.Length; w++)
            {
                if (t == StarWaves[w])
                {
                    SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.4f, Volume = 0.8f }, Boss.Core);

                    if (Server)
                    {
                        columns = w == 0 ? 5 : 6;
                        columnsX = player.Center.X - (columns - 1) * ColumnStep / 2f;
                        columnsTop = player.Center.Y - StarDrop;

                        for (int i = 0; i < columns; i++)
                        {
                            Mark(Pair.Mage, new Vector2(columnsX + i * ColumnStep, columnsTop), MathHelper.PiOver2, 1000f, ColumnWarning);
                        }
                    }
                }

                // Three down each column, timed to land as its line goes out.
                int first = StarWaves[w] + ColumnWarning - (int)(StarDrop / StarSpeed);

                if (Server && t >= first && t <= first + 16 && (t - first) % 8 == 0)
                {
                    for (int i = 0; i < columns; i++)
                    {
                        Fire(Pair.Mage, ModContent.ProjectileType<PrototypeFallingStar>(), StarDamage, new Vector2(columnsX + i * ColumnStep, columnsTop), new Vector2(0f, StarSpeed));
                    }
                }
            }
        }

        // ==========================================================================================
        // THE RANGER: the bow
        // ==========================================================================================

        private int ShotCount => ByPhase(3, 3, 4);
        private int ShotEvery => ByPhase(30, 27, 23);
        private int ShotAt(int n) => 34 + n * ShotEvery;
        private const int DrawTicks = 18;

        // Fans of arrows, three or five at a time: the gaps are the way through.
        private void PlayVolley(int t, Player player)
        {
            aim[(int)Pair.Ranger] = MathHelper.Clamp(Toward(rig.Shoulder(Pair.Ranger, PrototypeWholeRig.Front), player.Center), -80f, 80f);

            for (int n = 0; n < ShotCount; n++)
            {
                if (t == ShotAt(n) - DrawTicks)
                {
                    SoundEngine.PlaySound(SoundID.Item7 with { Pitch = -0.6f, Volume = 0.45f }, Boss.Core);
                }

                if (t == ShotAt(n) - 8)
                {
                    Glint(rig.Bow, Pair.Ranger);
                }

                if (t != ShotAt(n))
                {
                    continue;
                }

                SoundEngine.PlaySound(SoundID.Item5 with { Pitch = -0.3f }, Boss.Core);
                int arrows = Boss.Phase == 1 ? 3 : 5;
                Vector2 from = rig.Bow;
                float middle = (player.Center - from).ToRotation();

                for (int i = 0; i < arrows; i++)
                {
                    float turn = 0.2f * (i - (arrows - 1) / 2f);
                    Fire(Pair.Ranger, ModContent.ProjectileType<PrototypeBoneArrow>(), ArrowDamage, from, (middle + turn).ToRotationVector2() * 12f);
                }
            }
        }

        private const int SkyShot = 26;
        private const int RainTicks = 42;
        private const float RainDrop = 640f;
        private const float RainSpeed = 16f;
        private int StripWarning => ByPhase(54, 48, 44);
        private int StripHalf => ByPhase(130, 140, 145);

        // A handful of arrows into the sky, and a strip of ground where they come down (phase 3: another where you
        // went).
        private void PlayRain(int t, Player player)
        {
            if (t == SkyShot - 8)
            {
                Glint(rig.Bow, Pair.Ranger);
            }

            if (t == SkyShot)
            {
                SoundEngine.PlaySound(SoundID.Item5 with { Pitch = -0.4f }, Boss.Core);

                for (int i = 0; i < 5; i++)
                {
                    Fire(Pair.Ranger, ModContent.ProjectileType<PrototypeBoneArrow>(), ArrowDamage, rig.Bow, new Vector2(0f, -19f).RotatedBy(MathHelper.Lerp(-0.25f, 0.25f, i / 4f)));
                }
            }

            int strips = Boss.Phase == 3 ? 2 : 1;

            for (int s = 0; s < strips; s++)
            {
                int marked = SkyShot + s * StripWarning;

                if (t == marked && Server)
                {
                    stripX[s] = player.Center.X;
                    stripTop[s] = player.Center.Y - RainDrop;

                    foreach (float edge in new[] { -StripHalf, StripHalf })
                    {
                        Mark(Pair.Ranger, new Vector2(stripX[s] + edge, stripTop[s]), MathHelper.PiOver2, 1100f, StripWarning);
                    }
                }

                int first = marked + StripWarning - (int)(RainDrop / RainSpeed);

                if (t >= first && t < first + RainTicks && (t - first) % 3 == 0)
                {
                    if (Server)
                    {
                        for (int k = 0; k < 2; k++)
                        {
                            Fire(Pair.Ranger, ModContent.ProjectileType<PrototypeBoneArrow>(), RainDamage, new Vector2(stripX[s] + Main.rand.NextFloat(-StripHalf, StripHalf), stripTop[s]), new Vector2(0f, RainSpeed), 1f);
                        }
                    }

                    if ((t - first) % 9 == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item5 with { Pitch = 0.4f, Volume = 0.35f }, player.Center);
                    }
                }
            }
        }

        // ==========================================================================================
        // THE SUMMONER: the whip, and the hand that calls
        // ==========================================================================================

        private const int CrackTicks = 11;
        private const int CrackAt = CrackTicks + 7;       // when the claw snaps through (the lag of the tip)
        private int CrackCount => ByPhase(2, 2, 3);
        private int WhipWind => ByPhase(34, 29, 25);
        private int CrackFrom(int n) => WhipWind + n * (WhipWind + CrackAt);
        private const int WhipWarning = 20;

        private void PlayLash(int t, Player player)
        {
            for (int n = 0; n < CrackCount; n++)
            {
                int from = CrackFrom(n);
                int locks = from - WhipWarning;
                int after = n == 0 ? 0 : CrackFrom(n - 1) + CrackAt;

                if (t > after && t <= locks)
                {
                    Follow(Pair.Summoner, rig.Shoulder(Pair.Summoner, PrototypeWholeRig.Back), player.Center, -45f, 55f, t, locks);
                }

                // The line it will crack along, and the claw glints.
                if (t == locks)
                {
                    float angle = World(aim[(int)Pair.Summoner]);
                    Mark(Pair.Summoner, rig.Shoulder(Pair.Summoner, PrototypeWholeRig.Back) + angle.ToRotationVector2() * 150f, angle, PrototypeWholeRig.Links * PrototypeWholeRig.LinkLong, WhipWarning);
                    SoundEngine.PlaySound(SoundID.Item152 with { Pitch = -0.5f, Volume = 0.7f }, Boss.Core);
                    Glint(rig.Whip(PrototypeWholeRig.Links), Pair.Summoner);
                }

                if (t == from)
                {
                    Strike(Pair.Summoner, 3, CrackAt + 10, WhipDamage, 4f);
                    SoundEngine.PlaySound(SoundID.Item152 with { Pitch = 0.1f }, Boss.Core);
                }

                if (t == from + CrackAt)
                {
                    Vector2 claw = rig.Whip(PrototypeWholeRig.Links);
                    SoundEngine.PlaySound(SoundID.Item153 with { Pitch = -0.2f }, claw);
                    ParticleBursts.Sparks(claw, PrototypeShotColors.Of(PrototypeShotColors.Summoner), 12, 6f, 18);
                    Spur();
                }
            }
        }

        // From phase 2 the crack orders every living hound to leap (its ai[1], which travels with it).
        private void Spur()
        {
            if (!Server || Boss.Phase < 2)
            {
                return;
            }

            int hound = ModContent.ProjectileType<PrototypeBoneHound>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.type == hound)
                {
                    p.ai[1] = 1f;
                    p.netUpdate = true;
                }
            }
        }

        // Whom its creatures hunt (the boss's target), and whether they burn (phase 3).
        private float Prey => NPC.target + (Boss.Phase >= 3 ? 256f : 0f);

        public const int MaxHounds = 5;
        private const int CallAt = 16;

        private void PlayPack(int t, Player player)
        {
            if (t != CallAt)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.Item44 with { Pitch = -0.4f, Volume = 0.8f }, Boss.Core);

            if (!Server)
            {
                return;
            }

            int hound = ModContent.ProjectileType<PrototypeBoneHound>();
            int out_ = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                if (Main.projectile[i].active && Main.projectile[i].type == hound)
                {
                    out_++;
                }
            }

            float[] offsets = { -290f, 290f, -430f };

            for (int i = 0; i < ByPhase(2, 2, 3) && out_ + i < MaxHounds; i++)
            {
                float x = player.Center.X + offsets[i];
                Fire(Pair.Summoner, hound, HoundDamage, new Vector2(x, FindGround(x, player.Center.Y - 160f) - 13f), Vector2.Zero, Prey);
            }
        }

        private const int WingFrom = 16;
        private const int WingEvery = 4;
        private int WingCount => ByPhase(3, 5, 6);
        private int DiveGap => ByPhase(16, 13, 11);
        private const int FirstDive = 84;

        // Wings out of its open hand, one after another; they ring you and dive in turn (PrototypeBoneWing: its
        // place on the ring is the fraction of its tick).
        private void PlayWings(int t)
        {
            int i = (t - WingFrom) / WingEvery;

            if (t < WingFrom || (t - WingFrom) % WingEvery != 0 || i >= WingCount)
            {
                return;
            }

            Vector2 palm = rig.Hand(Pair.Summoner, PrototypeWholeRig.Front);
            SoundEngine.PlaySound(SoundID.Item44 with { Pitch = 0.4f + 0.05f * i, Volume = 0.35f }, palm);
            float place = (i + 0.5f) / WingCount;
            Vector2 velocity = (MathHelper.TwoPi * place).ToRotationVector2() * 5f + new Vector2(0f, -3f);
            Fire(Pair.Summoner, ModContent.ProjectileType<PrototypeBoneWing>(), WingDamage, palm, velocity, Prey, FirstDive - t + WingFrom + i * DiveGap + place * 0.98f);
        }

        private const int CageFrom = 34;
        private const int RingEvery = 96;
        private const int RingCount = 2;
        private const int RingWaits = 48;
        private const int RibsRound = 20;
        private const float WayOut = 14f;

        // A cage of ribs closes on you, open on one side: out of it before it shuts.
        private void PlayCage(int t, Player player)
        {
            if (t == 1)
            {
                SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.2f }, Boss.Core);
            }

            int ring = (t - CageFrom) / RingEvery;

            if (t < CageFrom || ring >= RingCount)
            {
                return;
            }

            int beat = (t - CageFrom) % RingEvery;

            if (beat == RingWaits)
            {
                SoundEngine.PlaySound(SoundID.NPCDeath2 with { Pitch = -0.5f, Volume = 0.6f }, player.Center);
            }

            if (beat != 0)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.Item153 with { Pitch = -0.4f }, Boss.Core);
            float way = MathHelper.ToRadians(ring % 2 == 0 ? -WayOut : 180f + WayOut);
            float slot = MathHelper.TwoPi / RibsRound;

            for (int i = 0; i < RibsRound; i++)
            {
                float off = Math.Abs(MathHelper.WrapAngle(i * slot - way));

                if (off < slot * 2f)
                {
                    continue;
                }

                Vector2 out_ = (i * slot).ToRotationVector2();
                Fire(Pair.Summoner, ModContent.ProjectileType<PrototypeCageRib>(), RibDamage, player.Center + out_ * PrototypeCageRib.Radius, -out_ * PrototypeCageRib.Speed, RingWaits, off < slot * 3f ? 1f : 0f);
            }
        }

        // ==========================================================================================
        // What cuts: the line of each blade, while it is cutting (PrototypeBladeStrike)
        // ==========================================================================================

        private const float SwordWidth = 24f;
        private const float WhipWidth = 18f;
        private readonly bool[] cutting = new bool[4];

        public override bool Blade(int which, out Vector2 from, out Vector2 to, out float width)
        {
            if (which == 3)
            {
                from = rig.Whip(PrototypeWholeRig.Links / 2);
                to = rig.Whip(PrototypeWholeRig.Links);
                width = WhipWidth;
            }
            else
            {
                int hand = which == 2 ? PrototypeWholeRig.Front : PrototypeWholeRig.Back;
                from = rig.Sword(hand, PrototypeWholeRig.SwordGuard);
                to = rig.Sword(hand, PrototypeWholeRig.SwordTip);
                width = SwordWidth;
            }

            return which >= 1 && which <= 3 && cutting[which] && !Boss.Dying;
        }

        // ==========================================================================================
        // The breather: the four Souls go quiet
        // ==========================================================================================

        private int QuietTicks => ByPhase(116, 100, 96);
        private const int WakeTicks = 16;

        protected override bool OwnBreath(int t)
        {
            Player player = Main.player[NPC.target];

            // Down, and near enough, to where you can reach it.
            float apart = Boss.Core.X - player.Center.X;
            Boss.Move(new Vector2(player.Center.X + MathHelper.Clamp(apart, -210f, 210f), player.Center.Y - 120f), t < 46 ? 7f : 3f, 0.3f);
            NPC.velocity.X *= Math.Abs(apart) > 230f && t < 46 ? 1f : 0.88f;

            if (t == 1)
            {
                SoundEngine.PlaySound(SoundID.Item4 with { Pitch = -0.9f, Volume = 0.8f }, Boss.Core);
                SoundEngine.PlaySound(SoundID.NPCHit54 with { Pitch = -0.7f, Volume = 0.7f }, Boss.Core);

                // Each Soul's fire leaves the hands it was in.
                for (int p = 0; p < 4 && !Main.dedServ; p++)
                {
                    for (int which = 0; which < 2; which++)
                    {
                        ParticleBursts.Motes(rig.Hand((Pair)p, which), PrototypeShotColors.Of(PrototypeWholeRig.ColourOf((Pair)p)), 7, 12f, 46);
                    }
                }
            }

            if (!Main.dedServ && t % 4 == 0 && t < QuietTicks)
            {
                ParticleSystem.Spawn(new PixelParticle(rig.Soul + Main.rand.NextVector2Circular(14f, 14f), new Vector2(Main.rand.NextFloat(-0.8f, 0.8f), -Main.rand.NextFloat(0.6f, 2f)), Boss.Light, Main.rand.Next(26, 46)) { Drag = 0.97f });
            }

            // They wake.
            if (t == QuietTicks)
            {
                SoundEngine.PlaySound(SoundID.Item4 with { Pitch = 0.1f, Volume = 0.7f }, Boss.Core);
                ParticleBursts.Ring(rig.HaloMiddle, Boss.Light, 40f, 220f, 20, 2);
            }

            if (t >= QuietTicks + WakeTicks)
            {
                Boss.Done();
            }

            return true;
        }

        // ==========================================================================================
        // The pose: worked out every tick on every machine from the synced action and timer
        // ==========================================================================================

        // It does not turn while a blow is on its way, nor to and fro when you stand under it.
        public override bool HoldsFacing
        {
            get
            {
                Voice[] now = Now;

                if (now == null)
                {
                    return Resting || Math.Abs(Main.player[NPC.target].Center.X - Boss.Core.X) < 40f;
                }

                for (int i = 0; i < now.Length; i++)
                {
                    int t = Boss.ActionTimer - now[i].From;

                    if (t >= 1 && t < Long(now[i].Part) && Committed(now[i].Part, t))
                    {
                        return true;
                    }
                }

                return Math.Abs(Main.player[NPC.target].Center.X - Boss.Core.X) < 40f;
            }
        }

        private bool Committed(Part part, int t)
        {
            switch (part)
            {
                case Part.Blades:
                    for (int n = 0; n < 3; n++)
                    {
                        if (t >= CutAt(n) - 6 && t < CutAt(n) + CutTicks + 4)
                        {
                            return true;
                        }
                    }

                    return false;

                case Part.Ray:
                    return t >= RayLock;

                case Part.Lash:
                    for (int n = 0; n < CrackCount; n++)
                    {
                        if (t >= CrackFrom(n) - WhipWarning && t < CrackFrom(n) + CrackAt + 6)
                        {
                            return true;
                        }
                    }

                    return false;

                case Part.Descent:
                case Part.Verdict:
                    return true;

                case Part.Rain:
                    return t < SkyShot + 6;

                default:
                    return false;
            }
        }

        private static float EaseOut(float k) => 1f - (1f - k) * (1f - k) * (1f - k);

        private const int Back = PrototypeWholeRig.Back;
        private const int Front = PrototypeWholeRig.Front;

        public override void Update()
        {
            burning = false;
            cutting[1] = cutting[2] = cutting[3] = false;

            if (Boss.Dying)
            {
                // To rest, trembling: the sheet that takes over from the pieces stands at rest.
                rig.Shake = 1f + 2.5f * MathHelper.Clamp(NPC.ai[1] / PrototypeBoss.RigHolds, 0f, 1f);
                return;
            }

            if (Boss.Turning)
            {
                ThrowOpen();
                rig.Shake = 2.4f;
                return;
            }

            if (Boss.Arriving)
            {
                PoseArrival(Boss.ActionTimer - RitualTicks);
                return;
            }

            if (Resting)
            {
                PoseQuiet(Boss.ActionTimer);
                return;
            }

            Voice[] now = Now;

            if (now == null)
            {
                rig.Tuck = 0.25f;

                if (Boss.CurrentAction == PrototypeBoss.CoreVentAction)
                {
                    ThrowOpen();
                }

                return;
            }

            rig.Tuck = 0.4f;
            int last = -1;

            for (int i = 0; i < now.Length; i++)
            {
                int t = Boss.ActionTimer - now[i].From;

                if (t < 1 || t >= Long(now[i].Part))
                {
                    continue;
                }

                Pair pair = Whose(now[i].Part);
                rig.Burn(pair, 1f);

                if (now[i].From > last)
                {
                    last = now[i].From;
                    rig.Crowned = pair;
                }

                PoseFor(now[i].Part, t);
            }
        }

        // Every arm wide, every Soul burning: its core bare in the middle of them.
        private void ThrowOpen()
        {
            rig.PoseBoth(Pair.Mage, 146f, 166f, 0.24f);
            rig.PoseBoth(Pair.Ranger, 104f, 118f, 0.24f);
            rig.PoseBoth(Pair.Warrior, 80f, 92f, 0.24f);
            rig.PoseBoth(Pair.Summoner, 62f, 50f, 0.24f);
            rig.Aim(Held.SwordFront, World(18f), 0.24f);
            rig.Aim(Held.SwordBack, World(162f), 0.24f);
            rig.Nod = -8f;
            rig.TomeLift = 24f;

            for (int p = 0; p < 4; p++)
            {
                rig.Burn((Pair)p, 1f);
            }
        }

        private void PoseQuiet(int t)
        {
            if (t >= QuietTicks)
            {
                for (int p = 0; p < 4; p++)
                {
                    rig.Burn((Pair)p, 0.8f);
                }

                return;
            }

            const float slow = 0.1f;
            rig.PoseBoth(Pair.Mage, 58f, 14f, slow);
            rig.PoseBoth(Pair.Ranger, 38f, 8f, slow);
            rig.PoseBoth(Pair.Warrior, 22f, 5f, slow);
            rig.PoseBoth(Pair.Summoner, 14f, -8f, slow);
            rig.Aim(Held.SwordFront, World(72f), slow);
            rig.Aim(Held.SwordBack, World(108f), slow);
            rig.Aim(Held.Staff, World(-112f), slow);
            rig.Aim(Held.Bow, World(48f), slow);
            rig.Aim(Held.Arrows, World(112f), slow);
            rig.Aim(Held.Whip, World(112f), slow);
            rig.Nod = 16f;
            rig.Tuck = 1f;
            rig.TomeLift = -16f;
            rig.HaloLight = 0f;
            rig.Shake = t < 10 ? 2f : 0f;
        }

        private void PoseFor(Part part, int t)
        {
            switch (part)
            {
                case Part.Blades: PoseBlades(t); break;
                case Part.Descent: PoseDescent(t); break;
                case Part.Court: PoseCourt(t); break;
                case Part.Verdict: PoseVerdict(t); break;
                case Part.Runes: PoseRunes(t); break;
                case Part.Orbs: PoseTome(40f); break;
                case Part.Ray: PoseRay(t); break;
                case Part.Stars: PoseStars(); break;
                case Part.Volley: PoseVolley(t); break;
                case Part.Rain: PoseRain(t); break;
                case Part.Lash: PoseLash(t); break;
                case Part.Pack: PoseCall(-24f); break;
                case Part.Wings: PoseCall(-50f); break;
                default: PoseCage(t); break;
            }
        }

        // One sword through one cut: drawn back past 'from', through 'to' (degrees off the aim), the point behind
        // the hand as it winds and ahead of it as it lands.
        private void Swing(int hand, int t, int windFrom, int at, float from, float to)
        {
            if (t <= windFrom || t > at + CutTicks + 9)
            {
                return;
            }

            float middle = aim[(int)Pair.Warrior];
            float way = Math.Sign(to - from);
            Held sword = hand == Front ? Held.SwordFront : Held.SwordBack;

            if (t < at)
            {
                rig.Reach(Pair.Warrior, hand, World(middle + from), 82f, 0.24f);
                rig.Aim(sword, World(middle + from - 40f * way), 0.24f);
                return;
            }

            float k = EaseOut(MathHelper.Clamp((t - at) / (float)CutTicks, 0f, 1f));
            float arm = middle + MathHelper.Lerp(from, to, k);
            rig.Reach(Pair.Warrior, hand, World(arm), 102f, 1f);
            rig.Aim(sword, World(arm + MathHelper.Lerp(-40f, 14f, k) * way), 1f);
            cutting[hand == Front ? 2 : 1] = t <= at + CutTicks;
        }

        private void PoseBlades(int t)
        {
            rig.Tuck = 1f;
            Swing(Front, t, 6, CutAt(0), -128f, 72f);
            Swing(Back, t, CutAt(0), CutAt(1), -122f, 74f);
            Swing(Front, t, CutAt(1), CutAt(2), -132f, 58f);
            Swing(Back, t, CutAt(1) + CutTicks + 9, CutAt(2), 112f, -78f);
        }

        private void PoseDescent(int t)
        {
            rig.Tuck = 1f;

            if (landed > 0)
            {
                // Leaning on both of them, buried.
                Plant(66f, 0.4f);
                rig.Nod = 12f;
                rig.Shake = 4f * MathHelper.Clamp(1f - (t - landed) / 12f, 0f, 1f);
                cutting[1] = cutting[2] = t - landed < 3;
                return;
            }

            if (t < Rise + HangTicks - 10)
            {
                rig.Reach(Pair.Warrior, Front, World(-68f), 96f, 0.2f);
                rig.Reach(Pair.Warrior, Back, World(-112f), 96f, 0.2f);
                rig.Aim(Held.SwordFront, World(-100f), 0.2f);
                rig.Aim(Held.SwordBack, World(-80f), 0.2f);
                return;
            }

            Plant(96f, 0.45f);
            cutting[1] = cutting[2] = t >= Rise + HangTicks;
        }

        // Both swords straight down in front of it.
        private void Plant(float far, float speed)
        {
            rig.Reach(Pair.Warrior, Front, World(104f), far, speed);
            rig.Reach(Pair.Warrior, Back, World(76f), far, speed);
            rig.Aim(Held.SwordFront, World(90f), speed);
            rig.Aim(Held.SwordBack, World(90f), speed);
        }

        private void PoseCourt(int t)
        {
            if (t > CourtAt + 18)
            {
                return;
            }

            // One sword to the sky.
            rig.Reach(Pair.Warrior, Front, World(-74f), 102f, 0.22f);
            rig.Aim(Held.SwordFront, World(-90f), 0.22f);
            rig.Nod = -6f;
        }

        private void PoseVerdict(int t)
        {
            rig.PoseBoth(Pair.Mage, 150f, 168f, 0.12f);
            rig.PoseBoth(Pair.Ranger, 104f, 122f, 0.12f);
            rig.PoseBoth(Pair.Summoner, 66f, 58f, 0.12f);

            if (t < StrikeAt)
            {
                rig.Reach(Pair.Warrior, Front, World(-66f), 98f, 0.18f);
                rig.Reach(Pair.Warrior, Back, World(-114f), 98f, 0.18f);
                rig.Aim(Held.SwordFront, World(-122f), 0.18f);
                rig.Aim(Held.SwordBack, World(-58f), 0.18f);
                rig.Nod = -8f;
                rig.Shake = 2f * MathHelper.Clamp((t - MarkAt) / (float)(StrikeAt - MarkAt), 0f, 1f);
                return;
            }

            float k = EaseOut(MathHelper.Clamp((t - StrikeAt) / 9f, 0f, 1f));
            rig.Reach(Pair.Warrior, Front, World(MathHelper.Lerp(-66f, 52f, k)), 102f, 1f);
            rig.Reach(Pair.Warrior, Back, World(MathHelper.Lerp(-114f, -232f, k)), 102f, 1f);
            rig.Aim(Held.SwordFront, World(MathHelper.Lerp(-122f, 64f, k)), 1f);
            rig.Aim(Held.SwordBack, World(MathHelper.Lerp(-58f, -244f, k)), 1f);
        }

        // The hand over the tome lifts it; it burns.
        private void PoseTome(float high)
        {
            rig.Pose(Pair.Mage, Front, 128f, 146f, 0.16f);
            rig.TomeLift = high;
        }

        private void PoseRunes(int t)
        {
            int since = t - RuneAt;

            if (Boss.Phase == 3 && since > 0 && since < RuneEvery * RuneCount)
            {
                since %= RuneEvery;
            }

            // Up, and down on nothing: the ground answers.
            bool down = since >= 0 && since < (Boss.Phase == 3 ? 6 : 14);
            rig.Reach(Pair.Mage, Back, World(-108f), down ? 46f : 104f, down ? 0.6f : 0.22f);
            rig.Aim(Held.Staff, World(-90f), 0.3f);
        }

        private void PoseRay(int t)
        {
            float angle = t < RayLock ? aim[(int)Pair.Mage] : RayAngle(t);
            burning = t >= RayFrom && t < RayFrom + RayTicks;
            float speed = burning ? 1f : t >= RayLock ? 0.35f : 0.16f;
            rig.Reach(Pair.Mage, Back, World(angle), RayArm, speed);
            rig.Aim(Held.Staff, World(angle), speed);

            if (t >= RayLock && !Main.dedServ && !burning && t < RayFrom)
            {
                // The light gathers in its star.
                Vector2 at = rig.Orb + Main.rand.NextVector2CircularEdge(34f, 34f);
                ParticleSystem.Spawn(new PixelParticle(at, (rig.Orb - at) / 12f, PrototypeShotColors.SparkOf(PrototypeShotColors.Mage), 12) { Drag = 1f });
            }
        }

        private void PoseStars()
        {
            rig.PoseBoth(Pair.Mage, 158f, 176f, 0.14f);
            rig.Aim(Held.Staff, World(-90f), 0.14f);
            rig.TomeLift = 34f;
            rig.Nod = -8f;
        }

        // The bow on its aim, the string drawn as far as 'k' and three arrows on it.
        private void DrawTheBow(float angle, float k, float speed)
        {
            rig.Reach(Pair.Ranger, Front, World(angle), 90f, speed);
            rig.Aim(Held.Bow, World(angle), speed);
            rig.Drawn = Math.Max(0.02f, k);
            rig.Nocked = k > 0.05f ? 3 : 0;

            // The sword on that side out of its way.
            if (!Fighting(Pair.Warrior))
            {
                rig.Pose(Pair.Warrior, Front, 34f, 2f);
                rig.Aim(Held.SwordFront, World(100f), 0.16f);
            }
        }

        private void PoseVolley(int t)
        {
            float k = 0f;

            for (int n = 0; n < ShotCount; n++)
            {
                if (t >= ShotAt(n) - DrawTicks && t < ShotAt(n))
                {
                    k = EaseOut((t - (ShotAt(n) - DrawTicks)) / (DrawTicks - 4f));
                }
            }

            DrawTheBow(aim[(int)Pair.Ranger], MathHelper.Clamp(k, 0f, 1f), 0.24f);
        }

        private void PoseRain(int t)
        {
            if (t > SkyShot + 14)
            {
                return;
            }

            DrawTheBow(-82f, t < SkyShot ? MathHelper.Clamp((t - 6f) / 14f, 0f, 1f) : 0f, 0.24f);
        }

        private void PoseLash(int t)
        {
            rig.Tuck = 0.8f;

            for (int n = 0; n < CrackCount; n++)
            {
                int from = CrackFrom(n);
                int after = n == 0 ? 0 : CrackFrom(n - 1) + CrackAt;

                if (t <= after || t > from + CrackAt + 8)
                {
                    continue;
                }

                float middle = aim[(int)Pair.Summoner];
                rig.WhipLoose = true;

                if (t < from)
                {
                    // Back, over its head.
                    rig.Reach(Pair.Summoner, Back, World(middle - 150f), 92f, 0.18f);
                    rig.Aim(Held.Whip, World(middle - 172f), 0.18f);
                }
                else
                {
                    float k = MathHelper.Clamp((t - from) / (float)CrackTicks, 0f, 1f);
                    k = k * k * (3f - 2f * k);
                    rig.Reach(Pair.Summoner, Back, World(middle + MathHelper.Lerp(-150f, 4f, k)), 102f, 1f);
                    rig.Aim(Held.Whip, World(middle + MathHelper.Lerp(-172f, 0f, k)), 1f);
                    cutting[3] = t > from + 6 && t <= from + CrackAt + 6;
                }
            }
        }

        private void PoseCall(float up) => rig.Reach(Pair.Summoner, Front, World(up), 100f, 0.2f);

        private void PoseCage(int t)
        {
            // Round and round over its head.
            rig.Reach(Pair.Summoner, Back, World(-96f), 100f, 0.2f);
            rig.WhipLoose = true;
            rig.Aim(Held.Whip, World(-90f + t * 13f), t < 10 ? 0.3f : 1f);
            PoseCall(-20f);
        }

        // ==========================================================================================
        // The entrance (D-071): the four Souls come first. Four fires fall from the sky, each its own colour, and
        // circle one spot of the air, closer and closer; where they meet a halo lights and the vessel is inside
        // it, every arm folded. Then each Soul opens its pair, one after another, and it is whole. Nothing in the
        // entrance can hurt or be hurt.
        // ==========================================================================================

        private const int FiresMeet = 58;
        private const int FirstPair = 80;
        private const int PairEvery = 13;
        private const int AllOpen = FirstPair + 4 * PairEvery;
        private static readonly Pair[] Opening = { Pair.Summoner, Pair.Warrior, Pair.Ranger, Pair.Mage };

        private static Vector2 Meeting(Vector2 spot, int side) => spot + new Vector2(side * 250f, -266f);

        protected override Vector2 ArrivalCenter(int t, Vector2 spot, int side) =>
            Meeting(spot, side) + new Vector2(0f, 4f * (float)Math.Sin(t * 0.06f));

        protected override float ArrivalAlpha(int t) => (t - FiresMeet) / 14f;

        // Where fire i is at tick t: down out of the sky, then round the meeting place.
        private static Vector2 FireAt(int i, int t, Vector2 middle)
        {
            float k = MathHelper.Clamp(t / (float)FiresMeet, 0f, 1f);
            float round = i * MathHelper.PiOver2 + 0.6f + t * 0.055f + 3.4f * k * k;
            float far = MathHelper.Lerp(210f, 6f, k * k);
            float drop = MathHelper.Clamp(t / 26f, 0f, 1f);
            return middle + round.ToRotationVector2() * far + new Vector2(0f, -760f * (1f - EaseOut(drop)));
        }

        protected override void ArrivalEffects(int t, Vector2 spot, int side)
        {
            Vector2 middle = Meeting(spot, side);

            if (t == 1)
            {
                SoundEngine.PlaySound(SoundID.Item9 with { Pitch = -0.5f, Volume = 0.8f }, middle);
            }

            if (t < FiresMeet)
            {
                for (int i = 0; i < 4 && !Main.dedServ; i++)
                {
                    float whose = PrototypeWholeRig.ColourOf((Pair)i);
                    ParticleSystem.Spawn(new PixelParticle(FireAt(i, t, middle), Main.rand.NextVector2Circular(0.6f, 0.6f), PrototypeShotColors.Of(whose), 26) { Drag = 0.95f });
                }

                if (t % 14 == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item4 with { Pitch = -0.8f + t / 14 * 0.2f, Volume = 0.35f }, middle);
                }
            }
            else if (t == FiresMeet)
            {
                SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.3f }, middle);
                SoundEngine.PlaySound(SoundID.Item122 with { Pitch = -0.4f, Volume = 0.7f }, middle);
                ParticleBursts.Flash(middle, Boss.Light, 3, 9, 20);
                ParticleBursts.Ring(middle, Boss.Light, 20f, 320f, 30, 3);
            }

            for (int i = 0; i < 4; i++)
            {
                if (t != FirstPair + i * PairEvery)
                {
                    continue;
                }

                Pair pair = Opening[i];
                Color colour = PrototypeShotColors.Of(PrototypeWholeRig.ColourOf(pair));
                SoundEngine.PlaySound(SoundID.Item4 with { Pitch = -0.4f + 0.25f * i, Volume = 0.7f }, middle);

                for (int which = 0; which < 2 && !Main.dedServ; which++)
                {
                    ParticleBursts.Ring(rig.Shoulder(pair, which), colour, 6f, 90f, 18, 2);
                    ParticleBursts.Sparks(rig.Shoulder(pair, which), colour, 12, 7f, 24);
                }
            }

            // Whole: both swords ring together.
            if (t == AllOpen + 10)
            {
                SoundEngine.PlaySound(SoundID.Roar with { Pitch = 0.1f, Volume = 0.8f }, middle);
                SoundEngine.PlaySound(SoundID.Item37 with { Pitch = -0.4f }, middle);
                ParticleBursts.Ring(middle, Boss.Light, 40f, 420f, 34, 3);

                if (!Main.dedServ)
                {
                    ShotFx.Punch(middle, 9f, 22);
                }
            }
        }

        private void PoseArrival(int t)
        {
            // Folded: the arms crossed over its chest, the swords down, the legs drawn up.
            for (int i = 0; i < 4; i++)
            {
                Pair pair = Opening[i];
                int own = t - (FirstPair + i * PairEvery);

                if (own < 0)
                {
                    rig.PoseBoth(pair, 24f + 8f * i, -112f, 1f);
                }
                else if (own < 24)
                {
                    rig.Burn(pair, 1f);
                    rig.Crowned = pair;
                }
            }

            if (t < FirstPair + PairEvery)
            {
                rig.Aim(Held.SwordFront, World(98f), 1f);
                rig.Aim(Held.SwordBack, World(82f), 1f);
            }

            rig.Tuck = t < AllOpen ? 1f : 0f;
            rig.Nod = t < FirstPair ? 16f : 0f;
        }

        protected override void DrawArrival(SpriteBatch spriteBatch, Vector2 screenPos, int t, Vector2 spot, int side)
        {
            Vector2 middle = Meeting(spot, side);
            Darken(spriteBatch, 0.38f * MathHelper.Clamp(t / 24f, 0f, 1f) * MathHelper.Clamp((AllOpen + 16 - t) / 24f, 0f, 1f));

            if (t < FiresMeet)
            {
                for (int i = 0; i < 4; i++)
                {
                    Color colour = PrototypeShotColors.Of(PrototypeWholeRig.ColourOf((Pair)i));
                    Vector2 at = FireAt(i, t, middle);
                    ShotFx.Halo(at, colour, 3, 0.7f);
                    ShotFx.Flare(at, Color.White, 5, 0.9f);

                    for (int back = 1; back < 5; back++)
                    {
                        ShotFx.Arc(spriteBatch, FireAt(i, Math.Max(0, t - back), middle), FireAt(i, Math.Max(0, t - back + 1), middle), screenPos, ShotFx.Light(colour), 0f, 0, 0.8f - 0.15f * back, 2);
                    }
                }
            }

            // The ring its halo lights in.
            float lit = MathHelper.Clamp((t - 20f) / 30f, 0f, 1f) * MathHelper.Clamp((FirstPair + 10f - t) / 20f, 0f, 1f);
            LightRing(spriteBatch, screenPos, middle + new Vector2(0f, -100f), 113f, 113f, SoulColour, 0.8f * lit, 2, 40, t * 0.03f);
        }

        // ==========================================================================================
        // Drawing over the body
        // ==========================================================================================

        // While its Souls are quiet its core shows where to strike: a ring that closes on it, over and over.
        public override void Draw(SpriteBatch spriteBatch, Vector2 screenPos, Color tint, float opacity, int dying)
        {
            if (dying >= 0 || !Resting || Boss.ActionTimer >= QuietTicks)
            {
                return;
            }

            float k = Boss.ActionTimer % 30 / 30f;
            LightRing(spriteBatch, screenPos, rig.Soul, 66f - 40f * k, 66f - 40f * k, SoulColour, 0.7f * k * opacity, 1, 28);
        }
    }
}
