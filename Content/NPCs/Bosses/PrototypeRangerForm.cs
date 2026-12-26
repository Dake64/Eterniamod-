using System.IO;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Bosses;

namespace Eternia.Content.NPCs.Bosses
{
    // PROTOTYPE-01 AS A RANGER: THE VESSEL OF THE BOW (D-070, 2026-12-18; docs/prototype01-forms.md
    // section 5). Woken by a Ranger, the vessel copies it: a lean hunter of bone, a violet hood behind
    // its skull, a long torn cloak, a mantle of bone feathers, a quiver of bone arrows on its back, its
    // chain worn as a bandolier -- and a longbow of bone vertebrae whose STRING is a length of its own
    // chain, burning (D-056: it never loses its chains). It keeps its distance and moves away when you
    // close in, and every shot is warned first (the bow is drawn and the arrow's point glints, or a
    // line marks the path).
    //
    //   * VOLLEY: it draws, the point glints, and it looses 3 / 4 / 5 arrows one after another, each
    //     aimed at you; phase 3 draws and looses twice.
    //   * MARKED SHOT: a full draw; a faint line follows you, then locks and flares -- the line stops
    //     following you: move -- and a piercing shot crosses the screen down it. 1 / 2 / 3 shots.
    //   * ARROW RAIN: it shoots into the sky; two lines mark a wide strip of ground under you and
    //     arrows rain down it: leave the strip. Phase 3 marks a second strip where you are when the
    //     first one begins.
    //   * LEAP (phase 2+): it crouches (the point glints), leaps back away from you and looses a fan
    //     of 5 (7) arrows at you in mid-air.
    //   * VAULT (phase 2+, D-079): it somersaults over you to your other side, planting arrows in the ground
    //     as it goes; once it has landed they leap out of the ground at you, in the order it planted them.
    //   * THE LONG NIGHT (phase 3, D-079): the dark falls and it is gone. Its shots come out of the dark
    //     one at a time, each down a line drawn through where you are; then it drops back out of the sky.
    //   * the shared CORE VENT (phase 3), the bow lowered.
    //   * HUNTER'S SWEEP (phase 3): it crosses the sky over you in an arc, shooting all the way --
    //     always at where you were a moment ago: stand still and it hits.
    //
    // Its body is a skeleton of pieces (PrototypeRig): the bow arm turns from its shoulder and aims, and the
    // other arm really draws the string back to a nocked arrow and lets it go. The bow is its own sheet
    // (tools/prototype/ranger.js: "Prototype01_RangerBow"); the string and the nocked arrow are drawn here, a
    // 2x2 pixel at a time. The pose is worked out on every machine from the synced action, step and timer
    // (and the locked aim), so every client sees the same draw.
    public class PrototypeRangerForm : PrototypeForm
    {
        public PrototypeRangerForm(PrototypeBoss boss) : base(boss)
        {
            Rig = new PrototypeRig(boss, Sheet, new PrototypeRig.Pose(9f, 0f, -44f, 30f, 6f, 40f, 34f, -30f, -4f, -46f), scarf: true);
        }

        public override string Sheet => "Prototype01_Ranger";

        public const int Volley = 0;
        public const int Marked = 1;
        public const int Rain = 2;
        public const int Leap = 3;
        public const int Sweep = 4;
        public const int Vault = 5;
        public const int LongNight = 6;

        // Damage before the boss's own scale (01: 0.75) and the Expert / Master step. The shared
        // fight's shots sit between 22 and 30; the Warrior's between 18 and 36; the Mage's 16 to 30.
        private const int ArrowDamage = 20;
        private const int PiercingDamage = 32;
        private const int RainDamage = 18;

        // --- The bow's geometry (texture px; tools/prototype/ranger.js draws to it) -----------------------
        public const float ArmLength = 68f;       // shoulder to the bow's grip

        // The grip in the texture (on its frame's middle row, so a flip keeps it).
        public static readonly Vector2 BowPivot = new Vector2(56f, 116f);

        // The bow's tips, where the string is tied, from its grip: back toward the archer and out
        // along the limbs (the bow lies across the arm); and how far back of the grip a full draw is.
        private const float TipBack = 24f;
        private const float TipOut = 100f;
        private const float FullDraw = 104f;

        // --- Synced: what an attack locked in (SendExtraAI) -------------------------------------
        private float aim;        // the marked shot's angle, in facing space (0 forward, negative up)
        private float sweepSide;  // the Hunter's Sweep: the side it starts from (-1 or 1); the Vault's too
        private Vector2 mark;     // the Vault's middle: where you were when it jumped

        // Server only: the rain's strips, and the shots on their way in the Long Night (only the server spawns
        // the warnings and the arrows).
        private readonly Vector2[] nightFrom = new Vector2[2];
        private readonly float[] nightWay = new float[2];
        private readonly float[] stripX = new float[2];
        private readonly float[] stripTop = new float[2];
        private readonly int[] stripAt = new int[2];
        private int strips;

        // --- The pose, on every machine (visual) -------------------------------------------------
        private float arm = MathHelper.ToRadians(55f);     // the bow arm's angle in facing space
        private float pull;                                // how far the string is drawn (0 to 1)
        private bool tracking;                             // the marked shot's faint line follows you
        private float trackAlpha;

        private static float D(float degrees) => MathHelper.ToRadians(degrees);

        private static float EaseOut(float k) => 1f - (1f - k) * (1f - k) * (1f - k);

        private int Facing => NPC.spriteDirection == 1 ? 1 : -1;

        // An angle in facing space (0 straight ahead, negative up) as a world angle.
        private float World(float facing) => Facing == 1 ? facing : MathHelper.Pi - facing;

        // The facing-space angle from the shoulder toward a point, kept in front of it.
        private float Toward(Vector2 at)
        {
            Vector2 d = at - ShoulderWorld();
            return MathHelper.Clamp((float)System.Math.Atan2(d.Y, d.X * Facing), D(-80f), D(80f));
        }

        private bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        // Whom it shoots at, as every machine knows it (NPC.target travels with the boss).
        private Vector2 TargetCenter
        {
            get
            {
                Player player = NPC.target >= 0 && NPC.target < Main.maxPlayers ? Main.player[NPC.target] : null;
                return player != null && player.active ? player.Center : Boss.Core + new Vector2(Facing * 300f, 0f);
            }
        }

        // Its phrases (D-079). Phase 1: aim, sky, and the leap that opens the ground between you. Phase 2 adds
        // the Vault. Phase 3 opens with the Long Night and closes with the Sweep and its core bare.
        private static readonly int[][] First =
        {
            new[] { FormAction(Volley), FormAction(Marked) },
            new[] { FormAction(Rain), FormAction(Volley) },
            new[] { FormAction(Leap), FormAction(Marked) },
        };

        private static readonly int[][] Second =
        {
            new[] { FormAction(Vault), FormAction(Volley) },
            new[] { FormAction(Marked), FormAction(Leap), FormAction(Rain) },
            new[] { FormAction(Volley), FormAction(Vault), FormAction(Marked) },
        };

