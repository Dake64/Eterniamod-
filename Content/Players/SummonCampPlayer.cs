using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Guardian;

namespace Eternia.Content.Players
{
    // YOUR SUMMONS FOLLOW YOU (D-091, 2026-12-26; the owner: "haz que te sigan, no que se queden a tu lado"). With no foe
    // near they used to stand in fixed places on your two flanks, moving with you as if nailed to you; before that, on top
    // of you ("no se pongan tan cerca del personaje, se ve feo").
    //
    // Now they walk behind you as if on a leash. You go, and they wait until you are Slack pixels farther; then they come,
    // in file, over the ground you went over, jumping where you jumped (Past). You stop, and they close up behind you,
    // never nearer than Clear. You turn back through them, and they let you by and come after you again: nobody runs
    // across you to keep a place. Many of them make several rows, as many as the file needs to stay a flock and not a tail.
    //
    // Whatever they are, legion, fleet and pack, they are one file: each asks for its place every tick with the room its
    // drawing takes (Place), and the file is laid out again from those that asked. Every client works out the same one and
    // nothing travels.
    //
    // THEY LIVE (D-092, 2026-12-27). The owner, of an army standing in rows: "no me gusta que se queden asi de estaticas [...]
    // me gustaria que se movieran dentro de un rango y que se sintieran que tuvieran vida como las de terraria vanilla".
    // Measured in the engine: a vanilla raven is still 1% of the time and goes about a place of 180 by 140 pixels; ours were
    // still 100% of it. So once you stand a moment they break the file and each goes its own way round you (Roam): it picks
    // somewhere free, goes there as fast as its kind goes (SummonHabit), stays a while, looks about, now and then does a
    // little thing of its own, and goes again. They step aside when you come near, push each other apart as vanilla's do, and
    // cross to your other side over your head, never through you. Walk CampWide away and they come after you in the file.
    // Where each goes comes out of its identity and how many errands it has run, the same on every screen.
    //
    // ON FOOT (D-098, 2026-12-27). The owner, of ten riders in three rows over each other: "me gustaria que esos se movieran
    // en el piso, no uno encima de otro, se ve raro". What has legs goes on them: one behind the other, each on the floor of
    // the way you went (March), closing up as they are more so that the last is still in sight. They run up what you
    // climbed and fall off what you jumped from; only when you fly far over the ground do they ride through the air after
    // you, still one behind the other. The nearest is always the first (InStep), so they never run through each other.
    public class SummonCampPlayer : ModPlayer
    {
        // From your middle to the first of them, how far you get before they start after you, and how much of that they
        // keep once you stand still.
        public const float Clear = 58f;
        public const float Slack = 84f;
        private const float Settled = 20f;

        private const float Gap = 6f;
        private const float Shortest = 300f;

        // Those on foot: how long their file may be, how far out they go while you stay, how much of the way you went is
        // remembered, and how high you fly before they leave the ground (and come back to it), in tiles.
        private const float WalkersFile = 620f;
        private const int Crumbs = 96;
        private const float CrumbEvery = 10f;
        private const float Leap = 70f;
        private const int Deep = 40;
        private const int LeavesGround = 26;
        private const int BackOnGround = 18;

        private const float Walk = 1.2f;
        private const int TurnTicks = 8;
        private const int StopTicks = 14;

        // You stand still this long and they spread out; you go this far from there and they follow.
        private const int SpreadTicks = 30;
        private const float CampWide = 150f;
        private const float CampTall = 130f;

        // It got there; it will not get there; it starts its antic this long after it came.
        private const float There = 22f;
        private const int LongestWay = 420;
        private const int AnticAfter = 14;
        private const int Tries = 8;
        private const int TriesOnFoot = 14;
        private const int Remembered = 90;
        private const int Most = 96;

        private struct Seat
        {
            public int Who;
            public Vector2 Body;
            public bool Walks;
            public bool Asked;
            public int Row;
            public float Near;
            public float Up;

            // its errand: it is out of the file, and at what
            public bool Out;
            public bool Stays;
            public Vector2 Spot;
            public int Count;
            public int Since;
            public int Stay;
        }

