using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.Players
{
    // WHERE YOUR SUMMONS WAIT (the owner, 2026-12-26: "me gustaria que las invocaciones no se pongan tan cerca del
    // personaje, se ve feo asi"). They stood on a ring 60 pixels wide, each at the place its number gave it: a lancer 72
    // wide covered you, one of every eight stood under the floor, and the ninth on top of the first.
    //
    // Now they camp on your two flanks, whatever they are, legion and fleet together: Clear pixels of air round you, each
    // as much room as its drawing takes, the next row over the first one's heads, and never in the ground. They keep their
    // side when you turn round, so nothing crosses over you. Each asks for its place every tick, in the engine's order, so
    // every client works out the same camp and nothing travels.
    public class SummonCampPlayer : ModPlayer
    {
        // From your middle to the first of them, and how far the camp goes before it starts another row.
        public const float Clear = 58f;
        public const float Far = 270f;
        private const float Gap = 6f;

        private readonly float[] reach = { Clear, Clear };
        private readonly float[] ahead = new float[2];
        private readonly float[] taken = new float[2];
        private float row;
        private float tallest;
        private float train;
        private int turned;

        // The way you look, once you have kept it a moment: what stands before you or walks behind you does not run across you
        // at every glance back.
        public int Facing { get; private set; } = 1;
        private const int Glance = 30;

        public override void ResetEffects()
        {
            // what the phalanx took last tick is out of bounds in this one
            for (int side = 0; side < 2; side++)
            {
                taken[side] = Math.Max(Clear, ahead[side]);
                ahead[side] = 0f;
            }

            row = 0f;
            Start();
            train = Clear;

            if (Player.direction == Facing)
            {
                turned = 0;
            }
            else if (++turned >= Glance)
            {
                Facing = Player.direction;
                turned = 0;
            }
        }

        private void Start()
        {
            reach[0] = taken[0];
            reach[1] = taken[1];
            tallest = 0f;
        }

        // A place for one this large that floats this high over the ground: its middle.
        public Vector2 Place(Vector2 body, float over)
        {
            int side = reach[0] <= reach[1] ? 0 : 1;

            // no room left on either flank: the row above. (One alone in its row always fits.)
            if (reach[side] + body.X > Math.Max(Far, taken[side] + body.X))
            {
                row += tallest + Gap;
                Start();
                side = reach[0] <= reach[1] ? 0 : 1;
            }

            float x = reach[side] + body.X / 2f;
            reach[side] += body.X + Gap;
            tallest = Math.Max(tallest, body.Y + over);
            float at = Player.Center.X + (side == 0 ? -x : x);
            return new Vector2(at, Ground(at, body.X / 4f, Player.Bottom.Y) - row - over - body.Y / 2f);
        }

        // The phalanx stands before you, out to here: the others leave it that ground.
        public void Hold(float upTo)
        {
            int side = Facing < 0 ? 0 : 1;
            ahead[side] = Math.Max(ahead[side], upTo + Gap);
        }

        // Your tamed creatures follow you, one behind another: where this one's middle goes, left or right of yours.
        public float Follow(float width)
        {
            if (train + width > Far + Clear)
            {
                train = Clear;
            }

            float behind = train + width / 2f;
            train += width + Gap;
            return -Facing * behind;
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