        private static readonly int[][] Third =
        {
            new[] { FormAction(LongNight), FormAction(Volley) },
            new[] { FormAction(Vault), FormAction(Leap), FormAction(Marked) },
            new[] { FormAction(Rain), FormAction(Sweep), PrototypeBoss.CoreVentAction },
        };

        protected override int[][] Score(int phase) => phase == 1 ? First : phase == 2 ? Second : Third;

        // It waits far away and at your height, and it is quick: a Ranger keeps its distance.
        public override bool Reposition(Player player, int phase, out Vector2 anchor, out float speed, out int hover)
        {
            float side = Boss.Core.X < player.Center.X ? -1f : 1f;
            anchor = player.Center + new Vector2(side * 460f, -60f);
            speed = (phase == 3 ? 12f : phase == 2 ? 10.5f : 9f) * Boss.Speed;
            hover = phase == 3 ? 26 : phase == 2 ? 36 : 50;
            return true;
        }

        // A draw, a leap and the rain's first shot keep the side they began on.
        public override bool HoldsFacing =>
            Resting || (Boss.CurrentAction == FormAction(Vault) && Boss.Step < 2) ||
            Boss.CurrentAction == FormAction(Leap) ||
            ((Boss.CurrentAction == FormAction(Volley) || Boss.CurrentAction == FormAction(Marked)) && Boss.Step > 0) ||
            (Boss.CurrentAction == FormAction(Rain) && Boss.Step == 0);

        public override void Act(int attack, Player player)
        {
            switch (attack)
            {
                case Volley: DoVolley(player); break;
                case Marked: DoMarked(player); break;
                case Rain: DoRain(player); break;
                case Leap: DoLeap(player); break;
                case Sweep: DoSweep(player); break;
                case Vault: DoVault(player); break;
                case LongNight: DoLongNight(player); break;
                default: Boss.Done(); break;
            }
        }

        // ==========================================================================================
        // The attacks
        // ==========================================================================================

        private int DrawTicks => Boss.Phase == 3 ? 18 : Boss.Phase == 2 ? 24 : 30;
        private int VolleyCount => Boss.Phase == 3 ? 5 : Boss.Phase == 2 ? 4 : 3;
        private const int ShotEvery = 6;
        private const float ArrowSpeed = 13f;

        private void DoVolley(Player player)
        {
            int t = Boss.ActionTimer;

            switch (Boss.Step)
            {
                case 0:
                    // To its range, a little above you.
                    float side = Boss.Core.X < player.Center.X ? -1f : 1f;
                    Boss.Move(player.Center + new Vector2(side * 440f, -40f), 10f * Boss.Speed, 0.35f);

                    if (t >= 24)
                    {
                        Boss.Next(1);
                    }

                    break;

                case 1:
                    // The draw; the point glints before the first arrow.
                    NPC.velocity *= 0.85f;

                    if (t == 1)
                    {
                        DrawSound();
                    }

                    if (t == DrawTicks - 8)
                    {
                        Glint();
                    }

                    if (t >= DrawTicks)
                    {
                        Boss.Next(2);
                    }

                    break;

                case 2:
                    NPC.velocity *= 0.85f;

                    if (t % ShotEvery == 0 && t / ShotEvery <= VolleyCount)
                    {
                        LooseSound();

                        if (Server)
                        {
                            float spread = Main.rand.NextFloat(-0.06f, 0.06f);
                            Vector2 from = Grip(Toward(player.Center));
                            Vector2 velocity = (player.Center - from).SafeNormalize(Vector2.UnitX).RotatedBy(spread) * ArrowSpeed;
                            Shoot(from, velocity, ModContent.ProjectileType<PrototypeBoneArrow>(), ArrowDamage, 0f);
                        }
                    }

                    if (t >= VolleyCount * ShotEvery + 10)
                    {
                        // Phase 3 draws and looses a second time.
                        if (Boss.Phase >= 3 && Boss.Reps == 0)
                        {
                            Boss.Reps = 1;
                            Boss.Next(1);
                        }
                        else
                        {
                            Boss.Next(3);
                        }
                    }

                    break;

                default:
                    NPC.velocity *= 0.9f;

                    if (t >= 20)
                    {
                        Boss.Done();
                    }

                    break;
            }
        }

        private int TrackTicks => Boss.Phase == 3 ? 28 : Boss.Phase == 2 ? 34 : 40;
        private int LockTicks => Boss.Phase == 3 ? 15 : Boss.Phase == 2 ? 18 : 22;
        private int MarkedShots => Boss.Phase;
        private const float PiercingSpeed = 26f;

        private void DoMarked(Player player)
        {
            int t = Boss.ActionTimer;

            switch (Boss.Step)
            {
                case 0:
                    // Far off to one side, a little above.
                    float side = Boss.Core.X < player.Center.X ? -1f : 1f;
                    Boss.Move(player.Center + new Vector2(side * 520f, -90f), 10f * Boss.Speed, 0.35f);

                    if (t >= 26)
                    {
                        Boss.Next(1);
                    }

                    break;

                case 1:
                    // The full draw, a faint line following you (drawn on every client).
                    NPC.velocity *= 0.8f;

                    if (t == 1)
                    {
                        DrawSound();
                    }

                    if (t >= TrackTicks)
                    {
                        // The line locks and flares: it stops following you.
                        if (Server)
                        {
                            aim = Toward(player.Center);
                            NPC.netUpdate = true;
                            Warn(Grip(aim), World(aim), 1600f, LockTicks);
                        }

                        Glint();
                        Boss.Next(2);
                    }

                    break;

                case 2:
                    NPC.velocity *= 0.8f;

                    if (t >= LockTicks)
                    {
                        SoundEngine.PlaySound(SoundID.Item5 with { Pitch = -0.6f }, Boss.Core);
                        SoundEngine.PlaySound(SoundID.Item40 with { Pitch = -0.4f, Volume = 0.7f }, Boss.Core);

                        if (Server)
                        {
                            Vector2 velocity = World(aim).ToRotationVector2() * PiercingSpeed;
                            Shoot(Grip(aim), velocity, ModContent.ProjectileType<PrototypePiercingShot>(), PiercingDamage, 0f);
                        }

                        if (!Main.dedServ)
                        {
                            ParticleBursts.Flash(Grip(aim), Color.White, 1, 4, 12);
                            ParticleBursts.Sparks(Grip(aim), Boss.Light, 10, 6f, 18);
                        }

                        // A kick back from the shot.
                        NPC.velocity -= World(aim).ToRotationVector2() * 4f;
                        Boss.Reps++;
                        Boss.Next(Boss.Reps < MarkedShots ? 1 : 3);
                    }

                    break;

                default:
                    NPC.velocity *= 0.9f;

                    if (t >= 24)
                    {
                        Boss.Done();
                    }

                    break;
            }
        }

        private int StripWarning => Boss.Phase == 3 ? 42 : Boss.Phase == 2 ? 48 : 54;
        private int StripHalf => Boss.Phase == 3 ? 150 : Boss.Phase == 2 ? 140 : 130;
        private const int RainTicks = 42;
        private const float RainDrop = 640f;
        private const float RainSpeed = 16f;
        private const int SkyShot = 24;

