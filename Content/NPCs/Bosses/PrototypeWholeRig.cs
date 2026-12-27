using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Bosses;

namespace Eternia.Content.NPCs.Bosses
{
    // PROTOTYPE-02'S SKELETON (D-097, 2026-12-27; the owner: "que el prototipo 2 tenga todas las variantes del
    // prototipo 1 ... y le metieras mas brazos y se vea prestigioso como un ser completo"). One body seen from
    // the front with a pair of arms for each Soul: the Mage's highest, behind it; the Ranger's level; the
    // Warrior's under its great pauldrons; the Summoner's lowest, in front. Each pair holds what is its own, and
    // moves on its own, so two or four Souls can fight at the same time.
    //
    // The pieces are drawn by tools/gen_prototype02.js from tools/prototype/whole.js, which also says where each
    // lies on the sheet and where its joint is (CELLS, BONES); tests/PrototypeWholeSourceSmokeTest.ps1 keeps the
    // tables here equal to those.
    //
    // It never turns its back or its side: only its hands change over. The FRONT hand of a pair is the one on the
    // side it faces (the bow, the tome, the hand that calls), the BACK hand the other (the arrows, the staff, the
    // whip). Every limb is drawn for each side of the screen, so the light stays where it is when it turns.
    //
    // Its form asks for poses every tick (Pose, Reach, Aim...) and what it does not ask for goes back to rest. The
    // joints are worked out on every machine from the synced action and timer; the cloth and the drawing are a
    // client's alone.
    //
    // Angles: the screen's radians, except in Pose: degrees from straight down, + away from the body.
    public sealed class PrototypeWholeRig : PrototypeBody
    {
        // ---- the four Souls and what they hold --------------------------------------------------------------

        // From the back of the body to the front, as they are drawn.
        public enum Pair
        {
            Mage, Ranger, Warrior, Summoner
        }

        public const int Back = 0;
        public const int Front = 1;

        public enum Held
        {
            SwordBack, SwordFront, Staff, Bow, Whip, Arrows
        }

        // ---- the sheet ----------------------------------------------------------------------------------------

        public enum Piece
        {
            Halo, Head, Torso, Hips, ThighR, ThighL,
            ShinR, ShinL, PauldronR, PauldronL, UpperMageR, UpperMageL,
            UpperRangerR, UpperRangerL, UpperWarriorR, UpperWarriorL, UpperSummonerR, UpperSummonerL,
            ForeMageR, ForeMageL, ForeRangerR, ForeRangerL, ForeWarriorR, ForeWarriorL,
            ForeSummonerR, ForeSummonerL, ForeStaffR, ForeStaffL, Sword, Staff,
            Tome, Bow, Arrow, Handle, Link, Claw,
            BannerMage, BannerRanger, BannerWarrior, BannerSummoner, Tabard
        }

        // x, y, width, height and the joint, in art pixels: tools/prototype/whole.js, CELLS, in the same order.
        private static readonly int[,] Cells =
        {
            { 0, 0, 200, 200, 100, 100 }, { 200, 0, 84, 92, 42, 80 }, { 284, 0, 104, 92, 52, 36 }, { 388, 0, 72, 64, 36, 10 },
            { 460, 0, 32, 56, 16, 8 }, { 480, 200, 32, 56, 16, 8 }, { 248, 296, 40, 72, 20, 10 }, { 288, 296, 40, 72, 20, 10 },
            { 128, 296, 60, 60, 26, 30 }, { 188, 296, 60, 60, 34, 30 }, { 0, 200, 48, 48, 24, 9 }, { 48, 200, 48, 48, 24, 9 },
            { 96, 200, 48, 48, 24, 9 }, { 144, 200, 48, 48, 24, 9 }, { 192, 200, 48, 48, 24, 9 }, { 240, 200, 48, 48, 24, 9 },
            { 288, 200, 48, 48, 24, 9 }, { 336, 200, 48, 48, 24, 9 }, { 384, 200, 48, 48, 24, 9 }, { 432, 200, 48, 48, 24, 9 },
            { 0, 248, 48, 48, 24, 9 }, { 48, 248, 48, 48, 24, 9 }, { 96, 248, 48, 48, 24, 9 }, { 144, 248, 48, 48, 24, 9 },
            { 192, 248, 48, 48, 24, 9 }, { 240, 248, 48, 48, 24, 9 }, { 288, 248, 48, 48, 24, 9 }, { 336, 248, 48, 48, 24, 9 },
            { 328, 156, 112, 40, 16, 20 }, { 200, 156, 128, 44, 48, 22 }, { 328, 320, 60, 44, 30, 38 }, { 460, 64, 44, 128, 22, 64 },
            { 328, 364, 72, 16, 12, 8 }, { 424, 360, 40, 20, 12, 10 }, { 492, 0, 20, 18, 9, 10 }, { 388, 320, 36, 32, 6, 16 },
            { 328, 92, 128, 64, 2, 32 }, { 384, 256, 128, 64, 2, 32 }, { 200, 92, 128, 64, 2, 32 }, { 0, 296, 128, 64, 2, 32 },
            { 424, 320, 72, 40, 2, 20 }
        };

