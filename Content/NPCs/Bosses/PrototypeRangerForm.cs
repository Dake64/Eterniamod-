using System.Collections.Generic;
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
    //   * the shared CORE VENT (phase 3), the bow lowered.
    //   * HUNTER'S SWEEP (phase 3): it crosses the sky over you in an arc, shooting all the way --
    //     always at where you were a moment ago: stand still and it hits.
    //
    // BOTH ARMS are drawn here, not in the body sheet (tools/gen_bosses.ps1: "Prototype01_RangerArm",
    // "_RangerBow", "_RangerHand"): the bow arm turns from its shoulder and aims, and the other arm
    // really draws the string back to a nocked arrow and lets it go. The string and the nocked arrow
    // are drawn here too, a 2x2 pixel at a time. The pose is worked out on every machine from the
    // synced action, step and timer (and the locked aim), so every client sees the same draw.
    public class PrototypeRangerForm : PrototypeForm
    {
        public PrototypeRangerForm(PrototypeBoss boss) : base(boss)
        {
        }

        public override string Sheet => "Prototype01_Ranger";

        public const int Volley = 0;
        public const int Marked = 1;
        public const int Rain = 2;
        public const int Leap = 3;
        public const int Sweep = 4;

        // Damage before the boss's own scale (01: 0.75) and the Expert / Master step. The shared
        // fight's shots sit between 22 and 30; the Warrior's between 18 and 36; the Mage's 16 to 30.
        private const int ArrowDamage = 20;
        private const int PiercingDamage = 32;
        private const int RainDamage = 18;

        // --- The arms' and the bow's geometry (texture px; tools/gen_bosses.ps1 draws to these) ---
        // The shoulders they turn from, from the soul (Core + (0,-6)): the bow arm's on the side it
        // faces, the drawing arm's on the other (layout (-17,-4) and (17,-4)).
        private static readonly Vector2 Shoulder = new Vector2(34f, -8f);
        private static readonly Vector2 BackShoulder = new Vector2(-34f, -8f);
        public const float ArmLength = 68f;       // shoulder to the bow's grip
        public const float DrawArmLength = 64f;   // the other shoulder to the fingers on the string

        // The pivots in the textures (each on its frame's middle row, so a flip keeps it).
        public static readonly Vector2 ArmPivot = new Vector2(14f, 20f);
        public static readonly Vector2 BowPivot = new Vector2(32f, 104f);
        public static readonly Vector2 HandPivot = new Vector2(10f, 16f);

        // The bow's tips, where the string is tied, from its grip: back toward the archer and out
        // along the limbs (the bow lies across the arm).
        private const float TipBack = 25f;
        private const float TipOut = 100f;

        // --- Synced: what an attack locked in (SendExtraAI) -------------------------------------
        private float aim;        // the marked shot's angle, in facing space (0 forward, negative up)
        private float sweepSide;  // the Hunter's Sweep: the side it starts from (-1 or 1)

        // Server only: attacks since the last Sweep, and the rain's strips (only the server spawns
        // the warnings and the arrows).
        private int sinceSweep = 3;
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
        private float World(float facing) => (Facing == 1 ? facing : MathHelper.Pi - facing) + NPC.rotation;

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

        public override void FillPool(List<int> pool, int phase)
        {
            sinceSweep++;

            pool.Add(FormAction(Volley));
            pool.Add(FormAction(Volley));
            pool.Add(FormAction(Marked));
            pool.Add(FormAction(Marked));
            pool.Add(FormAction(Rain));

            if (phase >= 2)
            {
                pool.Add(FormAction(Leap));
                pool.Add(FormAction(Rain));
            }

            if (phase >= 3)
            {
                pool.Add(PrototypeBoss.CoreVentAction);

                if (sinceSweep > 3)
                {
                    pool.Add(FormAction(Sweep));
                    pool.Add(FormAction(Sweep));
                }
            }
        }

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

                    if (t % ShotEvery == 0 && t / ShotEvery < VolleyCount)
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

                        if (Server)
                        {
                            int n = Boss.Phase >= 3 ? 7 : 5;
                            Vector2 from = Grip(Toward(player.Center));
                            float middle = (player.Center - from).ToRotation();

                            for (int i = 0; i < n; i++)
                            {
                                float angle = middle + MathHelper.Lerp(-0.44f, 0.44f, i / (float)(n - 1));
                                Shoot(from, angle.ToRotationVector2() * 12f, ModContent.ProjectileType<PrototypeBoneArrow>(), ArrowDamage, 0f);
                            }
                        }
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
                        sinceSweep = 0;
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

        public override void Update()
        {
            float tArm = D(RestArm + 3f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 1.5f));
            float tPull = 0f;
            bool snap = false;
            tracking = false;

            int t = Boss.ActionTimer;
            int step = Boss.Step;
            int action = Boss.CurrentAction;
            float atYou = Toward(TargetCenter);

            if (Boss.Dying)
            {
                tArm = D(95f);
            }
            else if (action == 0)
            {
                // The intro: it raises the bow at whoever woke it and half draws.
                tArm = atYou;
                tPull = 0.5f;
            }
            else if (action == PrototypeBoss.CoreVentAction)
            {
                // The bow lowered while the core opens.
                tArm = D(80f);
            }
            else if (action == FormAction(Volley) || action == FormAction(Sweep))
            {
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
                tArm = atYou;
                snap = true;
                tPull = step == 0 ? EaseOut(MathHelper.Clamp(t / (float)Crouch, 0f, 1f)) : step == 1 && t < LooseInAir ? 1f : 0.05f;
            }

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

        // A point of its body in facing space, from the soul, bobbing with its idle frame and tilting
        // with its body.
        private Vector2 Body(Vector2 at)
        {
            int frame = NPC.frame.Height > 0 ? NPC.frame.Y / NPC.frame.Height : 0;
            float bob = frame == 1 ? 2f : frame == 3 ? -2f : 0f;
            Vector2 local = Boss.Core - NPC.Center + new Vector2(0f, -6f) + new Vector2(Facing * at.X, at.Y + bob);
            return NPC.Center + local.RotatedBy(NPC.rotation);
        }

        private Vector2 ShoulderWorld() => Body(Shoulder);

        private Vector2 BackShoulderWorld() => Body(BackShoulder);

        private Vector2 HandWorld() => ShoulderWorld() + World(arm).ToRotationVector2() * ArmLength;

        // Where a shot leaves the bow when the arm points along a facing-space angle (worked out from
        // the angle alone, so the server and every client agree).
        private Vector2 Grip(float facingAngle) => ShoulderWorld() + World(facingAngle).ToRotationVector2() * (ArmLength + 12f);

        // The string: its two tips, and where the fingers hold it (the nock). Drawn, the nock lies on
        // the line of the arm behind the grip, as far back as the drawing arm reaches.
        private void Bowstring(out Vector2 top, out Vector2 bottom, out Vector2 nock, out Vector2 hook)
        {
            Vector2 grip = HandWorld();
            Vector2 u = World(arm).ToRotationVector2();
            Vector2 across = new Vector2(-u.Y, u.X);
            top = grip - u * TipBack - across * TipOut;
            bottom = grip - u * TipBack + across * TipOut;

            Vector2 back = BackShoulderWorld();
            Vector2 w = grip - back;
            float wu = Vector2.Dot(w, u);
            float disc = wu * wu - w.LengthSquared() + DrawArmLength * DrawArmLength;
            float full = disc >= 0f ? wu - (float)System.Math.Sqrt(disc) : wu;
            full = MathHelper.Clamp(full, TipBack, 110f);

            nock = grip - u * MathHelper.Lerp(TipBack, full, pull);
            hook = back + (nock - back).SafeNormalize(Vector2.UnitY) * DrawArmLength;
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

        private static Asset<Texture2D> armAsset;
        private static Asset<Texture2D> armGlowAsset;
        private static Asset<Texture2D> bowAsset;
        private static Asset<Texture2D> bowGlowAsset;
        private static Asset<Texture2D> handAsset;
        private static Asset<Texture2D> handGlowAsset;

        private static Texture2D Load(ref Asset<Texture2D> asset, string path)
        {
            asset ??= ModContent.Request<Texture2D>(path, AssetRequestMode.ImmediateLoad);
            return asset.Value;
        }

        private const string Here = "ETERNIA/Content/NPCs/Bosses/";

        private static readonly Color Bone = new Color(190, 176, 206);

        public override void Draw(SpriteBatch spriteBatch, Vector2 screenPos, Color tint, float opacity, int dying)
        {
            // While it dies its bow and its arms burn away with it.
            if (dying >= 0)
            {
                opacity *= 1f - MathHelper.Clamp((dying - 30) / 50f, 0f, 1f);

                if (opacity <= 0f)
                {
                    return;
                }
            }

            bool broken = Boss.Phase >= 3;
            float beat = 0.75f + 0.25f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 4f);
            float power = (0.55f + 0.45f * Boss.Glow) * beat * opacity;

            Texture2D armTex = Load(ref armAsset, Here + "Prototype01_RangerArm");
            Texture2D armGlow = Load(ref armGlowAsset, Here + "Prototype01_RangerArm_Glow");
            Texture2D bowTex = Load(ref bowAsset, Here + "Prototype01_RangerBow");
            Texture2D bowGlow = Load(ref bowGlowAsset, Here + "Prototype01_RangerBow_Glow");
            Texture2D handTex = Load(ref handAsset, Here + "Prototype01_RangerHand");
            Texture2D handGlow = Load(ref handGlowAsset, Here + "Prototype01_RangerHand_Glow");

            int frame = broken ? 1 : 0;
            Rectangle armSrc = new Rectangle(0, frame * armTex.Height / 2, armTex.Width, armTex.Height / 2);
            Rectangle bowSrc = new Rectangle(0, frame * bowTex.Height / 2, bowTex.Width, bowTex.Height / 2);
            Rectangle handSrc = new Rectangle(0, frame * handTex.Height / 2, handTex.Width, handTex.Height / 2);

            // Facing left the pieces are turned past the vertical: flipped top to bottom, their top
            // stays on top (each pivot sits on the middle row, so the flip keeps it).
            SpriteEffects fx = Facing == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;

            Bowstring(out Vector2 top, out Vector2 bottom, out Vector2 nock, out Vector2 hook);
            bool drawn = pull > 0.12f;
            Vector2 shoulder = ShoulderWorld() - screenPos;
            Vector2 back = BackShoulderWorld() - screenPos;
            Vector2 grip = HandWorld() - screenPos;
            float armAngle = World(arm);
            float handAngle = drawn ? (hook - BackShoulderWorld()).ToRotation() : World(D(100f));

            // The marked shot's line, following you, faint and broken.
            if (tracking && !Boss.Dying)
            {
                Vector2 from = HandWorld() + World(arm).ToRotationVector2() * 16f;
                PixelLine(spriteBatch, from - screenPos, from + World(arm).ToRotationVector2() * 900f - screenPos, Glow(0.35f * trackAlpha * opacity, Boss.Light), 4);
            }

            // The bow, then its string of light, the nocked arrow, the bow arm (its fist over the
            // grip) and last the drawing arm (its fingers over the string).
            spriteBatch.Draw(bowTex, grip, bowSrc, tint * opacity, armAngle, BowPivot, 1f, fx, 0f);
            Glows(spriteBatch, bowGlow, grip, bowSrc, armAngle, BowPivot, fx, power * (0.8f + 0.6f * pull));

            Color cord = Glow((0.55f + 0.45f * pull) * opacity * beat, Boss.Light);
            Color heart = Glow(0.35f * opacity, Color.White);

            if (drawn)
            {
                PixelLine(spriteBatch, top - screenPos, nock - screenPos, cord, 0);
                PixelLine(spriteBatch, nock - screenPos, bottom - screenPos, cord, 0);
                DrawArrow(spriteBatch, nock - screenPos, grip, armAngle, tint, opacity, power);
            }
            else
            {
                PixelLine(spriteBatch, top - screenPos, bottom - screenPos, cord, 0);
            }

            PixelLine(spriteBatch, top - screenPos, top - screenPos, heart, 0);
            PixelLine(spriteBatch, bottom - screenPos, bottom - screenPos, heart, 0);

            spriteBatch.Draw(armTex, shoulder, armSrc, tint * opacity, armAngle, ArmPivot, 1f, fx, 0f);
            Glows(spriteBatch, armGlow, shoulder, armSrc, armAngle, ArmPivot, fx, power);

            spriteBatch.Draw(handTex, back, handSrc, tint * opacity, handAngle, HandPivot, 1f, fx, 0f);
            Glows(spriteBatch, handGlow, back, handSrc, handAngle, HandPivot, fx, power);

            Lighting.AddLight(HandWorld(), Boss.Light.ToVector3() * (0.35f + 0.5f * pull) * opacity);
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
        }

        public override void Receive(BinaryReader reader)
        {
            aim = reader.ReadSingle();
            sweepSide = reader.ReadSingle();
        }
    }
}