        private readonly Seat[] file = new Seat[Most];
        private readonly Vector2[] past = new Vector2[Remembered];
        private readonly Vector2[] trail = new Vector2[Crumbs];
        private int crumb;
        private float closed = 1f;
        private bool fresh;
        private bool aloft;
        private int seated;
        private int now;
        private int turning;
        private int still;
        private int stood;
        private Vector2 camp;
        private float end = Clear;

        // Where the last of them may be.
        public float Tail => end + Slack;

        // The way you are going, or went last: they are on the other side.
        public int Facing { get; private set; } = 1;

        private bool Walking => still < StopTicks;

        // You are staying here: they are spread out round you.
        public bool Camped { get; private set; }

        public override void ResetEffects()
        {
            Remember();
            bool turned = Turned(), stayed = Camped;
            Settle();

            // those that did not ask have gone, or have a foe
            int kept = 0;

            for (int i = 0; i < seated; i++)
            {
                if (file[i].Asked)
                {
                    file[kept] = file[i];
                    file[kept++].Asked = false;
                }
            }

            seated = kept;

            // you walked through them: the first is the last now
            if (turned)
            {
                AboutFace();
            }

            if (turned || fresh || stayed && !Camped)
            {
                InStep();
            }

            fresh = false;

            LayOut();
        }

        private void Remember()
        {
            // carried elsewhere at once (a mirror, a teleporter): that way was not walked
            if (Vector2.DistanceSquared(past[now], Player.Bottom) > 400f * 400f)
            {
                Array.Fill(past, Player.Bottom);
                Array.Fill(trail, Player.Bottom);
            }

            now = (now + 1) % Remembered;
            past[now] = Player.Bottom;

            if (Vector2.DistanceSquared(trail[crumb], Player.Bottom) > CrumbEvery * CrumbEvery)
            {
                crumb = (crumb + 1) % Crumbs;
                trail[crumb] = Player.Bottom;
            }

            float? under = Footing(Player.Center.X, Player.Bottom.Y, LeavesGround + 1);
            aloft = under == null || under - Player.Bottom.Y > (aloft ? BackOnGround : LeavesGround) * 16f;
        }

        // How high your feet were when you went by x: the last time, if it was more than one.
        private float WentBy(float x)
        {
            float y = Player.Bottom.Y, nearest = Math.Abs(Player.Bottom.X - x);

            for (int i = 0; i < Crumbs && nearest > CrumbEvery; i++)
            {
                Vector2 at = trail[(crumb - i + Crumbs) % Crumbs];

                if (Math.Abs(at.X - x) < nearest)
                {
                    nearest = Math.Abs(at.X - x);
                    y = at.Y;
                }
            }

            return y;
        }

        // Where your feet were this many ticks ago.
        public Vector2 Past(int ticks) => past[(now - Math.Clamp(ticks, 0, Remembered - 1) + Remembered) % Remembered];

        private bool Turned()
        {
            float speed = Player.velocity.X;
            still = Math.Abs(speed) > Walk ? 0 : Math.Min(still + 1, StopTicks);

            if (still > 0 || Math.Sign(speed) == Facing)
            {
                turning = 0;
                return false;
            }

            if (++turning < TurnTicks)
            {
                return false;
            }

            Facing = -Facing;
            turning = 0;
            return true;
        }

        private void Settle()
        {
            stood = Math.Abs(Player.velocity.X) > Walk || Math.Abs(Player.velocity.Y) > Walk ? 0 : Math.Min(stood + 1, SpreadTicks);

            if (Camped)
            {
                Camped = Math.Abs(Player.Bottom.X - camp.X) < CampWide && Math.Abs(Player.Bottom.Y - camp.Y) < CampTall;
            }

            if (!Camped && stood == SpreadTicks)
            {
                Camped = true;
                camp = Player.Bottom;
            }
        }

        // Each row the other way round.
        private void AboutFace()
        {
            for (int i = 0; i < seated; i++)
            {
                int j = i;

                while (j + 1 < seated && file[j + 1].Row == file[i].Row && file[j + 1].Walks == file[i].Walks)
                {
                    j++;
                }

                Array.Reverse(file, i, j - i + 1);
                i = j;
            }
        }

        // Those on foot in the order they are in now, the nearest to you first.
        private void InStep()
        {
            for (int i = 1; i < seated; i++)
            {
                for (int j = i, k; file[j].Walks && (k = BeforeIt(j)) >= 0 && Ahead(j) > Ahead(k); j = k)
                {
                    (file[j], file[k]) = (file[k], file[j]);
                }
            }
        }

