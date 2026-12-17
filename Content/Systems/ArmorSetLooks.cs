using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria.ModLoader;

using static Eternia.Content.Systems.ArmorSetLook;

namespace Eternia.Content.Systems
{
    // THE FULL-SET LOOK OF EVERY ARMOUR SET (owner, 2026-12-16: "las armaduras tiene efectos
    // visuales cuando tiene el set completo?" -- they had none -- then "si ... haz los efectos").
    //
    // One row per set, the single source: its three pieces, what it gives off, where from, how
    // often, its light and its colours (taken from its own drawing in tools/armor-sets/<set>.js).
    // Each set has a touch of its own and only that: a few particles, never a screen full, so a
    // subclass's power-up still stands out on top of it. The top of each ladder pulses an aura ring
    // instead of vanilla's afterimages or outlines, which the subclass powers already use as their
    // own sign (the Fighter's Gates, the Cursed Burst, the Overload, the Bastion...).
    //
    // It follows the LOOK, like vanilla: the three pieces as shown, vanity slots included.
    public class ArmorSetLooks : ModSystem
    {
        private static Color C(int r, int g, int b) => new Color(r, g, b);

        public static readonly ArmorSetLook[] All =
        {
            // ---- soul-metal, the ore's ladder ----
            new ArmorSetLook("Soulstone", "SoulstoneHelm", "SoulstoneChest", "SoulstoneGreaves", Fx.Motes, Spot.Chest, 9, 0.25f, false, null, C(90, 214, 244), C(222, 252, 255)),
            new ArmorSetLook("Animite", "AnimiteHelm", "AnimiteChest", "AnimiteGreaves", Fx.Glint, Spot.Body, 45, 0.06f, false, null, C(255, 250, 200)),
            new ArmorSetLook("Revenite", "ReveniteHelm", "ReveniteChest", "ReveniteGreaves", Fx.Motes, Spot.Chest, 10, 0.18f, false, null, C(255, 130, 110), C(196, 56, 56)),
            new ArmorSetLook("Wraithite", "WraithiteHelm", "WraithiteChest", "WraithiteGreaves", Fx.Wisps, Spot.Body, 12, 0.18f, false, null, C(240, 160, 172), C(255, 226, 232)),
            new ArmorSetLook("Nullsteel", "NullsteelHelm", "NullsteelChest", "NullsteelGreaves", Fx.Implode, Spot.Around, 6, 0.2f, false, null, C(176, 96, 255), C(228, 200, 255)),
            new ArmorSetLook("Aetherium", "AetheriumHelm", "AetheriumChest", "AetheriumGreaves", Fx.Snow, Spot.Head, 10, 0.3f, true, null, C(250, 252, 255), C(196, 214, 250)),

            // ---- Warrior: Steelbound, then the Swordsman, the Fighter and the Guardian ----
            new ArmorSetLook("Steelbound", "SteelboundHelm", "SteelboundChest", "SteelboundGreaves", Fx.Glint, Spot.Body, 50, 0f, false, null, C(216, 160, 48)),
            new ArmorSetLook("Hemocarnage", "HemocarnageHelm", "HemocarnageChest", "HemocarnageGreaves", Fx.Drips, Spot.Chest, 14, 0.12f, false, C(255, 96, 112), C(150, 16, 34), C(196, 30, 50)),
            new ArmorSetLook("Gorewrought", "GorewroughtHelm", "GorewroughtChest", "GorewroughtGreaves", Fx.Drips, Spot.Body, 16, 0f, false, null, C(110, 26, 52), C(150, 40, 70)),
            new ArmorSetLook("Carnifex", "CarnifexHood", "CarnifexPlate", "CarnifexGreaves", Fx.Embers, Spot.Body, 8, 0.2f, true, null, C(255, 32, 56), C(255, 190, 180)),
            new ArmorSetLook("Ironknuckle", "IronknuckleHelm", "IronknuckleChest", "IronknuckleGreaves", Fx.Embers, Spot.Chest, 14, 0f, false, null, C(255, 154, 48), C(255, 210, 140)),
            new ArmorSetLook("Ironchain", "IronchainHelm", "IronchainChest", "IronchainGreaves", Fx.Glint, Spot.Body, 40, 0f, false, null, C(255, 200, 190)),
            new ArmorSetLook("Titanfist", "TitanfistHelm", "TitanfistChest", "TitanfistGreaves", Fx.Embers, Spot.Crown, 5, 0.25f, true, null, C(255, 208, 96), C(255, 240, 170)),
            new ArmorSetLook("Wardplate", "WardplateHelm", "WardplateChest", "WardplateGreaves", Fx.Glint, Spot.Body, 40, 0f, false, null, C(232, 208, 112)),
            new ArmorSetLook("AegisBulwark", "AegisBulwarkHelm", "AegisBulwarkChest", "AegisBulwarkGreaves", Fx.Motes, Spot.Body, 10, 0.2f, false, null, C(140, 228, 250), C(235, 252, 255)),
            new ArmorSetLook("Rampart", "RampartHelm", "RampartChest", "RampartGreaves", Fx.Snow, Spot.Head, 8, 0.2f, true, null, C(150, 200, 255), C(232, 244, 255)),

            // ---- Mage: Emberweave, then the Infinity, Elementalist and Cursed ladders, the Lich ----
            new ArmorSetLook("Emberweave", "EmberweaveHood", "EmberweaveRobe", "EmberweaveLeggings", Fx.Embers, Spot.Body, 7, 0.25f, false, null, C(255, 130, 40), C(255, 208, 96)),
            new ArmorSetLook("Manaweave", "ManaweaveHat", "ManaweaveRobe", "ManaweaveLeggings", Fx.Glint, Spot.Around, 18, 0.12f, false, null, C(255, 208, 112), C(255, 244, 190)),
            new ArmorSetLook("Everflow", "EverflowCrown", "EverflowRobe", "EverflowLeggings", Fx.Bubbles, Spot.Body, 9, 0.2f, false, null, C(168, 240, 255), C(110, 200, 230)),
            new ArmorSetLook("Boundless", "BoundlessCrown", "BoundlessRobe", "BoundlessLeggings", Fx.Glint, Spot.Around, 8, 0.3f, true, null, C(255, 255, 255), C(200, 212, 255)),
            new ArmorSetLook("Attuner", "AttunerWrap", "AttunerMantle", "AttunerLeggings", Fx.Motes, Spot.Body, 14, 0.15f, false, null, C(58, 192, 232), C(200, 240, 255)),
            new ArmorSetLook("Prismatic", "PrismaticHood", "PrismaticRobe", "PrismaticLeggings", Fx.Motes, Spot.Body, 7, 0.15f, false, C(224, 200, 240), C(224, 96, 192), C(255, 110, 110), C(255, 220, 110), C(130, 240, 160), C(110, 170, 255)),
            // the four elements of ElementalAttunement.ColorOf: fire, water, wind, earth
            new ArmorSetLook("Quintessence", "QuintessenceCrown", "QuintessenceRobe", "QuintessenceLeggings", Fx.Orbit, Spot.Head, 1, 0.25f, true, C(244, 240, 255), C(255, 110, 50), C(70, 150, 255), C(150, 240, 170), C(210, 160, 100)),
            new ArmorSetLook("Ritualist", "RitualistHood", "RitualistRobe", "RitualistLeggings", Fx.Smoke, Spot.Feet, 10, 0.12f, false, C(176, 112, 240), C(60, 40, 80)),
            new ArmorSetLook("Hexbinder", "HexbinderHat", "HexbinderRobe", "HexbinderLeggings", Fx.Spores, Spot.Body, 10, 0.15f, false, null, C(208, 96, 240), C(244, 196, 255)),
            new ArmorSetLook("Blightweave", "BlightweaveHood", "BlightweaveRobe", "BlightweaveLeggings", Fx.Spores, Spot.Body, 8, 0.15f, false, null, C(200, 255, 96), C(236, 255, 190)),
            new ArmorSetLook("Ruinsworn", "RuinswornHood", "RuinswornRobe", "RuinswornLeggings", Fx.Smoke, Spot.Body, 7, 0.18f, true, C(176, 96, 255), C(70, 20, 40)),
            new ArmorSetLook("LichRegalia", "LichRegaliaHood", "LichRegaliaRobe", "LichRegaliaLeggings", Fx.Wisps, Spot.Body, 8, 0.25f, true, null, C(60, 232, 208), C(180, 255, 240)),

            // ---- Ranger: the Hunter's Garb, then the Archer, Gunslinger and Energy Gunner ----
            new ArmorSetLook("HuntersGarb", "HuntersGarbHood", "HuntersGarbChest", "HuntersGarbLeggings", Fx.Leaves, Spot.Head, 40, 0f, false, null, C(138, 154, 72), C(196, 210, 124)),
            new ArmorSetLook("Stalker", "StalkerCap", "StalkerJerkin", "StalkerLeggings", Fx.Smoke, Spot.Feet, 16, 0f, false, null, C(90, 90, 100)),
            new ArmorSetLook("HawkeyeGarb", "HawkeyeGarbHood", "HawkeyeGarbChest", "HawkeyeGarbLeggings", Fx.Leaves, Spot.Head, 32, 0f, false, null, C(90, 150, 100), C(232, 192, 64)),
            new ArmorSetLook("Sunhawk", "SunhawkHelm", "SunhawkCuirass", "SunhawkGreaves", Fx.Embers, Spot.Body, 9, 0.22f, true, null, C(255, 176, 64), C(255, 244, 180)),
            new ArmorSetLook("Duelist", "DuelistTricorne", "DuelistCoat", "DuelistBoots", Fx.Glint, Spot.Body, 35, 0f, false, null, C(244, 244, 250)),
            new ArmorSetLook("GunslingerRig", "GunslingerRigHelm", "GunslingerRigChest", "GunslingerRigGreaves", Fx.Smoke, Spot.Chest, 22, 0f, false, null, C(150, 140, 130)),
            new ArmorSetLook("Marshal", "MarshalHat", "MarshalDuster", "MarshalSpurs", Fx.Glint, Spot.Chest, 30, 0f, true, null, C(255, 208, 80), C(255, 250, 220)),
            new ArmorSetLook("ReactorSuit", "ReactorSuitHelm", "ReactorSuitChest", "ReactorSuitGreaves", Fx.Motes, Spot.Body, 8, 0.25f, false, null, C(80, 255, 200), C(204, 255, 238)),
            new ArmorSetLook("Coilwright", "CoilwrightGoggles", "CoilwrightHarness", "CoilwrightBoots", Fx.Arc, Spot.Body, 30, 0.15f, false, null, C(72, 216, 240), C(204, 248, 255)),
            new ArmorSetLook("FusionExo", "FusionExoHelm", "FusionExoPlate", "FusionExoGreaves", Fx.Sparks, Spot.Chest, 18, 0.22f, true, null, C(255, 112, 48), C(255, 192, 124)),

            // ---- Summoner: the Packmaster, then the Beast Tamer, Advanced and Tech Summoners ----
            new ArmorSetLook("Packmaster", "PackmasterHood", "PackmasterChest", "PackmasterLeggings", Fx.Kick, Spot.Feet, 4, 0f, false, null, C(170, 150, 110)),
            new ArmorSetLook("Wildstalker", "WildstalkerHood", "WildstalkerCoat", "WildstalkerBoots", Fx.Leaves, Spot.Head, 36, 0.06f, false, C(255, 130, 96), C(90, 110, 60), C(140, 150, 90)),
            new ArmorSetLook("Alphahide", "AlphahideHood", "AlphahideChest", "AlphahideGreaves", Fx.Motes, Spot.Chest, 18, 0.12f, false, null, C(232, 176, 64), C(255, 224, 140)),
            new ArmorSetLook("Primeval", "PrimevalSkull", "PrimevalPlate", "PrimevalGreaves", Fx.Spores, Spot.Body, 8, 0.2f, true, null, C(96, 240, 176), C(180, 255, 220)),
            new ArmorSetLook("Herald", "HeraldCap", "HeraldMantle", "HeraldBoots", Fx.Glint, Spot.Body, 38, 0f, false, null, C(240, 208, 96)),
            new ArmorSetLook("LegionRegalia", "LegionRegaliaHood", "LegionRegaliaChest", "LegionRegaliaLeggings", Fx.Halo, Spot.Head, 50, 0.2f, false, null, C(255, 236, 150)),
            new ArmorSetLook("Ascendant", "AscendantCrown", "AscendantRobe", "AscendantLeggings", Fx.Rays, Spot.Crown, 10, 0.3f, true, null, C(255, 232, 144), C(255, 250, 220)),
            new ArmorSetLook("Salvager", "SalvagerMask", "SalvagerRig", "SalvagerBoots", Fx.Sparks, Spot.Head, 26, 0.15f, false, null, C(88, 208, 255), C(210, 244, 255)),
            new ArmorSetLook("Exoframe", "ExoframeHelm", "ExoframeChest", "ExoframeGreaves", Fx.Motes, Spot.Body, 10, 0.2f, false, null, C(160, 255, 96), C(100, 200, 60)),
            new ArmorSetLook("Dreadnought", "DreadnoughtHelm", "DreadnoughtChassis", "DreadnoughtGreaves", Fx.Exhaust, Spot.Back, 14, 0.15f, true, C(255, 74, 58), C(50, 50, 60)),
        };