        private void DoRain(Player player)
        {
            int t = Boss.ActionTimer;
            int fall = (int)(RainDrop / RainSpeed);

            switch (Boss.Step)
            {
                case 0:
                    // It draws up at the sky and looses a spray of arrows into it.
                    NPC.velocity *= 0.88f;

                    if (t == 1)
                    {
                        DrawSound();
                    }

                    if (t == SkyShot - 8)
                    {
                        Glint();
                    }

                    if (t == SkyShot)
                    {
                        LooseSound();

                        if (Server)
                        {
                            for (int i = 0; i < 5; i++)
                            {
                                Vector2 velocity = new Vector2(0f, -18f).RotatedBy(MathHelper.Lerp(-0.25f, 0.25f, i / 4f));
                                Shoot(Grip(D(-75f)), velocity, ModContent.ProjectileType<PrototypeBoneArrow>(), ArrowDamage, 0f);
                            }

                            strips = 0;
                            MarkStrip(player, 0);
                        }

                        Boss.Next(1);
                    }

                    break;

                case 1:
                    NPC.velocity *= 0.9f;
                    int first = StripWarning - fall;

                    // Phase 3: a second strip where you fled to, marked as the first one's arrows land.
                    if (t == StripWarning && Boss.Phase >= 3 && Server)
                    {
                        MarkStrip(player, t);
                    }

                    if (Server)
                    {
                        for (int s = 0; s < strips; s++)
                        {
                            int begins = stripAt[s] + first;

                            if (t >= begins && t < begins + RainTicks && (t - begins) % 3 == 0)
                            {
                                for (int k = 0; k < 2; k++)
                                {
                                    Vector2 at = new Vector2(stripX[s] + Main.rand.NextFloat(-StripHalf, StripHalf), stripTop[s]);
                                    Shoot(at, new Vector2(0f, RainSpeed), ModContent.ProjectileType<PrototypeBoneArrow>(), RainDamage, 1f);
                                }
                            }
                        }
                    }

                    if (t % 8 == 0 && t >= first)
                    {
                        SoundEngine.PlaySound(SoundID.Item5 with { Pitch = 0.4f, Volume = 0.35f }, player.Center);
                    }

                    int last = Boss.Phase >= 3 ? StripWarning : 0;

                    if (t >= last + StripWarning + RainTicks)
                    {
                        Boss.Next(2);
                    }

                    break;

                default:
                    NPC.velocity *= 0.9f;

                    if (t >= 20)
                    {
                        Boss.Done();
                    }

                    break;
            }
        }

        // A strip of ground where the arrows will fall, marked at tick `at` of the rain: two lines
        // down its edges, for as long as it takes the first arrows to land.
        private void MarkStrip(Player player, int at)
        {
            if (!Server || strips >= stripX.Length)
            {
                return;
            }

            stripX[strips] = player.Center.X;
            stripTop[strips] = player.Center.Y - RainDrop;
            stripAt[strips] = at;

            if (Server)
            {
                foreach (float edge in new[] { -StripHalf, StripHalf })
                {
                    Warn(new Vector2(stripX[strips] + edge, stripTop[strips]), MathHelper.PiOver2, 1100f, StripWarning);
                }
            }

            strips++;
        }

        private const int Crouch = 18;
        private const int LooseInAir = 8;

        private void DoLeap(Player player)
        {
            int t = Boss.ActionTimer;

            switch (Boss.Step)
            {
                case 0:
                    NPC.velocity *= 0.8f;

                    if (t == 1)
                    {
                        DrawSound();
                    }

                    if (t == 6)
                    {
                        Glint();
                    }

                    if (t >= Crouch)
                    {
                        // Back and up, away from you.
                        float away = Boss.Core.X < player.Center.X ? -1f : 1f;
                        NPC.velocity = new Vector2(away * 15f, -7f);
                        NPC.netUpdate = true;
                        SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.4f }, Boss.Core);

                        if (!Main.dedServ)
                        {
                            ParticleBursts.Puff(Boss.Core + new Vector2(0f, 90f), Boss.Light, 6, 24);
                        }

                        Boss.Next(1);
                    }

                    break;

                case 1:
                    NPC.velocity *= 0.93f;

                    if (t == LooseInAir)
                    {
                        LooseSound();

                        Fan(player, Boss.Phase >= 3 ? 7 : 5);
                    }

                    if (t >= 30)
                    {
                        Boss.Next(2);
                    }

                    break;

                default:
                    NPC.velocity *= 0.9f;

                    if (t >= 16)
                    {
                        Boss.Done();
                    }

