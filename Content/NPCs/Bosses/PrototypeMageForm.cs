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
    // PROTOTYPE-01 AS A MAGE: THE VESSEL OF THE TOME (D-070, 2026-12-18; docs/prototype01-forms.md
    // section 4). Woken by a Mage, the vessel copies it: a sorcerer of bone that FLOATS, robed, a fan
    // collar of bone behind its skull, a long staff of bone with an orb of light in three claws, and
    // a tome of bone floating over its off hand, chained to that wrist. It keeps its distance, moves
    // slowly, and every spell is warned first (the circle fills, a line marks the ray, the orb flickers).
    //
    //   * RUNE TRAPS: it strikes the air with its staff and circles of runes open on the ground under
    //     you and round you (3 / 4); each fills with light and bursts into a column of fire. Phase 3
    //     lays them one after another where you stand, chasing you.
    //   * ORBS: the tome rises over its head and opens; orbs of light circle it (3 / 4 / 5), and one
    //     by one they flicker and fly at you.
    //   * ARCANE RAY (phase 2+): it points the staff, a line marks where the ray begins, and a thick
    //     ray sweeps down an arc through you; phase 3 sweeps back up.
    //   * BLINK (phase 2+): it fades to motes, its core left hanging, and comes back on your other
    //     side throwing a ring of slow sparks (two in phase 3).
    //   * the shared CORE VENT (phase 3), the staff held up and the tome lowered.
    //   * STARFALL (phase 3): it rises with the tome held open over its head; columns over your
    //     ground are marked, leaving gaps, and stars fall down them -- twice, the gaps moved.
    //
    // THE STAFF ARM and THE TOME are drawn here, not in the body sheet (tools/gen_bosses.ps1:
    // "Prototype01_MageArm", "_MageStaff", "_MageTome"), so the staff really strikes and points and the
    // tome really rises, opens and turns its pages. The pose is worked out on every machine from the
    // synced action, step and timer; PrototypeArcaneBeam burns along Beam() while a ray is live.
    public class PrototypeMageForm : PrototypeForm
    {
        public PrototypeMageForm(PrototypeBoss boss) : base(boss)
        {
        }

        public override string Sheet => "Prototype01_Mage";

        public const int Runes = 0;
        public const int Orbs = 1;
        public const int Ray = 2;
        public const int Blink = 3;
        public const int Starfall = 4;

        // Damage before the boss's own scale (01: 0.75) and the Expert / Master step. The shared
        // fight's shots sit between 22 and 30; the Warrior's between 18 and 36.
        private const int OrbDamage = 20;
        private const int PillarDamage = 26;
        private const int BeamDamage = 30;
        private const int SparkDamage = 16;
        private const int StarDamage = 26;

        // --- The staff arm's and the tome's geometry (texture px; tools/gen_bosses.ps1 draws to these)
        // The shoulder it turns from, from the soul (Core + (0,-6)), on the side it faces.
        private static readonly Vector2 Shoulder = new Vector2(34f, -8f);
        public const float ArmLength = 68f;      // shoulder to fist
        public const float OrbAt = 160f;         // the staff, from the grip to the orb's heart

        // The pivots in the textures (each on its frame's middle row, so a flip keeps it).
        public static readonly Vector2 ArmPivot = new Vector2(14f, 20f);
        public static readonly Vector2 StaffPivot = new Vector2(40f, 24f);
        public static readonly Vector2 TomePivot = new Vector2(30f, 24f);
        private const float ClaspBelow = 20f;    // the tome's clasp, under its pivot

        // In facing space (x forward, y down) from the soul: where the tome rests, above the open off
        // hand (layout (36,-14)), and the shackle on that wrist its chain hangs from (layout (31,4)).
        private static readonly Vector2 TomeRest = new Vector2(-72f, -28f);
        private static readonly Vector2 Wrist = new Vector2(-62f, 8f);

        public const float BeamLength = 1100f;
        private static readonly float Sweep = MathHelper.ToRadians(35f);

        // --- Synced: what an attack locked in (SendExtraAI) -------------------------------------
        private float aim;        // the ray's middle angle, in facing space (0 forward, negative up)

        // Server only: attacks picked since the last Starfall, and where this wave's columns begin
        // (only the server spawns the warnings and the stars).
        private int sinceStarfall = 3;
        private float columnsX;
        private int columns;

        // --- The pose, on every machine (visual) -------------------------------------------------
        private float arm = MathHelper.ToRadians(70f);     // the arm's angle in facing space
        private float wrist = MathHelper.ToRadians(-150f); // the staff's turn from the arm
        private Vector2 tome = TomeRest;                   // the tome, in facing space from the soul
        private float tomeScale = 1f;
        private float tomeGlow = 0.3f;
        private float pages;                               // the clock its pages turn by
        private bool burning;                              // a ray is live

        private static float D(float degrees) => MathHelper.ToRadians(degrees);

        private static float EaseOut(float k) => 1f - (1f - k) * (1f - k) * (1f - k);

        private int Facing => NPC.spriteDirection == 1 ? 1 : -1;

        // An angle in facing space (0 straight ahead, negative up) as a world angle.
        private float World(float facing) => (Facing == 1 ? facing : MathHelper.Pi - facing) + NPC.rotation;

        // The facing-space angle from the shoulder toward a point.
        private float Toward(Vector2 at)
        {
            Vector2 d = at - ShoulderWorld();
            return (float)System.Math.Atan2(d.Y, d.X * Facing);
        }

        private bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        public override void FillPool(List<int> pool, int phase)
        {
            sinceStarfall++;

            pool.Add(FormAction(Runes));
            pool.Add(FormAction(Runes));
            pool.Add(FormAction(Orbs));
            pool.Add(FormAction(Orbs));

            if (phase >= 2)
            {
                pool.Add(FormAction(Ray));
                pool.Add(FormAction(Blink));
            }

            if (phase >= 3)
            {
                pool.Add(PrototypeBoss.CoreVentAction);

                if (sinceStarfall > 3)
                {
                    pool.Add(FormAction(Starfall));
                    pool.Add(FormAction(Starfall));
                }
            }
        }

        // It waits far and high, slowly: a Mage keeps its distance.
        public override bool Reposition(Player player, int phase, out Vector2 anchor, out float speed, out int hover)
        {
            float side = Boss.Core.X < player.Center.X ? -1f : 1f;
            anchor = player.Center + new Vector2(side * 380f, -200f);
            speed = (phase == 3 ? 10f : phase == 2 ? 8.5f : 7f) * Boss.Speed;
            hover = phase == 3 ? 28 : phase == 2 ? 40 : 56;
            return true;
        }

        // A ray, a strike of runes and the Starfall keep the side they began on.
        public override bool HoldsFacing =>
            Boss.CurrentAction == FormAction(Starfall) ||
            ((Boss.CurrentAction == FormAction(Ray) || Boss.CurrentAction == FormAction(Runes)) && Boss.Step > 0);

        public override void Act(int attack, Player player)
        {
            switch (attack)
            {
                case Runes: DoRunes(player); break;
                case Orbs: DoOrbs(player); break;
                case Ray: DoRay(player); break;
                case Blink: DoBlink(player); break;
                case Starfall: DoStarfall(player); break;
                default: Boss.Done(); break;
            }
        }

        // ==========================================================================================
        // The attacks
        // ==========================================================================================

        private int RuneFuse => Boss.Phase == 3 ? 42 : Boss.Phase == 2 ? 50 : 60;
        private const int Strike = 10;
        private const int ChaseEvery = 12;
        private const int ChaseCount = 5;

        private void DoRunes(Player player)
        {
            int t = Boss.ActionTimer;

            switch (Boss.Step)
            {
                case 0:
                    // It raises the staff, a little above you and to one side.
                    float side = Boss.Core.X < player.Center.X ? -1f : 1f;
                    Boss.Move(player.Center + new Vector2(side * 320f, -220f), 8f * Boss.Speed, 0.3f);

                    if (t == 6)
                    {
                        Glint();
                    }

                    if (t >= 22)
                    {
                        Boss.Next(1);
                    }

                    break;

                case 1:
                    NPC.velocity *= 0.85f;

                    if (Boss.Phase < 3)
                    {
                        // The strike: every circle at once, one under you.
                        if (t == Strike / 2)
                        {
                            StrikeSound();

                            if (Server)
                            {
                                float[] offsets = Boss.Phase == 2
                                    ? new[] { 0f, -130f, 130f, Main.rand.NextBool() ? -260f : 260f }
                                    : new[] { 0f, -150f, 150f };

                                foreach (float dx in offsets)
                                {
                                    Rune(player.Center.X + dx, player.Center.Y);
                                }
                            }
                        }

                        if (t >= Strike + RuneFuse)
                        {
                            Boss.Next(2);
                        }
                    }
                    else
                    {
                        // Phase 3: one after another, each where you stand when it is laid.
                        if (t % ChaseEvery == Strike / 2 && t < ChaseEvery * ChaseCount)
                        {
                            StrikeSound();

                            if (Server)
                            {
                                Rune(player.Center.X + player.velocity.X * 8f, player.Center.Y);
                            }
                        }

                        if (t >= ChaseEvery * ChaseCount + RuneFuse)
                        {
                            Boss.Next(2);
                        }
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

        private void Rune(float x, float y)
        {
            if (!Server)
            {
                return;
            }

            float ground = FindGround(x, y - 32f);
            Projectile.NewProjectile(
                NPC.GetSource_FromAI(), new Vector2(x, ground - 2f), Vector2.Zero,
                ModContent.ProjectileType<PrototypeRuneTrap>(),
                PrototypeBoss.Damage((int)(PillarDamage * Boss.DamageScale)), 0f, Main.myPlayer, RuneFuse, 0f, Boss.Colour);
        }

        private int OrbCount => Boss.Phase == 3 ? 5 : Boss.Phase == 2 ? 4 : 3;
        private const int FirstThrow = 50;
        private int ThrowEvery => Boss.Phase == 3 ? 12 : 16;

        private void DoOrbs(Player player)
        {
            int t = Boss.ActionTimer;
            NPC.velocity *= 0.9f;

            if (t == 1)
            {
                SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.3f }, Boss.Core);

                if (Server)
                {
                    int n = OrbCount;

                    for (int i = 0; i < n; i++)
                    {
                        // ai[1]: the tick it is thrown, and (as the fraction) its place on the circle.
                        float launch = FirstThrow + i * ThrowEvery + i / (float)n;
                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(), Boss.Core, Vector2.Zero,
                            ModContent.ProjectileType<PrototypeArcaneOrb>(),
                            PrototypeBoss.Damage((int)(OrbDamage * Boss.DamageScale)), 0f, Main.myPlayer, NPC.whoAmI, launch, Boss.Colour);
                    }
                }
            }

            if (t >= FirstThrow + (OrbCount - 1) * ThrowEvery + 24)
            {
                Boss.Done();
            }
        }

        // The ray turns with the staff from the shoulder, so it cannot be jumped: it is dodged by
        // leaving its fan -- behind the Mage, or close in under the staff, inside its reach (the ray
        // begins at the orb). Two lines mark the fan's edges before it burns.
        private int RayWarning => Boss.Phase == 3 ? 24 : Boss.Phase == 2 ? 30 : 36;
        private int SweepTicks => Boss.Phase == 3 ? 44 : 50;

        private void DoRay(Player player)
        {
            int t = Boss.ActionTimer;

            switch (Boss.Step)
            {
                case 0:
                    // Off to one side, a little above, close enough that its reach can be won.
                    float side = Boss.Core.X < player.Center.X ? -1f : 1f;
                    Boss.Move(player.Center + new Vector2(side * 360f, -60f), 9f * Boss.Speed, 0.35f);

                    if (t >= 30)
                    {
                        NPC.velocity *= 0.2f;

                        if (Server)
                        {
                            aim = MathHelper.Clamp(Toward(player.Center), D(-50f), D(50f));
                            NPC.netUpdate = true;
                        }

                        Glint();
                        Boss.Next(1);
                    }

                    break;

                case 1:
                    NPC.velocity *= 0.8f;

                    // Two lines show the fan: where the ray will begin and where it will stop. Each
                    // starts where the orb will be once the staff points along it (arm and staff in line).
                    if (t == 2 && Server)
                    {
                        foreach (float edge in new[] { aim - Sweep, aim + Sweep })
                        {
                            Vector2 orb = ShoulderWorld() + World(edge).ToRotationVector2() * (ArmLength + OrbAt);
                            Warn(orb, World(edge), 1000f, RayWarning - 2);
                        }
                    }

                    if (t >= RayWarning)
                    {
                        if (Server)
                        {
                            int ticks = SweepTicks * (Boss.Phase >= 3 ? 2 : 1);
                            Projectile.NewProjectile(
                                NPC.GetSource_FromAI(), Boss.Core, Vector2.Zero,
                                ModContent.ProjectileType<PrototypeArcaneBeam>(),
                                PrototypeBoss.Damage((int)(BeamDamage * Boss.DamageScale)), 0f, Main.myPlayer, NPC.whoAmI, ticks + 4, Boss.Colour);
                        }

                        SoundEngine.PlaySound(SoundID.Item72 with { Pitch = -0.4f }, Boss.Core);
                        SoundEngine.PlaySound(SoundID.Item122 with { Pitch = -0.5f, Volume = 0.6f }, Boss.Core);
                        Boss.Next(2);
                    }

                    break;

                case 2:
                case 3:
                    NPC.velocity *= 0.85f;

                    if (t % 12 == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item15 with { Pitch = -0.5f, Volume = 0.5f }, Boss.Core);
                    }

                    if (t >= SweepTicks)
                    {
                        Boss.Next(Boss.Step == 2 && Boss.Phase >= 3 ? 3 : 4);
                    }

                    break;

                default:
                    NPC.velocity *= 0.9f;

                    if (t >= 30)
                    {
                        Boss.Done();
                    }

                    break;
            }
        }

        // The ray's angle now, in facing space: down from above the aim, and in phase 3 back up.
        private float RayAngle()
        {
            float k = MathHelper.Clamp(Boss.ActionTimer / (float)SweepTicks, 0f, 1f);
            k = MathHelper.SmoothStep(0f, 1f, k);
            return Boss.Step == 3
                ? MathHelper.Lerp(aim + Sweep, aim - Sweep, k)
                : MathHelper.Lerp(aim - Sweep, aim + Sweep, k);
        }

        private const int FadeOut = 24;
        private const int Gone = 10;
        private const int FadeIn = 16;
        private const int SparkRing = 12;

        private void DoBlink(Player player)
        {
            int t = Boss.ActionTimer;

            switch (Boss.Step)
            {
                case 0:
                    NPC.velocity *= 0.85f;

                    if (t == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.6f }, Boss.Core);
                    }

                    if (!Main.dedServ && t % 3 == 0)
                    {
                        ParticleBursts.Motes(Boss.Core + new Vector2(0f, 40f), Boss.Light, 4, 70f, 30);
                    }

                    if (t >= FadeOut)
                    {
                        // The server moves it to your other side; the clients get it with the sync.
                        if (Server)
                        {
                            float side = Boss.Core.X < player.Center.X ? 1f : -1f;
                            Vector2 to = player.Center + new Vector2(side * 320f, -140f);
                            NPC.Center += to - Boss.Core;
                            NPC.velocity = Vector2.Zero;
                            NPC.netUpdate = true;
                        }

                        Boss.Next(1);
                    }

                    break;

                case 1:
                    NPC.velocity = Vector2.Zero;

                    if (!Main.dedServ && t % 2 == 0)
                    {
                        Vector2 from = Boss.Core + Main.rand.NextVector2CircularEdge(90f, 90f);
                        ParticleSystem.Spawn(new PixelParticle(from, (Boss.Core - from) * 0.08f, Boss.Light, 14) { Drag = 1f });
                    }

                    if (t >= Gone)
                    {
                        SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.1f }, Boss.Core);
                        Boss.Next(2);
                    }

                    break;

                case 2:
                    NPC.velocity = Vector2.Zero;

                    if (t == FadeIn || (Boss.Phase >= 3 && t == FadeIn + 20))
                    {
                        Nova(t == FadeIn ? 0f : MathHelper.Pi / SparkRing);
                    }

                    if (t >= FadeIn + (Boss.Phase >= 3 ? 34 : 14))
                    {
                        Boss.Next(3);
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

        // A ring of slow sparks thrown out from the core.
        private void Nova(float turn)
        {
            SoundEngine.PlaySound(SoundID.Item9 with { Pitch = -0.3f }, Boss.Core);

            if (!Main.dedServ)
            {
                ParticleBursts.Ring(Boss.Core, Boss.Light, 10f, 120f, 20, 2);
            }

            if (!Server)
            {
                return;
            }

            for (int i = 0; i < SparkRing; i++)
            {
                Vector2 velocity = (turn + i * MathHelper.TwoPi / SparkRing).ToRotationVector2() * 4.5f;
                Projectile.NewProjectile(
                    NPC.GetSource_FromAI(), Boss.Core, velocity,
                    ModContent.ProjectileType<PrototypeArcaneOrb>(),
                    PrototypeBoss.Damage((int)(SparkDamage * Boss.DamageScale)), 0f, Main.myPlayer, -1f, 0f, Boss.Colour);
            }
        }

        // The first wave puts 5 columns on you, centred; the second puts 6 in the gaps between them.
        private const int ColumnWarning = 48;
        private const float ColumnStep = 128f;
        private const float StarDrop = 560f;
        private const float StarSpeed = 15f;
        private static readonly int[] Waves = { 24, 84 };

        private void DoStarfall(Player player)
        {
            int t = Boss.ActionTimer;

            switch (Boss.Step)
            {
                case 0:
                    if (t == 1)
                    {
                        sinceStarfall = 0;
                        SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.2f }, Boss.Core);
                    }

                    float side = Boss.Core.X < player.Center.X ? -1f : 1f;
                    Boss.Move(player.Center + new Vector2(side * 160f, -330f), 8f * Boss.Speed, 0.3f);

                    for (int w = 0; w < Waves.Length; w++)
                    {
                        int at = Waves[w];

                        if (t == at)
                        {
                            SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.4f, Volume = 0.8f }, Boss.Core);

                            if (Server)
                            {
                                columns = w == 0 ? 5 : 6;
                                columnsX = player.Center.X - (columns - 1) * ColumnStep / 2f;

                                for (int i = 0; i < columns; i++)
                                {
                                    Warn(new Vector2(columnsX + i * ColumnStep, player.Center.Y - StarDrop), MathHelper.PiOver2, 1000f, ColumnWarning);
                                }
                            }
                        }

                        // Three stars down each column, timed to land as its warning ends.
                        int fall = (int)(StarDrop / StarSpeed);

                        for (int s = 0; s < 3; s++)
                        {
                            if (t == at + ColumnWarning - fall + s * 8 && Server)
                            {
                                for (int i = 0; i < columns; i++)
                                {
                                    Projectile.NewProjectile(
                                        NPC.GetSource_FromAI(), new Vector2(columnsX + i * ColumnStep, player.Center.Y - StarDrop), new Vector2(0f, StarSpeed),
                                        ModContent.ProjectileType<PrototypeFallingStar>(),
                                        PrototypeBoss.Damage((int)(StarDamage * Boss.DamageScale)), 0f, Main.myPlayer, 0f, 0f, Boss.Colour);
                                }
                            }
                        }
                    }

                    if (t >= Waves[Waves.Length - 1] + ColumnWarning + 40)
                    {
                        Boss.Next(1);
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

        // The orb on the staff flares: the cue that a spell is coming (every client).
        private void Glint()
        {
            SoundEngine.PlaySound(SoundID.Item9 with { Pitch = 0.3f, Volume = 0.7f }, Boss.Core);

            if (!Main.dedServ)
            {
                Vector2 orb = OrbWorld();
                ParticleBursts.Flash(orb, Color.White, 1, 4, 14);
                ParticleBursts.Sparks(orb, Boss.Light, 8, 5f, 18);
            }
        }

        private void StrikeSound()
        {
            SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 0.2f, Volume = 0.6f }, Boss.Core);
            SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.2f }, Boss.Core);

            if (!Main.dedServ)
            {
                ParticleBursts.Sparks(OrbWorld(), Boss.Light, 10, 6f, 18);
            }
        }

        // ==========================================================================================
        // The pose: worked out every tick on every machine from the synced action, step and timer
        // ==========================================================================================

        private const float RestArm = 70f;
        private const float RestWrist = -150f;

        public override void Update()
        {
            float tArm = D(RestArm + 3f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 1.6f));
            float tWrist = D(RestWrist);
            Vector2 tTome = TomeRest;
            float tScale = 1f;
            float tGlow = 0.3f;
            int alpha = 0;
            bool snap = false;
            burning = false;

            int t = Boss.ActionTimer;
            int step = Boss.Step;
            int action = Boss.CurrentAction;

            if (Boss.Dying)
            {
                tArm = D(100f);
                tWrist = D(-170f);
                tTome = TomeRest + new Vector2(0f, 30f);
                tGlow = 0f;
            }
            else if (action == 0)
            {
                // The intro: it raises the staff at whoever woke it, the tome opening.
                tArm = D(-20f);
                tWrist = D(-60f);
                tGlow = 0.8f;
            }
            else if (action == PrototypeBoss.CoreVentAction)
            {
                // The staff held up while the core opens, the tome lowered and closing.
                tArm = D(-40f);
                tWrist = D(-50f);
                tTome = TomeRest + new Vector2(6f, 26f);
                tScale = 0.85f;
                tGlow = 0f;
            }
            else if (action == FormAction(Runes))
            {
                tGlow = 0.9f;

                if (step == 0)
                {
                    tArm = D(-60f);
                    tWrist = D(-35f);
                }
                else if (step == 1)
                {
                    // The strike: the staff brought down at the ground (in phase 3, once for each
                    // rune, then held down while the last ones burn).
                    int local = Boss.Phase >= 3 && t < ChaseEvery * ChaseCount ? t % ChaseEvery : t;
                    float k = MathHelper.Clamp(local / (float)Strike, 0f, 1f);
                    tArm = MathHelper.Lerp(D(-60f), D(60f), EaseOut(k));
                    tWrist = MathHelper.Lerp(D(-35f), D(-10f), k);
                    snap = true;
                }
            }
            else if (action == FormAction(Orbs))
            {
                // The tome rises over its head and opens; the staff is raised to it.
                tArm = D(-55f);
                tWrist = D(-35f);
                tTome = new Vector2(-30f, -130f);
                tScale = 1.15f;
                tGlow = 1f;
            }
            else if (action == FormAction(Ray))
            {
                tGlow = 0.6f;

                switch (step)
                {
                    case 0: tArm = D(0f); tWrist = 0f; break;
                    case 1: tArm = aim - Sweep; tWrist = 0f; break;
                    case 2:
                    case 3:
                        tArm = RayAngle();
                        tWrist = 0f;
                        snap = true;
                        burning = true;
                        break;
                }
            }
            else if (action == FormAction(Blink))
            {
                tArm = D(-30f);
                tWrist = D(-60f);
                tGlow = 0.8f;

                switch (step)
                {
                    case 0: alpha = (int)MathHelper.Lerp(0f, 245f, MathHelper.Clamp(t / (float)FadeOut, 0f, 1f)); break;
                    case 1: alpha = 245; break;
                    case 2: alpha = (int)MathHelper.Lerp(245f, 0f, MathHelper.Clamp(t / (float)FadeIn, 0f, 1f)); break;
                }

                // While it is gone it can be neither struck nor touched.
                if (step == 1 || (step == 0 && t > FadeOut - 6) || (step == 2 && t < 6))
                {
                    NPC.dontTakeDamage = true;
                    NPC.damage = 0;
                }
            }
            else if (action == FormAction(Starfall))
            {
                // It rises with the tome held open over its head, the staff raised high.
                tArm = D(-75f);
                tWrist = D(-15f);
                tTome = new Vector2(0f, -160f);
                tScale = step == 0 ? 1.4f : 1f;
                tGlow = 1f;
            }

            NPC.alpha = alpha;

            if (snap)
            {
                arm = tArm;
                wrist = tWrist;
            }
            else
            {
                arm = tArm + MathHelper.WrapAngle(arm - tArm);
                arm = MathHelper.Lerp(arm, tArm, 0.25f);
                wrist = MathHelper.Lerp(wrist, tWrist, 0.25f);
            }

            tome = Vector2.Lerp(tome, tTome, 0.12f);
            tomeScale = MathHelper.Lerp(tomeScale, tScale, 0.15f);
            tomeGlow = MathHelper.Lerp(tomeGlow, tGlow, 0.1f);
            pages += tomeGlow > 0.5f ? 1f : 0.2f;

            // Its open tome sheds motes while it casts.
            if (!Main.dedServ && tomeGlow > 0.7f && Main.rand.NextBool(4))
            {
                Vector2 at = TomeWorld() + Main.rand.NextVector2Circular(20f, 8f);
                ParticleSystem.Spawn(new PixelParticle(at, new Vector2(0f, -Main.rand.NextFloat(0.5f, 1.4f)), Boss.Light, Main.rand.Next(20, 36)) { Drag = 0.97f });
            }
        }

        // ==========================================================================================
        // The entrance (D-071): a circle of runes opens in the air before the summoner, the pages of
        // its tome spiral into it one after another, the vessel takes shape in the middle, and its
        // crown lights; then the circle closes into it.
        // ==========================================================================================

        public override Color SoulColour => Color.DeepSkyBlue;

        private const int CircleOpen = 30;
        private const int BodyForms = 50;
        private const int CrownLights = 100;
        private const int CircleCloses = 130;
        private const int Pages = 12;
        private const float CircleSize = 100f;

        private static Vector2 CircleCentre(Vector2 spot, int side) => spot + new Vector2(side * 260f, -190f);

        // Its soul in the middle of the circle, breathing.
        protected override Vector2 ArrivalCenter(int t, Vector2 spot, int side) =>
            CircleCentre(spot, side) - (Boss.Core - NPC.Center) + new Vector2(0f, 3f * (float)System.Math.Sin(t * 0.08f));

        protected override float ArrivalAlpha(int t) => (t - BodyForms) / 50f;

        private static float CircleRadius(int t)
        {
            if (t < CircleOpen)
            {
                return CircleSize * EaseOutQuad(t / (float)CircleOpen);
            }

            return CircleSize * (1f - MathHelper.Clamp((t - CrownLights) / (float)(CircleCloses - CrownLights), 0f, 1f));
        }

        // Page i spirals in from far round the circle, one after another: 0 far, 1 in.
        private static float PageProgress(int t, int i) => MathHelper.Clamp((t - 14 - i * 4) / 46f, 0f, 1f);

        private static Vector2 PageAt(Vector2 centre, int t, int i)
        {
            float p = PageProgress(t, i);
            float r = (300f + 50f * (i % 3)) * (1f - p * p);
            float a = MathHelper.TwoPi * i / Pages + 3f * p;
            return centre + a.ToRotationVector2() * r * new Vector2(1f, 0.75f);
        }

        protected override void ArrivalEffects(int t, Vector2 spot, int side)
        {
            Vector2 centre = CircleCentre(spot, side);

            if (t == 0)
            {
                SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.4f, Volume = 0.8f }, centre);
            }
            else if (t == CrownLights)
            {
                SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.2f, Volume = 0.9f }, centre);

                if (!Main.dedServ)
                {
                    Vector2 crown = NPC.Top + new Vector2(0f, 24f);
                    ParticleBursts.Flash(crown, SoulColour, 1, 4, 14);
                    ParticleBursts.Sparks(crown, SoulColour, 16, 6f, 24);
                    ParticleBursts.Ring(centre, SoulColour, 10f, 170f, 20, 2);
                }
            }
            else if (t == 120)
            {
                SoundEngine.PlaySound(SoundID.Roar, Boss.Core);
            }

            if (Main.dedServ)
            {
                return;
            }

            // A page reaching the middle glints.
            int arrived = t - 60;

            if (arrived >= 0 && arrived % 4 == 0 && arrived / 4 < Pages)
            {
                Projectiles.ShotFx.Twinkle(centre, Color.White, 2, 12);
            }

            // Motes rise off the rim while the circle is open.
            float r = CircleRadius(t);

            if (r > 10f && t % 3 == 0)
            {
                Vector2 at = centre + Main.rand.NextFloat(MathHelper.TwoPi).ToRotationVector2() * r;
                ParticleSystem.Spawn(new PixelParticle(at, new Vector2(0f, -Main.rand.NextFloat(0.4f, 1.1f)), SoulColour, 26) { Drag = 0.98f });
            }
        }

        protected override void DrawArrival(SpriteBatch spriteBatch, Vector2 screenPos, int t, Vector2 spot, int side)
        {
            Vector2 centre = CircleCentre(spot, side);
            float r = CircleRadius(t);
            float spin = t * 0.02f;

            if (r > 2f)
            {
                float o = MathHelper.Clamp(r / 40f, 0f, 1f);
                Color rune = Projectiles.ShotFx.Light(Color.Lerp(SoulColour, Color.White, 0.4f));

                LightRing(spriteBatch, screenPos, centre, r, r, SoulColour, 0.9f * o, 2, 32, spin);
                LightRing(spriteBatch, screenPos, centre, r * 0.72f, r * 0.72f, SoulColour, 0.6f * o, 1, 24, -spin);

                // the six-pointed star inside
                for (int k = 0; k < 6; k++)
                {
                    Vector2 a = centre + (spin * 1.5f + MathHelper.TwoPi * k / 6f).ToRotationVector2() * r * 0.72f;
                    Vector2 b = centre + (spin * 1.5f + MathHelper.TwoPi * (k + 2) / 6f).ToRotationVector2() * r * 0.72f;
                    Projectiles.ShotFx.Arc(spriteBatch, a, b, screenPos, Projectiles.ShotFx.Light(SoulColour), 0f, 0, 0.45f * o, 1);
                }

                // eight runes round the rim
                for (int k = 0; k < 8; k++)
                {
                    Vector2 at = centre + (-spin + MathHelper.TwoPi * k / 8f).ToRotationVector2() * r * 0.86f;
                    Projectiles.ShotFx.Flare(spriteBatch, at, screenPos, rune, 2, o, k % 2 == 0);
                }
            }

            // The pages, fluttering as they spiral in, a line of glowing writing on each.
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Rectangle one = new Rectangle(0, 0, 1, 1);

            for (int i = 0; i < Pages; i++)
            {
                float p = PageProgress(t, i);

                if (p <= 0f || p >= 1f)
                {
                    continue;
                }

                Vector2 at = (PageAt(centre, t, i) - screenPos).Floor();
                float turn = t * 0.1f + i;
                float width = 2f + 10f * System.Math.Abs((float)System.Math.Cos(t * 0.25f + i));
                float fade = p < 0.1f ? p / 0.1f : 1f;

                spriteBatch.Draw(pixel, at, one, new Color(236, 230, 214) * fade, turn, new Vector2(0.5f, 0.5f), new Vector2(width, 12f), SpriteEffects.None, 0f);
                spriteBatch.Draw(pixel, at, one, Projectiles.ShotFx.Light(SoulColour) * fade, turn, new Vector2(0.5f, 0.5f), new Vector2(width * 0.6f, 2f), SpriteEffects.None, 0f);
            }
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

        private Vector2 HandWorld() => ShoulderWorld() + World(arm).ToRotationVector2() * ArmLength;

        private Vector2 OrbWorld() => HandWorld() + World(arm + wrist).ToRotationVector2() * OrbAt;

        // The tome floats: it bobs on its own, slower than the body.
        private Vector2 TomeWorld() => Body(tome) + new Vector2(0f, 4f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 2f));

        // Where its orbs circle (PrototypeArcaneOrb): round the tome.
        public Vector2 Focus => TomeWorld();

        public override bool Beam(out Vector2 from, out float angle, out float length)
        {
            from = OrbWorld();
            angle = World(arm + wrist);
            length = BeamLength;
            return burning && !Boss.Dying;
        }

        // ==========================================================================================
        // Phase 3 and drawing
        // ==========================================================================================

        // Phase 3: the chain that holds its tome snaps, and the robe tears.
        public override bool BreakApart(Vector2 soul)
        {
            Color iron = new Color(122, 108, 148);
            Vector2 wristAt = Body(Wrist);
            Vector2 tomeAt = TomeWorld();

            for (int i = 0; i <= 6; i++)
            {
                ParticleBursts.Sparks(Vector2.Lerp(wristAt, tomeAt, i / 6f), iron, 3, 5f, 24);
            }

            ParticleBursts.Ring(wristAt, Boss.Light, 6f, 70f, 18, 2);
            ParticleBursts.Ring(tomeAt, Boss.Light, 6f, 90f, 20, 2);

            for (int i = 0; i < 16; i++)
            {
                Dust.NewDustDirect(soul + new Vector2(-50f, 120f), 100, 60, DustID.PurpleTorch, Main.rand.NextFloat(-3f, 3f), Main.rand.NextFloat(1f, 4f), 0, default, 1.3f);
            }

            SoundEngine.PlaySound(SoundID.Unlock with { Pitch = -0.4f }, Boss.Core);
            SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.6f, Volume = 0.7f }, Boss.Core);
            return true;
        }

        private static Asset<Texture2D> armAsset;
        private static Asset<Texture2D> armGlowAsset;
        private static Asset<Texture2D> staffAsset;
        private static Asset<Texture2D> staffGlowAsset;
        private static Asset<Texture2D> tomeAsset;
        private static Asset<Texture2D> tomeGlowAsset;
        private static Asset<Texture2D> linkAsset;

        private static Texture2D Load(ref Asset<Texture2D> asset, string path)
        {
            asset ??= ModContent.Request<Texture2D>(path, AssetRequestMode.ImmediateLoad);
            return asset.Value;
        }

        private const string Here = "ETERNIA/Content/NPCs/Bosses/";

        public override void Draw(SpriteBatch spriteBatch, Vector2 screenPos, Color tint, float opacity, int dying)
        {
            // While it dies its staff and tome burn away with it.
            if (dying >= 0)
            {
                opacity *= 1f - MathHelper.Clamp((dying - 30) / 50f, 0f, 1f);

                if (opacity <= 0f)
                {
                    return;
                }
            }

            bool broken = Boss.Phase >= 3;
            float pulse = 0.75f + 0.25f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 4f);
            float power = (0.55f + 0.45f * Boss.Glow) * pulse * opacity;

            DrawChain(spriteBatch, screenPos, tint, opacity, broken);
            DrawTome(spriteBatch, screenPos, tint, opacity, power, broken);

            Texture2D armTex = Load(ref armAsset, Here + "Prototype01_MageArm");
            Texture2D armGlow = Load(ref armGlowAsset, Here + "Prototype01_MageArm_Glow");
            Texture2D staffTex = Load(ref staffAsset, Here + "Prototype01_MageStaff");
            Texture2D staffGlow = Load(ref staffGlowAsset, Here + "Prototype01_MageStaff_Glow");

            int frame = broken ? 1 : 0;
            Rectangle armSrc = new Rectangle(0, frame * armTex.Height / 2, armTex.Width, armTex.Height / 2);
            Rectangle staffSrc = new Rectangle(0, frame * staffTex.Height / 2, staffTex.Width, staffTex.Height / 2);

            // Facing left the pieces are turned past the vertical: flipped top to bottom, their top
            // stays on top (each pivot sits on the middle row, so the flip keeps it).
            SpriteEffects fx = Facing == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;

            Vector2 shoulder = ShoulderWorld() - screenPos;
            Vector2 hand = HandWorld() - screenPos;
            float armAngle = World(arm);
            float staffAngle = World(arm + wrist);
            float staffPower = power * (0.7f + 0.5f * tomeGlow + (burning ? 0.6f : 0f));

            spriteBatch.Draw(staffTex, hand, staffSrc, tint * opacity, staffAngle, StaffPivot, 1f, fx, 0f);
            spriteBatch.Draw(armTex, shoulder, armSrc, tint * opacity, armAngle, ArmPivot, 1f, fx, 0f);

            for (int i = 0; i < 4; i++)
            {
                Vector2 step = i == 0 ? new Vector2(2f, 0f) : i == 1 ? new Vector2(-2f, 0f) : i == 2 ? new Vector2(0f, 2f) : new Vector2(0f, -2f);
                spriteBatch.Draw(staffGlow, hand + step, staffSrc, Glow(0.25f * staffPower), staffAngle, StaffPivot, 1f, fx, 0f);
                spriteBatch.Draw(armGlow, shoulder + step, armSrc, Glow(0.25f * power), armAngle, ArmPivot, 1f, fx, 0f);
            }

            spriteBatch.Draw(staffGlow, hand, staffSrc, Glow(0.7f * staffPower), staffAngle, StaffPivot, 1f, fx, 0f);
            spriteBatch.Draw(armGlow, shoulder, armSrc, Glow(0.7f * power), armAngle, ArmPivot, 1f, fx, 0f);

            Lighting.AddLight(OrbWorld(), Boss.Light.ToVector3() * (0.5f + 0.4f * tomeGlow) * opacity);
        }

        private void DrawTome(SpriteBatch spriteBatch, Vector2 screenPos, Color tint, float opacity, float power, bool broken)
        {
            Texture2D tex = Load(ref tomeAsset, Here + "Prototype01_MageTome");
            Texture2D glow = Load(ref tomeGlowAsset, Here + "Prototype01_MageTome_Glow");

            int frameHeight = tex.Height / 8;
            int page = ((int)(pages / 6f) % 4) + (broken ? 4 : 0);
            Rectangle src = new Rectangle(0, page * frameHeight, tex.Width, frameHeight);
            Vector2 at = TomeWorld() - screenPos;
            float lit = power * (0.5f + 0.9f * tomeGlow);

            spriteBatch.Draw(tex, at, src, tint * opacity, 0f, TomePivot, tomeScale, SpriteEffects.None, 0f);

            for (int i = 0; i < 4; i++)
            {
                Vector2 step = i == 0 ? new Vector2(2f, 0f) : i == 1 ? new Vector2(-2f, 0f) : i == 2 ? new Vector2(0f, 2f) : new Vector2(0f, -2f);
                spriteBatch.Draw(glow, at + step, src, Glow(0.25f * lit), 0f, TomePivot, tomeScale, SpriteEffects.None, 0f);
            }

            spriteBatch.Draw(glow, at, src, Glow(0.8f * lit), 0f, TomePivot, tomeScale, SpriteEffects.None, 0f);
            Lighting.AddLight(TomeWorld(), Boss.Light.ToVector3() * 0.35f * tomeGlow * opacity);
        }

        // The chain from the shackle on its off wrist to the tome's clasp, sagging; in phase 3 only a
        // torn end hangs from the wrist. Its links are the chain's own (PrototypeChainLash), every
        // other one turned edge-on.
        private void DrawChain(SpriteBatch spriteBatch, Vector2 screenPos, Color tint, float opacity, bool broken)
        {
            Texture2D link = Load(ref linkAsset, "ETERNIA/Content/Projectiles/Bosses/PrototypeChainLash");
            Vector2 origin = link.Size() / 2f;
            Vector2 from = Body(Wrist);

            if (broken)
            {
                for (int i = 0; i < 3; i++)
                {
                    Vector2 at = from + new Vector2(0f, 6f + i * 11f) - screenPos;
                    spriteBatch.Draw(link, at, null, tint * opacity, 0f, origin, new Vector2(i % 2 == 1 ? 0.4f : 1f, 0.8f), SpriteEffects.None, 0f);
                }

                return;
            }

            Vector2 to = TomeWorld() + new Vector2(0f, ClaspBelow * tomeScale);
            float distance = Vector2.Distance(from, to);
            Vector2 middle = (from + to) / 2f + new Vector2(0f, 10f + distance * 0.15f);
            int count = System.Math.Max(2, (int)(distance / 12f));

            for (int i = 0; i <= count; i++)
            {
                float k = i / (float)count;
                Vector2 a = Bezier(from, middle, to, k);
                Vector2 b = Bezier(from, middle, to, System.Math.Min(1f, k + 0.02f));
                float angle = (b - a).ToRotation() - MathHelper.PiOver2;
                spriteBatch.Draw(link, a - screenPos, null, tint * opacity, angle, origin, new Vector2(i % 2 == 1 ? 0.4f : 1f, 0.8f), SpriteEffects.None, 0f);
            }
        }

        private static Vector2 Bezier(Vector2 a, Vector2 m, Vector2 b, float k) =>
            (1f - k) * (1f - k) * a + 2f * (1f - k) * k * m + k * k * b;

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
        }

        public override void Receive(BinaryReader reader)
        {
            aim = reader.ReadSingle();
        }
    }
}
