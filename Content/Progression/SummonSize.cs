using Terraria;
using Terraria.ID;

namespace Eternia.Content.Progression
{
    // HOW MUCH ROOM A SUMMON TAKES (D-091, 2026-12-26; the owner: "el espacio que ocupan los minions, balancealos"). Every
    // legionnaire took half a slot and every drone one, a wisp or a wraith, a scout or a warship: an army of the last tier
    // was thirty bodies. Now a summon of any of the three Summoners takes the slots of its size, and hits for them: what a
    // SLOT deals is still weighed against the vanilla summon of its stage (SummonDps, BeastDps, TechDps).
    public static class SummonSize
    {
        public const float Small = 0.5f;    // smaller than you, or one of a rank: a wisp, a bat, a scout, a spear of the phalanx
        public const float Normal = 1f;     // your size
        public const float Large = 2f;      // bigger than you, or a machine of war: a griffin, a shark, a warship
        public const float Huge = 3f;       // a beast of legend: the Hydra, the Star Dragon

        // As the player reads it.
        public static string Words(float slots) =>
            slots < 1f ? "half a minion slot" : slots > 1f ? $"{slots:0.#} minion slots" : "1 minion slot";

        // The last line of a staff's or a kit's gestures.
        public static string LineOf(int projectileType) =>
            ContentSamples.ProjectilesByType.TryGetValue(projectileType, out Projectile sample) && sample.minionSlots > 0f
                ? $"Each takes {Words(sample.minionSlots)}"
                : "";
    }
}
