using Eternia.Content.Souls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.UI
{
    // THE MENU'S ICONS (2026-12-20). Owner, on the Soul page: "si puedes mejorarlas dimelas te
    // puedes apoyar con pixel art tambien para la ui". Every page of the hub was text and
    // rectangles; a row with an icon is read before its words.
    //
    // One sheet, EterniaIcons.png, drawn by tools/gen_ui_icons.js (never by hand, D-028): cells of
    // 24x24 (12x12 art pixels at 2x), eight a row. Icon is the sheet's order: a value's number is
    // its cell. Add an icon at the END of both lists (tests/UIIconSheetSourceSmokeTest.ps1).
    //
    // A ModSystem only so Unload can drop the texture: a static Asset kept across a mod reload
    // points at a disposed texture.
    public class EterniaIcons : ModSystem
    {
        public enum Icon
        {
            // the tabs
            Soul, Stats, Passives, Codex, Stable,
            // the four Souls
            Warrior, Mage, Ranger, Summoner,
            // the path: the bosses that open the subclass and deepen it
            WallOfFlesh, Plantera, MoonLord, Lock,
            // the stat rows
            Star, Crosshair, Bolt, Spear, Minion, Whip, ManaDrop, Heart, Shield, Helmet, Regen,
            ManaStar, Boot, Dash,
            // the affinities
            Blood, Fist, Yoyo, Flame, Chain, Elements, Skull, Infinity, Rune, Energy, Gun, Note,
            Fusion, Gear, Bone,

            // The Codex and the Stable (2026-12-20).
            Bag, Leaf, Hourglass, Crown,

            // What a passive node gives (2026-12-23).
            Stone, Reach,
        }

        public const int Cell = 24;
        private const int Columns = 8;

        private static Asset<Texture2D> sheet;

        private static Texture2D Sheet =>
            (sheet ??= ModContent.Request<Texture2D>("ETERNIA/Content/UI/EterniaIcons", AssetRequestMode.ImmediateLoad)).Value;

        public override void Unload()
        {
            sheet = null;
        }

        public static Rectangle Frame(Icon icon)
        {
            int i = (int)icon;
            return new Rectangle(i % Columns * Cell, i / Columns * Cell, Cell, Cell);
        }

        // Draws an icon with its top-left at `at`. Scale stays a whole number so the art pixels
        // stay square. `fade` below 1 sinks it toward the panel's colour: a row that is zero, an
        // affinity that is sealed, a tab that is not open.
        public static void Draw(SpriteBatch spriteBatch, Icon icon, Vector2 at, int scale = 1, float fade = 1f)
        {
            if (Main.dedServ)
            {
                return;
            }

            Color tint = fade >= 1f
                ? Color.White
                : Color.Lerp(new Color(70, 62, 96), Color.White, MathHelper.Clamp(fade, 0f, 1f));

            spriteBatch.Draw(
                Sheet,
                new Vector2((int)at.X, (int)at.Y),
                Frame(icon),
                tint,
                0f,
                Vector2.Zero,
                scale,
                SpriteEffects.None,
                0f);
        }

        // The same, centred on a point.
        public static void DrawCentered(SpriteBatch spriteBatch, Icon icon, Vector2 center, int scale = 1, float fade = 1f)
        {
            float half = Cell * scale / 2f;
            Draw(spriteBatch, icon, new Vector2(center.X - half, center.Y - half), scale, fade);
        }

        // Centred on a point, at any size, cut at the frame of the canvas it lies on (the Passive
        // Tree, whose zoom halves and doubles it).
        public static void DrawClipped(SpriteBatch spriteBatch, Icon icon, Vector2 center, float scale, float fade, Rectangle clip)
        {
            if (Main.dedServ)
            {
                return;
            }

            int size = (int)System.Math.Round(Cell * scale);

            EterniaUI.DrawClipped(
                spriteBatch,
                Sheet,
                new Rectangle((int)center.X - size / 2, (int)center.Y - size / 2, size, size),
                Frame(icon),
                Color.Lerp(new Color(70, 62, 96), Color.White, MathHelper.Clamp(fade, 0f, 1f)),
                clip);
        }

        // The icon of each Soul: its crest on the Soul page, the first node of the path.
        public static Icon OfSoul(SoulId soul) => soul switch
        {
            SoulId.Mage => Icon.Mage,
            SoulId.Ranger => Icon.Ranger,
            SoulId.Summoner => Icon.Summoner,
            _ => Icon.Warrior,
        };

        // The icon of an affinity (the names of SoulUI's AffinitiesOf).
        public static Icon OfAffinity(string affinity) => affinity switch
        {
            "Bleed" => Icon.Blood,
            "Combo" => Icon.Fist,
            "Defense" => Icon.Shield,
            "Precision" => Icon.Yoyo,
            "Rage" => Icon.Flame,
            "Control" => Icon.Chain,
            "Elemental" => Icon.Elements,
            "Curse" => Icon.Skull,
            "Infinity" => Icon.Infinity,
            "Arcane" => Icon.Rune,
            "Energy" => Icon.Energy,
            "Bow" => Icon.Ranger,
            "Gun" => Icon.Gun,
            "Music" => Icon.Note,
            "Beast" => Icon.Stable,
            "Fusion" => Icon.Fusion,
            "Tech" => Icon.Gear,
            "Shadow" => Icon.Bone,
            _ => Icon.Soul,
        };
    }
}