        // The bones, in pixels from the soul (whole.js, BONES, in art pixels: half of these). The arms' and the
        // legs' are the right side's.
        private static readonly Vector2 HaloAt = new Vector2(0f, -100f);
        private static readonly Vector2 NeckAt = new Vector2(0f, -32f);
        private static readonly Vector2 HipsAt = new Vector2(0f, 76f);
        private static readonly Vector2 ThighAt = new Vector2(24f, 92f);
        private static readonly Vector2 TabardAt = new Vector2(0f, 92f);
        private static readonly Vector2 PauldronAt = new Vector2(54f, -20f);
        private static readonly Vector2 ShoulderMage = new Vector2(36f, -40f);
        private static readonly Vector2 ShoulderRanger = new Vector2(52f, -22f);
        private static readonly Vector2 ShoulderWarrior = new Vector2(56f, -6f);
        private static readonly Vector2 ShoulderSummoner = new Vector2(40f, 20f);
        private static readonly Vector2 HangMage = new Vector2(-40f, -8f);
        private static readonly Vector2 HangRanger = new Vector2(40f, -8f);
        private static readonly Vector2 HangWarrior = new Vector2(-28f, 16f);
        private static readonly Vector2 HangSummoner = new Vector2(28f, 16f);
        private const float UpperLong = 50f;
        private const float ForeLong = 58f;
        private const float ThighLong = 68f;
        private const float ShinLong = 118f;

        public const float ArmLong = UpperLong + ForeLong - 2f;     // as far as a hand goes from its shoulder

        // What it holds, from the hand (pixels along it).
        public const float SwordGuard = 26f;
        public const float SwordTip = 184f;
        public const float StaffOrb = 126f;
        public const float WhipHandle = 44f;

        private static readonly Vector2[] Shoulders = { ShoulderMage, ShoulderRanger, ShoulderWarrior, ShoulderSummoner };

        // At rest: the upper arm and the forearm of each pair, degrees from straight down, outward.
        private static readonly Vector2[] Rests =
        {
            new Vector2(138f, 158f), new Vector2(94f, 88f), new Vector2(62f, 40f), new Vector2(40f, -14f)
        };

        // And what each holds, degrees in facing space (0 ahead, - up).
        private static readonly float[] HeldRests = { 118f, 62f, -95f, 7f, 150f, -118f };

        private readonly PrototypeBoss boss;

        public PrototypeWholeRig(PrototypeBoss boss)
        {
            this.boss = boss;
            Relax();

            for (int i = 0; i < 8; i++)
            {
                upper[i] = upperTo[i];
                fore[i] = foreTo[i];
            }

            for (int i = 0; i < way.Length; i++)
            {
                way[i] = wayTo[i];
            }

            Array.Fill(past, way[(int)Held.Whip]);
        }

        // ---- what its form asks for, each tick ------------------------------------------------------------------

        private readonly float[] upperTo = new float[8];
        private readonly float[] foreTo = new float[8];
        private readonly float[] quick = new float[8];
        private readonly Vector2[] reach = new Vector2[8];       // the hand from its shoulder; zero: it follows its pose
        private readonly bool[] stirs = new bool[8];
        private readonly float[] wayTo = new float[6];
        private readonly float[] wayQuick = new float[6];

        // How much of itself each Soul is burning (its fire in the halo, the light in its hands).
        private readonly float[] fireTo = new float[4];
        private readonly float[] fire = new float[4];

        // The legs drawn up under it, 0 to 1.
        public float Tuck { get; set; }

        // Pixels the whole body drops, and degrees it nods.
        public float Sink { get; set; }
        public float Nod { get; set; }

        // The bow drawn (0 to 1) and the arrows on its string.
        public float Drawn { get; set; }
        public int Nocked { get; set; }

        // How high the tome floats over its hand, in pixels.
        public float TomeLift { get; set; }

        // The whip let go of the other hand: it flies where its arm throws it.
        public bool WhipLoose { get; set; }

        // How bright the halo burns, and whose fire stands at the top of it (null: it turns on, slowly).
        public float HaloLight { get; set; } = 1f;
        public Pair? Crowned { get; set; }

        public override float Shake { get; set; }
        public override float Roll { get; set; }
        public override bool Grounded { get; set; }

        private static int At(Pair pair, int hand) => (int)pair * 2 + hand;

        // Which side of the screen a hand is on: 1 the right.
        private int Side(int hand) => hand == Front ? Facing : -Facing;