        private int BeforeIt(int i)
        {
            do
            {
                i--;
            }
            while (i >= 0 && !file[i].Walks);

            return i;
        }

        private float Ahead(int i) => Main.projectile[file[i].Who].Center.X * Facing;

        // The ground those on foot need, side by side.
        private float Afoot()
        {
            float all = 0f;

            for (int i = 0; i < seated; i++)
            {
                all += file[i].Walks ? file[i].Body.X + Gap : 0f;
            }

            return all;
        }

        // Those on foot in one file on the ground; those in the air over them, in rows, each row a little out of step.
        private void LayOut()
        {
            float at = Clear, tallest = 0f, area = 0f;
            closed = Math.Min(1f, WalkersFile / Math.Max(1f, Afoot()));

            for (int i = 0; i < seated; i++)
            {
                ref Seat seat = ref file[i];

                if (!seat.Walks)
                {
                    area += (seat.Body.X + Gap) * (seat.Body.Y + Gap);
                    continue;
                }

                seat.Row = 0;
                seat.Near = at;
                seat.Up = 0f;
                at += (seat.Body.X + Gap) * closed;
                tallest = Math.Max(tallest, seat.Body.Y + Gap);
            }

            float length = Math.Max(Shortest, (float)Math.Sqrt(area) * 1.5f), start = Clear, up = tallest;
            end = at;
            at = Clear;
            tallest = 0f;
            int row = 0;

            for (int i = 0; i < seated; i++)
            {
                ref Seat seat = ref file[i];

                if (seat.Walks)
                {
                    continue;
                }

                if (at > start && at + seat.Body.X > Clear + length)
                {
                    row++;
                    up += tallest;
                    tallest = 0f;
                    start = at = Clear + row % 2 * 22f;
                }

                seat.Row = row;
                seat.Near = at;
                seat.Up = up;
                at += seat.Body.X + Gap;
                tallest = Math.Max(tallest, seat.Body.Y + Gap);
            }

            end = Math.Max(end, at);
        }

        // A summon with no foe asks where it goes, saying the room it takes, how high it floats and whether it goes on foot
        // (then only x counts: the ground is its own business). The answer is its middle.
        public Vector2 Place(Projectile who, Vector2 body, float over, bool walks = false)
        {
            int i = Sit(who, body, over, walks);

            if (i < 0)
            {
                return new Vector2(Leash(who.Center.X, end, body.X), Player.Center.Y - over);
            }

            ref Seat seat = ref file[i];
            float x = Leash(who.Center.X, seat.Near, body.X);

            if (walks)
            {
                return new Vector2(x, Player.Center.Y);
            }

            // it goes over the ground you went over, a little after you, and it is never quite still
            float time = Main.GameUpdateCount, own = who.identity * 1.7f, feet = Past(4 + (int)(seat.Near / 9f)).Y;
            float sway = 9f * (float)Math.Sin(time * 0.023f + own * 1.3f), drift = 5f - 5f * (float)Math.Sin(time * 0.045f + own);
            return new Vector2(x + sway, Ground(x, body.X / 4f, feet) - seat.Up - over - body.Y / 2f - drift);
        }

        // Its seat in the file, which it keeps for as long as it asks (-1: there are too many).
        private int Sit(Projectile who, Vector2 body, float over, bool walks)
        {
            int i = 0;

            while (i < seated && file[i].Who != who.whoAmI)
            {
                i++;
            }

            // a new one goes last until the file is laid out again
            if (i == seated)
            {
                if (seated == Most)
                {
                    return -1;
                }

                file[seated++] = new Seat { Who = who.whoAmI, Near = end };
                fresh = true;
            }

            ref Seat seat = ref file[i];
            seat.Asked = true;
            seat.Walks = walks;
            seat.Body = new Vector2(body.X, body.Y + (walks ? 0f : over));
            return i;
        }

