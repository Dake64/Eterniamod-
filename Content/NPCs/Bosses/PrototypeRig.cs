using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.NPCs.Bosses
{
    // PROTOTYPE-01'S SKELETON (D-079, 2026-12-25; the owner: "mejora el boss prototipo 1, en cuestion de
    // patron de ataques y diseño y todo"). Until now the body was one still frontal drawing with a single
    // arm that moved. Now it is fifteen pieces (tools/gen_prototype.js draws them, tools/prototype/kit.js
    // says where each joint is; tests/PrototypeRigSourceSmokeTest.ps1 keeps the two tables equal) hung
    // from joints that are posed every tick:
    //   * a POSE (angles of the back, the head, both legs and the free arm) that its action asks for and
    //     the body eases into;
    //   * on top of it, what its own speed does to it: it leans into a charge, its legs trail behind,
    //     its knees come up as it falls, it breathes when it waits;
    //   * its weapon arm reaches for the point its form holds the weapon at, the elbow following (two
    //     bones, so a drawn-back thrust really folds the arm);
    //   * its rags and its broken chains are ropes with weight, so they fly behind it and settle.
    //
    // The joints are worked out on every machine from the synced action and timer (the server spawns shots
    // from the hand and the point of the sword); the ropes and the drawing are a client's alone.
    //
    // Angles: degrees from straight down, in facing space; + swings the end of the limb BACK, - forward.
    public sealed class PrototypeRig
    {
        // ---- the sheet ---------------------------------------------------------------------------------

        private const int Cell = 128;            // 64 art pixels

        public enum Piece
        {
            Head, Torso, Pelvis, Shoulder,
            Upper, Fist, Claw, Thigh,
            Shin, Back, Far, Flame,
            Mantle, Tabard, Scarf
        }

        // column, row, the joint in art pixels: tools/prototype/kit.js, PARTS, in the same order.
        private static readonly int[,] Cells =
        {
            { 0, 0, 30, 56 }, { 1, 0, 34, 26 }, { 2, 0, 32, 14 }, { 3, 0, 32, 34 },
            { 0, 1, 32, 10 }, { 1, 1, 32, 10 }, { 2, 1, 32, 10 }, { 3, 1, 32, 12 },
            { 0, 2, 32, 12 }, { 1, 2, 32, 46 }, { 2, 2, 32, 34 }, { 3, 2, 8, 30 },
            { 0, 3, 2, 32 }, { 2, 3, 2, 32 }, { 3, 3, 2, 32 }
        };

        // The bones, in pixels from the soul, facing right (kit.js, BONES, in art pixels: half of these).
        private static readonly Vector2 WaistAt = new Vector2(-6f, 56f);
        private static readonly Vector2 NeckAt = new Vector2(6f, -26f);
        public static readonly Vector2 FrontAt = new Vector2(40f, -10f);
        private static readonly Vector2 RearAt = new Vector2(-32f, -12f);
        private static readonly Vector2 HipFrontAt = new Vector2(10f, 16f);
        private static readonly Vector2 HipRearAt = new Vector2(-12f, 14f);
        private const float UpperLong = 42f;
        private const float ForeLong = 42f;
        private const float ThighLong = 62f;
        private const float SoleLong = 90f;      // knee to sole
        private const float RobeHem = 196f;

        // ---- a pose --------------------------------------------------------------------------------------

        public struct Pose
        {
            public float Lean;                      // the back: + leans forward
            public float Head;
            public float ThighF, ShinF;             // the near leg
            public float ThighR, ShinR;             // the far one
            public float UpR, ForeR;                // the free arm
            public float UpF, ForeF;                // the weapon arm, while no attack aims it
            public float Sink;                      // pixels the body drops (a knee on the ground, a slump)

            public Pose(float lean, float head, float thighF, float shinF, float thighR, float shinR, float upR, float foreR, float upF = 6f, float foreF = -34f, float sink = 0f)
            {
                Lean = lean; Head = head; ThighF = thighF; ShinF = shinF; ThighR = thighR; ShinR = shinR; UpR = upR; ForeR = foreR; UpF = upF; ForeF = foreF; Sink = sink;
            }

            public static Pose Lerp(Pose a, Pose b, float k) => new Pose(
                MathHelper.Lerp(a.Lean, b.Lean, k), MathHelper.Lerp(a.Head, b.Head, k),
                MathHelper.Lerp(a.ThighF, b.ThighF, k), MathHelper.Lerp(a.ShinF, b.ShinF, k),
                MathHelper.Lerp(a.ThighR, b.ThighR, k), MathHelper.Lerp(a.ShinR, b.ShinR, k),
                MathHelper.Lerp(a.UpR, b.UpR, k), MathHelper.Lerp(a.ForeR, b.ForeR, k),
                MathHelper.Lerp(a.UpF, b.UpF, k), MathHelper.Lerp(a.ForeF, b.ForeF, k), MathHelper.Lerp(a.Sink, b.Sink, k));
        }

        // Poses every form shares. (Each form's own rest is its constructor's.)
        public static readonly Pose Coil = new Pose(18f, -6f, -62f, 52f, 6f, 58f, 58f, 10f, sink: 8f); // knees bent, about to spring
        public static readonly Pose Lunge = new Pose(34f, -16f, -48f, 4f, 52f, 66f, 82f, 50f);         // the whole body behind the blow
        public static readonly Pose Rear = new Pose(-20f, 10f, -34f, 34f, -6f, 40f, 70f, 20f);         // thrown back, weapon high
        public static readonly Pose Drop = new Pose(20f, -10f, -78f, 78f, -40f, 86f, 118f, 90f);       // falling on you, knees up
        public static readonly Pose Kneel = new Pose(30f, 14f, -84f, 6f, 8f, 88f, 20f, -8f);           // one knee down
        public static readonly Pose Slump = new Pose(28f, 38f, -30f, 34f, 0f, 48f, 14f, -4f, -6f, -14f, 10f);   // spent: head down, soul bare
        public static readonly Pose Hung = new Pose(4f, 38f, -8f, 24f, 10f, 36f, 152f, 164f);          // held up by its chains
        public static readonly Pose Open = new Pose(-12f, -14f, -22f, 24f, 12f, 40f, 104f, 128f);      // arms wide, chest open

        private readonly PrototypeBoss boss;
        private readonly string sheet;
        private readonly bool legs;
        private readonly bool tabardOver;
        private readonly bool scarf;

        public Pose Rest { get; }

        private Pose now;
        private Pose goal;
        private float ease = 0.16f;

        // What its speed adds, eased.
        private float drag;       // legs behind it
        private float tuck;       // knees up as it falls
        private float push;       // the back into a charge

        // ---- set by its form each tick (Tick reads them and puts them back) ---------------------------------

        // The weapon hand: which way from its shoulder (world radians) and how far (14 to 83 pixels; the
        // elbow bends for the rest). NaN: it hangs at its side.
        public float HandAngle { get; set; } = float.NaN;
        public float HandOut { get; set; } = 68f;

        // The free hand the same way; NaN and it follows the pose.
        public float FreeAngle { get; set; } = float.NaN;
        public float FreeOut { get; set; } = 78f;

        // The free arm in front of the chest (an archer's draw) instead of behind it.
        public bool RearOver { get; set; }

        // The whole body turned over (a somersault), radians on the screen.
        public float Roll { get; set; }

        // How much of its side it shows: 1 in profile, 0 with its shoulders in line (a body turning round).
        public float Turn { get; set; } = 1f;

        // Not a breath: the exact pose, for a hand that has to be somewhere to the pixel.
        public bool Rigid { get; set; }

        // Its feet are on something: it walks instead of floating. Set by the boss (PrototypeBoss.Stand).
        public bool Grounded { get; set; }

        // How far under the core its lower foot is now (the hem of a robe with no legs in it).
        public float FootDrop { get; private set; } = 206f;
        private float stride;
        private float walking;

        // How hard it trembles as it is drawn, in pixels.
        public float Shake { get; set; }

        public PrototypeRig(PrototypeBoss boss, string sheet, Pose rest, bool legs = true, bool tabardOver = false, bool scarf = false)
        {
            this.boss = boss;
            this.sheet = sheet;
            this.legs = legs;
            this.tabardOver = tabardOver;
            this.scarf = scarf;
            Rest = now = goal = rest;
        }

        // The pose to ease into, and how fast (1 = at once).
        public void Take(Pose pose, float speed = 0.16f)
        {
            goal = pose;
            ease = speed;
        }

        // ---- the joints, worked out by Tick -------------------------------------------------------------------
        // Kept from the middle of the NPC: the game adds the velocity after the AI, and the body must be
        // drawn where the NPC then is.

        private NPC NPC => boss.NPC;
        public int Facing => NPC.spriteDirection == 1 ? 1 : -1;

        private Vector2 soul, front, rear, neck, hand, free;
        private Vector2 waist, hipF, hipR, kneeF, kneeR, elbowF, elbowR;
        private float torso, hips, thighF, shinF, thighR, shinR, upF, foF, upR, foR, head;

        private Vector2 Middle => NPC.Center + new Vector2(0f, NPC.gfxOffY);

        public Vector2 Soul => Middle + soul;
        public Vector2 Front => Middle + front;            // the weapon shoulder
        public Vector2 RearShoulder => Middle + rear;
        public Vector2 Neck => Middle + neck;
        public Vector2 Hand => Middle + hand;              // the weapon hand
        public Vector2 FreeHand => Middle + free;
        public Vector2 Wrist => Middle + Vector2.Lerp(elbowF, hand, 0.68f);          // its shackles
        public Vector2 FreeWrist => Middle + Vector2.Lerp(elbowR, free, 0.68f);
        public float Forearm => foF + MathHelper.PiOver2;  // the way the weapon forearm points (world radians)

        private static float Rad(float degrees) => MathHelper.ToRadians(degrees);

        // A point of a piece whose joint stands at 'at', turned by 'angle' (screen radians), facing its way.
        private Vector2 On(Vector2 at, Vector2 local, float angle) => at + new Vector2(local.X * Facing * Turn, local.Y).RotatedBy(angle);

        // The far end of a limb 'length' long hanging from 'from' at 'angle' (screen radians from straight down).
        private static Vector2 End(Vector2 from, float length, float angle) => from + new Vector2(0f, length).RotatedBy(angle);

        public void Tick()
        {
            now = Pose.Lerp(now, goal, ease);

            float vx = NPC.velocity.X * Facing;
            float vy = NPC.velocity.Y;
            bool still = boss.Dying || boss.Arriving;
            drag = MathHelper.Lerp(drag, still ? 0f : MathHelper.Clamp(vx * 2.6f, -26f, 46f), 0.14f);
            tuck = MathHelper.Lerp(tuck, still ? 0f : MathHelper.Clamp(vy * 2f, -16f, 30f), 0.14f);
            push = MathHelper.Lerp(push, still ? 0f : MathHelper.Clamp(vx * 1.1f, -12f, 20f), 0.18f);

            // On its feet it strides: the legs scissor with the ground it covers.
            walking = MathHelper.Lerp(walking, Grounded && !still ? MathHelper.Clamp(Math.Abs(vx) / 3.5f, 0f, 1f) : 0f, 0.15f);
            stride += vx * 0.026f;
            float scissor = walking * (float)Math.Sin(stride);
            float lift = walking * Math.Max(0f, (float)Math.Cos(stride));
            float liftR = walking * Math.Max(0f, -(float)Math.Cos(stride));
            drag *= 1f - 0.12f * walking;

            float time = Main.GlobalTimeWrappedHourly;
            float breath = Rigid ? 0f : (float)Math.Sin(time * 2.1f);
            float slow = Rigid ? 0f : (float)Math.Sin(time * 1.3f + 1f);

            // The soul is the body's fixed point: attacks, the Gunslinger's spot and the core's light are
            // all placed from it, so everything else hangs off it.
            soul = boss.Core - NPC.Center + new Vector2(0f, -6f + now.Sink + 2f * breath);

            float f = Facing;
            float lean = Rigid ? now.Lean : now.Lean + push + 1.2f * slow;
            torso = Roll + f * Rad(lean);
            waist = On(soul, WaistAt, torso);
            neck = On(soul, NeckAt, torso);
            front = On(soul, FrontAt, torso);
            rear = On(soul, RearAt, torso);
            head = Roll + f * Rad(now.Head + lean * 0.35f + (Rigid ? 0f : 2f * (float)Math.Sin(time * 1.7f + 2f)));

            hips = Roll + f * Rad(lean) * 0.35f;
            hipF = On(waist, HipFrontAt, hips);
            hipR = On(waist, HipRearAt, hips);
            thighF = Roll + f * Rad(now.ThighF * (1f - walking) + drag * 0.7f * (1f - 0.8f * walking) - Math.Max(0f, tuck) + 2f * breath - 34f * scissor - 12f * lift);
            shinF = Roll + f * Rad(now.ShinF * (1f - walking) + drag * (1f - 0.8f * walking) + tuck * 0.8f + 3f * breath - 14f * scissor + 46f * lift);
            thighR = Roll + f * Rad(now.ThighR * (1f - walking) + drag * 0.9f * (1f - 0.8f * walking) - Math.Max(0f, tuck) * 0.6f - 2f * breath + 34f * scissor - 12f * liftR);
            shinR = Roll + f * Rad(now.ShinR * (1f - walking) + drag * 1.15f * (1f - 0.8f * walking) + tuck * 0.8f - 3f * breath + 14f * scissor + 46f * liftR);
            kneeF = End(hipF, ThighLong, thighF);
            kneeR = End(hipR, ThighLong, thighR);

            // The sole is a little past the ankle the shin ends at. A knee on the ground counts too.
            float lowest = Math.Max(Math.Max(End(kneeF, SoleLong, shinF).Y, kneeF.Y + 12f), Math.Max(End(kneeR, SoleLong, shinR).Y, kneeR.Y + 12f));
            // With no legs it is the hem of the robe, just brushing the ground.
            FootDrop = legs ? MathHelper.Lerp(FootDrop, lowest - (boss.Core.Y - NPC.Center.Y), 0.2f) : RobeHem;

            if (float.IsNaN(HandAngle))
            {
                upF = Roll + f * Rad(now.UpF + drag * 0.4f + 2f * slow);
                foF = Roll + f * Rad(now.ForeF + drag * 0.5f + 3f * breath);
                elbowF = End(front, UpperLong, upF);
                hand = End(elbowF, ForeLong, foF);
            }
            else
            {
                hand = front + HandAngle.ToRotationVector2() * MathHelper.Clamp(HandOut, 14f, UpperLong + ForeLong - 1f);
                Bend(front, hand, out elbowF, out upF, out foF);
            }

            if (float.IsNaN(FreeAngle))
            {
                upR = Roll + f * Rad(now.UpR + drag * 0.5f + 3f * slow);
                foR = Roll + f * Rad(now.ForeR + drag * 0.7f + 5f * breath);
                elbowR = End(rear, UpperLong, upR);
                free = End(elbowR, ForeLong, foR);
            }
            else
            {
                free = rear + FreeAngle.ToRotationVector2() * MathHelper.Clamp(FreeOut, 14f, UpperLong + ForeLong - 1f);
                Bend(rear, free, out elbowR, out upR, out foR);
            }

            if (!Main.dedServ)
            {
                TickRopes();
            }
        }

        // Ready for the next tick's orders: what a form does not ask for again is let go.
        public void Relax()
        {
            Grounded = false;
            HandAngle = FreeAngle = float.NaN;
            HandOut = 68f;
            FreeOut = 78f;
            RearOver = Rigid = false;
            Shake = 0f;
            Roll = 0f;
            Turn = 1f;
        }

        // Two bones from a shoulder to a hand: the elbow hangs under and behind the line between them.
        private void Bend(Vector2 from, Vector2 to, out Vector2 elbow, out float upper, out float fore)
        {
            Vector2 line = to - from;
            float length = MathHelper.Clamp(line.Length(), 14f, UpperLong + ForeLong - 0.5f);
            Vector2 along = line.SafeNormalize(Vector2.UnitY);
            float half = (UpperLong * UpperLong - ForeLong * ForeLong + length * length) / (2f * length);
            float out_ = (float)Math.Sqrt(Math.Max(0f, UpperLong * UpperLong - half * half));
            Vector2 side = new Vector2(-along.Y, along.X) * Facing;
            elbow = from + along * half + side * out_;
            upper = (elbow - from).ToRotation() - MathHelper.PiOver2;
            fore = (from + along * length - elbow).ToRotation() - MathHelper.PiOver2;
        }

        // Somewhere on the body, for the embers it sheds.
        public Vector2 RandomSpot()
        {
            Vector2 at = Main.rand.Next(7) switch
            {
                0 => On(neck, new Vector2(4f, -66f), head),
                1 => On(neck, new Vector2(4f, -66f), head),
                2 => front - new Vector2(0f, 26f),
                3 => rear - new Vector2(0f, 24f),
                4 => free,
                5 => legs ? kneeF : waist + new Vector2(0f, 90f),
                _ => legs ? kneeR : waist + new Vector2(-30f * Facing, 110f)
            };
            return Middle + at + Main.rand.NextVector2Circular(8f, 8f);
        }

        // ---- ropes: its rags, the ends of its chains --------------------------------------------------------

        private sealed class Rope
        {
            public readonly Vector2[] At;
            private readonly Vector2[] was;
            public readonly float Step;

            public Rope(int links, float step)
            {
                At = new Vector2[links + 1];
                was = new Vector2[links + 1];
                Step = step;
            }

            public float Length => (At.Length - 1) * Step;

            private void Lay(Vector2 root, Vector2 along)
            {
                for (int i = 0; i < At.Length; i++)
                {
                    At[i] = was[i] = root + along * (i * Step);
                }
            }

            // root: where it hangs. along: the way it leaves the body. stiff: how strongly its first links
            // keep to that way. force: weight and wind, a tick.
            public void Tick(Vector2 root, Vector2 along, float stiff, Vector2 force, float keep)
            {
                if (Vector2.DistanceSquared(At[0], root) > 240f * 240f)
                {
                    Lay(root, along);
                }

                for (int i = 1; i < At.Length; i++)
                {
                    Vector2 speed = (At[i] - was[i]) * keep;
                    was[i] = At[i];
                    At[i] += speed + force;
                }

                At[0] = was[0] = root;

                for (int pass = 0; pass < 4; pass++)
                {
                    At[1] = Vector2.Lerp(At[1], root + along * Step, stiff);

                    if (At.Length > 2)
                    {
                        At[2] = Vector2.Lerp(At[2], root + along * (2f * Step), stiff * 0.4f);
                    }

                    for (int i = 1; i < At.Length; i++)
                    {
                        Vector2 d = At[i] - At[i - 1];
                        float length = d.Length();

                        if (length < 0.01f)
                        {
                            continue;
                        }

                        Vector2 fix = d * ((length - Step) / length);

                        if (i == 1)
                        {
                            At[i] -= fix;
                        }
                        else
                        {
                            At[i - 1] += fix * 0.5f;
                            At[i] -= fix * 0.5f;
                        }
                    }
                }
            }

            // The point s pixels down it, and the way it runs there.
            public Vector2 Point(float s, out float angle)
            {
                float k = MathHelper.Clamp(s / Step, 0f, At.Length - 1.001f);
                int i = (int)k;
                float u = k - i;
                Vector2 here = At[i + 1] - At[i];
                Vector2 next = i + 2 < At.Length ? At[i + 2] - At[i + 1] : here;
                Vector2 last = i > 0 ? At[i] - At[i - 1] : here;
                Vector2 way = u < 0.5f ? Vector2.Lerp((last + here) * 0.5f, here, u * 2f) : Vector2.Lerp(here, (here + next) * 0.5f, u * 2f - 1f);
                angle = way.ToRotation();
                return Vector2.Lerp(At[i], At[i + 1], u);
            }
        }

        private Rope mantle, tabard, tail, chainF, chainR;

        private void TickRopes()
        {
            mantle ??= new Rope(15, 16f);
            tabard ??= new Rope(8, 14f);
            chainF ??= new Rope(5, 14f);
            chainR ??= new Rope(6, 14f);

            float f = Facing;
            float time = Main.GlobalTimeWrappedHourly;
            float gust = (float)Math.Sin(time * 1.9f) + 0.5f * (float)Math.Sin(time * 4.3f + 1f);

            // Where the body will be when it is drawn: the game adds the velocity after the AI.
            Vector2 to = Middle + NPC.velocity;
            Vector2 down = new Vector2(0f, 0.42f);
            Vector2 behind = (new Vector2(-0.55f * f, 1f)).SafeNormalize(Vector2.UnitY).RotatedBy(torso);
            mantle.Tick(to + On(soul, new Vector2(-10f, -18f), torso), behind, 0.34f, down + new Vector2((-0.09f - 0.07f * gust) * f, 0f), 0.94f);

            Vector2 lap = new Vector2(0.12f * f, 1f).SafeNormalize(Vector2.UnitY).RotatedBy(hips);
            tabard.Tick(to + On(waist, tabardOver ? new Vector2(2f, 8f) : new Vector2(2f, 12f), hips), lap, 0.4f, down + new Vector2(-0.05f * gust * f, 0f), 0.92f);

            if (scarf)
            {
                tail ??= new Rope(9, 14f);
                Vector2 streaming = new Vector2(-1f * f, 0.1f).RotatedBy(torso);
                tail.Tick(to + On(soul, new Vector2(-14f, -28f), torso), streaming, 0.24f, new Vector2((-0.3f - 0.1f * gust) * f, 0.2f + 0.16f * (float)Math.Sin(time * 5.2f)), 0.92f);
            }

            chainF.Tick(to + Vector2.Lerp(elbowF, hand, 0.68f), Vector2.UnitY, 0f, new Vector2(0f, 0.6f), 0.95f);
            chainR.Tick(to + Vector2.Lerp(elbowR, free, 0.68f), Vector2.UnitY, 0f, new Vector2(0f, 0.6f), 0.95f);
        }

        // ---- drawing -----------------------------------------------------------------------------------------

        private Asset<Texture2D> body, glow;
        private static Asset<Texture2D> link;

        private static Asset<Texture2D> Load(string name) =>
            ModContent.Request<Texture2D>("ETERNIA/Content/NPCs/Bosses/" + name, AssetRequestMode.ImmediateLoad);

        // What this frame is drawn with: set by Begin, read by every piece.
        private SpriteBatch batch;
        private Vector2 screen;
        private Color tint;
        private float opacity;
        private float power;
        private bool broken;
        private bool echo;       // an after-image: its lights only, in one colour
        private Color echoColour;
        private bool mirrored;   // the after-image seen in a mirror, turned round through the core

        public void Begin(SpriteBatch spriteBatch, Vector2 screenPos, Color bodyTint, float bodyOpacity, float glowPower)
        {
            body ??= Load(sheet + "Parts");
            glow ??= Load(sheet + "Parts_Glow");
            link ??= Load("Prototype01_Link");
            batch = spriteBatch;
            float shake = Shake + (boss.Phase >= 3 ? 1.2f : 0f);
            screen = screenPos + (shake > 0f ? Main.rand.NextVector2Circular(shake, shake) : Vector2.Zero);
            tint = bodyTint;
            opacity = bodyOpacity;
            power = glowPower;
            broken = boss.Phase >= 3;
            echo = false;
        }

        private static Color Lit(Color color, float strength)
        {
            Color c = color * strength;
            c.A = 0;
            return c;
        }

        // One piece with its joint at 'at' (from the middle of the NPC), turned by 'angle'. shade: how dark
        // it stands (the far side).
        private void Put(Piece piece, Vector2 at, float angle, float shade = 1f)
        {
            int i = (int)piece;
            Rectangle src = new Rectangle((Cells[i, 0] + (broken ? 4 : 0)) * Cell, Cells[i, 1] * Cell, Cell, Cell);
            Vector2 origin = new Vector2(Cells[i, 2] * 2f, Cells[i, 3] * 2f);
            SpriteEffects fx = SpriteEffects.None;

            if (Facing == -1)
            {
                fx = SpriteEffects.FlipHorizontally;
                origin.X = Cell - origin.X;
            }

            Paint(src, Middle + at, angle, origin, fx, shade);
        }

        private void Paint(Rectangle src, Vector2 at, float angle, Vector2 origin, SpriteEffects fx, float shade)
        {
            at -= screen;

            if (echo)
            {
                if (mirrored)
                {
                    at.X = 2f * (boss.Core.X - screen.X) - at.X;
                    angle = -angle;
                    origin.X = src.Width - origin.X;
                    fx ^= SpriteEffects.FlipHorizontally;
                }

                batch.Draw(body.Value, at, src, echoColour, angle, origin, 1f, fx, 0f);
                return;
            }

            Color c = tint * opacity;

            if (shade < 1f)
            {
                c = new Color((int)(c.R * shade), (int)(c.G * shade), (int)(c.B * shade), c.A);
            }

            batch.Draw(body.Value, at, src, c, angle, origin, 1f, fx, 0f);
            batch.Draw(glow.Value, at, src, Lit(Color.White, 0.75f * power * opacity * (0.4f + 0.6f * shade)), angle, origin, 1f, fx, 0f);
        }

        // A rag, in slices eight pixels long down its rope.
        private void Rag(Piece piece, Rope rope, float shade = 1f)
        {
            if (rope == null)
            {
                return;
            }

            int i = (int)piece;
            int x0 = (Cells[i, 0] + (broken ? 4 : 0)) * Cell + 4;
            int y0 = Cells[i, 1] * Cell;
            int longest = (piece == Piece.Mantle ? 2 * Cell : Cell) - 6;
            float reach = Math.Min(rope.Length, longest);
            SpriteEffects fx = Facing == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;

            for (int s = 0; s < reach; s += 8)
            {
                Vector2 at = rope.Point(s, out float angle);
                Paint(new Rectangle(x0 + s, y0, Math.Min(10, longest - s), Cell), at, angle, new Vector2(0f, Cell / 2f), fx, shade);
            }
        }

        private void Links(Rope rope, int count, float shade)
        {
            if (rope == null || echo)
            {
                return;
            }

            for (int i = 0; i < Math.Min(count, rope.At.Length - 1); i++)
            {
                DrawLink((rope.At[i] + rope.At[i + 1]) * 0.5f, (rope.At[i + 1] - rope.At[i]).ToRotation(), i, shade);
            }
        }

        public void DrawLink(Vector2 at, float angle, int i, float shade)
        {
            Texture2D texture = link.Value;
            Rectangle src = new Rectangle(0, i % 2 * texture.Height / 2, texture.Width, texture.Height / 2);
            Color c = tint * opacity;
            batch.Draw(texture, at - screen, src, new Color((int)(c.R * shade), (int)(c.G * shade), (int)(c.B * shade), c.A), angle, new Vector2(texture.Width / 2f, texture.Height / 4f), 1f, SpriteEffects.None, 0f);
        }

        // A great chain between two points, sagging by 'slack' pixels in its middle and shaken by 'shake'.
        public void DrawChain(Vector2 from, Vector2 to, float slack, float shake, float shade = 1f)
        {
            float length = Vector2.Distance(from, to);
            int count = Math.Max(1, (int)(length / 14f));
            Vector2 side = (to - from).SafeNormalize(Vector2.UnitY);
            side = new Vector2(-side.Y, side.X);
            Vector2 last = from;

            for (int i = 1; i <= count; i++)
            {
                float k = i / (float)count;
                float bow = (float)Math.Sin(k * MathHelper.Pi);
                Vector2 at = Vector2.Lerp(from, to, k) + new Vector2(0f, slack * bow)
                    + side * (shake * bow * (float)Math.Sin(k * 19f + Main.GlobalTimeWrappedHourly * 46f));
                DrawLink((last + at) * 0.5f, (at - last).ToRotation(), i, shade);
                last = at;
            }
        }

        // Its violet fire, four beats a flame: on the crown, and wherever the body has burst.
        private void Fire(Vector2 at, int seed, bool small = false)
        {
            if (echo)
            {
                return;
            }

            at += Middle;
            int i = (int)Piece.Flame;
            int beat = (int)(Main.GlobalTimeWrappedHourly * 11f + seed * 1.7f) % 4;
            Rectangle src = new Rectangle((Cells[i, 0] + (broken ? 4 : 0)) * Cell + beat * 32, Cells[i, 1] * Cell + (small ? 64 : 0), 32, 64);
            float bend = MathHelper.Clamp(-NPC.velocity.X * 0.05f, -0.8f, 0.8f);
            SpriteEffects fx = seed % 2 == 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            batch.Draw(body.Value, at - screen, src, Color.White * opacity, bend, new Vector2(16f, 60f), 1f, fx, 0f);
            batch.Draw(body.Value, at - screen, src, Lit(Color.White, 0.45f * power * opacity), bend, new Vector2(16f, 60f), 1f, fx, 0f);
        }

        // Everything behind the weapon: rags, the far side, legs, the trunk and the head.
        public void DrawBody()
        {
            Rag(Piece.Mantle, mantle);

            if (scarf)
            {
                Rag(Piece.Scarf, tail);
            }

            Put(Piece.Back, neck, torso);

            if (!RearOver)
            {
                DrawRearArm(0.7f);
            }

            if (legs)
            {
                Put(Piece.Thigh, hipR, thighR, 0.62f);
                Put(Piece.Shin, kneeR, shinR, 0.62f);
                Put(Piece.Thigh, hipF, thighF);
                Put(Piece.Shin, kneeF, shinF);
            }

            if (!tabardOver)
            {
                Rag(Piece.Tabard, tabard);
            }

            Put(Piece.Pelvis, waist, hips);

            if (tabardOver)
            {
                Rag(Piece.Tabard, tabard);
            }

            Put(Piece.Torso, soul, torso);

            // The crown burns from behind the skull.
            Fire(On(neck, new Vector2(-6f, -52f), head), 0);
            Fire(On(neck, new Vector2(12f, -56f), head), 1);
            Put(Piece.Head, neck, head);

            if (broken)
            {
                Fire(On(neck, new Vector2(2f, -50f), head), 2, true);
                Fire(On(soul, new Vector2(-22f, -20f), torso), 3, true);
                Fire(On(waist, new Vector2(14f, 4f), torso), 4, true);
            }
        }

        // The free arm: its shackle's broken chain, the arm, the plate over it.
        public void DrawRearArm(float shade)
        {
            Put(Piece.Upper, rear, upR, shade);
            Put(Piece.Claw, elbowR, foR, shade);
            Links(chainR, broken ? 3 : 6, shade);
            Put(Piece.Far, rear, torso, Math.Min(1f, shade + 0.16f));

            if (broken)
            {
                Fire(rear + new Vector2(-6f * Facing, -14f), 5, true);
            }
        }

        // The weapon arm, before the weapon (DrawGrip after it: the fingers close over the hilt).
        public void DrawFrontArm() => Put(Piece.Upper, front, upF);

        public void DrawGrip(bool open = false)
        {
            Links(chainF, broken ? 2 : 5, 1f);
            Put(open ? Piece.Claw : Piece.Fist, elbowF, foF);
            Put(Piece.Shoulder, front, torso);
        }

        // A fading copy of the whole body, 'offset' away from where it is, in one colour of light; turned: facing
        // the other way.
        public void DrawEcho(Vector2 offset, Color colour, bool turned = false)
        {
            mirrored = turned;
            Vector2 kept = screen;
            echo = true;
            echoColour = colour;
            screen -= offset;
            Rag(Piece.Mantle, mantle);
            Put(Piece.Back, neck, torso);

            if (legs)
            {
                Put(Piece.Thigh, hipR, thighR);
                Put(Piece.Shin, kneeR, shinR);
                Put(Piece.Thigh, hipF, thighF);
                Put(Piece.Shin, kneeF, shinF);
            }

            Put(Piece.Pelvis, waist, hips);
            Put(Piece.Torso, soul, torso);
            Put(Piece.Head, neck, head);
            Put(Piece.Upper, front, upF);
            Put(Piece.Fist, elbowF, foF);
            Put(Piece.Shoulder, front, torso);
            screen = kept;
            echo = mirrored = false;
        }
    }
}
