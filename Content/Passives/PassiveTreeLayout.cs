using System;
using System.Collections.Generic;

namespace Eternia.Content.Passives
{
    // WHERE EVERY NODE OF THE PASSIVE TREE SITS (D-073, 2026-12-23). The tree was three straight
    // spokes of text cards, so wide that no zoom showed it whole (the owner: "lo siento muy
    // basico"). Now each branch is an arm of a spiral of small settings with their names under
    // them, and the whole of it fits the page zoomed out.
    //
    // Only geometry lives here: no Terraria, no drawing, and nothing newer than C# 5, so
    // tests/PassiveTreeLayoutSmokeTest.ps1 can compile this very file and check with the real
    // nodes that nothing overlaps and that every Soul's tree fits.
    //
    // Units are screen pixels at zoom 1, with the Soul (the core) at 0,0.
    public static class PassiveTreeLayout
    {
        // The shape says how strong a node is.
        public enum Shape
        {
            Small,
            Strong,
            Master,
            Keystone,
            Core
        }

        // How far the first ring sits from the core, and how far apart two nodes of a ring are.
        public const float HubRadius = 100f;
        public const float LaneSpacing = 92f;

        // A ring of four or more (the Elementalist's fan) sits a little closer.
        private const float WideLaneSpacing = 78f;

        // The spiral: an arm leaves the core straight and bends more with every pixel travelled,
        // up to MaxBend (radians off the straight line out).
        private const float BendPerPixel = 0.0045f;
        private const float MaxBend = 1.38f;

        // Clear space round a node and its name, and how finely an arm is pushed on to get it.
        private const float Gap = 3f;
        private const float Nudge = 3f;

        // The direction of the first arm. With this one the four trees fit best.
        public const double FirstAngle = 95.0 * Math.PI / 180.0;

        // The core and its rings: nothing is laid over them.
        public const int CoreRadius = 44;
        public const int CoreKeepOut = 60;

        public static Shape ShapeOf(int cost, bool minor, bool keystone)
        {
            if (keystone)
            {
                return Shape.Keystone;
            }

            if (minor || cost <= 2)
            {
                return Shape.Small;
            }

            return cost <= 5 ? Shape.Strong : Shape.Master;
        }

        // Twice the radius, in art pixels, of the same shape in tools/gen_passive_tree.js.
        public static int RadiusOf(Shape shape)
        {
            switch (shape)
            {
                case Shape.Small: return 18;
                case Shape.Strong: return 20;
                case Shape.Master: return 24;
                case Shape.Keystone: return 42;
                default: return CoreRadius;
            }
        }

        public struct Box
        {
            public float Left, Top, Right, Bottom;

            public Box(float left, float top, float right, float bottom)
            {
                Left = left;
                Top = top;
                Right = right;
                Bottom = bottom;
            }

            public bool Hits(Box other, float gap)
            {
                return Left - gap < other.Right && other.Left - gap < Right &&
                    Top - gap < other.Bottom && other.Top - gap < Bottom;
            }
        }

        // A node's place: what it needs (its shape, the size of its name) and where it went.
        public sealed class Spot
        {
            public readonly Shape Shape;
            public readonly int LabelWidth;
            public readonly int LabelHeight;

            public int X;
            public int Y;

            public Spot(Shape shape, int labelWidth, int labelHeight)
            {
                Shape = shape;
                LabelWidth = labelWidth;
                LabelHeight = labelHeight;
            }

            public int Radius
            {
                get { return RadiusOf(Shape); }
            }

            public Box Body
            {
                get { return BodyAt(X, Y); }
            }

            public Box Label
            {
                get { return LabelAt(X, Y); }
            }

            internal Box BodyAt(float x, float y)
            {
                float r = Radius + 3;
                return new Box(x - r, y - r, x + r, y + r);
            }

            internal Box LabelAt(float x, float y)
            {
                float top = y + Radius + 3;
                return new Box(x - LabelWidth / 2f, top, x + LabelWidth / 2f, top + LabelHeight);
            }

            internal bool Clashes(float x, float y, Spot other)
            {
                Box body = BodyAt(x, y), label = LabelAt(x, y);
                Box otherBody = other.Body, otherLabel = other.Label;

                return body.Hits(otherBody, Gap) || body.Hits(otherLabel, Gap) ||
                    label.Hits(otherBody, Gap) || label.Hits(otherLabel, Gap);
            }
        }