        // One on foot goes there (Place): over the floor, in its own column; the game adds the velocity after the AI.
        public void March(Projectile who, Vector2 body, float x, float pace)
        {
            who.velocity.X = MathHelper.Lerp(who.velocity.X, MathHelper.Clamp((x - who.Center.X) * 0.3f, -pace, pace), 0.25f);
            Elbow(who, body, closed, 0.35f);
            float at = who.Center.X + who.velocity.X * 1.5f, went = WentBy(at);

            if (aloft)
            {
                who.velocity.Y = MathHelper.Lerp(who.velocity.Y, MathHelper.Clamp((went - body.Y / 2f - who.Center.Y) * 0.3f, -pace, pace), 0.3f);
                return;
            }

            // (you came down from so high that there is no floor to be seen from there: the one at your own height)
            Stand(who, body, Highest(at, body.X, went, Deep) ?? Highest(at, body.X, Player.Bottom.Y, Deep) ?? Player.Bottom.Y);
        }

        // Two on foot in the same place make room for each other (they have only the ground to do it on).
        public void Elbow(Projectile who, Vector2 body, float share, float push)
        {
            for (int j = 0; j < seated; j++)
            {
                if (!file[j].Walks || file[j].Who == who.whoAmI || file[j].Out && !file[j].Stays)
                {
                    continue;
                }

                Vector2 between = who.Center - Main.projectile[file[j].Who].Center;

                if (Math.Abs(between.X) < (body.X + file[j].Body.X) * 0.5f * share && Math.Abs(between.Y) < body.Y)
                {
                    who.velocity.X += between.X > 0f || between.X == 0f && who.whoAmI > file[j].Who ? push : -push;
                }
            }
        }

        // On its feet: it falls to the floor, keeps to it as it goes down a hill, and climbs onto what is higher.
        private static void Stand(Projectile who, Vector2 body, float floor)
        {
            float drop = floor - body.Y / 2f - 2f - who.Center.Y;

            who.velocity.Y = drop > 0f
                ? Math.Min(drop, Math.Max(Math.Min(Math.Max(who.velocity.Y, 0f) + 0.6f, 16f), drop < 24f ? drop * 0.45f : 0f))
                : Math.Max(drop * 0.3f, -11f);
        }

        // The floor under a body this wide.
        private static float? Highest(float x, float wide, float feet, int down)
        {
            float? floor = null;

            for (int i = -1; i <= 1; i++)
            {
                if (Footing(x + i * wide * 0.2f, feet, down) is float here && !(here > floor))
                {
                    floor = here;
                }
            }

            return floor;
        }

        // The floor at x for feet that were this high: up to eight blocks over them if they are in the ground, and this many
        // under them if they are not. Slopes and half blocks as they are.
        private static float? Footing(float x, float feet, int down)
        {
            int column = (int)(x / 16f), row = (int)((feet - 1f) / 16f);

            if (Rock(column, row))
            {
                for (int up = 1; up <= 8; up++)
                {
                    if (!Rock(column, row - up))
                    {
                        return Surface(column, row - up + 1, x);
                    }
                }

                return feet;
            }

            for (int under = 1; under <= down; under++)
            {
                if (Rock(column, row + under) || WorldGen.InWorld(column, row + under, 2) && Main.tile[column, row + under].HasUnactuatedTile && Main.tileSolidTop[Main.tile[column, row + under].TileType])
                {
                    return Surface(column, row + under, x);
                }
            }

            return null;
        }

        private static bool Rock(int column, int row) => WorldGen.InWorld(column, row, 2) && WorldGen.SolidOrSlopedTile(column, row);

        private static float Surface(int column, int row, float x)
        {
            Tile tile = Main.tile[column, row];
            float into = x - column * 16f;
            return row * 16f + (tile.IsHalfBlock ? 8f : tile.Slope == SlopeType.SlopeDownLeft ? into : tile.Slope == SlopeType.SlopeDownRight ? 16f - into : 0f);
        }

        // --- Spread out round you -------------------------------------------------------------------------------------