        // Degrees from straight down, outward: the upper arm and the forearm.
        public void Pose(Pair pair, int hand, float up, float low, float speed = 0.16f)
        {
            int i = At(pair, hand);
            upperTo[i] = -Rad(up) * Side(hand);
            foreTo[i] = -Rad(low) * Side(hand);
            quick[i] = speed;
            reach[i] = Vector2.Zero;
        }

        public void PoseBoth(Pair pair, float up, float low, float speed = 0.16f)
        {
            Pose(pair, Back, up, low, speed);
            Pose(pair, Front, up, low, speed);
        }

        // The hand that way from its shoulder, that far (14 to ArmLong pixels; the elbow bends for the rest).
        public void Reach(Pair pair, int hand, float angle, float far, float speed = 0.3f)
        {
            int i = At(pair, hand);
            reach[i] = angle.ToRotationVector2() * MathHelper.Clamp(far, 14f, ArmLong);
            quick[i] = speed;
            stirs[i] = false;
        }

        // What it holds, pointing that way.
        public void Aim(Held held, float angle, float speed = 0.3f)
        {
            wayTo[(int)held] = angle - MathHelper.PiOver2;
            wayQuick[(int)held] = speed;
        }

        public void Burn(Pair pair, float power) => fireTo[(int)pair] = Math.Max(fireTo[(int)pair], power);

        // Ready for the next tick's orders: what the form does not ask for again goes back to rest.
        public override void Relax()
        {
            for (int p = 0; p < 4; p++)
            {
                PoseBoth((Pair)p, Rests[p].X, Rests[p].Y, 0.13f);
                stirs[p * 2] = stirs[p * 2 + 1] = true;
                fireTo[p] = 0f;
            }

            for (int i = 0; i < wayTo.Length; i++)
            {
                Aim((Held)i, World(HeldRests[i]), 0.13f);
            }

            Tuck = Sink = Nod = Drawn = TomeLift = Shake = Roll = 0f;
            Nocked = 0;
            WhipLoose = Grounded = false;
            HaloLight = 1f;
            Crowned = null;
        }

        // ---- the joints, worked out by Tick ------------------------------------------------------------------------
        // Kept from the middle of the NPC: the game adds the velocity after the AI, and the body must be drawn
        // where the NPC then is. Limbs and weapons as angles from straight down.

        private NPC NPC => boss.NPC;
        public int Facing => NPC.spriteDirection == 1 ? 1 : -1;
        private int faced;

        private readonly float[] upper = new float[8];
        private readonly float[] fore = new float[8];
        private readonly float[] way = new float[6];
        private readonly Vector2[] shoulder = new Vector2[8];
        private readonly Vector2[] elbow = new Vector2[8];
        private readonly Vector2[] hand = new Vector2[8];
        private readonly Vector2[] hip = new Vector2[2];
        private readonly Vector2[] knee = new Vector2[2];
        private readonly float[] thigh = new float[2];
        private readonly float[] shin = new float[2];
        private Vector2 soul, neck, hips, tome;
        private float torso, hipTurn, head, haloTurn, haloLight = 1f;
        private float lean, drag, tuck, sink, nod, drawn, lift, loose;
        private float footDrop = 278f;

        private Vector2 Middle => NPC.Center + new Vector2(0f, NPC.gfxOffY);

        public override Vector2 Soul => Middle + soul;
        public override float FootDrop => footDrop;

        public Vector2 Shoulder(Pair pair, int which) => Middle + shoulder[At(pair, which)];
        public Vector2 Hand(Pair pair, int which) => Middle + hand[At(pair, which)];
        public Vector2 Tome => Middle + tome;
        public Vector2 HaloMiddle => Middle + On(soul, HaloAt, torso);
        public float Way(Held held) => way[(int)held] + MathHelper.PiOver2;

        // A point along one of its swords (SwordGuard to SwordTip), and the star of its staff.
        public Vector2 Sword(int which, float along) => Hand(Pair.Warrior, which) + Way(which == Front ? Held.SwordFront : Held.SwordBack).ToRotationVector2() * along;
        public Vector2 Orb => Hand(Pair.Mage, Back) + Way(Held.Staff).ToRotationVector2() * StaffOrb;
        public Vector2 Bow => Hand(Pair.Ranger, Front) + Way(Held.Bow).ToRotationVector2() * 6f;

        private static float Rad(float degrees) => MathHelper.ToRadians(degrees);

        // Degrees in facing space (0 ahead, - up) as an angle on the screen.
        public float World(float degrees) => Facing == 1 ? Rad(degrees) : MathHelper.Pi - Rad(degrees);

        private static Vector2 On(Vector2 at, Vector2 local, float angle) => at + local.RotatedBy(angle);

        private static Vector2 End(Vector2 from, float length, float angle) => from + new Vector2(0f, length).RotatedBy(angle);

        private static float Ease(float from, float to, float k) => from + MathHelper.WrapAngle(to - from) * k;