                    break;
            }
        }

        private const int SweepTicks = 110;
        private const int SweepEvery = 6;
        private const float SweepWidth = 430f;
        private const float SweepLag = 12f;

        private void DoSweep(Player player)
        {
            int t = Boss.ActionTimer;

            switch (Boss.Step)
            {
                case 0:
                    if (t == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Roar with { Pitch = 0.1f }, Boss.Core);
                    }

                    // To one end of the arc; the server fixes which end and sends it.
                    if (t == 2 && Server)
                    {
                        sweepSide = Boss.Core.X < player.Center.X ? -1f : 1f;
                        NPC.netUpdate = true;
                    }

                    float side = sweepSide == 0f ? -1f : sweepSide;
                    Boss.Move(player.Center + new Vector2(side * SweepWidth, -150f), 12f * Boss.Speed, 0.5f);

                    if (t == 16)
                    {
                        Glint();
                    }

                    if (t >= 26)
                    {
                        DrawSound();
                        Boss.Next(1);
                    }

                    break;

                case 1:
                {
                    // Over you from one side to the other, high in the middle.
                    float k = t / (float)SweepTicks;
                    float theta = MathHelper.Pi * k;
                    float s = sweepSide == 0f ? -1f : sweepSide;
                    Vector2 spot = player.Center + new Vector2(s * SweepWidth * (float)System.Math.Cos(theta), -150f - 130f * (float)System.Math.Sin(theta));
                    Boss.Move(spot, 16f * Boss.Speed, 0.9f);

                    if (t % SweepEvery == 0 && t < SweepTicks - 6)
                    {
                        SoundEngine.PlaySound(SoundID.Item5 with { Pitch = 0.2f, Volume = 0.5f }, Boss.Core);

                        if (Server)
                        {
                            // At where you were a moment ago: keep moving and the stream trails you.
                            Vector2 was = player.Center - player.velocity * SweepLag;
                            Vector2 from = Grip(Toward(was));
                            Shoot(from, (was - from).SafeNormalize(Vector2.UnitY) * 14f, ModContent.ProjectileType<PrototypeBoneArrow>(), ArrowDamage, 0f);
                        }
                    }

                    if (t >= SweepTicks)
                    {
                        Boss.Next(2);
                    }

                    break;
                }

                default:
                    NPC.velocity *= 0.9f;

                    if (t >= 30)
                    {
                        Boss.Done();
                    }

                    break;
            }
        }

        // ---- the Vault --------------------------------------------------------------------------------

        private const int VaultCrouch = 20;
        private const int VaultTicks = 46;
        private const float VaultWidth = 400f;
        private const float VaultHeight = 300f;
        private const int PlantEvery = 6;
        private const int PlantFirst = 6;
        private const int Planted = 6;
        private const int AnswerAfter = 24;       // from the landing to the first arrow's leap
        private const int AnswerEvery = 9;

        private void DoVault(Player player)
        {
            int t = Boss.ActionTimer;

            switch (Boss.Step)
            {
                case 0:
                    NPC.velocity *= 0.8f;

                    if (t == 4)
                    {
                        Glint();
                    }

                    if (t >= VaultCrouch)
                    {
                        if (Server)
                        {
                            sweepSide = Boss.Core.X < player.Center.X ? -1f : 1f;
                            mark = player.Center;
                            NPC.netUpdate = true;
                        }

                        SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.5f }, Boss.Core);

                        if (!Main.dedServ)
                        {
                            ParticleBursts.Puff(Boss.Core + new Vector2(0f, 190f), new Color(90, 86, 104), 8, 40);
                        }

                        Boss.Next(1);
                    }

                    break;

                case 1:
                {
                    float k = MathHelper.Clamp(t / (float)VaultTicks, 0f, 1f);
                    float s = sweepSide == 0f ? -1f : sweepSide;
                    Vector2 goal = mark + new Vector2(s * VaultWidth * (1f - 2f * k), -110f - VaultHeight * 4f * k * (1f - k));
                    NPC.velocity = Vector2.Clamp(goal - Boss.Core, new Vector2(-30f), new Vector2(30f));

                    int n = (t - PlantFirst) / PlantEvery;

                    if (t >= PlantFirst && (t - PlantFirst) % PlantEvery == 0 && n < Planted)
                    {
                        SoundEngine.PlaySound(SoundID.Item5 with { Pitch = 0.3f, Volume = 0.6f }, Boss.Core);

                        if (Server)
                        {
                            int answers = VaultTicks - t + AnswerAfter + n * AnswerEvery;
                            Vector2 from = Boss.Core + new Vector2(0f, 40f);
                            Projectile.NewProjectile(
                                NPC.GetSource_FromAI(), from, new Vector2(0f, 17f),
                                ModContent.ProjectileType<PrototypePlantedArrow>(),
                                PrototypeBoss.Damage((int)(ArrowDamage * Boss.DamageScale)), 0f, Main.myPlayer, answers, FindGround(from.X, mark.Y - 60f), Boss.Colour);
                        }
                    }

                    if (t >= VaultTicks)
                    {
                        NPC.velocity = new Vector2(-s * 5f, 6f);
                        SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.1f, Volume = 0.5f }, Boss.Core);
                        Boss.Next(2);
                    }

                    break;
                }

                default:
                    NPC.velocity *= 0.86f;

                    if (t >= AnswerAfter + Planted * AnswerEvery - 6)
                    {
                        Boss.Done();
                    }

                    break;
            }
        }

        // ---- the Long Night -----------------------------------------------------------------------------

        private const int NightFalls = 34;
        private const int NightBeat = 32;
        private const int NightAim = 28;          // from the line to the shot
        private const int NightShots = 7;
        private const int NightEnds = NightShots * NightBeat + 10;
        private const int DropsIn = 20;

        private void DoLongNight(Player player)
        {
            int t = Boss.ActionTimer;

            switch (Boss.Step)
            {
                case 0:
                    NPC.velocity *= 0.8f;

                    if (t == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Roar with { Pitch = 0.2f }, Boss.Core);
                    }

                    if (t == 14)
                    {
                        NPC.velocity = new Vector2(0f, -26f);
                        SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.6f }, Boss.Core);
                    }

                    if (t > 14)
                    {
                        NPC.velocity = new Vector2(0f, -22f);
                    }

                    if (t >= NightFalls)
                    {
                        Boss.Next(1);
                    }

                    break;

                case 1:
                {
                    // Gone, it stays near you (hidden, and nothing can touch it), so its shots are always seen.
                    NPC.velocity = (player.Center + new Vector2(0f, -240f) - Boss.Core) * 0.2f;
                    int shot = t / NightBeat;
                    int local = t % NightBeat;

                    if (local == 1 && shot < NightShots)
                    {
                        SoundEngine.PlaySound(SoundID.Item7 with { Pitch = -0.6f, Volume = 0.8f }, player.Center);

                        if (Server)
                        {
                            // From one side and then the other, never out of the ground; every second one is
                            // aimed ahead of you.
                            float side = shot % 2 == 0 ? 1f : -1f;
                            float down = D(Main.rand.NextFloat(4f, 62f));
                            Vector2 way = new Vector2(side * (float)System.Math.Cos(down), (float)System.Math.Sin(down));
                            Vector2 at = player.Center + (shot % 2 == 1 ? player.velocity * 14f : Vector2.Zero);
                            nightFrom[shot % 2] = at - way * 640f;
                            nightWay[shot % 2] = way.ToRotation();
                            Warn(nightFrom[shot % 2], nightWay[shot % 2], 1500f, NightAim);
                        }
                    }

                    // The shot of this beat.
                    if (local == 1 + NightAim && shot < NightShots)
                    {
                        SoundEngine.PlaySound(SoundID.Item5 with { Pitch = -0.6f }, player.Center);
                        SoundEngine.PlaySound(SoundID.Item40 with { Pitch = -0.4f, Volume = 0.6f }, player.Center);

                        if (Server)
                        {
                            Shoot(nightFrom[shot % 2], nightWay[shot % 2].ToRotationVector2() * PiercingSpeed, ModContent.ProjectileType<PrototypePiercingShot>(), PiercingDamage, 0f);
                        }
                    }

                    if (t >= NightEnds)
                    {
                        // It comes back out of the sky, to one side of you.
                        if (Server)
                        {
                            float side = Main.rand.NextBool() ? 1f : -1f;
                            NPC.Center += player.Center + new Vector2(side * 380f, -460f) - Boss.Core;
                            NPC.velocity = new Vector2(0f, 12f);
                            NPC.netUpdate = true;
                        }

                        Boss.Next(2);
                    }

                    break;
                }

                case 2:
                    NPC.velocity = new Vector2(0f, MathHelper.Lerp(13f, 9f, t / (float)DropsIn));

                    if (t == DropsIn - 8)
                    {
                        Glint();
                    }

                    if (t >= DropsIn)
                    {
                        LooseSound();
                        Fan(player, 7);
                        Boss.Next(3);
                    }

                    break;

                default:
                    NPC.velocity = t < 14 ? new Vector2(0f, 9f) : NPC.velocity * 0.8f;

                    if (t >= 34)
                    {
                        Boss.Done();
                    }

                    break;
            }
        }

        // How dark it is (0 to 1).
        private float Darkness()
        {
            if (Boss.CurrentAction != FormAction(LongNight) || Boss.Dying)
            {
                return 0f;
            }

            int t = Boss.ActionTimer;
            return Boss.Step == 0 ? MathHelper.Clamp(t / (float)NightFalls, 0f, 1f) : Boss.Step == 1 ? 1f : Boss.Step == 2 ? 1f - 0.6f * t / DropsIn : 0.4f * (1f - MathHelper.Clamp(t / 20f, 0f, 1f));
        }

        public override void DrawBehind(SpriteBatch spriteBatch, Vector2 screenPos, Color tint, float opacity)
        {
            float dark = Darkness();

            if (dark <= 0f)
            {
                return;
            }

            // Over the sky, the ground and the creatures; you, drawn after, stand lit in it.
            Darken(spriteBatch, 0.62f * dark);

            // Its eyes, in the dark on the side the next shot comes from.
            if (Boss.Step == 1)
            {
                int shot = Boss.ActionTimer / NightBeat;
                float local = (Boss.ActionTimer % NightBeat) / (float)NightBeat;
                float side = shot % 2 == 0 ? -1f : 1f;
                float blink = shot < NightShots ? MathHelper.Clamp(local * 5f, 0f, 1f) * MathHelper.Clamp((1f - local) * 5f, 0f, 1f) : 0f;
                Vector2 eyes = TargetCenter + new Vector2(side * (330f + 24f * (shot % 3)), -170f - 34f * (shot % 4));

                foreach (float dx in new[] { -9f, 9f })
                {
                    ShotFx.Halo(eyes + new Vector2(dx, 0f), Boss.Light, 1, 0.7f * blink);
                    ShotFx.Flare(spriteBatch, eyes + new Vector2(dx, 0f), screenPos, ShotFx.Light(Color.White), 3, blink, false);
                }
            }
        }

        // A fan of arrows at you.
        private void Fan(Player player, int n)
        {
            if (!Server)
            {
                return;
            }

            Vector2 from = Grip(Toward(player.Center));
            float middle = (player.Center - from).ToRotation();

            for (int i = 0; i < n; i++)
            {
                float angle = middle + MathHelper.Lerp(-0.44f, 0.44f, i / (float)(n - 1));
                Shoot(from, angle.ToRotationVector2() * 12f, ModContent.ProjectileType<PrototypeBoneArrow>(), ArrowDamage, 0f);
            }
        }

        // Every arrow and shot, spawned for everyone by the server in the Prototype's colour.
        private void Shoot(Vector2 from, Vector2 velocity, int type, int damage, float mode)
        {
            if (!Server)
            {
                return;
            }

            Projectile.NewProjectile(
                NPC.GetSource_FromAI(), from, velocity, type,
                PrototypeBoss.Damage((int)(damage * Boss.DamageScale)), 0f, Main.myPlayer, mode, 0f, Boss.Colour);
        }

        // ==========================================================================================
        // Helpers
        // ==========================================================================================

        // The arrow's point flares on the drawn bow: the cue that a shot is coming (every client).
        private void Glint()
        {
            SoundEngine.PlaySound(SoundID.Item9 with { Pitch = 0.5f, Volume = 0.6f }, Boss.Core);

            if (!Main.dedServ)
            {
                Vector2 point = HandWorld() + World(arm).ToRotationVector2() * 24f;
                ParticleBursts.Flash(point, Color.White, 1, 4, 14);
                ParticleBursts.Sparks(point, Boss.Light, 8, 5f, 18);
            }
        }

        // The creak of the draw: a slow, low swish.
        private void DrawSound() =>
            SoundEngine.PlaySound(SoundID.Item7 with { Pitch = -0.6f, Volume = 0.45f }, Boss.Core);

        private void LooseSound()
        {
            SoundEngine.PlaySound(SoundID.Item5 with { Pitch = -0.2f, Volume = 0.8f }, Boss.Core);

            if (!Main.dedServ)
            {
                ParticleBursts.Sparks(HandWorld(), Boss.Light, 4, 4f, 14);
            }
        }

        // ==========================================================================================
        // The pose: worked out every tick on every machine from the synced action, step and timer
        // ==========================================================================================

        private const float RestArm = 55f;

        // How it stands (D-079): side on to draw, one knee down for the shot it takes its time over, thrown
        // back to shoot at the sky, balled up in a somersault.
        private static readonly PrototypeRig.Pose Draws = new PrototypeRig.Pose(-6f, 2f, -32f, 8f, 26f, 34f, 60f, 20f);
        private static readonly PrototypeRig.Pose Sights = new PrototypeRig.Pose(6f, 4f, -84f, 4f, 10f, 88f, 60f, 20f);
        private static readonly PrototypeRig.Pose Skyward = new PrototypeRig.Pose(-24f, -26f, -30f, 20f, 16f, 44f, 60f, 20f);
        private static readonly PrototypeRig.Pose Balled = new PrototypeRig.Pose(38f, 26f, -104f, 60f, -84f, 74f, 60f, 10f);
        private static readonly PrototypeRig.Pose Flies = new PrototypeRig.Pose(-14f, 4f, -58f, 62f, -14f, 78f, 60f, 20f);

        public override void Update()
        {
            bool shared = SharedPose();
            float tArm = D(RestArm + 3f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 1.5f));
            float tPull = 0f;
            bool snap = false;
            tracking = false;

            int t = Boss.ActionTimer;
            int step = Boss.Step;
            int action = Boss.CurrentAction;
            float atYou = Toward(TargetCenter);

            int alpha = 0;

            if (shared)
            {
                tArm = Boss.Dying ? D(95f) : D(70f);
            }
            else if (action == 0)
            {
                Rig.Take(Draws, 0.08f);
                // The intro: it raises the bow at whoever woke it and half draws.
                tArm = atYou;
                tPull = 0.5f;
            }
            else if (action == PrototypeBoss.CoreVentAction)
            {
                // The bow lowered while the core opens.
                Rig.Take(PrototypeRig.Open);
                tArm = D(80f);
            }
            else if (action == FormAction(Volley) || action == FormAction(Sweep))
            {
                Rig.Take(action == FormAction(Sweep) ? Flies : step == 1 || step == 2 ? Draws : Rig.Rest);
                tArm = atYou;
                snap = step >= 1;

                if (step == 1 && action == FormAction(Volley))
                {
                    tPull = EaseOut(MathHelper.Clamp(t / (float)DrawTicks, 0f, 1f));
                }
                else if (step == 1 || step == 2 && action == FormAction(Volley))
                {
                    // Loosed and drawn again between arrows.
                    int every = action == FormAction(Sweep) ? SweepEvery : ShotEvery;
                    tPull = t % every < 2 ? 0.05f : 0.75f;
                    snap = true;
                }
                else if (step == 0)
                {
                    tPull = 0.2f;
                }
            }
            else if (action == FormAction(Marked))
            {
                Rig.Take(step == 0 ? Rig.Rest : Sights, 0.2f);
                switch (step)
                {
                    case 0: tArm = atYou; tPull = 0.3f; break;
                    case 1:
                        tArm = atYou;
                        tPull = EaseOut(MathHelper.Clamp(t / (float)(TrackTicks * 0.6f), 0f, 1f));
                        tracking = true;
                        snap = true;
                        break;
                    case 2: tArm = aim; tPull = 1f; snap = true; break;
                    default: tArm = aim; tPull = 0f; snap = true; break;
                }
            }
            else if (action == FormAction(Rain))
            {
                Rig.Take(step == 0 ? Skyward : Rig.Rest, step == 0 ? 0.24f : 0.1f);
                if (step == 0)
                {
                    tArm = D(-75f);
                    tPull = EaseOut(MathHelper.Clamp(t / (float)SkyShot, 0f, 1f));
                    snap = t > 2;
                }
                else
                {
                    tArm = D(-40f);
                }
            }
            else if (action == FormAction(Leap))
            {
                Rig.Take(step == 0 ? PrototypeRig.Coil : step == 1 ? Flies : PrototypeRig.Kneel, step == 1 ? 0.4f : 0.22f);
                tArm = atYou;
                snap = true;
                tPull = step == 0 ? EaseOut(MathHelper.Clamp(t / (float)Crouch, 0f, 1f)) : step == 1 && t < LooseInAir ? 1f : 0.05f;
            }
            else if (action == FormAction(Vault))
            {
                if (step == 0)
                {
                    Rig.Take(PrototypeRig.Coil, 0.24f);
                    tArm = D(40f);
                }
                else if (step == 1)
                {
                    // Head over heels, the way it is going, shooting straight down.
                    float k = MathHelper.Clamp((t - 6) / (float)(VaultTicks - 14), 0f, 1f);
                    Rig.Take(k <= 0f || k >= 1f ? Flies : Balled, 0.3f);
                    Rig.Roll = Facing * MathHelper.TwoPi * k * k * (3f - 2f * k);
                    tArm = D(84f);
                    tPull = t % PlantEvery < 3 ? 0.1f : 0.6f;
                    snap = true;
                }
                else
                {
                    Rig.Take(t < 18 ? PrototypeRig.Kneel : Rig.Rest, 0.3f);
                    tArm = t < 18 ? D(30f) : atYou;
                }
            }
            else if (action == FormAction(LongNight))
            {
                Rig.Take(step == 0 && t < 14 ? PrototypeRig.Coil : step == 2 ? Flies : step == 3 ? PrototypeRig.Kneel : Rig.Rest, 0.3f);
                tArm = step == 2 ? atYou : D(40f);
                tPull = step == 2 ? EaseOut(MathHelper.Clamp(t / (float)DropsIn, 0f, 1f)) : 0f;
                snap = step == 2;
                alpha = step == 0 ? (int)(255f * MathHelper.Clamp((t - 16) / (float)(NightFalls - 16), 0f, 1f)) : step == 1 ? 255 : step == 2 ? (int)(255f * (1f - MathHelper.Clamp(t / 8f, 0f, 1f))) : 0;

                if (step == 1 || (step == 0 && t > 20))
                {
                    NPC.dontTakeDamage = true;
                    NPC.damage = 0;
                }
            }
            else
            {
                Rig.Take(Rig.Rest, 0.12f);
            }

            NPC.alpha = alpha;

            if (snap)
            {
                arm = tArm;
            }
            else
            {
                arm = tArm + MathHelper.WrapAngle(arm - tArm);
                arm = MathHelper.Lerp(arm, tArm, 0.2f);
            }

            // The string is let go at once and drawn back slowly.
            pull = tPull < pull ? tPull : MathHelper.Lerp(pull, tPull, 0.35f);

            // The bow in one hand; the other takes the string and draws it (the shared pose may have both).
            if (!shared || (Resting && !Bound))
            {
                Rig.HandAngle = World(arm);
                Rig.HandOut = ArmLength;

                if (pull > 0.12f)
                {
                    Vector2 grip = Rig.Front + World(arm).ToRotationVector2() * ArmLength;
                    Vector2 nock = grip - World(arm).ToRotationVector2() * MathHelper.Lerp(TipBack, FullDraw, pull) - Rig.RearShoulder;
                    Rig.FreeAngle = nock.ToRotation();
                    Rig.FreeOut = nock.Length();
                    Rig.RearOver = true;
                }
            }
            trackAlpha = tracking ? MathHelper.Lerp(trackAlpha, 1f, 0.1f) : 0f;

            // The quiver's arrows burn in phase 3: embers drift off its back.
            if (!Main.dedServ && Boss.Phase >= 3 && !Boss.Dying && Main.rand.NextBool(5))
            {
                Vector2 at = Body(new Vector2(-30f, -50f)) + Main.rand.NextVector2Circular(10f, 6f);
                ParticleSystem.Spawn(new PixelParticle(at, new Vector2(0f, -Main.rand.NextFloat(0.6f, 1.6f)), Boss.Light, Main.rand.Next(18, 32)) { Drag = 0.97f });
            }
        }

        // ==========================================================================================
        // The entrance (D-071): the first thing it does is shoot. An arrow of light streaks down and
        // stands at the summoner's feet -- a warning, it hurts no one -- and far off, high up, the
        // vessel is seen with its bow still raised; then it comes in one leap.
        // ==========================================================================================

        public override Color SoulColour => Color.LimeGreen;

        private const int Loosed = 6;
        private const int ArrowLands = 22;
        private const int ArrowGone = 100;
        private const int Leaps = 80;
        private const int Lands = 118;
        private const float ArrowLength = 44f;

        private static Vector2 Perch(Vector2 spot, int side) => spot + new Vector2(side * 640f, -360f);

        private static Vector2 Landing(Vector2 spot, int side) => spot + new Vector2(side * 320f, -170f);

        private static Vector2 ArrowMark(Vector2 spot, int side)
        {
            float x = spot.X + side * 24f;
            return new Vector2(x, FindGround(x, spot.Y - 40f));
        }

        // It leaves the bow, a little in front of the perched vessel's soul.
        private static Vector2 ArrowFrom(Vector2 spot, int side) => Perch(spot, side) + new Vector2(-side * 50f, -10f);

        protected override Vector2 ArrivalCenter(int t, Vector2 spot, int side)
        {
            Vector2 lift = Boss.Core - NPC.Center;
            Vector2 perch = Perch(spot, side) - lift;

            if (t < Leaps)
            {
                return perch;
            }

            float u = MathHelper.Clamp((t - Leaps) / (float)(Lands - Leaps), 0f, 1f);
            float k = u * u * (3f - 2f * u);
            return Vector2.Lerp(perch, Landing(spot, side) - lift, k) + new Vector2(0f, -150f * 4f * u * (1f - u));
        }

        protected override float ArrivalAlpha(int t) => t / 14f;

        protected override void ArrivalEffects(int t, Vector2 spot, int side)
        {
            Vector2 mark = ArrowMark(spot, side);

            if (t == Loosed)
            {
                SoundEngine.PlaySound(SoundID.Item5 with { Pitch = -0.3f }, ArrowFrom(spot, side));

                if (!Main.dedServ)
                {
                    Projectiles.ShotFx.Twinkle(ArrowFrom(spot, side), SoulColour, 3, 16);
                }
            }
            else if (t == ArrowLands)
            {
                SoundEngine.PlaySound(SoundID.Item10 with { Pitch = -0.2f, Volume = 0.8f }, mark);

                if (!Main.dedServ)
                {
                    ParticleBursts.Sparks(mark, SoulColour, 12, 5f, 20);
                    ParticleBursts.Ring(mark, SoulColour, 4f, 50f, 16, 1);
                }
            }
            else if (t == Leaps)
            {
                SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.7f, Volume = 0.8f }, Boss.Core);

                if (!Main.dedServ)
                {
                    ParticleBursts.Puff(Boss.Core + new Vector2(0f, 60f), new Color(70, 80, 70), 6, 40);
                }
            }
            else if (t == Lands)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.2f, Volume = 0.5f }, Boss.Core);

                if (!Main.dedServ)
                {
                    ParticleBursts.Ring(Boss.Core, Boss.Light, 8f, 110f, 20, 2);
                }
            }
            else if (t == 125)
            {
                SoundEngine.PlaySound(SoundID.Roar, Boss.Core);
            }

            // The arrow's wake.
            if (!Main.dedServ && t >= Loosed && t < ArrowLands)
            {
                ArrowAt(spot, side, t, out Vector2 head, out _);
                ParticleSystem.Spawn(new PixelParticle(head, Vector2.Zero, SoulColour, 16) { Drag = 0.9f });
            }
        }

        // Where the arrow's head is and which way it points.
        private static void ArrowAt(Vector2 spot, int side, int t, out Vector2 head, out Vector2 direction)
        {
            Vector2 from = ArrowFrom(spot, side);
            Vector2 mark = ArrowMark(spot, side);
            direction = (mark - from).SafeNormalize(Vector2.UnitY);
            float u = MathHelper.Clamp((t - Loosed) / (float)(ArrowLands - Loosed), 0f, 1f);
            head = t >= ArrowLands ? mark + direction * 8f : Vector2.Lerp(from, mark, u);
        }

        protected override void DrawArrival(SpriteBatch spriteBatch, Vector2 screenPos, int t, Vector2 spot, int side)
        {
            if (t < Loosed || t >= ArrowGone)
            {
                return;
            }

            ArrowAt(spot, side, t, out Vector2 head, out Vector2 direction);
            Vector2 tail = head - direction * ArrowLength;
            bool flying = t < ArrowLands;
            float fade = flying ? 1f : 1f - (t - ArrowLands) / (float)(ArrowGone - ArrowLands);
            float pulse = 0.8f + 0.2f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 7f);

            Color soul = Projectiles.ShotFx.Light(SoulColour);
            Color white = Projectiles.ShotFx.Light(Color.White);
            Vector2 across = new Vector2(-direction.Y, direction.X);

            if (flying)
            {
                Projectiles.ShotFx.Arc(spriteBatch, tail, tail - direction * 120f, screenPos, soul, 0f, 0, 0.3f, 1);
            }
            else
            {
                Projectiles.ShotFx.Halo(head - direction * 6f, SoulColour, 1, 0.35f * fade * pulse);
            }

            // the shaft, its bright heart, the barbs of the head and the fletching
            Projectiles.ShotFx.Arc(spriteBatch, tail, head, screenPos, soul, 0f, 0, fade, 2);
            Projectiles.ShotFx.Arc(spriteBatch, tail, head, screenPos, white, 0f, 0, fade * pulse, 1);
            Projectiles.ShotFx.Arc(spriteBatch, head, head - direction * 10f + across * 6f, screenPos, soul, 0f, 0, fade, 1);
            Projectiles.ShotFx.Arc(spriteBatch, head, head - direction * 10f - across * 6f, screenPos, soul, 0f, 0, fade, 1);
            Projectiles.ShotFx.Arc(spriteBatch, tail, tail - direction * 8f + across * 5f, screenPos, soul, 0f, 0, 0.7f * fade, 1);
            Projectiles.ShotFx.Arc(spriteBatch, tail, tail - direction * 8f - across * 5f, screenPos, soul, 0f, 0, 0.7f * fade, 1);
        }

        // ==========================================================================================
        // Geometry
        // ==========================================================================================

        // A point in facing space, from the soul.
        private Vector2 Body(Vector2 at) => Rig.Soul + new Vector2(Facing * at.X, at.Y);

        // Where the shoulder and the fist are: the skeleton's.
        private Vector2 ShoulderWorld() => Rig.Front;

        private Vector2 HandWorld() => Rig.Hand;

        // The way the bow points: along its arm (hung by its chains, straight down).
        private float BowAngle() => Bound || Boss.Turning ? World(D(84f)) : World(arm);

        // Where a shot leaves the bow when the arm points along a facing-space angle (worked out from
        // the angle alone, so the server and every client agree).
        private Vector2 Grip(float facingAngle) => ShoulderWorld() + World(facingAngle).ToRotationVector2() * (ArmLength + 12f);

        // The string's two tips.
        private void Bowstring(Vector2 grip, float angle, out Vector2 top, out Vector2 bottom)
        {
            Vector2 u = angle.ToRotationVector2();
            Vector2 across = new Vector2(-u.Y, u.X);
            top = grip - u * TipBack - across * TipOut;
            bottom = grip - u * TipBack + across * TipOut;
        }

        // ==========================================================================================
        // Phase 3 and drawing
        // ==========================================================================================

        // Phase 3: its bandolier snaps and its hood catches fire.
        public override bool BreakApart(Vector2 soul)
        {
            Color iron = new Color(122, 108, 148);
            Vector2 from = Body(new Vector2(28f, -16f));
            Vector2 to = Body(new Vector2(-28f, 52f));

            for (int i = 0; i <= 6; i++)
            {
                ParticleBursts.Sparks(Vector2.Lerp(from, to, i / 6f), iron, 3, 5f, 24);
            }

            Vector2 head = Body(new Vector2(0f, -70f));
            ParticleBursts.Ring(head, Boss.Light, 6f, 80f, 20, 2);

            for (int i = 0; i < 20; i++)
            {
                Dust.NewDustDirect(head - new Vector2(40f, 30f), 80, 60, DustID.PurpleTorch, Main.rand.NextFloat(-3f, 3f), Main.rand.NextFloat(-4f, -1f), 0, default, 1.4f);
            }

            SoundEngine.PlaySound(SoundID.Unlock with { Pitch = -0.4f }, Boss.Core);
            SoundEngine.PlaySound(SoundID.Item45 with { Pitch = -0.5f, Volume = 0.7f }, Boss.Core);
            return true;
        }

        private static Asset<Texture2D> bowAsset;
        private static Asset<Texture2D> bowGlowAsset;
        private static Texture2D Load(ref Asset<Texture2D> asset, string path)
        {
            asset ??= ModContent.Request<Texture2D>(path, AssetRequestMode.ImmediateLoad);
            return asset.Value;
        }

        private const string Here = "ETERNIA/Content/NPCs/Bosses/";

        private static readonly Color Bone = new Color(190, 176, 206);

        public override void Draw(SpriteBatch spriteBatch, Vector2 screenPos, Color tint, float opacity, int dying)
        {
            // While it dies its bow slips from its hand, falls and burns away.
            float dropped = dying > 12 ? 0.22f * (dying - 12) * (dying - 12) : 0f;
            float held = dying < 0 ? opacity : opacity * (1f - MathHelper.Clamp((dying - 24) / 30f, 0f, 1f));
            bool holding = dying < PrototypeBoss.RigHolds;

            if (dying >= 0 && held <= 0f && !holding)
            {
                return;
            }

            float beat = 0.75f + 0.25f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 4f);
            float power = (0.55f + 0.45f * Boss.Glow) * beat * held;

            Texture2D bowTex = Load(ref bowAsset, Here + "Prototype01_RangerBow");
            Texture2D bowGlow = Load(ref bowGlowAsset, Here + "Prototype01_RangerBow_Glow");
            Rectangle bowSrc = new Rectangle(0, (Boss.Phase >= 3 ? 1 : 0) * bowTex.Height / 2, bowTex.Width, bowTex.Height / 2);

            // Facing left the bow is turned past the vertical: flipped top to bottom, its top stays on top (the
            // grip sits on the middle row, so the flip keeps it).
            SpriteEffects fx = Facing == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            float angle = BowAngle() + Facing * dropped * 0.004f;
            Vector2 fall = new Vector2(0f, dropped);
            Vector2 grip = HandWorld() + fall;
            bool drawn = pull > 0.12f && Rig.RearOver && dying < 0;
            Bowstring(grip, angle, out Vector2 top, out Vector2 bottom);

            // The marked shot's line, following you, faint and broken.
            if (tracking && !Boss.Dying)
            {
                Vector2 from = grip + angle.ToRotationVector2() * 16f;
                PixelLine(spriteBatch, from - screenPos, from + angle.ToRotationVector2() * 900f - screenPos, Glow(0.35f * trackAlpha * held, Boss.Light), 4);
            }

            // The arm, the bow, its string of light and the nocked arrow, the fist over the grip, and last the
            // drawing arm, its fingers on the string.
            if (holding)
            {
                Rig.DrawFrontArm();
            }

            spriteBatch.Draw(bowTex, grip - screenPos, bowSrc, tint * held, angle, BowPivot, 1f, fx, 0f);
            Glows(spriteBatch, bowGlow, grip - screenPos, bowSrc, angle, BowPivot, fx, power * (0.8f + 0.6f * pull));

            Color cord = Glow((0.55f + 0.45f * pull) * held * beat, Boss.Light);
            Color heart = Glow(0.35f * held, Color.White);

            if (drawn)
            {
                Vector2 nock = Rig.FreeHand;
                PixelLine(spriteBatch, top - screenPos, nock - screenPos, cord, 0);
                PixelLine(spriteBatch, nock - screenPos, bottom - screenPos, cord, 0);
                DrawArrow(spriteBatch, nock - screenPos, grip - screenPos, (grip - nock).ToRotation(), tint, held, power);
            }
            else
            {
                PixelLine(spriteBatch, top - screenPos, bottom - screenPos, cord, 0);
            }

            PixelLine(spriteBatch, top - screenPos, top - screenPos, heart, 0);
            PixelLine(spriteBatch, bottom - screenPos, bottom - screenPos, heart, 0);

            if (holding)
            {
                Rig.DrawGrip();

                if (Rig.RearOver)
                {
                    Rig.DrawRearArm(0.86f);
                }
            }

            Lighting.AddLight(HandWorld(), Boss.Light.ToVector3() * (0.35f + 0.5f * pull) * held);
        }

        // The arrow on the string: a shaft of bone from the nock to past the fist (so its head shows
        // beyond the bow), a head of light, and two short vanes at the nock -- drawn a 2x2 pixel at
        // a time.
        private void DrawArrow(SpriteBatch spriteBatch, Vector2 nock, Vector2 grip, float angle, Color tint, float opacity, float power)
        {
            Vector2 u = angle.ToRotationVector2();
            Vector2 across = new Vector2(-u.Y, u.X);
            Vector2 head = grip + u * 24f;
            Color shaft = new Color(Bone.ToVector4() * tint.ToVector4()) * opacity;
            Color light = Glow(0.9f * power, Boss.Light);

            PixelLine(spriteBatch, nock, head, shaft, 0);
            PixelLine(spriteBatch, head - u * 8f + across * 4f, head + u * 2f, light, 0);
            PixelLine(spriteBatch, head - u * 8f - across * 4f, head + u * 2f, light, 0);
            PixelLine(spriteBatch, head, head + u * 2f, Glow(0.8f * opacity, Color.White), 0);

            foreach (float side in new[] { -1f, 1f })
            {
                PixelLine(spriteBatch, nock + u * 2f, nock + u * 10f + across * side * 5f, Glow(0.6f * power, Boss.Light), 0);
            }
        }

        // A piece's lights over it, with a soft copy a step out each way.
        private static void Glows(SpriteBatch spriteBatch, Texture2D glow, Vector2 at, Rectangle src, float angle, Vector2 pivot, SpriteEffects fx, float power)
        {
            for (int i = 0; i < 4; i++)
            {
                Vector2 step = i == 0 ? new Vector2(2f, 0f) : i == 1 ? new Vector2(-2f, 0f) : i == 2 ? new Vector2(0f, 2f) : new Vector2(0f, -2f);
                spriteBatch.Draw(glow, at + step, src, Glow(0.25f * power, Color.White), angle, pivot, 1f, fx, 0f);
            }

            spriteBatch.Draw(glow, at, src, Glow(0.7f * power, Color.White), angle, pivot, 1f, fx, 0f);
        }

        // A line of the game's own 2x2 pixels from a to b (screen space); dash > 0 leaves gaps of
        // that many pixels.
        private static void PixelLine(SpriteBatch spriteBatch, Vector2 a, Vector2 b, Color color, int dash)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Vector2 d = b - a;
            int steps = System.Math.Max(1, (int)(d.Length() / 2f));

            for (int i = 0; i <= steps; i++)
            {
                if (dash > 0 && (i / dash) % 2 == 1)
                {
                    continue;
                }

                Vector2 p = a + d * (i / (float)steps);
                int x = (int)System.Math.Floor(p.X / 2f) * 2;
                int y = (int)System.Math.Floor(p.Y / 2f) * 2;
                spriteBatch.Draw(pixel, new Rectangle(x, y, 2, 2), color);
            }
        }

        // Light that ADDS to what is under it (no alpha in a premultiplied batch).
        private static Color Glow(float strength, Color color)
        {
            Color c = color * strength;
            c.A = 0;
            return c;
        }

        // ==========================================================================================
        // Sync
        // ==========================================================================================

        public override void Send(BinaryWriter writer)
        {
            writer.Write(aim);
            writer.Write(sweepSide);
            writer.Write(mark.X);
            writer.Write(mark.Y);
        }

        public override void Receive(BinaryReader reader)
        {
            aim = reader.ReadSingle();
            sweepSide = reader.ReadSingle();
            mark = new Vector2(reader.ReadSingle(), reader.ReadSingle());
        }
    }
}
