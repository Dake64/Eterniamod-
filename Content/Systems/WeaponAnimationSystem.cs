using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Systems
{
    // D-060: every weapon has its own design, and it moves -- a drop of blood falls, a glint climbs
    // the blade, a rune smoulders. The art is a vertical strip of frames drawn by the tools/gen_*.ps1
    // scripts; this table registers each strip the way ExampleMod's soul does
    // (Main.RegisterItemAnimation + ItemID.Sets.AnimatesAsSoul). Checked in tModLoader.dll 1.4.4.9:
    // the held item (PlayerDrawLayers.DrawPlayer_27_HeldItem -> Player.GetItemDrawFrame), the
    // inventory slot (ItemSlot.DrawItemIcon) and the item on the ground (Main.DrawItem_GetBasics,
    // with AnimatesAsSoul) all draw Main.itemAnimations' current frame; so do the mod's own draws
    // (HeldItemOnBackLayer, EterniaAffixGlobalItem, BossLogUI).
    //
    // WeaponAnimationSourceSmokeTest keeps this table and the PNGs in step: every listed PNG is
    // exactly Frames frames tall, and every weapon strip is listed.
    public class WeaponAnimationSystem : ModSystem
    {
        // Item class name, frames in its strip, ticks each frame shows.
        public static readonly (string Name, int Frames, int Ticks)[] Animated =
        {
            // tools/gen_swords.ps1
            ("TrainingBlade", 4, 10),        // the tassel swings
            ("SerratedIronBlade", 4, 8),     // a drop of blood falls off the last tooth
            ("SilverlightRapier", 4, 6),     // a glint climbs to a star at the point
            ("HuntersWarblade", 4, 10),      // the claw charm swings
            ("CorruptorsRipper", 4, 8),      // cursed vein pulses, the eye blinks, the tip burns
            ("DreadReaver", 4, 9),           // the inner edge breathes crimson
            ("Thornrender", 4, 8),           // sap gathers on a thorn and falls
            ("BonewardenSabre", 4, 9),       // the blood rune smoulders, the skull's eyes kindle
            ("ReveniteCleaver", 4, 10),      // the ore nuggets wake in turn
            ("MoltenGutripper", 4, 7),       // lava runs the cracks, a drop falls
            ("BloodletterBlade", 4, 6),      // blood runs the temper line
            ("QuicksilverFang", 4, 7),       // a ripple runs the liquid edge, a bead drips
            ("SanguineCleaver", 4, 9),       // the vial at the guard fills (the charge)
            ("HallowedBloodletter", 4, 8),   // the facets' colours climb the blade
            ("NullsteelReaver", 4, 9),       // the broken pieces float, the void burns between them
            ("ChlorophyteHemoblade", 4, 9),  // the red veins beat
            ("TitansGutcleaver", 4, 10),     // a rune on each plate wakes, then all: the quake
            ("CrimsonRequiem", 4, 7),        // crimson light flows, the ring's runes turn
            ("Exsanguinator", 4, 9),         // the barrel fills with blood
            ("SoulforgedSabre", 4, 8),       // the caged Soul pulses, the chain swings
            ("SoulforgedGreatsaber", 4, 8),  // a glint runs the gold seams
        };

        public override void PostSetupContent()
        {
            foreach ((string name, int frames, int ticks) in Animated)
            {
                if (!Mod.TryFind(name, out ModItem item))
                {
                    Mod.Logger.Warn($"WeaponAnimationSystem: no item named {name}; its animation is not registered.");
                    continue;
                }

                Main.RegisterItemAnimation(item.Type, new DrawAnimationVertical(ticks, frames));
                ItemID.Sets.AnimatesAsSoul[item.Type] = true;
            }
        }
    }
}