        // What a summon with no foe is at. False: you are on your way (or there is no room here), and it follows in the file.
        public bool Roam(Projectile who, Vector2 body, SummonHabit habit, out SummonErrand errand)
        {
            errand = default;
            int i = habit == null || !Camped ? -1 : Sit(who, body, 0f, habit.OnFoot);

            if (i < 0)
            {
                Return(who);
                return false;
            }

            ref Seat seat = ref file[i];

            // it stays a moment where the file left it, and each sets out in its own time
            if (!seat.Out)
            {
                seat.Out = seat.Stays = true;
                seat.Spot = who.Center;
                seat.Since = 0;
                seat.Stay = 6 + (int)(50f * Roll(who.identity, seat.Count, 1));
            }

            seat.Since++;

            // (pushed aside where it stands, that is where it is)
            if (seat.Stays && habit.OnFoot)
            {
                seat.Spot.X = who.Center.X;
            }

            bool there = habit.OnFoot ? Math.Abs(who.Center.X - seat.Spot.X) < There : Vector2.DistanceSquared(who.Center, seat.Spot) < There * There;

            if (!seat.Stays && (there || seat.Since > LongestWay))
            {
                seat.Stays = true;
                seat.Spot = there ? seat.Spot : who.Center;
                seat.Since = 0;
                seat.Stay = habit.Least + (int)((habit.Most - habit.Least) * Roll(who.identity, seat.Count, 2));
            }

            // its time here is over, or you came too near, or it is a long way off
            float room = Clear * 0.8f + body.X / 2f, away = Math.Abs(seat.Spot.X - Player.Center.X);
            bool near = away < room && seat.Spot.Y + body.Y / 2f > Player.position.Y - 16f;

            if (seat.Stays && seat.Since >= seat.Stay || near || away > Clear + Math.Max(habit.Far * 2.3f, habit.OnFoot ? WalkersFile : 0f) + CampWide)
            {
                if (!Choose(i, who, body, habit))
                {
                    Return(who);
                    return false;
                }
            }

            // looking about: at you as often as not
            float look = Roll(who.identity, seat.Count * 31 + seat.Since / 48, 3);
            int you = Player.Center.X < who.Center.X ? -1 : 1;

            errand.To = seat.Spot;
            errand.Stays = seat.Stays;
            errand.Since = seat.Since;
            errand.Count = seat.Count;
            errand.Look = look < 0.5f ? you : look < 0.75f ? 1 : -1;
            errand.Antic = seat.Stays && seat.Since >= AnticAfter && Roll(who.identity, seat.Count, 4) < 0.5f ? seat.Since - AnticAfter : -1;
            return true;
        }

        // Back in the file.
        private void Return(Projectile who)
        {
            for (int i = 0; i < seated; i++)
            {
                if (file[i].Who == who.whoAmI)
                {
                    file[i].Out = false;
                    return;
                }
            }
        }

        // Somewhere else to be: in sight of you, off your body, out of the walls, and as far from where the others are or go as
        // it can find.
        private bool Choose(int mine, Projectile who, Vector2 body, SummonHabit habit)
        {
            ref Seat seat = ref file[mine];
            seat.Count++;

            // the more there are, the wider they spread
            float crowd = 1f + 0.4f * Math.Min(1f, seated / 12f), best = float.MinValue, headroom = Player.position.Y - 26f;
            int side = who.Center.X < Player.Center.X ? -1 : 1;
            bool crosses = habit.Crosses && !Collision.SolidCollision(new Vector2(Player.Center.X - body.X / 2f, headroom - body.Y - 20f), (int)body.X, (int)body.Y);
            Vector2 pick = Vector2.Zero;

            // all of them on one side of you for want of air over your head: farther out, then
            float wide = habit.Far * crowd * (habit.Crosses && !crosses ? 1.6f : 1f);
            int tries = Tries, more = 0;

            // those on foot have only the ground: as much of it as they need, and they jump over you only to where there is room
            if (habit.OnFoot)
            {
                tries = TriesOnFoot;
                wide = Math.Max(wide, Math.Min(WalkersFile, Afoot() * (crosses ? 0.6f : 1.15f)));

                for (int j = 0; j < seated; j++)
                {
                    more += j == mine || !file[j].Walks || !file[j].Out ? 0 : file[j].Spot.X < Player.Center.X == side < 0 ? 1 : -1;
                }
            }

            for (int n = 0; n < tries; n++)
            {
                int draw = 10 + n * 4;
                float far = Roll(who.identity, seat.Count, draw), up = habit.Low + (habit.High - habit.Low) * (habit.OnFoot ? 1f : crowd) * Roll(who.identity, seat.Count, draw + 1);

                // under a low roof: nothing so far, so lower and nearer each time
                if (best == float.MinValue)
                {
                    far *= 1f - n / (float)tries;
                    up *= 1f - n / (float)tries;
                }

                int to = crosses && (habit.OnFoot ? more > 0 : Roll(who.identity, seat.Count, draw + 2) < 0.4f) ? -side : side;
                float x = Player.Center.X + to * (Clear + body.X / 2f + far * wide);

                // high enough, it may be over your head
                if (crosses && !habit.OnFoot && camp.Y - up < headroom && Roll(who.identity, seat.Count, draw + 3) < 0.4f)
                {
                    x = Player.Center.X + to * far * Clear;
                }

                float? floor = ShieldGround.Floor(x, camp.Y, 5, 9);

                if (floor == null && habit.OnFoot)
                {
                    continue;
                }

                Vector2 spot = new Vector2(x, (floor ?? camp.Y) - up - body.Y / 2f - 2f);

                if (Collision.SolidCollision(spot - new Vector2(body.X * 0.3f, body.Y / 2f), (int)(body.X * 0.6f), (int)body.Y - 4) ||
                    !Collision.CanHitLine(Player.Center - Vector2.One, 2, 2, spot - Vector2.One, 2, 2))
                {
                    continue;
                }

                // a step away is no errand
                float free = Vector2.DistanceSquared(spot, who.Center) < 60f * 60f ? -80f : 0f, others = 160f;

                for (int j = 0; j < seated; j++)
                {
                    if (j != mine && file[j].Out)
                    {
                        // (on foot it would have to go through the ones on the way there)
                        free -= habit.OnFoot && file[j].Walks && (file[j].Spot.X - who.Center.X) * (file[j].Spot.X - spot.X) < 0f ? 26f : 0f;
                        others = Math.Min(others, habit.OnFoot && file[j].Walks
                            ? Math.Abs(spot.X - file[j].Spot.X) - (body.X + file[j].Body.X) * 0.5f
                            : Vector2.Distance(spot, file[j].Spot) - (body.X + file[j].Body.X) * 0.3f);
                    }
                }

                if (free + others > best)
                {
                    best = free + others;
                    pick = spot;
                }
            }

            seat.Stays = false;
            seat.Since = 0;
            seat.Spot = pick;
            return best > float.MinValue;
        }

