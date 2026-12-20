using System.Collections.Generic;
using System.IO;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Bosses;

namespace Eternia.Content.NPCs.Bosses
{
    // PROTOTYPE-01 AS A WARRIOR: THE VESSEL OF THE BLADE (D-070, 2026-12-18; docs/prototype01-forms.md
    // section 3). Woken by a Warrior, the vessel copies it: a knight of bone with a greatsword of fused
    // bone as tall as half its body, a chain mantle down its back, a chain-wrapped fist, and it fights
    // close -- it waits less, stands nearer, and every blow is warned first (the sword rises and its
    // point glints, or a line marks the path).
    //
    //   * CLEAVE: it closes in, raises the sword and brings it down in an arc. Phase 2 follows with an
    //     upward cut, phase 3 finishes with a thrust; from phase 2 every cut throws a crescent.
    //   * THRUST: level with you to one side, a line marks the path, and it crosses the screen sword
    //     first; from phase 2 it ends with a rising cut.
    //   * METEOR SLAM: it rises over you, a column marks where it will land, it drops, and two
    //     fissures of fire run along the ground both ways. Phase 3 slams three times.
    //   * WHIRLWIND (phase 2+): it spins with the sword out and drifts at you; phase 3 throws
    //     crescents as it turns. Then it stands dazed a moment -- your opening.
    //   * the shared CORE VENT (phase 3), the sword planted in the ground while the core opens.
    //   * EXECUTION (phase 3): it rises, its sword grows and burns, two lines mark an X across the
    //     screen, and it cuts the X.
    //
    // THE SWORD ARM is drawn here, not in the body sheet: its own arm (pauldron to fist) and its own
    // blade (tools/gen_bosses.ps1, "Prototype01_WarriorArm" and "_WarriorBlade"), turned from the
    // shoulder and the wrist by the pose below, so a cut is a real cut and not a still drawing with a
    // shot on top. The pose is worked out on every machine from the synced action, step and timer;
    // PrototypeBladeStrike hurts along the blade while a cut is live.
    public class PrototypeWarriorForm : PrototypeForm
    {
        public PrototypeWarriorForm(PrototypeBoss boss) : base(boss)
        {
        }

        public override string Sheet => "Prototype01_Warrior";

        public const int Cleave = 0;
        public const int Thrust = 1;
        public const int Slam = 2;
        public const int Whirlwind = 3;
        public const int Execution = 4;

        // Damage before the boss's own scale (01: 0.75) and the Expert / Master step. The shared
        // fight's shots sit between 22 and 30.
        private const int BladeDamage = 28;
        private const int WaveDamage = 18;
        private const int RuptureDamage = 24;
        private const int RiftDamage = 36;

        // --- The sword arm's geometry (texture px; tools/gen_bosses.ps1 draws to these) --------
        // The shoulder it turns from, from the soul (Core + (0,-6)), on the side it faces.
        private static readonly Vector2 Shoulder = new Vector2(34f, -8f);
        public const float ArmLength = 68f;      // shoulder to fist
        public const float GripToTip = 180f;     // the blade, from the fist to its point
        private const float GuardAt = 24f;       // where the edge begins, past the crossguard
        private const float EdgeWidth = 30f;     // how wide a cut hurts

        // The pivots in the arm and blade textures (both vertically centred, so a flip keeps them).
        public static readonly Vector2 ArmPivot = new Vector2(14f, 20f);
        public static readonly Vector2 BladePivot = new Vector2(10f, 24f);

        // --- Synced: what an attack locked in (SendExtraAI) -------------------------------------
        private float aim;        // the thrust's angle, in facing space (0 forward, negative up)
        private float slamX;      // where the slam lands
        private float groundY;    // and the ground there
        private Vector2 mark;     // the Execution's X

        // Server only: attacks picked since the last Execution.
        private int sinceExecution = 3;

        // --- The pose, on every machine (visual) -------------------------------------------------
        private float arm = MathHelper.ToRadians(75f);   // the arm's angle in facing space
        private float wrist = MathHelper.ToRadians(-25f); // the blade's turn from the arm
        private float reach;                            // the shoulder pushed along the arm
        private float bladeScale = 1f;
        private bool live;

        // Its entrance's sword (D-071): while it stands buried, the ground it is buried in (what is
        // under it is not drawn), from the ground where it fell (kept by ArrivalEffects).
        private float bladeGround = float.NaN;
        private float plantGround;

        private static float D(float degrees) => MathHelper.ToRadians(degrees);

        private static float EaseOut(float k) => 1f - (1f - k) * (1f - k) * (1f - k);

        private static float EaseInOut(float k) => k < 0.5f ? 4f * k * k * k : 1f - (float)System.Math.Pow(-2f * k + 2f, 3) / 2f;

        private int Facing => NPC.spriteDirection == 1 ? 1 : -1;

        // An angle in facing space (0 straight ahead, negative up) as a world angle.
        private float World(float facing) => (Facing == 1 ? facing : MathHelper.Pi - facing) + NPC.rotation;

        // The facing-space angle from the shoulder toward a point.
        private float Toward(Vector2 at)
        {
            Vector2 d = at - ShoulderWorld();
            return (float)System.Math.Atan2(d.Y, d.X * Facing);
        }

        public override void FillPool(List<int> pool, int phase)
        {
            sinceExecution++;

            pool.Add(FormAction(Cleave));
            pool.Add(FormAction(Cleave));
            pool.Add(FormAction(Thrust));
            pool.Add(FormAction(Slam));

            if (phase >= 2)
            {
                pool.Add(FormAction(Whirlwind));
            }

            if (phase >= 3)
            {
                pool.Add(PrototypeBoss.CoreVentAction);

                if (sinceExecution > 3)
                {
                    pool.Add(FormAction(Execution));
                    pool.Add(FormAction(Execution));
                }
            }
        }

        // It waits close and briefly: a Warrior does not keep its distance.
        public override bool Reposition(Player player, int phase, out Vector2 anchor, out float speed, out int hover)
        {
            float side = Boss.Core.X < player.Center.X ? -1f : 1f;
            anchor = player.Center + new Vector2(side * (phase == 1 ? 240f : 200f), -90f);
            speed = (phase == 3 ? 12f : phase == 2 ? 10f : 8.5f) * Boss.Speed;
            hover = phase == 3 ? 22 : phase == 2 ? 32 : 48;
            return true;
        }

        // A cut keeps the hand it started with: only the approach of each attack may turn round.
        public override bool HoldsFacing =>
            Boss.CurrentAction >= PrototypeBoss.FormActionBase &&
            (Boss.Step > 0 || Boss.CurrentAction == FormAction(Execution));

        private bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        public override void Act(int attack, Player player)
        {
            switch (attack)
            {
                case Cleave: DoCleave(player); break;
                case Thrust: DoThrust(player); break;
                case Slam: DoSlam(player); break;
                case Whirlwind: DoWhirlwind(player); break;
                case Execution: DoExecution(player); break;
                default: Boss.Done(); break;
            }
        }

