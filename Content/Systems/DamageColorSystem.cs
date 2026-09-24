using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.DamageClasses;

namespace Eternia.Content.Systems
{
    // Paints the number of a hit (see DamageColors). NPC.StrikeNPC knows the hit's damage class and
    // then asks CombatText for the number in vanilla's orange: the first hook remembers the class
    // for as long as the strike lasts, the second swaps the colour -- only for that strike's own
    // number (DamagedHostile / DamagedHostileCrit), never a damage-over-time tick (dot: a bleed, a
    // poison), a heal or a player's own damage. Every client paints every strike it shows, so in
    // multiplayer the others' hits wear their colours too. Nothing on a dedicated server (it draws
    // no numbers) and nothing while Colored Damage Types is loaded.
    public class DamageColorSystem : ModSystem
    {
        private static DamageClass striking;

        public override void Load()
        {
            DamageColors.Decide();

            if (Main.dedServ || !DamageColors.Active)
            {
                return;
            }

            On_NPC.StrikeNPC_HitInfo_bool_bool += RememberClass;
            On_CombatText.NewText_Rectangle_Color_int_bool_bool += PaintNumber;
        }

        public override void Unload()
        {
            striking = null;
        }

        private static int RememberClass(On_NPC.orig_StrikeNPC_HitInfo_bool_bool orig, NPC self, NPC.HitInfo hit, bool fromNet, bool noPlayerInteraction)
        {
            DamageClass outer = striking;
            striking = hit.DamageType;
            try { return orig(self, hit, fromNet, noPlayerInteraction); }
            finally { striking = outer; }
        }

        private static int PaintNumber(On_CombatText.orig_NewText_Rectangle_Color_int_bool_bool orig, Rectangle location, Color color, int amount, bool dramatic, bool dot)
        {
            if (striking != null && !dot && DamageColors.TryGet(striking, out Color hit, out Color crit))
            {
                if (color == CombatText.DamagedHostile)
                {
                    color = hit;
                }
                else if (color == CombatText.DamagedHostileCrit)
                {
                    color = crit;
                }
            }

            return orig(location, color, amount, dramatic, dot);
        }
    }
}