        private static readonly Dictionary<(int, int, int), ArmorSetLook> bySlots = new Dictionary<(int, int, int), ArmorSetLook>();
        private static readonly Dictionary<string, ArmorSetLook> byName = new Dictionary<string, ArmorSetLook>();

        // The equip slots exist once every item is loaded.
        public override void PostSetupContent()
        {
            foreach (ArmorSetLook look in All)
            {
                int head = EquipLoader.GetEquipSlot(Mod, look.Helm, EquipType.Head);
                int body = EquipLoader.GetEquipSlot(Mod, look.Chest, EquipType.Body);
                int legs = EquipLoader.GetEquipSlot(Mod, look.Greaves, EquipType.Legs);

                if (head < 0 || body < 0 || legs < 0)
                {
                    Mod.Logger.Warn($"ArmorSetLooks: {look.Name} names a piece that is not loaded ({look.Helm}, {look.Chest}, {look.Greaves}).");
                    continue;
                }

                bySlots[(head, body, legs)] = look;
                byName[look.Name] = look;
            }
        }

        public override void Unload()
        {
            bySlots.Clear();
            byName.Clear();
        }

        public static ArmorSetLook Find(int head, int body, int legs) =>
            bySlots.TryGetValue((head, body, legs), out ArmorSetLook look) ? look : null;

        public static ArmorSetLook Named(string name) =>
            name != null && byName.TryGetValue(name, out ArmorSetLook look) ? look : null;
    }
}