        public override void Tick()
        {
            // It turns: every hand changes over with what it holds.
            if (faced != Facing)
            {
                if (faced != 0)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        upper[i] = -upper[i];
                        fore[i] = -fore[i];
                    }

                    for (int i = 0; i < way.Length; i++)
                    {
                        way[i] = -way[i];
                    }

                    for (int i = 0; i < past.Length; i++)
                    {
                        past[i] = -past[i];
                    }
                }

                faced = Facing;
            }

            bool still = boss.Dying || boss.Arriving;
            Vector2 v = still ? Vector2.Zero : NPC.velocity;
            float time = Main.GlobalTimeWrappedHourly;
            float breath = (float)Math.Sin(time * 2f);
            float slow = (float)Math.Sin(time * 1.2f + 1f);

            lean = MathHelper.Lerp(lean, MathHelper.Clamp(v.X * 0.9f, -12f, 12f), 0.12f);
            drag = MathHelper.Lerp(drag, MathHelper.Clamp(v.X * 2f, -34f, 34f), 0.1f);
            tuck = MathHelper.Lerp(tuck, MathHelper.Clamp(Tuck + Math.Max(0f, v.Y) * 0.012f, 0f, 1f), 0.12f);
            sink = MathHelper.Lerp(sink, Sink, 0.12f);
            nod = MathHelper.Lerp(nod, Nod, 0.12f);
            drawn = MathHelper.Lerp(drawn, Drawn, Drawn < drawn ? 0.6f : 0.25f);
            lift = MathHelper.Lerp(lift, TomeLift, 0.12f);
            loose = WhipLoose ? Math.Min(1f, loose + 0.12f) : Math.Max(0f, loose - 0.045f);

            // The soul is the body's fixed point: attacks, the Gunslinger's spot and the core's light are all
            // placed from it, so everything else hangs off it.
            soul = boss.Core - NPC.Center + new Vector2(0f, -6f + sink + 2.4f * breath);
            torso = Roll + Rad(lean + 0.8f * slow);
            neck = On(soul, NeckAt, torso);
            head = Roll + Rad(lean * 0.5f + 1.6f * slow) + Rad(nod) * Facing;
            hips = On(soul, HipsAt, torso);
            hipTurn = Roll + Rad(lean) * 0.4f;

            float lowest = 0f;

            for (int k = 0; k < 2; k++)
            {
                int s = k == 0 ? -1 : 1;
                float swing = Rad(drag) + Rad(2f) * (float)Math.Sin(time * 1.5f + k * 1.4f);
                hip[k] = On(hips, new Vector2(ThighAt.X * s, ThighAt.Y - HipsAt.Y), hipTurn);
                thigh[k] = Roll - Rad(MathHelper.Lerp(9f, 66f, tuck)) * s + swing * 0.55f;
                shin[k] = Roll + Rad(MathHelper.Lerp(4f, 58f, tuck)) * s + swing;
                knee[k] = End(hip[k], ThighLong, thigh[k]);
                lowest = Math.Max(lowest, End(knee[k], ShinLong, shin[k]).Y);
            }

            footDrop = MathHelper.Lerp(footDrop, lowest - (boss.Core.Y - NPC.Center.Y), 0.25f);

            for (int i = 0; i < way.Length; i++)
            {
                way[i] = Ease(way[i], wayTo[i], wayQuick[i]);
            }

            for (int p = 0; p < 4; p++)
            {
                fire[p] = MathHelper.Lerp(fire[p], fireTo[p], fireTo[p] > fire[p] ? 0.2f : 0.06f);

                // The front hand first: the archer's other hand goes to the string of the bow in it.
                for (int which = Front; which >= Back; which--)
                {
                    int i = At((Pair)p, which);
                    int s = Side(which);
                    shoulder[i] = On(soul, new Vector2(Shoulders[p].X * s, Shoulders[p].Y), torso);

                    if (p == (int)Pair.Ranger && which == Back && Drawn > 0f)
                    {
                        Vector2 to = StringAt(0f) - Middle - shoulder[i];
                        reach[i] = to.SafeNormalize(Vector2.UnitY) * MathHelper.Clamp(to.Length(), 14f, ArmLong);
                        quick[i] = 0.5f;
                    }

                    float up = upperTo[i];
                    float low = foreTo[i];

                    if (reach[i] != Vector2.Zero)
                    {
                        Bend(reach[i], s, out up, out low);
                    }
                    else if (stirs[i])
                    {
                        // At rest no two of them hang alike.
                        up += Rad(3f) * (float)Math.Sin(time * 1.3f + i * 1.9f) + Rad(drag) * 0.18f;
                        low += Rad(4.5f) * (float)Math.Sin(time * 1.6f + i * 1.3f + 0.7f) + Rad(drag) * 0.26f;
                    }

                    upper[i] = Ease(upper[i], up, quick[i]);
                    fore[i] = Ease(fore[i], low, quick[i]);
                    elbow[i] = End(shoulder[i], UpperLong, upper[i]);
                    hand[i] = End(elbow[i], ForeLong, fore[i]);
                }
            }

