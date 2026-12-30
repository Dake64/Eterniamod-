namespace Eternia.Content.Taming
{
    // What the Beastkeeper takes for teaching you a creature (D-104): so many of one thing it drops. None: it needs no teaching.
    public readonly struct BeastLesson
    {
        public readonly int Item;
        public readonly int Count;

        // One kill in this many leaves the part. 0: the game, or the creature, already drops it.
        public readonly int DropsOneIn;

        public bool Free => Count <= 0;

        public BeastLesson(int item, int count, int dropsOneIn = 0)
        {
            Item = item;
            Count = count;
            DropsOneIn = dropsOneIn;
        }
    }
}
