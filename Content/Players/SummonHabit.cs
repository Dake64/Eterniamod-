namespace Eternia.Content.Players
{
    // WHAT A SUMMON IS LIKE when there is nothing to fight (D-092, 2026-12-27): where it cares to go round you, how fast, and
    // how long it stays there. SummonCampPlayer.Roam gives it somewhere to go; this says what kind of thing goes.
    public sealed class SummonHabit
    {
        // It goes along the ground, or it flies.
        public bool OnFoot;

        // It may go to the other side of you, over your head (a creature of flesh stays on its own).
        public bool Crosses = true;

        // How far to each side of you, past the air it always leaves you, and how high its feet may be over the ground.
        public float Far = 220f;
        public float Low;
        public float High = 150f;

        // Pixels a tick, and how slowly it turns: the larger, the wider its curves.
        public float Pace = 1.8f;
        public float Loose = 24f;

        // How long it stays where it got to, in ticks.
        public int Least = 30;
        public int Most = 110;

        // While it stays, how much it still floats about.
        public float Floats = 0.55f;
    }
}