            tome = hand[At(Pair.Mage, Front)] + new Vector2(10f * Facing, -26f - lift + 3f * (float)Math.Sin(time * 2.3f));

            // The halo: the Soul that leads stands at its top; while none does it turns on.
            haloTurn = Crowned == null ? haloTurn + 0.004f * HaloLight : Ease(haloTurn, CrownTurns[(int)Crowned.Value], 0.09f);
            haloLight = MathHelper.Lerp(haloLight, HaloLight, 0.08f);

            for (int i = past.Length - 1; i > 0; i--)
            {
                past[i] = past[i - 1];
            }

            past[0] = way[(int)Held.Whip];
            LayWhip(time);

            if (!Main.dedServ)
            {
                TickCloth(time);
            }
        }

        // Two bones from a shoulder to a hand 'to' away: the elbow hangs under the line between them, or outside it.
        private static void Bend(Vector2 to, int side, out float up, out float low)
        {
            float length = to.Length();
            Vector2 along = to / length;
            float half = (UpperLong * UpperLong - ForeLong * ForeLong + length * length) / (2f * length);
            float out_ = (float)Math.Sqrt(Math.Max(0f, UpperLong * UpperLong - half * half));
            Vector2 across = new Vector2(-along.Y, along.X);

            if (across.X * side * 0.6f + across.Y < 0f)
            {
                across = -across;
            }

            Vector2 joint = along * half + across * out_;
            up = joint.ToRotation() - MathHelper.PiOver2;
            low = (to - joint).ToRotation() - MathHelper.PiOver2;
        }

        // Somewhere on it, for the gold dust it sheds: its crown, the points of its halo, its shoulders, its blades.
        public override Vector2 RandomSpot()
        {
            Vector2 at = Main.rand.Next(5) switch
            {
                0 => Middle + On(neck, new Vector2(Main.rand.NextFloat(-34f, 34f), -118f), head),
                1 or 2 => HaloMiddle + (haloTurn + MathHelper.TwoPi * Main.rand.Next(12) / 12f).ToRotationVector2() * 176f,
                3 => Middle + On(soul, new Vector2(Main.rand.NextBool() ? 96f : -96f, -44f), torso),
                _ => Sword(Main.rand.Next(2), Main.rand.NextFloat(60f, SwordTip))
            };
            return at + Main.rand.NextVector2Circular(5f, 5f);
        }

        // ---- the whip ------------------------------------------------------------------------------------------------
        // At rest it hangs from the hand that holds it to the other, and its end from that one. Loose, each link
        // points the way the arm pointed a little earlier, the further out the longer ago: a crack runs down it.

        public const int Links = 22;
        public const float LinkLong = 19f;
        private const float Lag = 0.45f;

        private readonly float[] past = new float[48];
        private readonly Vector2[] whip = new Vector2[Links + 1];
        private Vector2 sway;

        // The way it hangs between the hands, in pixels from the soul, facing right; and what hangs past the
        // second, from that hand.
        private static readonly Vector2[] Hanging = { new Vector2(-84f, 188f), new Vector2(-18f, 226f), new Vector2(46f, 198f) };
        private static readonly Vector2[] Hung = { new Vector2(0f, 4f), new Vector2(26f, -4f), new Vector2(38f, 40f) };

        private readonly Vector2[] curve = new Vector2[Links + 1];

        // A point of it: 0 where it leaves the handle, Links at the claw.
        public Vector2 Whip(int link) => Middle + whip[link];
        public float WhipFree => loose;

        private void LayWhip(float time)
        {
            Vector2 from = hand[At(Pair.Summoner, Back)] + Way(Held.Whip).ToRotationVector2() * WhipHandle;
            sway = Vector2.Lerp(sway, NPC.velocity * -3.2f, 0.08f);
            HangWhip(from, hand[At(Pair.Summoner, Front)], time);

            float free = loose * loose * (3f - 2f * loose);
            Vector2 p = from;
            whip[0] = from;

            for (int i = 1; i <= Links; i++)
            {
                float ago = i * Lag;
                int a = Math.Min((int)ago, past.Length - 2);
                float angle = past[a] + MathHelper.WrapAngle(past[a + 1] - past[a]) * MathHelper.Clamp(ago - a, 0f, 1f);
                p += (angle + MathHelper.PiOver2).ToRotationVector2() * LinkLong;
                whip[i] = Vector2.Lerp(curve[i], p, free);
            }
        }

        // The hanging curve, cut into links of one length.
        private void HangWhip(Vector2 from, Vector2 to, float time)
        {
            const int cuts = 8;
            int knots = 1 + Hanging.Length + Hung.Length;
            Vector2 last = from;
            float total = 0f;

            Vector2 Knot(int i)
            {
                i = Math.Clamp(i, 0, knots - 1);

                if (i == 0)
                {
                    return from;
                }

                if (i > Hanging.Length)
                {
                    Vector2 past_ = Hung[i - Hanging.Length - 1];
                    return to + new Vector2(past_.X * Facing, past_.Y) + sway * (0.3f * (i - Hanging.Length - 1));
                }

                Vector2 at = Hanging[i - 1];
                float low = i == 2 ? 1f : 0.6f;
                return On(soul, new Vector2(at.X * Facing, at.Y), hipTurn) + sway * (0.4f + low) + new Vector2(5f * (float)Math.Sin(time * 1.4f + i), 4f * (float)Math.Sin(time * 1.9f + i * 1.3f)) * low;
            }

            Vector2 Point(int c)
            {
                int i = Math.Min(c / cuts, knots - 2);
                return Vector2.CatmullRom(Knot(i - 1), Knot(i), Knot(i + 1), Knot(i + 2), c / (float)cuts - i);
            }

            for (int c = 1; c <= (knots - 1) * cuts; c++)
            {
                Vector2 next = Point(c);
                total += Vector2.Distance(last, next);
                last = next;
            }

            float step = total / Links;
            float left = step;
            int laid = 1;
            curve[0] = last = from;

            for (int c = 1; c <= (knots - 1) * cuts && laid < Links; c++)
            {
                Vector2 next = Point(c);
                float long_ = Vector2.Distance(last, next);

                while (long_ >= left && laid < Links && long_ > 0.001f)
                {
                    last = Vector2.Lerp(last, next, left / long_);
                    curve[laid++] = last;
                    long_ = Vector2.Distance(last, next);
                    left = step;
                }

                left -= long_;
                last = next;
            }

            while (laid <= Links)
            {
                curve[laid++] = last;
            }
        }

        // ---- the cloth -------------------------------------------------------------------------------------------------

        private static readonly Vector2[] Hangs = { HangMage, HangRanger, HangWarrior, HangSummoner };
        private static readonly float[] HangLeans = { 26f, -26f, 12f, -12f };
        private readonly PrototypeRope[] banners = new PrototypeRope[4];
        private PrototypeRope tabard;

        private void TickCloth(float time)
        {
            // Where the body will be when it is drawn: the game adds the velocity after the AI.
            Vector2 to = Middle + NPC.velocity;

            for (int p = 0; p < 4; p++)
            {
                PrototypeRope rope = banners[p] ??= new PrototypeRope(15, 16f);
                float gust = (float)Math.Sin(time * 1.7f + p * 1.6f) + 0.5f * (float)Math.Sin(time * 3.9f + p);
                Vector2 along = new Vector2(0f, 1f).RotatedBy(torso + Rad(HangLeans[p]));
                float open = -Math.Sign(HangLeans[p]) * (p < 2 ? 0.1f : 0.04f);
                rope.Tick(to + On(soul, Hangs[p], torso), along, 0.32f, new Vector2(open + 0.05f * gust, 0.46f), 0.9f, 0.26f);
            }

            tabard ??= new PrototypeRope(8, 16f);
            tabard.Tick(to + On(hips, TabardAt - HipsAt, hipTurn), new Vector2(0f, 1f).RotatedBy(hipTurn), 0.4f, new Vector2(0.03f * (float)Math.Sin(time * 2.1f), 0.44f), 0.92f, 0.3f);
        }

        // ---- drawing -----------------------------------------------------------------------------------------------------

        private Asset<Texture2D> sheet, sheetGlow, broken, brokenGlow;

        private static Asset<Texture2D> Load(string name) =>
            ModContent.Request<Texture2D>("ETERNIA/Content/NPCs/Bosses/" + name, AssetRequestMode.ImmediateLoad);

        // What this frame is drawn with: set by Begin, read by every piece.
        private SpriteBatch batch;
        private Texture2D body, glow;
        private Vector2 screen;
        private Color tint;
        private float opacity;
        private float power;
        private bool echo;       // an after-image: its shape only, in one colour
        private Color echoColour;

        // How far the halo turns to put each Soul's fire at its top, and where that fire is in it.
        private static readonly float[] CrownTurns = { -MathHelper.PiOver4, -3f * MathHelper.PiOver4, MathHelper.PiOver4, 3f * MathHelper.PiOver4 };
        private static readonly float[] Colours = { PrototypeShotColors.Mage, PrototypeShotColors.Ranger, PrototypeShotColors.Warrior, PrototypeShotColors.Summoner };
        private const float FireOut = 113f;

        public static float ColourOf(Pair pair) => Colours[(int)pair];

        public override void Begin(SpriteBatch spriteBatch, Vector2 screenPos, Color bodyTint, float bodyOpacity, float glowPower)
        {
            bool open = boss.Phase >= 3;

            if (open)
            {
                broken ??= Load("Prototype02Parts_Phase3");
                brokenGlow ??= Load("Prototype02Parts_Phase3_Glow");
            }
            else
            {
                sheet ??= Load("Prototype02Parts");
                sheetGlow ??= Load("Prototype02Parts_Glow");
            }

            body = (open ? broken : sheet).Value;
            glow = (open ? brokenGlow : sheetGlow).Value;
            batch = spriteBatch;
            float shake = Shake + (open ? 1f : 0f);
            screen = screenPos + (shake > 0f ? Main.rand.NextVector2Circular(shake, shake) : Vector2.Zero);
            tint = bodyTint;
            opacity = bodyOpacity;
            power = glowPower;
            echo = false;
        }

        private static Color Lit(Color color, float strength)
        {
            Color c = color * strength;
            c.A = 0;
            return c;
        }

        // One piece with its joint at 'at' (from the middle of the NPC), turned by 'angle'. shade: how dark it stands.
        private void Put(Piece piece, Vector2 at, float angle, float shade = 1f, SpriteEffects fx = SpriteEffects.None)
        {
            int i = (int)piece;
            Rectangle src = new Rectangle(Cells[i, 0] * 2, Cells[i, 1] * 2, Cells[i, 2] * 2, Cells[i, 3] * 2);
            Vector2 origin = new Vector2(Cells[i, 4] * 2f, Cells[i, 5] * 2f);

            if ((fx & SpriteEffects.FlipHorizontally) != 0)
            {
                origin.X = src.Width - origin.X;
            }

            if ((fx & SpriteEffects.FlipVertically) != 0)
            {
                origin.Y = src.Height - origin.Y;
            }

            Paint(src, Middle + at, angle, origin, fx, shade);
        }

        private void Paint(Rectangle src, Vector2 at, float angle, Vector2 origin, SpriteEffects fx, float shade)
        {
            at -= screen;

            if (echo)
            {
                batch.Draw(body, at, src, echoColour, angle, origin, 1f, fx, 0f);
                return;
            }

            Color c = tint * opacity;

            if (shade < 1f)
            {
                c = new Color((int)(c.R * shade), (int)(c.G * shade), (int)(c.B * shade), c.A);
            }

            batch.Draw(body, at, src, c, angle, origin, 1f, fx, 0f);
            batch.Draw(glow, at, src, Lit(Color.White, 0.75f * power * opacity * (0.4f + 0.6f * shade)), angle, origin, 1f, fx, 0f);
        }

        // What a hand holds: it lies along the way it points, turned over when that hand is on the left.
        private void Carry(Piece piece, Held held, Vector2 at, int side, float shade = 1f, float more = 0f) =>
            Put(piece, at, way[(int)held] + MathHelper.PiOver2 + more, shade, side == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically);

        // A cloth, in slices eight pixels long down its rope.
        private void Cloth(Piece piece, PrototypeRope rope, float shade = 1f)
        {
            if (rope == null || echo)
            {
                return;
            }

            int i = (int)piece;
            int x0 = Cells[i, 0] * 2 + 4;
            int longest = Cells[i, 2] * 2 - 6;
            int tall = Cells[i, 3] * 2;

            for (int s = 0; s < Math.Min(rope.Length, longest); s += 8)
            {
                Vector2 at = rope.Point(s, out float angle);
                Paint(new Rectangle(x0 + s, Cells[i, 1] * 2, Math.Min(10, longest - s), tall), at, angle, new Vector2(0f, tall / 2f), SpriteEffects.None, shade);
            }
        }

        private void Arm(Pair pair, int which, float shade = 1f, bool fist = false)
        {
            int i = At(pair, which);
            int left = Side(which) == 1 ? 0 : 1;
            Put(Piece.UpperMageR + (int)pair * 2 + left, shoulder[i], upper[i], shade);
            Put((fist ? Piece.ForeStaffR : Piece.ForeMageR + (int)pair * 2) + left, elbow[i], fore[i], shade);

            // The Soul's fire in the hand it is using.
            if (!echo && fire[(int)pair] > 0.05f)
            {
                ShotFx.Halo(Middle + hand[i], PrototypeShotColors.Of(Colours[(int)pair]), 2, 0.5f * fire[(int)pair] * opacity);
            }
        }

        // A point of the bow's string: -1 and 1 its ends, 0 where it is held.
        private Vector2 StringAt(float end)
        {
            Vector2 local = end == 0f ? new Vector2(-32f - 50f * drawn, 0f) : new Vector2(-26f, 118f * end);
            float angle = Way(Held.Bow);
            Vector2 along = angle.ToRotationVector2();
            Vector2 across = new Vector2(-along.Y, along.X) * Facing;
            return Bow + along * local.X + across * local.Y;
        }

        // Everything, from the halo to the hands in front.
        public override void DrawBody()
        {
            float halo = 0.45f + 0.4f * haloLight;
            Put(Piece.Halo, On(soul, HaloAt, torso), haloTurn + torso, halo);

            if (!echo)
            {
                for (int p = 0; p < 4; p++)
                {
                    Vector2 at = HaloMiddle + (haloTurn + torso - CrownTurns[p] - MathHelper.PiOver2).ToRotationVector2() * FireOut;
                    ShotFx.Halo(at, PrototypeShotColors.Of(Colours[p]), 2, (0.18f * haloLight + 0.75f * fire[p]) * opacity);
                }
            }

            Cloth(Piece.BannerMage, banners[0], 0.92f);
            Cloth(Piece.BannerRanger, banners[1], 0.92f);
            Cloth(Piece.BannerWarrior, banners[2]);
            Cloth(Piece.BannerSummoner, banners[3]);

            // The Mage's, behind everything: the staff in a fist, the tome over an open hand.
            Carry(Piece.Staff, Held.Staff, hand[At(Pair.Mage, Back)] + new Vector2(0f, 6f), Facing, 0.92f);
            Arm(Pair.Mage, Back, 0.92f, true);
            Arm(Pair.Mage, Front, 0.92f);
            Put(Piece.Tome, tome, Rad(7f) * Facing + 0.04f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 1.8f));

            // (The Ranger's come forward to shoot.)
            if (Drawn <= 0f)
            {
                DrawArcher();
            }

            for (int k = 0; k < 2; k++)
            {
                int left = k == 0 ? 1 : 0;
                Put(Piece.ThighR + left, hip[k], thigh[k]);
                Put(Piece.ShinR + left, knee[k], shin[k]);
            }

            Cloth(Piece.Tabard, tabard);
            Put(Piece.Hips, hips, hipTurn);
            Put(Piece.Torso, soul, torso);
            Put(Piece.Head, neck, head);

            for (int which = Back; which <= Front; which++)
            {
                int side = Side(which);
                Carry(Piece.Sword, which == Front ? Held.SwordFront : Held.SwordBack, hand[At(Pair.Warrior, which)], side);
                Arm(Pair.Warrior, which);
                Put(side == 1 ? Piece.PauldronR : Piece.PauldronL, On(soul, new Vector2(PauldronAt.X * side, PauldronAt.Y), torso), torso + Rad(1.5f) * side * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2f));
            }

            if (Drawn > 0f)
            {
                DrawArcher();
            }

            DrawWhip();
            Arm(Pair.Summoner, Back);
            Arm(Pair.Summoner, Front);
        }

        // The Ranger's: the arrows in its hand, or on the string between both.
        private void DrawArcher()
        {
            const float shade = 0.95f;
            float aim = Way(Held.Bow);
            SpriteEffects over = Facing == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;

            if (Drawn <= 0f)
            {
                for (int k = -1; k <= 1; k++)
                {
                    Carry(Piece.Arrow, Held.Arrows, hand[At(Pair.Ranger, Back)], Facing, shade, Rad(17f) * k * Facing);
                }
            }

            Arm(Pair.Ranger, Back, shade);

            if (!echo)
            {
                Color thread = Lit(PrototypeShotColors.SparkOf(PrototypeShotColors.Ranger), 1f);
                ShotFx.Arc(batch, StringAt(-1f), StringAt(0f), screen, thread, 0f, 0, opacity, 1);
                ShotFx.Arc(batch, StringAt(0f), StringAt(1f), screen, thread, 0f, 0, opacity, 1);
            }

            for (int n = 0; n < Nocked; n++)
            {
                Put(Piece.Arrow, StringAt(0f) - Middle, aim + 0.13f * (n - (Nocked - 1) / 2f), shade, over);
            }

            // (The bow stands: facing left it is turned over sideways, its horns still up.)
            Put(Piece.Bow, Bow - Middle, Facing == 1 ? aim : aim - MathHelper.Pi, shade, Facing == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
            Arm(Pair.Ranger, Front, shade);
        }

        private void DrawWhip()
        {
            Carry(Piece.Handle, Held.Whip, hand[At(Pair.Summoner, Back)], Facing);

            if (echo)
            {
                return;
            }

            for (int i = 0; i < Links; i++)
            {
                Put(Piece.Link, (whip[i] + whip[i + 1]) * 0.5f, (whip[i + 1] - whip[i]).ToRotation());
            }

            Put(Piece.Claw, whip[Links], (whip[Links] - whip[Links - 1]).ToRotation(), 1f, Facing == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically);
        }

        // A fading copy of it, 'offset' away from where it is, in one colour of light. (Seen from the front it
        // is the same whichever way it faces.)
        public override void DrawEcho(Vector2 offset, Color colour, bool turned = false)
        {
            Vector2 kept = screen;
            echo = true;
            echoColour = colour;
            screen -= offset;
            DrawBody();
            screen = kept;
            echo = false;
        }
    }
}