        // The direction arm `index` of `count` leaves the core in.
        public static double AngleOf(int index, int count)
        {
            return FirstAngle + 2.0 * Math.PI * index / Math.Max(1, count);
        }

        // Lays one arm out, ring by ring. Each ring steps out by steps[ring] at least, then as
        // much further as its nodes and names need to clear the ones already placed.
        public static void PlaceBranch(
            List<List<Spot>> rings,
            List<float> steps,
            double angle,
            float hubRadius,
            float laneSpacing)
        {
            double phi = angle;
            double radius = hubRadius;
            double travelled = 0;
            List<Spot> placed = new List<Spot>();

            for (int t = 0; t < rings.Count; t++)
            {
                List<Spot> ring = rings[t];
                float lane = ring.Count > 3 ? Math.Min(laneSpacing, WideLaneSpacing) : laneSpacing;
                double bend = Math.Min(MaxBend, travelled * BendPerPixel);
                double go = t > 0 ? steps[t] : 0;

                for (int tries = 0; tries <= 80; tries++)
                {
                    radius += go * Math.Cos(bend);
                    phi += go * Math.Sin(bend) / radius;
                    travelled += go;
                    go = Nudge;

                    Settle(ring, phi, radius, phi + bend, lane);

                    if (!AnyClash(ring, placed))
                    {
                        break;
                    }
                }

                placed.AddRange(ring);
            }
        }

        // Puts a ring's nodes side by side across the arm's direction, on the 2-pixel grid of the art.
        private static void Settle(List<Spot> ring, double phi, double radius, double heading, float lane)
        {
            for (int j = 0; j < ring.Count; j++)
            {
                double offset = (j - (ring.Count - 1) / 2.0) * lane;
                ring[j].X = 2 * (int)Math.Round((Math.Cos(phi) * radius - Math.Sin(heading) * offset) / 2.0);
                ring[j].Y = 2 * (int)Math.Round((Math.Sin(phi) * radius + Math.Cos(heading) * offset) / 2.0);
            }
        }

        private static bool AnyClash(List<Spot> ring, List<Spot> placed)
        {
            foreach (Spot spot in ring)
            {
                foreach (Spot other in placed)
                {
                    if (spot.Clashes(spot.X, spot.Y, other))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // The box round every node, names aside: what the far view centres on.
        public static Box BoundsOf(IEnumerable<Spot> spots)
        {
            Box all = new Box(-CoreKeepOut, -CoreKeepOut, CoreKeepOut, CoreKeepOut);

            foreach (Spot spot in spots)
            {
                Box body = spot.Body;
                all.Left = Math.Min(all.Left, body.Left);
                all.Top = Math.Min(all.Top, body.Top);
                all.Right = Math.Max(all.Right, body.Right);
                all.Bottom = Math.Max(all.Bottom, body.Bottom);
            }

            return all;
        }

        // The free place for a banner of this size nearest to a point (within 320 of it). False
        // when there is none: the banner is then not drawn, never laid over a node.
        public static bool FindFree(
            List<Box> taken,
            int width,
            int height,
            float nearX,
            float nearY,
            Box limits,
            out int x,
            out int y)
        {
            const int Reach = 320, Step = 8;
            double best = double.MaxValue;
            x = 0;
            y = 0;

            for (int dy = -Reach; dy <= Reach; dy += Step)
            {
                for (int dx = -Reach; dx <= Reach; dx += Step)
                {
                    double distance = Math.Sqrt((double)dx * dx + (double)dy * dy);

                    if (distance >= best)
                    {
                        continue;
                    }

                    int left = 2 * (int)Math.Round((nearX + dx - width / 2f) / 2f);
                    int top = 2 * (int)Math.Round((nearY + dy - height / 2f) / 2f);
                    Box box = new Box(left, top, left + width, top + height);

                    if (box.Left < limits.Left || box.Top < limits.Top ||
                        box.Right > limits.Right || box.Bottom > limits.Bottom)
                    {
                        continue;
                    }

                    bool free = true;

                    foreach (Box other in taken)
                    {
                        if (box.Hits(other, 4f))
                        {
                            free = false;
                            break;
                        }
                    }

                    if (free)
                    {
                        best = distance;
                        x = left;
                        y = top;
                    }
                }
            }

            return best < double.MaxValue;
        }
    }
}
