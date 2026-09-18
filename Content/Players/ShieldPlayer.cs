using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.Players
{
    // The "guard" bonus shared by ALL shields: while the Defensive Aura is up (the
    // shield is raised), the wielder takes less damage. This is what lets any class
    // survive hugging a boss to damage it with the aura -- it replaces knockback, which
    // would only push enemies out of the aura's small radius.
    //
    // Works for every class (shields are class-neutral). The Guardian (Escudero) stacks
    // this on top of its own defense/endurance, so it tanks the hug best.
    //
    // It also keeps the per-wielder state the shield SIGNATURES count on (2026-09-18):
    //   * PulsesLanded  pulses that landed since the shield came up (Splinters, Eruption);
    //   * Temper        the Iron Shield's stacks of defense, one per pulse that lands;
    //   * Resonance     the Mythril Bulwark's streak of pulses that landed in a row.
    // All of it is gone the moment the shield is lowered.
    public class ShieldPlayer : ModPlayer
    {
        public const float GuardEndurance = 0.10f;

        public const int TemperMax = 8;
        public const int ResonanceMax = 8;

        public int PulsesLanded;
        public int Temper;
        public int Resonance;

        public bool AuraUp =>
            Player.ownedProjectileCounts[
                ModContent.ProjectileType<Eternia.Content.Projectiles.Guardian.DefensiveAuraProjectile>()] > 0;

        public override void PostUpdateEquips()
        {
            // The aura projectile only exists while the shield is raised.
            if (!AuraUp)
            {
                PulsesLanded = 0;
                Temper = 0;
                Resonance = 0;
                return;
            }

            Player.endurance += GuardEndurance;

            // Temper (the Iron Shield): a point of defense per pulse that landed, eight at most.
            Player.statDefense += Temper;
        }
    }
}