        // ==========================================================================================
        // The attacks
        // ==========================================================================================

        private int WindUp => Boss.Phase == 3 ? 16 : Boss.Phase == 2 ? 22 : 30;
        private const int Swing = 12;

        private void DoCleave(Player player)
        {
            int t = Boss.ActionTimer;

            switch (Boss.Step)
            {
                case 0:
                    // Close in beside the player, a little above.
                    float side = Boss.Core.X < player.Center.X ? -1f : 1f;
                    Boss.Move(player.Center + new Vector2(side * 170f, -40f), 10f * Boss.Speed, 0.45f);

                    if (t > 36 || Vector2.Distance(Boss.Core, player.Center) < 230f)
                    {
                        Boss.Next(1);
                    }

                    break;

                case 1:
                    NPC.velocity *= 0.85f;

                    if (t == WindUp - 8)
                    {
                        Glint();
                    }

                    if (t >= WindUp)
                    {
                        StartCut(Swing, 9f);
                        Boss.Next(2);
                    }

                    break;

                case 2:
                    NPC.velocity *= 0.9f;

                    if (t == Swing / 2)
                    {
                        Crescent(player);
                    }

                    if (t >= Swing)
                    {
                        Boss.Next(Boss.Phase >= 2 ? 3 : 6);
                    }

                    break;

                case 3:
                    NPC.velocity *= 0.85f;

                    if (t >= 8)
                    {
                        StartCut(Swing, 7f);
                        Boss.Next(4);
                    }

                    break;

                case 4:
                    NPC.velocity *= 0.9f;

                    if (t == Swing / 2)
                    {
                        Crescent(player);
                    }

                    if (t >= Swing)
                    {
                        Boss.Next(Boss.Phase >= 3 ? 5 : 6);
                    }

                    break;

                case 5:
                    // Phase 3's finishing thrust: drawn back a moment, then driven at the player.
                    if (t < 8)
                    {
                        NPC.velocity *= 0.8f;
                        aim = MathHelper.Clamp(Toward(player.Center), D(-60f), D(60f));
                    }
                    else if (t == 8)
                    {
                        NPC.velocity = World(aim).ToRotationVector2() * 16f * Boss.Speed;
                        StartCut(16, 0f);
                    }
                    else if (t >= 24)
                    {
                        Boss.Next(6);
                    }

                    break;

                default:
                    NPC.velocity *= 0.9f;

                    if (t >= (Boss.Phase == 1 ? 30 : 24))
                    {
                        Boss.Done();
                    }

                    break;
            }
        }

        private void DoThrust(Player player)
        {
            int t = Boss.ActionTimer;
            int telegraph = Boss.Phase == 3 ? 18 : Boss.Phase == 2 ? 24 : 30;

            switch (Boss.Step)
            {
                case 0:
                    Vector2 lineUp = new Vector2(
                        Boss.Core.X < player.Center.X ? player.Center.X - 420f : player.Center.X + 420f,
                        player.Center.Y + 10f);
                    Boss.Move(lineUp, 15f * Boss.Speed, 0.5f);

                    if (t > (Boss.Phase == 3 ? 22 : 30) || (System.Math.Abs(Boss.Core.Y - player.Center.Y) < 30f && t > 14))
                    {
                        aim = MathHelper.Clamp(Toward(player.Center), D(-25f), D(25f));
                        NPC.velocity *= 0.3f;

                        if (Server)
                        {
                            Warn(ShoulderWorld(), World(aim), 1000f, telegraph);
                        }

                        Glint();
                        Boss.Next(1);
                    }

                    break;

                case 1:
                    NPC.velocity *= 0.8f;

                    if (t >= telegraph)
                    {
                        float speed = (Boss.Phase == 3 ? 30f : Boss.Phase == 2 ? 26f : 22f) * Boss.Speed;
                        NPC.velocity = World(aim).ToRotationVector2() * speed;
                        StartCut(24, 0f);
                        Boss.Next(2);
                    }

                    break;

                case 2:
                    if (t >= 24)
                    {
                        NPC.velocity *= 0.5f;

                        if (Boss.Phase >= 2)
                        {
                            StartCut(Swing, 0f);
                            Boss.Next(3);
                        }
                        else
                        {
                            Boss.Next(4);
                        }
                    }

                    break;

                case 3:
                    NPC.velocity *= 0.88f;

                    if (t >= Swing)
                    {
                        Boss.Next(4);
                    }

                    break;

                default:
                    NPC.velocity *= 0.9f;

                    if (t >= 26)
                    {
                        Boss.Done();
                    }

                    break;
            }
        }

        // How far its feet hang below the core (the body sheet: feet 113 layout units under the soul).
        private const float FeetBelowCore = 220f;

        private void DoSlam(Player player)
        {
            int t = Boss.ActionTimer;
            int telegraph = Boss.Phase == 3 ? 18 : Boss.Phase == 2 ? 24 : 30;

            switch (Boss.Step)
            {
                case 0:
                    Boss.Move(player.Center + new Vector2(0f, -360f), 14f * Boss.Speed, 0.6f);

                    if (t > 36 || Vector2.Distance(Boss.Core, player.Center + new Vector2(0f, -360f)) < 40f)
                    {
                        if (Server)
                        {
                            slamX = player.Center.X;
                            groundY = FindGround(slamX, player.Center.Y - 32f);
                            Warn(new Vector2(slamX, Boss.Core.Y), MathHelper.PiOver2, groundY - Boss.Core.Y, telegraph);
                            NPC.netUpdate = true;
                        }

                        Glint();
                        Boss.Next(1);
                    }

                    break;

                case 1:
                    // It slides over the mark and hangs there, the sword high.
                    Boss.Move(new Vector2(slamX, Boss.Core.Y), 9f, 0.8f);
                    NPC.velocity.Y *= 0.5f;

                    if (t >= telegraph)
                    {
                        NPC.velocity = new Vector2(0f, 18f * Boss.Speed);
                        StartCut(48, 0f);
                        Boss.Next(2);
                    }

                    break;

                case 2:
                    NPC.velocity.X = (slamX - Boss.Core.X) * 0.3f;
                    NPC.velocity.Y = System.Math.Min(NPC.velocity.Y + 1.2f, 34f * Boss.Speed);

                    if (Boss.Core.Y + FeetBelowCore >= groundY || t > 46)
                    {
                        Impact();
                        Boss.Next(3);
                    }

                    break;

                case 3:
                    NPC.velocity *= 0.6f;

                    if (t >= (Boss.Phase == 1 ? 40 : 30))
                    {
                        Boss.Reps++;

                        if (Boss.Phase >= 3 && Boss.Reps < 3)
                        {
                            Boss.Next(0);
                        }
                        else
                        {
                            Boss.Done();
                        }
                    }

                    break;
            }
        }

        private void Impact()
        {
            NPC.velocity = Vector2.Zero;
            Vector2 at = new Vector2(slamX, groundY);

            if (Server)
            {
                foreach (float dir in new[] { -1f, 1f })
                {
                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(), at, new Vector2(dir * 7f, 0f),
                        ModContent.ProjectileType<PrototypeGroundRupture>(),
                        PrototypeBoss.Damage((int)(RuptureDamage * Boss.DamageScale)), 3f, Main.myPlayer, dir, 0f, Boss.Colour);
                }
            }

            SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.3f }, at);
            SoundEngine.PlaySound(SoundID.Item70 with { Pitch = -0.5f }, at);

            if (!Main.dedServ)
            {
                ParticleBursts.Flash(at, Boss.Light, 2, 6, 16);
                ParticleBursts.Ring(at, Boss.Light, 12f, 200f, 24, 2);
                ParticleBursts.Sparks(at, Boss.Light, 30, 10f, 30);
                ParticleBursts.Puff(at, new Color(60, 48, 80), 10, 50);
                Main.instance.CameraModifiers.Add(new PunchCameraModifier(at, Vector2.UnitY, 12f, 6f, 20, 1400f, "PrototypeSlam"));

                for (int i = 0; i < 24; i++)
                {
                    Dust.NewDustDirect(at - new Vector2(60f, 8f), 120, 16, DustID.Stone, Main.rand.NextFloat(-4f, 4f), -Main.rand.NextFloat(2f, 6f));
                }
            }
        }

        private void DoWhirlwind(Player player)
        {
            int t = Boss.ActionTimer;
            int spin = Boss.Phase == 3 ? 110 : 90;

            switch (Boss.Step)
            {
                case 0:
                    Boss.Move(player.Center + new Vector2(Boss.Core.X < player.Center.X ? -200f : 200f, -40f), 8f * Boss.Speed, 0.3f);

                    if (t == 10)
                    {
                        Glint();
                    }

                    if (t >= 26)
                    {
                        StartCut(spin, 0f);
                        Boss.Next(1);
                    }

                    break;

                case 1:
                    Boss.Move(player.Center, 5f * Boss.Speed, 0.2f);

                    if (t % 21 == 0)   // once a turn
                    {
                        SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.2f, Volume = 0.6f }, Boss.Core);
                    }

                    if (Boss.Phase >= 3 && t % 20 == 10 && Server && Blade(out _, out Vector2 tip, out _))
                    {
                        Vector2 dir = (tip - Boss.Core).SafeNormalize(Vector2.UnitX);
                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(), tip, dir * 8f,
                            ModContent.ProjectileType<PrototypeCleaveWave>(),
                            PrototypeBoss.Damage((int)(WaveDamage * Boss.DamageScale)), 2f, Main.myPlayer, 0f, 0f, Boss.Colour);
                    }

                    if (t >= spin)
                    {
                        Boss.Next(2);
                    }

                    break;

                default:
                    // Dazed: it hangs, the sword dragging. Strike now.
                    NPC.velocity *= 0.9f;

                    if (t % 10 == 0 && !Main.dedServ)
                    {
                        ParticleBursts.Motes(Boss.Core + new Vector2(0f, -140f), Boss.Light, 3, 18f, 30);
                    }

                    if (t >= 40)
                    {
                        Boss.Done();
                    }

                    break;
            }
        }

        private void DoExecution(Player player)
        {
            int t = Boss.ActionTimer;
            const int lockAt = 12;
            const int strikeAt = 54;

            switch (Boss.Step)
            {
                case 0:
                    // The first tick of an action reads 1 (the boss counts it up the tick it is picked).
                    if (t == 1)
                    {
                        sinceExecution = 0;
                        SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.3f }, Boss.Core);
                    }

                    float side = Boss.Core.X < player.Center.X ? -1f : 1f;
                    Boss.Move(player.Center + new Vector2(side * 280f, -230f), 9f * Boss.Speed, 0.35f);

                    if (t == lockAt)
                    {
                        if (Server)
                        {
                            mark = player.Center;
                            NPC.netUpdate = true;

                            foreach (float angle in new[] { MathHelper.PiOver4, 3f * MathHelper.PiOver4 })
                            {
                                Vector2 dir = angle.ToRotationVector2();
                                Warn(mark - dir * 760f, angle, 1520f, strikeAt - lockAt);
                            }
                        }

                        SoundEngine.PlaySound(SoundID.Item113 with { Pitch = -0.4f }, Boss.Core);
                    }

                    if (t > lockAt && t % 6 == 0 && !Main.dedServ && TipWorld(out Vector2 tip))
                    {
                        ParticleBursts.Sparks(tip, Boss.Light, 4, 4f, 18);
                    }

                    if (t >= strikeAt)
                    {
                        NPC.velocity *= 0.2f;
                        StartCut(12, 0f);

                        if (Server)
                        {
                            foreach (float angle in new[] { MathHelper.PiOver4, 3f * MathHelper.PiOver4 })
                            {
                                Projectile.NewProjectile(
                                    NPC.GetSource_FromAI(), mark, Vector2.Zero,
                                    ModContent.ProjectileType<PrototypeExecutionRift>(),
                                    PrototypeBoss.Damage((int)(RiftDamage * Boss.DamageScale)), 6f, Main.myPlayer, angle, 760f, Boss.Colour);
                            }
                        }

                        SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.4f }, mark);
                        SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.7f }, Boss.Core);

                        if (!Main.dedServ)
                        {
                            Main.instance.CameraModifiers.Add(new PunchCameraModifier(mark, Main.rand.NextVector2Unit(), 16f, 6f, 24, 1800f, "PrototypeExecution"));
                        }

                        Boss.Next(1);
                    }

                    break;

                case 1:
                    NPC.velocity *= 0.85f;

                    if (t >= 12)
                    {
                        Boss.Next(2);
                    }

                    break;

                default:
                    NPC.velocity *= 0.9f;

                    if (t >= 40)
                    {
                        Boss.Done();
                    }

                    break;
            }
        }

        // ==========================================================================================
        // Helpers
        // ==========================================================================================

        // A cut begins: the blade hurts for 'ticks' (PrototypeBladeStrike), the body lunges forward.
        private void StartCut(int ticks, float lunge)
        {
            if (lunge > 0f)
            {
                NPC.velocity = new Vector2(Facing * lunge * Boss.Speed, NPC.velocity.Y * 0.3f);
            }

            if (Server)
            {
                Projectile.NewProjectile(
                    NPC.GetSource_FromAI(), Boss.Core, Vector2.Zero,
                    ModContent.ProjectileType<PrototypeBladeStrike>(),
                    PrototypeBoss.Damage((int)(BladeDamage * Boss.DamageScale)), 5f, Main.myPlayer, NPC.whoAmI, ticks + 4, Boss.Colour);
                NPC.netUpdate = true;
            }

            SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.45f }, Boss.Core);
        }

        // From phase 2 each cut throws a crescent at the player.
        private void Crescent(Player player)
        {
            if (Boss.Phase < 2 || !Server || !TipWorld(out Vector2 tip))
            {
                return;
            }

            Vector2 from = Vector2.Lerp(HandWorld(), tip, 0.6f);
            Vector2 dir = (player.Center - from).SafeNormalize(new Vector2(Facing, 0f));
            Projectile.NewProjectile(
                NPC.GetSource_FromAI(), from, dir * 9f,
                ModContent.ProjectileType<PrototypeCleaveWave>(),
                PrototypeBoss.Damage((int)(WaveDamage * Boss.DamageScale)), 2f, Main.myPlayer, 0f, 0f, Boss.Colour);
        }

        // The point of the sword flashes: the cue that a blow is coming (every client).
        private void Glint()
        {
            SoundEngine.PlaySound(SoundID.Item9 with { Pitch = 0.4f, Volume = 0.7f }, Boss.Core);

            if (!Main.dedServ && TipWorld(out Vector2 tip))
            {
                ParticleBursts.Flash(tip, Color.White, 1, 4, 14);
                ParticleBursts.Sparks(tip, Boss.Light, 8, 5f, 18);
            }
        }

        // (Warn and FindGround, shared by every form, are in PrototypeForm.)

        // ==========================================================================================
        // The pose: worked out every tick on every machine from the synced action, step and timer
        // ==========================================================================================

        private const float RestArm = 75f;
        private const float RestWrist = -25f;

        public override void Update()
        {
            float tArm;
            float tWrist;
            float tReach = 0f;
            float tScale = 1f;
            bool snap = false;
            bool exact = false;
            live = false;
            bladeGround = float.NaN;

            int t = Boss.ActionTimer;
            int step = Boss.Step;
            int action = Boss.CurrentAction;
            float sway = 3f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 2.2f);

            tArm = D(RestArm + sway);
            tWrist = D(RestWrist);

            if (Boss.Dying)
            {
                tArm = D(105f);
                tWrist = D(20f);
            }
            else if (action == 0)
            {
                // The intro: it points the sword at whoever woke it.
                tArm = D(-15f);
                tWrist = D(0f);

                // Its entrance (D-071): its own sword, giant, stands buried in the ground. It falls
                // onto it with the arm reaching down, grips it (the hand now holds the very sword that
                // fell: same sheet, same size, same place), rips it out, swings it over its head,
                // and the blade shrinks back to its own size. Exact poses: the hand must stay on
                // the hilt.
                int arriving = Boss.Arriving ? t - RitualTicks : int.MaxValue;

                if (arriving < PulledOut)
                {
                    tArm = D(90f);
                    tWrist = 0f;
                    tScale = arriving < BodyLands ? 0.02f : GiantScale;
                    snap = exact = true;

                    if (arriving >= BodyLands)
                    {
                        bladeGround = plantGround;
                    }
                }
                else if (arriving < SwingEnds)
                {
                    float k = (arriving - PulledOut) / (float)(SwingEnds - PulledOut);
                    tArm = MathHelper.Lerp(D(90f), D(-100f), EaseInOut(k));
                    tWrist = MathHelper.Lerp(0f, D(-10f), k);
                    tScale = GiantScale;
                    snap = exact = true;
                }
                else if (arriving < BladeShrunk)
                {
                    // Held over its head, trembling, while the giant blade burns down to its size.
                    float k = (arriving - SwingEnds) / (float)(BladeShrunk - SwingEnds);
                    tArm = D(-100f) + D(1.5f) * (float)System.Math.Sin(arriving * 1.9f);
                    tWrist = D(-10f);
                    tScale = MathHelper.Lerp(GiantScale, 1f, EaseOut(k));
                    snap = exact = true;
                }
            }
            else if (action == PrototypeBoss.CoreVentAction)
            {
                // The sword planted in the ground while the core opens.
                tArm = D(82f);
                tWrist = D(8f);
            }
            else if (action == FormAction(Cleave))
            {
                switch (step)
                {
                    case 0: tArm = D(55f); tWrist = D(-30f); break;
                    case 1:
                        float k = MathHelper.Clamp(t / (float)WindUp, 0f, 1f);
                        tArm = MathHelper.Lerp(D(55f), D(-150f), EaseOut(k));
                        tWrist = MathHelper.Lerp(D(-30f), D(-40f), k);
                        break;
                    case 2:
                        k = MathHelper.Clamp(t / (float)Swing, 0f, 1f);
                        tArm = MathHelper.Lerp(D(-150f), D(110f), EaseInOut(k));
                        tWrist = MathHelper.Lerp(D(-40f), D(0f), k);
                        snap = live = t < Swing;
                        break;
                    case 3: tArm = D(110f); tWrist = D(0f); break;
                    case 4:
                        k = MathHelper.Clamp(t / (float)Swing, 0f, 1f);
                        tArm = MathHelper.Lerp(D(110f), D(-115f), EaseInOut(k));
                        tWrist = MathHelper.Lerp(D(0f), D(-20f), k);
                        snap = live = t < Swing;
                        break;
                    case 5:
                        tArm = aim;
                        tWrist = 0f;
                        tReach = t < 8 ? -10f : 14f;
                        live = t >= 8 && t < 24;
                        break;
                }
            }
            else if (action == FormAction(Thrust))
            {
                switch (step)
                {
                    case 0: tArm = D(0f); tWrist = 0f; tReach = -8f; break;
                    case 1: tArm = aim; tWrist = 0f; tReach = -14f; break;
                    case 2: tArm = aim; tWrist = 0f; tReach = 14f; snap = true; live = t < 24; break;
                    case 3:
                        float k = MathHelper.Clamp(t / (float)Swing, 0f, 1f);
                        tArm = MathHelper.Lerp(aim, D(-120f), EaseInOut(k));
                        tWrist = MathHelper.Lerp(0f, D(-20f), k);
                        snap = live = t < Swing;
                        break;
                }
            }
            else if (action == FormAction(Slam))
            {
                switch (step)
                {
                    case 0: tArm = D(-95f); tWrist = D(-10f); break;
                    case 1: tArm = D(-100f) + D(2f) * (float)System.Math.Sin(t * 1.3f); tWrist = D(-15f); break;
                    case 2:
                        float k = MathHelper.Clamp(t / 10f, 0f, 1f);
                        tArm = MathHelper.Lerp(D(-100f), D(95f), k * k);
                        tWrist = MathHelper.Lerp(D(-15f), 0f, k);
                        snap = true;
                        live = true;
                        break;
                    case 3: tArm = D(92f); tWrist = D(5f); break;
                }
            }
            else if (action == FormAction(Whirlwind))
            {
                switch (step)
                {
                    case 0:
                        tArm = MathHelper.Lerp(D(RestArm), 0f, MathHelper.Clamp(t / 20f, 0f, 1f));
                        tWrist = 0f;
                        break;
                    case 1:
                        tArm = -0.3f * t;   // about three turns a second: fast, but the blade still reads
                        tWrist = 0f;
                        tReach = 6f;
                        snap = true;
                        live = true;
                        break;
                    default: tArm = D(100f); tWrist = D(12f); break;
                }
            }
            else if (action == FormAction(Execution))
            {
                switch (step)
                {
                    case 0:
                        tArm = D(-100f);
                        tWrist = D(-10f);
                        tScale = MathHelper.Lerp(1f, 1.7f, EaseOut(MathHelper.Clamp(t / 40f, 0f, 1f)));
                        break;
                    case 1:
                        float k = MathHelper.Clamp(t / 10f, 0f, 1f);
                        tArm = MathHelper.Lerp(D(-100f), D(115f), EaseInOut(k));
                        tWrist = 0f;
                        tScale = 1.7f;
                        snap = true;
                        live = t < 10;
                        break;
                    default:
                        tScale = MathHelper.Lerp(1.7f, 1f, MathHelper.Clamp(t / 30f, 0f, 1f));
                        break;
                }
            }

            if (snap)
            {
                arm = tArm;
                wrist = tWrist;
                reach = tReach;
            }
            else
            {
                // Ease toward the pose; the long way round a spin is never taken.
                arm = tArm + MathHelper.WrapAngle(arm - tArm);
                arm = MathHelper.Lerp(arm, tArm, 0.3f);
                wrist = MathHelper.Lerp(wrist, tWrist, 0.3f);
                reach = MathHelper.Lerp(reach, tReach, 0.3f);
            }

            bladeScale = exact ? tScale : MathHelper.Lerp(bladeScale, tScale, 0.25f);

            // The burning blade of the Execution sheds fire while it grows (not from a blade still
            // buried in the entrance).
            if (!Main.dedServ && bladeScale > 1.15f && float.IsNaN(bladeGround) && Main.rand.NextBool(2) && TipWorld(out Vector2 at))
            {
                Vector2 along = Vector2.Lerp(HandWorld(), at, Main.rand.NextFloat(0.2f, 1f));
                ParticleSystem.Spawn(new PixelParticle(along, new Vector2(0f, -Main.rand.NextFloat(0.6f, 1.6f)), Boss.Light, Main.rand.Next(20, 40)) { Drag = 0.97f });
            }
        }

        // ==========================================================================================
        // The entrance (D-071): the owner, 2026-12-19: "la espada que cae del cielo has que sea la
        // misma que tiene la mano y has que su animacion sea mas amenazante algo que infunda temor y
        // haz su animacion mas exagerada". The dark falls and a heart beats, ever faster. Its OWN
        // sword, twice its size, comes down out of the sky, hangs trembling and crackling over a mark
        // on the ground, draws back and dives; the earth breaks where it buries itself. The vessel
        // falls onto the hilt, grips it (from then on its hand holds that very sword), rips it out,
        // swings it over the summoner's head and roars with its name; the blade burns down to its own
        // size and the dark lifts. Harmless: it strikes and takes nothing until the fight begins.
        // ==========================================================================================

        public override Color SoulColour => Color.OrangeRed;

        private const int DarkFalls = 24;     // the dark has fallen
        private const int SwordSeen = 8;      // the sword comes out of the sky
        private const int SwordHangs = 36;    // it hangs over the mark
        private const int SwordDives = 50;    // it dives
        private const int SwordLands = 54;    // and buries itself
        private const int BodyDrops = 66;
        private const int BodyLands = 80;     // the hand closes on the hilt
        private const int BladeTaken = 92;    // it rips the sword out
        private const int PulledOut = 102;    // the point is out of the ground; the swing begins
        private const int SwingEnds = 110;    // over its head: the roar comes with the name (TitleTick)
        private const int BladeShrunk = 146;  // the blade is its own size again
        private const int DarkLifts = 150;

        // The heart that beats while it comes, ever faster.
        private static readonly int[] Heartbeats = { 14, 26, 36, 43, 48 };

        private const float GiantScale = 2f;     // twice its size: a whole scale, crisp 4x4 art pixels
        private const float Buried = 150f;      // how deep its point goes
        private const float HangHeight = 120f;  // its point over the ground while it hangs
        private const float DrawBack = 40f;       // how far it draws back before it dives
        private const float SkyHeight = 900f;   // where its point comes from
        private const float RipRise = 170f;     // how far the vessel rises pulling it out (more than Buried)

        // Where the sword falls: on the ground before the summoner, on the side they face.
        private static Vector2 PlantPoint(Vector2 spot, int side)
        {
            float x = spot.X + side * 230f;
            return new Vector2(x, FindGround(x, spot.Y - 40f));
        }

        // Where the buried sword's grip stands.
        private static Vector2 BuriedGrip(Vector2 plant) => new Vector2(plant.X, plant.Y + Buried - GripToTip * GiantScale);

        // The hand from the body with the arm straight down (ShoulderWorld plus the arm, at rest).
        private Vector2 HandDown => Boss.Core - NPC.Center + new Vector2(Facing * Shoulder.X, Shoulder.Y - 6f + ArmLength);

        protected override Vector2 ArrivalCenter(int t, Vector2 spot, int side)
        {
            // Placed by its hand: wherever puts the hand on the hilt.
            Vector2 landed = BuriedGrip(PlantPoint(spot, side)) - HandDown;
            Vector2 high = landed - new Vector2(0f, 520f);

            if (t < BodyDrops)
            {
                return high;
            }

            // It lands a tick early: the AI runs a tick ahead of the drawing, so the hand is on the
            // hilt the frame the sword stops being drawn on its own.
            if (t < BodyLands - 1)
            {
                float k = (t - BodyDrops) / (float)(BodyLands - 1 - BodyDrops);
                return Vector2.Lerp(high, landed, k * k);
            }

            if (t < BladeTaken)
            {
                return landed;
            }

            float u = MathHelper.Clamp((t - BladeTaken) / (float)(PulledOut - BladeTaken), 0f, 1f);
            return landed - new Vector2(0f, RipRise * EaseOut(u));
        }

        protected override float ArrivalAlpha(int t) => (t - BodyDrops) / 8f;

        protected override void ArrivalEffects(int t, Vector2 spot, int side)
        {
            Vector2 plant = PlantPoint(spot, side);
            plantGround = plant.Y;

            if (t == 0)
            {
                // The dark falls, and something far above answers.
                SoundEngine.PlaySound(SoundID.Roar with { Pitch = -1f, Volume = 0.45f }, plant);
            }
            else if (t == SwordSeen)
            {
                SoundEngine.PlaySound(SoundID.Item9 with { Pitch = -0.8f, Volume = 0.8f }, plant);
            }
            else if (t == SwordDives)
            {
                SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.9f }, plant);
            }
            else if (t == SwordLands)
            {
                Buries(plant);
            }
            else if (t == BodyLands)
            {
                SoundEngine.PlaySound(SoundID.Item37 with { Pitch = -0.4f }, plant);
                SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.6f, Volume = 0.6f }, plant);

                if (!Main.dedServ)
                {
                    Main.instance.CameraModifiers.Add(new PunchCameraModifier(plant, Vector2.UnitY, 7f, 6f, 16, 1600f, "PrototypeArrivalGrip"));
                    ParticleBursts.Sparks(BuriedGrip(plant), Boss.Light, 18, 7f, 22);
                }
            }
            else if (t == BladeTaken)
            {
                SoundEngine.PlaySound(SoundID.Item70 with { Pitch = -0.9f }, plant);
                SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.5f, Volume = 0.7f }, plant);

                if (!Main.dedServ)
                {
                    Main.instance.CameraModifiers.Add(new PunchCameraModifier(plant, -Vector2.UnitY, 11f, 6f, 22, 2000f, "PrototypeArrivalRip"));
                    ParticleBursts.Sparks(plant, SoulColour, 26, 10f, 30);
                    ParticleBursts.Puff(plant, new Color(34, 24, 44), 12, 60);
                }
            }
            else if (t == PulledOut)
            {
                SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.7f }, Boss.Core);
            }
            else if (t == SwingEnds)
            {
                SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.2f }, Boss.Core);

                if (!Main.dedServ)
                {
                    Main.instance.CameraModifiers.Add(new PunchCameraModifier(Boss.Core, Vector2.UnitX, 14f, 5f, 40, 2400f, "PrototypeArrivalRoar"));
                    ParticleBursts.Ring(HandWorld(), SoulColour, 12f, 260f, 26, 2);
                }
            }

            // The heart beats under it all, ever faster.
            if (System.Array.IndexOf(Heartbeats, t) >= 0)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -1f, Volume = 0.3f }, plant);

                if (!Main.dedServ)
                {
                    Main.instance.CameraModifiers.Add(new PunchCameraModifier(plant, Vector2.UnitY, 2.5f, 4f, 10, 2400f, "PrototypeArrivalBeat"));
                }
            }

            if (Main.dedServ)
            {
                return;
            }

            if (t >= SwordSeen && t < BodyLands)
            {
                // It lights what is round it while it falls and stands, and embers drip from it while it
                // comes; once it stands, they rise from the wound.
                Vector2 grip = FallingGrip(t, plant, out _);
                Vector2 tip = grip + new Vector2(0f, GripToTip * GiantScale);
                Lighting.AddLight(Vector2.Lerp(grip, tip, 0.3f), Boss.Light.ToVector3() * 0.7f);
                Lighting.AddLight(Vector2.Lerp(grip, tip, 0.7f), Boss.Light.ToVector3() * 0.7f);

                if (t < SwordLands && t % 2 == 0)
                {
                    Vector2 at = grip + new Vector2(Main.rand.NextFloat(-10f, 10f), Main.rand.NextFloat(GripToTip * GiantScale));
                    ParticleSystem.Spawn(new PixelParticle(at, new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), Main.rand.NextFloat(0.6f, 2f)), SoulColour, Main.rand.Next(30, 50)) { Drag = 0.98f });
                }
            }

            if (t >= SwordLands && t < BladeTaken && t % 3 == 0)
            {
                Vector2 at = plant + new Vector2(Main.rand.NextFloat(-40f, 40f), -2f);
                ParticleSystem.Spawn(new PixelParticle(at, new Vector2(0f, -Main.rand.NextFloat(0.6f, 1.8f)), SoulColour, Main.rand.Next(24, 40)) { Drag = 0.97f });
            }

            // Gripped, the sword holds fast: the ground keeps breaking round it.
            if (t > BodyLands && t < BladeTaken && t % 4 == 0)
            {
                Projectiles.ShotFx.Punch(plant, 2.5f, 6);
                GroundBreaks(plant, 6, 3f);
            }

            // And bursts while it comes out.
            if (t >= BladeTaken && t < PulledOut)
            {
                GroundBreaks(plant, 5, 6f);
            }
        }

        // The sword buries itself: the one flash of the entrance, the ground breaking far round it.
        private void Buries(Vector2 plant)
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.8f }, plant);
            SoundEngine.PlaySound(SoundID.Item70 with { Pitch = -0.7f }, plant);
            SoundEngine.PlaySound(SoundID.Item37 with { Pitch = -0.6f, Volume = 0.8f }, plant);

            if (Main.dedServ)
            {
                return;
            }

            Main.instance.CameraModifiers.Add(new PunchCameraModifier(plant, Vector2.UnitY, 20f, 7f, 36, 2400f, "PrototypeArrival"));
            ParticleBursts.Flash(plant, SoulColour, 3, 8, 18);
            ParticleBursts.Ring(plant, SoulColour, 16f, 340f, 28, 3);
            ParticleBursts.Ring(plant, Boss.Light, 9f, 170f, 22, 2);
            ParticleBursts.Sparks(plant, SoulColour, 44, 13f, 36);
            ParticleBursts.Puff(plant, new Color(34, 24, 44), 18, 70);
            GroundBreaks(plant, 48, 8f);
        }

        // Earth and rock thrown up where the sword stands (clients).
        private static void GroundBreaks(Vector2 plant, int count, float force)
        {
            for (int i = 0; i < count; i++)
            {
                Dust.NewDustDirect(plant - new Vector2(40f, 8f), 80, 12, i % 3 == 0 ? DustID.Dirt : DustID.Stone,
                    Main.rand.NextFloat(-force, force), -Main.rand.NextFloat(force * 0.6f, force * 1.6f), 0, default, 1.2f);
            }
        }

        // How hard the heart is beating at tick t (1 on a beat, fading in a few ticks).
        private static float Heartbeat(int t)
        {
            float beat = 0f;

            foreach (int b in Heartbeats)
            {
                if (t >= b)
                {
                    beat = System.Math.Max(beat, (float)System.Math.Exp(-(t - b) / 4f));
                }
            }

            return beat;
        }

        // Where the giant sword's grip is at tick t, before the hand takes it, and its angle: it
        // points straight down; it comes out of the sky slowing, hangs trembling ever harder, draws
        // back, dives; buried, it quivers round its point and settles.
        private static Vector2 FallingGrip(int t, Vector2 plant, out float angle)
        {
            float length = GripToTip * GiantScale;
            angle = MathHelper.PiOver2;

            if (t < SwordHangs)
            {
                float k = MathHelper.Clamp((t - SwordSeen) / (float)(SwordHangs - SwordSeen), 0f, 1f);
                return new Vector2(plant.X, MathHelper.Lerp(plant.Y - SkyHeight, plant.Y - HangHeight, EaseOut(k)) - length);
            }

            if (t < SwordDives)
            {
                float k = (t - SwordHangs) / (float)(SwordDives - SwordHangs);
                float shake = ((t / 2) % 2 == 0 ? 1f : -1f) * (1f + 3f * k);
                return new Vector2(plant.X + shake, plant.Y - HangHeight - DrawBack * EaseOut(k) - length);
            }

            if (t < SwordLands)
            {
                float k = (t - SwordDives) / (float)(SwordLands - SwordDives);
                return new Vector2(plant.X, MathHelper.Lerp(plant.Y - HangHeight - DrawBack, plant.Y + Buried, k * k) - length);
            }

            float lean = 7f * (float)System.Math.Sin((t - SwordLands) * 1.7f) * (float)System.Math.Exp(-(t - SwordLands) / 9f);
            angle = (float)System.Math.Atan2(length, -lean);
            return new Vector2(plant.X + lean, plant.Y + Buried - length);
        }

        protected override void DrawArrival(SpriteBatch spriteBatch, Vector2 screenPos, int t, Vector2 spot, int side)
        {
            Vector2 plant = PlantPoint(spot, side);
            Color soul = Projectiles.ShotFx.Light(SoulColour);
            float beat = Heartbeat(t);

            // The dark falls over everything drawn before it -- the sky, the ground, other creatures --
            // while the summoner (drawn after) stands lit in it. It throbs with the heart and lifts
            // with the roar.
            float dark = t < SwingEnds
                ? MathHelper.Clamp(t / (float)DarkFalls, 0f, 1f)
                : 1f - MathHelper.Clamp((t - SwingEnds) / (float)(DarkLifts - SwingEnds), 0f, 1f);

            if (dark > 0f)
            {
                spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(-200, -200, Main.screenWidth + 400, Main.screenHeight + 400),
                    Color.Black * (dark * (0.55f + 0.12f * beat)));
            }

            if (t >= SwordSeen && t < SwordLands)
            {
                // The sky marks the spot: a thread of light down to it, and rings closing on it ever faster.
                float near = MathHelper.Clamp((t - SwordSeen) / (float)(SwordDives - SwordSeen), 0f, 1f);
                Projectiles.ShotFx.Arc(spriteBatch, plant, plant - new Vector2(0f, 1100f), screenPos, soul, 0f, 0, (0.1f + 0.2f * near) * (1f + beat), 1);

                for (int i = 0; i < 3; i++)
                {
                    float c = (i / 3f + t * t * 0.0009f) % 1f;
                    float r = MathHelper.Lerp(150f, 14f, c);
                    LightRing(spriteBatch, screenPos, plant, r, r * 0.22f, SoulColour, (0.25f + 0.6f * near) * 4f * c * (1f - c), 1, 24);
                }

                // Hanging, it crackles down to the ground.
                if (t >= SwordHangs)
                {
                    Vector2 hung = FallingGrip(t, plant, out _);

                    for (int i = 0; i < 2; i++)
                    {
                        Vector2 from = hung + new Vector2(0f, GripToTip * GiantScale * (0.55f + 0.3f * i));
                        Vector2 to = plant + new Vector2((i == 0 ? -1f : 1f) * (30f + 25f * ((t / 3 + i) % 3)), 0f);
                        Projectiles.ShotFx.Arc(spriteBatch, from, to, screenPos, soul, 9f, (t / 3) * 7 + i * 13, 0.6f, 1);
                    }
                }
            }

            // The wound in the ground: cracks running out from it, glowing until it is torn open.
            if (t >= SwordLands)
            {
                float grow = MathHelper.Clamp((t - SwordLands) / 6f, 0f, 1f);
                float glow = 1f - MathHelper.Clamp((t - BladeTaken) / 50f, 0f, 1f);

                for (int i = 0; glow > 0f && i < 6; i++)
                {
                    float dir = i % 2 == 0 ? 1f : -1f;
                    Vector2 end = plant + new Vector2(dir * (60f + 28f * (i / 2)) * grow, 2f + 5f * (i / 2));
                    Projectiles.ShotFx.Arc(spriteBatch, plant + new Vector2(dir * 6f, 1f), end, screenPos, soul, 4f, 31 + i, 0.75f * glow * (0.85f + 0.15f * beat), 1);
                }

                Projectiles.ShotFx.Halo(plant, SoulColour, 3, 0.4f * glow);
            }

            // The giant sword itself, until the hand takes it; the dive leaves after-images.
            if (t >= SwordSeen && t < BodyLands)
            {
                float power = 1.15f + 0.35f * beat;

                if (t >= SwordDives && t <= SwordLands)
                {
                    for (int i = 3; i >= 1; i--)
                    {
                        Vector2 ghost = FallingGrip(t - i, plant, out float ghostAngle);
                        DrawGiantSword(spriteBatch, screenPos, ghost, ghostAngle, 0.35f / i, power, plant.Y);
                    }
                }

                Vector2 grip = FallingGrip(t, plant, out float angle);
                Projectiles.ShotFx.Halo(grip + new Vector2(0f, GripToTip), SoulColour, 4, 0.22f * (1f + beat));
                DrawGiantSword(spriteBatch, screenPos, grip, angle, 1f, power, plant.Y);
            }

            // The swing: the point's path burns in the air behind it.
            if (t > PulledOut && t < SwingEnds + 8)
            {
                Vector2 hand = HandWorld();
                float length = GripToTip * GiantScale * 0.95f;
                float fade = t < SwingEnds ? 1f : 1f - (t - SwingEnds) / 8f;
                float to = arm + wrist;
                Vector2 last = hand + World(D(90f)).ToRotationVector2() * length;

                for (int i = 1; i <= 12; i++)
                {
                    Vector2 next = hand + World(MathHelper.Lerp(D(90f), to, i / 12f)).ToRotationVector2() * length;
                    Projectiles.ShotFx.Arc(spriteBatch, last, next, screenPos, soul, 0f, 0, fade * (0.15f + 0.6f * i / 12f), 3);
                    last = next;
                }
            }
        }

        // The sword as its hand holds it -- its sheet and its glow, drawn as Draw draws them -- at twice
        // its size, pointing down; what is under the ground is cut away.
        private void DrawGiantSword(SpriteBatch spriteBatch, Vector2 screenPos, Vector2 grip, float angle, float opacity, float power, float ground)
        {
            Texture2D bladeTex = Load(ref bladeAsset, "Prototype01_WarriorBlade");
            Texture2D bladeGlow = Load(ref bladeGlowAsset, "Prototype01_WarriorBlade_Glow");

            Rectangle src = new Rectangle(0, 0, bladeTex.Width, bladeTex.Height / 2);
            src.Width = (int)MathHelper.Clamp(BladePivot.X + (ground - grip.Y) / GiantScale, 0f, bladeTex.Width);

            if (src.Width <= 0)
            {
                return;
            }

            SpriteEffects fx = Facing == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Vector2 at = grip - screenPos;

            spriteBatch.Draw(bladeTex, at, src, Color.White * opacity, angle, BladePivot, GiantScale, fx, 0f);

            for (int i = 0; i < 4; i++)
            {
                Vector2 step = i == 0 ? new Vector2(2f, 0f) : i == 1 ? new Vector2(-2f, 0f) : i == 2 ? new Vector2(0f, 2f) : new Vector2(0f, -2f);
                spriteBatch.Draw(bladeGlow, at + step, src, Glow(0.25f * power * opacity), angle, BladePivot, GiantScale, fx, 0f);
            }

            spriteBatch.Draw(bladeGlow, at, src, Glow(0.7f * power * opacity), angle, BladePivot, GiantScale, fx, 0f);
        }

        // ==========================================================================================
        // Geometry
        // ==========================================================================================

        // Where the shoulder is: beside the soul on the side it faces, bobbing with its idle frame
        // and tilting with its body.
        private Vector2 ShoulderWorld()
        {
            int frame = NPC.frame.Height > 0 ? NPC.frame.Y / NPC.frame.Height : 0;
            float bob = frame == 1 ? 2f : frame == 3 ? -2f : 0f;
            Vector2 local = Boss.Core - NPC.Center + new Vector2(0f, -6f) + new Vector2(Facing * Shoulder.X, Shoulder.Y + bob);
            return NPC.Center + local.RotatedBy(NPC.rotation) + World(arm).ToRotationVector2() * reach;
        }

        private Vector2 HandWorld() => ShoulderWorld() + World(arm).ToRotationVector2() * ArmLength;

        private bool TipWorld(out Vector2 tip)
        {
            tip = HandWorld() + World(arm + wrist).ToRotationVector2() * GripToTip * bladeScale;
            return true;
        }

        public override bool Blade(out Vector2 from, out Vector2 to, out float width)
        {
            Vector2 hand = HandWorld();
            Vector2 dir = World(arm + wrist).ToRotationVector2();
            from = hand + dir * GuardAt * bladeScale;
            to = hand + dir * GripToTip * bladeScale;
            width = EdgeWidth * bladeScale;
            return live && !Boss.Dying;
        }

        // ==========================================================================================
        // Phase 3 and drawing
        // ==========================================================================================

        // Phase 3: its chain mantle snaps from the shoulders and the crack in the blade bursts open.
        public override bool BreakApart(Vector2 soul)
        {
            Color iron = new Color(122, 108, 148);

            foreach (float side in new[] { -1f, 1f })
            {
                Vector2 shoulder = soul + new Vector2(side * 30f, -6f);
                ParticleBursts.Sparks(shoulder, iron, 16, 8f, 30);
                ParticleBursts.Ring(shoulder, Boss.Light, 8f, 80f, 18, 2);

                for (int i = 0; i < 8; i++)
                {
                    Dust.NewDustDirect(shoulder - new Vector2(12f), 24, 24, DustID.Iron, side * 3f, 1f, 0, default, 1.3f);
                }
            }

            if (TipWorld(out Vector2 tip))
            {
                Vector2 hand = HandWorld();

                for (int i = 0; i < 12; i++)
                {
                    ParticleBursts.Sparks(Vector2.Lerp(hand, tip, i / 11f), Boss.Light, 3, 5f, 22);
                }
            }

            SoundEngine.PlaySound(SoundID.Unlock with { Pitch = -0.5f }, Boss.Core);
            SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.6f, Volume = 0.7f }, Boss.Core);
            return true;
        }

        private static Asset<Texture2D> armAsset;
        private static Asset<Texture2D> armGlowAsset;
        private static Asset<Texture2D> bladeAsset;
        private static Asset<Texture2D> bladeGlowAsset;

        private static Texture2D Load(ref Asset<Texture2D> asset, string name)
        {
            asset ??= ModContent.Request<Texture2D>("ETERNIA/Content/NPCs/Bosses/" + name, AssetRequestMode.ImmediateLoad);
            return asset.Value;
        }

        public override void Draw(SpriteBatch spriteBatch, Vector2 screenPos, Color tint, float opacity, int dying)
        {
            // While it dies the sword hangs from its hand and burns away with it.
            if (dying >= 0)
            {
                opacity *= 1f - MathHelper.Clamp((dying - 30) / 50f, 0f, 1f);

                if (opacity <= 0f)
                {
                    return;
                }
            }

            Texture2D armTex = Load(ref armAsset, "Prototype01_WarriorArm");
            Texture2D armGlow = Load(ref armGlowAsset, "Prototype01_WarriorArm_Glow");
            Texture2D bladeTex = Load(ref bladeAsset, "Prototype01_WarriorBlade");
            Texture2D bladeGlow = Load(ref bladeGlowAsset, "Prototype01_WarriorBlade_Glow");

            int frame = Boss.Phase >= 3 ? 1 : 0;
            Rectangle armSrc = new Rectangle(0, frame * armTex.Height / 2, armTex.Width, armTex.Height / 2);
            Rectangle bladeSrc = new Rectangle(0, frame * bladeTex.Height / 2, bladeTex.Width, bladeTex.Height / 2);

            // In its entrance the blade stands buried, pointing straight down: what is under the
            // ground is cut from the sheet (the sheet runs from the grip to the point).
            if (!float.IsNaN(bladeGround))
            {
                float shown = (bladeGround - HandWorld().Y) / bladeScale;
                bladeSrc.Width = (int)MathHelper.Clamp(BladePivot.X + shown, 0f, bladeTex.Width);
            }

            // Facing left the pieces are turned past the vertical: flipped top to bottom, their
            // top stays on top (both pivots sit on the middle row, so the flip keeps them).
            SpriteEffects fx = Facing == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;

            Vector2 shoulder = ShoulderWorld() - screenPos;
            Vector2 hand = HandWorld() - screenPos;
            float armAngle = World(arm);
            float bladeAngle = World(arm + wrist);

            float pulse = 0.75f + 0.25f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 4f);
            float power = (0.55f + 0.45f * Boss.Glow) * pulse * opacity * (0.6f + 0.4f * bladeScale);

            spriteBatch.Draw(bladeTex, hand, bladeSrc, tint * opacity, bladeAngle, BladePivot, bladeScale, fx, 0f);
            spriteBatch.Draw(armTex, shoulder, armSrc, tint * opacity, armAngle, ArmPivot, 1f, fx, 0f);

            for (int i = 0; i < 4; i++)
            {
                Vector2 step = i == 0 ? new Vector2(2f, 0f) : i == 1 ? new Vector2(-2f, 0f) : i == 2 ? new Vector2(0f, 2f) : new Vector2(0f, -2f);
                spriteBatch.Draw(bladeGlow, hand + step, bladeSrc, Glow(0.25f * power), bladeAngle, BladePivot, bladeScale, fx, 0f);
                spriteBatch.Draw(armGlow, shoulder + step, armSrc, Glow(0.25f * power), armAngle, ArmPivot, 1f, fx, 0f);
            }

            spriteBatch.Draw(bladeGlow, hand, bladeSrc, Glow(0.7f * power), bladeAngle, BladePivot, bladeScale, fx, 0f);
            spriteBatch.Draw(armGlow, shoulder, armSrc, Glow(0.7f * power), armAngle, ArmPivot, 1f, fx, 0f);

            Lighting.AddLight(HandWorld(), Boss.Light.ToVector3() * 0.4f * bladeScale);
        }

        // Light that ADDS to what is under it (no alpha in a premultiplied batch).
        private static Color Glow(float strength)
        {
            Color c = Color.White * strength;
            c.A = 0;
            return c;
        }

        // ==========================================================================================
        // Sync
        // ==========================================================================================

        public override void Send(BinaryWriter writer)
        {
            writer.Write(aim);
            writer.Write(slamX);
            writer.Write(groundY);
            writer.Write(mark.X);
            writer.Write(mark.Y);
        }

        public override void Receive(BinaryReader reader)
        {
            aim = reader.ReadSingle();
            slamX = reader.ReadSingle();
            groundY = reader.ReadSingle();
            mark = new Vector2(reader.ReadSingle(), reader.ReadSingle());
        }
    }
}