        // It goes there, in its own way; and while it stays it floats about, or stands on its feet.
        public void Stroll(Projectile who, Vector2 body, SummonHabit habit, in SummonErrand errand)
        {
            float own = Roll(who.identity, 7, 5), pace = habit.Pace * (0.85f + 0.35f * own), time = Main.GameUpdateCount;
            bool over = Over(who.Center, errand.To, body, out Vector2 to);

            // on foot it runs up to you first, and jumps over you from there
            if (over && habit.OnFoot && Math.Abs(who.Center.X - Player.Center.X) > Clear + body.X / 2f + Leap)
            {
                over = false;
                to.X = Player.Center.X;
            }

            if (errand.Stays && !over)
            {
                Vector2 hangs = habit.OnFoot ? Vector2.Zero : new Vector2((float)Math.Cos(time * 0.031f + own * 40f), 1.3f * (float)Math.Sin(time * 0.052f + own * 60f)) * habit.Floats;
                // (a little nudge does not take it away from where it is)
                hangs += habit.OnFoot ? Vector2.Zero : (errand.To - who.Center) * 0.03f;
                who.velocity = Vector2.Lerp(who.velocity, hangs, habit.OnFoot ? 0.12f : 0.06f);
            }
            else
            {
                Vector2 way = to - who.Center;
                float far = Math.Max(1f, habit.OnFoot && !over ? Math.Abs(way.X) : way.Length());

                // from a long way off, or over you, it does not dawdle
                pace = Math.Max(over ? Math.Max(pace * 1.5f, 3.4f) : pace, far > 360f ? far * 0.022f : 0f);
                Vector2 goes = way / far * Math.Min(pace, 0.5f + far * 0.06f);
                who.velocity = Vector2.Lerp(who.velocity, goes, 1f / (over ? Math.Min(habit.Loose, 14f) : habit.Loose));
            }

            if (!habit.OnFoot)
            {
                Apart(who, body);
            }
            else if (errand.Stays && !over)
            {
                Elbow(who, body, 1f, 0.13f);
            }

            // off the floor (but not off a roof it has to come down through)
            if (!habit.OnFoot && ShieldGround.Floor(who.Center.X, who.Center.Y, 1, 4) is float under && who.Center.Y + body.Y / 2f > under - 2f && errand.To.Y < under)
            {
                who.velocity.Y = Math.Min(who.velocity.Y, 0f) - 0.12f;
            }

            if (habit.OnFoot && !over)
            {
                float floor = Highest(who.Center.X + who.velocity.X * 1.5f, body.X, who.Center.Y + body.Y / 2f, Deep) ?? camp.Y;

                // what it stands on is a roof, and it goes under it
                if (floor < camp.Y - 96f && errand.To.Y > floor)
                {
                    floor = errand.To.Y + body.Y / 2f + 2f;
                }

                Stand(who, body, floor);
            }
        }

