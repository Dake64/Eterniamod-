using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.ResourceSets;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.UI
{
    // THE CURSED ENERGY WHERE THE MANA WAS (2026-09-30). The owner: "me gustaria que el primer nodo
    // del arbol de pasivas te desbloquie la energia maldita (tu mana cambia de color a un color
    // morado de corrupcion, y en vez de estrellas con gotas)". Once Dark Ritual turns a Mage's mana
    // into Cursed Energy (CursedMagePlayer.EnergyUnlocked), every piece of the vanilla mana display
    // is drawn from Content/UI/CursedEnergy instead, in all three styles:
    //
    //   Classic  the column of stars          -> purple drops
    //   Fancy    the star fills and panels    -> drop fills, gold panels with drop windows
    //   Bars     the fill, body and end piece -> a purple bar ending in a gold drop
    //
    // The textures (tools/gen_energy_hud.ps1) are the size of the ones they replace, so the game's
    // own placement -- origin, source rectangle, stacking, the partial star's scale and fade --
    // carries over untouched: only the texture is swapped. The life display is never touched.
    public class CursedEnergyOverlay : ModResourceOverlay
    {
        private const string FancyFolder = "Images/UI/PlayerResourceSets/FancyClassic/";
        private const string BarsFolder = "Images/UI/PlayerResourceSets/HorizontalBars/";
        private const string Folder = "ETERNIA/Content/UI/CursedEnergy/";

        // A vanilla mana texture -> the Cursed Energy's. Classic's star is TextureAssets.Mana.
        private static readonly (string Vanilla, string Ours)[] Swaps =
        {
            (FancyFolder + "Star_Fill", "DropFill"),
            (FancyFolder + "Star_A", "PanelTop"),
            (FancyFolder + "Star_B", "PanelMiddle"),
            (FancyFolder + "Star_C", "PanelBottom"),
            (FancyFolder + "Star_Single", "PanelSingle"),
            (BarsFolder + "MP_Fill", "BarFill"),
            (BarsFolder + "MP_Panel_Middle", "BarMiddle"),
            (BarsFolder + "MP_Panel_Right", "BarEnd"),
        };

        // Keyed by the asset's NAME: the repository hands every requester the same asset, but the
        // name is what it normalises, so a slash either way still finds it.
        private Dictionary<string, Asset<Texture2D>> byName;
        private Asset<Texture2D> classicDrop;

        // Whether the mana display being drawn right now is the Cursed Energy's: decided once per
        // display (not per star), and only ever for the mana, never the life.
        private bool drawingEnergy;

        public override void Unload()
        {
            byName = null;
            classicDrop = null;
        }

        public override bool PreDrawResourceDisplay(PlayerStatsSnapshot snapshot, IPlayerResourcesDisplaySet displaySet, bool drawingLife, ref Color textColor, out bool drawText)
        {
            drawText = true;
            drawingEnergy = !drawingLife && Main.LocalPlayer.GetModPlayer<CursedMagePlayer>().EnergyUnlocked;

            return true;
        }

        public override void PostDrawResourceDisplay(PlayerStatsSnapshot snapshot, IPlayerResourcesDisplaySet displaySet, bool drawingLife, Color textColor, bool drawText)
        {
            drawingEnergy = false;
        }

        public override bool PreDrawResource(ResourceOverlayDrawContext context)
        {
            if (!drawingEnergy)
            {
                return true;
            }

            Asset<Texture2D> ours = EnergyTextureFor(context.texture);

            if (ours == null)
            {
                return true;
            }

            context.texture = ours;
            context.Draw();

            return false;
        }

        private Asset<Texture2D> EnergyTextureFor(Asset<Texture2D> vanilla)
        {
            if (vanilla == null)
            {
                return null;
            }

            if (vanilla == TextureAssets.Mana)
            {
                return classicDrop ??= ModContent.Request<Texture2D>(Folder + "Drop");
            }

            if (byName == null)
            {
                byName = new Dictionary<string, Asset<Texture2D>>();

                foreach (var (path, name) in Swaps)
                {
                    byName[Main.Assets.Request<Texture2D>(path).Name] = ModContent.Request<Texture2D>(Folder + name);
                }
            }

            return byName.TryGetValue(vanilla.Name, out Asset<Texture2D> ours) ? ours : null;
        }
    }
}
