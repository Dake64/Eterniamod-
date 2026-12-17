using Microsoft.Xna.Framework;

using Terraria;

namespace Eternia.Content.Systems
{
    // How one armour set looks when all three pieces are worn (or shown in the vanity slots, the
    // way vanilla does it): one small effect of its own, in its own colours, and a little light
    // when its drawing has some. The set at the top of a ladder also pulses an aura ring every few
    // seconds. The rows live in ArmorSetLooks; ArmorSetFx plays them.
    public sealed class ArmorSetLook
    {
        // What the set gives off.
        public enum Fx
        {
            Motes,    // soft lights drifting up
            Embers,   // sparks of fire rising fast
            Drips,    // drops falling (paint, not light)
            Smoke,    // puffs of smoke (paint)
            Glint,    // a four-pointed twinkle on the armour
            Leaves,   // bits of leaf drifting down (paint)
            Spores,   // lights wandering slowly in every direction
            Sparks,   // a couple of streaks thrown out and down
            Arc,      // a small bolt jumping across the body
            Snow,     // lights falling from above the head
            Bubbles,  // lights rising straight up
            Implode,  // lights pulled into the body from around it
            Orbit,    // its colours circling the head, one each
            Halo,     // a ring of light behind the head
            Rays,     // lights fanning up from the crown
            Exhaust,  // dark smoke puffing from behind the head
            Kick,     // dust kicked up at the feet while running (paint)
            Wisps,    // soft glows rising like spirits
        }

        // Where on the body it comes from.
        public enum Spot
        {
            Head,
            Crown,
            Chest,
            Body,
            Feet,
            Back,
            Around,
        }

        public readonly string Name;
        public readonly string Helm;
        public readonly string Chest;
        public readonly string Greaves;
        public readonly Fx Effect;
        public readonly Spot Where;

        // One effect every this many ticks, on average (1 = every tick).
        public readonly int Every;

        // How strong the set's light is (0 = none), and its colour.
        public readonly float LightPower;
        public readonly Color Light;

        // The top of its ladder: the aura ring.
        public readonly bool Top;

        public readonly Color[] Colors;

        public ArmorSetLook(string name, string helm, string chest, string greaves, Fx effect, Spot where, int every,
            float lightPower, bool top, Color? light, params Color[] colors)
        {
            Name = name;
            Helm = helm;
            Chest = chest;
            Greaves = greaves;
            Effect = effect;
            Where = where;
            Every = every < 1 ? 1 : every;
            LightPower = lightPower;
            Top = top;
            Colors = colors;
            Light = light ?? colors[0];
        }

        public Color AnyColor() => Colors[Main.rand.Next(Colors.Length)];
    }
}