        // The free air over your head, up to this much.
        public float Headroom(float most)
        {
            int column = (int)(Player.Center.X / 16f), top = (int)(Player.position.Y / 16f);

            for (int up = 1; up * 16f < most; up++)
            {
                if (WorldGen.InWorld(column, top - up, 2) && WorldGen.SolidTile(column, top - up))
                {
                    return (up - 1) * 16f;
                }
            }

            return most;
        }

        // The way to the other side of you goes over your head: up at your side, across, and down. True while it is on it.
        private bool Over(Vector2 from, Vector2 end, Vector2 body, out Vector2 to)
        {
            float room = Clear - 8f + body.X / 2f, mine = from.X - Player.Center.X, its = end.X - Player.Center.X;
            float height = Player.position.Y - 24f - body.Y / 2f;
            bool above = Math.Abs(its) < room;
            to = end;

            if (Math.Abs(mine) >= room && (above ? from.Y <= height : Math.Sign(mine) == Math.Sign(its)) || above && from.Y <= height)
            {
                return false;
            }

            // up first, then across
            to = new Vector2(Player.Center.X + (from.Y > height + 8f && Math.Abs(mine) >= room - 12f ? Math.Sign(mine) * (room + 6f) : (above ? its : Math.Sign(its) * (room + 30f))), height - 22f);
            return true;
        }

        // Two that lie over each other drift apart, as vanilla's do.
        private void Apart(Projectile who, Vector2 body)
        {
            for (int j = 0; j < seated; j++)
            {
                Projectile other = Main.projectile[file[j].Who];

                if (file[j].Who == who.whoAmI || !file[j].Out)
                {
                    continue;
                }

                Vector2 between = who.Center - other.Center;

                if (Math.Abs(between.X) < (body.X + file[j].Body.X) * 0.42f && Math.Abs(between.Y) < (body.Y + file[j].Body.Y) * 0.42f)
                {
                    who.velocity.X += between.X > 0f || between.X == 0f && who.whoAmI > other.whoAmI ? 0.05f : -0.05f;
                    who.velocity.Y += between.Y > 0f ? 0.04f : -0.04f;
                }
            }
        }

        // From 0 to 1, always the same for the same three.
        public static float Roll(int who, int count, int draw)
        {
            uint n = (uint)(who * 7919 + count * 104729 + draw * 1299709);
            n = (n ^ n >> 15) * 2246822519u;
            n = (n ^ n >> 13) * 3266489917u;
            return ((n ^ n >> 16) & 0xFFFF) / 65536f;
        }

        // --- The file -------------------------------------------------------------------------------------------------

        // THE LEASH: where one this wide, that is here and may come this near, goes. Between the two ends of it, nowhere.
        public float Leash(float x, float near, float width)
        {
            float edge = (Player.Center.X - x) * Facing - width / 2f, far = near + (Walking ? Slack : Settled);

            if (edge < near)
            {
                // you are walking away from it, or past it: it lets you
                if (!Walking || edge < -far - width)
                {
                    edge = near;
                }
            }
            else
            {
                edge = Math.Min(edge, far);
            }

            return Player.Center.X - Facing * (edge + width / 2f);
        }

        // Up to five blocks of rising ground lift them; a wall does not.
        private static float Ground(float x, float half, float feet) =>
            Math.Min(Top(x, feet), Math.Min(Top(x - half, feet), Top(x + half, feet)));

        private static float Top(float x, float feet)
        {
            int column = (int)(x / 16f), bottom = (int)((feet - 1f) / 16f);

            for (int up = 0; up <= 5; up++)
            {
                if (!WorldGen.InWorld(column, bottom - up, 2) || !WorldGen.SolidTile(column, bottom - up))
                {
                    return up == 0 ? feet : (bottom - up + 1) * 16f;
                }
            }

            return feet;
        }
    }
}
