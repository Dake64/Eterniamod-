using System.Collections.Generic;
using System.IO;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.Audio;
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

        // A line that warns where a blow will pass (harmless); the server spawns it for everyone.
        private void Warn(Vector2 from, float angle, float length, int ticks)
        {
            Projectile.NewProjectile(
                NPC.GetSource_FromAI(), from, Vector2.Zero,
                ModContent.ProjectileType<PrototypeWarningLine>(),
                0, ticks, Main.myPlayer, angle, length, Boss.Colour);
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

        // The first solid ground under x, searched down from fromY (or a little under it if none).
        private static float FindGround(float x, float fromY)
        {
            int i = (int)(x / 16f);
            int start = System.Math.Max(10, (int)(fromY / 16f));

            for (int j = start; j < start + 50 && j < Main.maxTilesY - 10; j++)
            {
                Tile tile = Framing.GetTileSafely(i, j);

                if (WorldGen.SolidTile(i, j) || (tile.HasTile && Main.tileSolidTop[tile.TileType]))
                {
                    return j * 16f;
                }
            }

            return fromY + 200f;
        }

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
            live = false;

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

            bladeScale = MathHelper.Lerp(bladeScale, tScale, 0.25f);

            // The burning blade of the Execution sheds fire while it grows.
            if (!Main.dedServ && bladeScale > 1.15f && Main.rand.NextBool(2) && TipWorld(out Vector2 at))
            {
                Vector2 along = Vector2.Lerp(HandWorld(), at, Main.rand.NextFloat(0.2f, 1f));
                ParticleSystem.Spawn(new PixelParticle(along, new Vector2(0f, -Main.rand.NextFloat(0.6f, 1.6f)), Boss.Light, Main.rand.Next(20, 40)) { Drag = 0.97f });
            }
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
