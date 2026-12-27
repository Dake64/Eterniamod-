using Microsoft.Xna.Framework;

using Terraria;

namespace Eternia.Content.NPCs.Bosses
{
    // A rope with weight, for what hangs from a Prototype: its rags, its banners, the ends of its chains
    // (PrototypeRig, PrototypeWholeRig). Links of one length that keep their speed, pulled back to each other
    // every tick. A client's alone: nothing is ever aimed from a rope.
    internal sealed class PrototypeRope
    {
        public readonly Vector2[] At;
        private readonly Vector2[] was;
        public readonly float Step;

        public PrototypeRope(int links, float step)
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
        // keep to that way. force: weight and wind, a tick. fold: how far one link turns from the last, in
        // radians (a wide cloth does not crumple as a cord does; 0: as far as it likes).
        public void Tick(Vector2 root, Vector2 along, float stiff, Vector2 force, float keep, float fold = 0f)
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

            if (fold <= 0f)
            {
                return;
            }

            float way = along.ToRotation();

            for (int i = 1; i < At.Length; i++)
            {
                way += MathHelper.Clamp(MathHelper.WrapAngle((At[i] - At[i - 1]).ToRotation() - way), -fold, fold);
                At[i] = At[i - 1] + way.ToRotationVector2() * Step;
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
}
