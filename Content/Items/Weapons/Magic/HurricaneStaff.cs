using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;

using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Wind, Pirate Invasion drop -- not craftable. TORNADO: it stands while the staff is held, walks after the
    // cursor and drags them in, and bursts when let go (Mage.Tornado). The Wind affinity trims mana cost and
    // speeds projectiles further in Hardmode.
    public class HurricaneStaff : ElementalStaff
    {
        public override int Element => 2;

        public override int Signature => ElementalSignature.Squall;

        // THE TORNADO (D-077, 2026-12-24): it stands while the staff is held and walks the ground after the
        // cursor, dragging the lesser foes in; let go, it bursts and throws them out (Mage.Tornado).
        public const float Tall = 190f;
        public const float Wide = 150f;             // full grown, after this many uses
        public const float GrownAt = 5f;
        public const float Reach = 560f;
        public const float Speed = 7f;
        public const float Drags = 70f;             // from its edge

        // What the burst is worth: half the hit for a breath of wind, one and a half for a grown storm.
        public static float BurstShare(float grown) => 0.5f + grown;

        protected override string ElementLine => "it strikes everyone inside it";

        protected override bool Gesture(in StaffCast cast)
        {
            Vector2 at = cast.Player.Center + new Vector2(MathHelper.Clamp(Main.MouseWorld.X - cast.Player.Center.X, -Reach, Reach), 0f);
            cast.Send<Tornado>(Tornado.Foot(new Vector2(at.X, Main.MouseWorld.Y)), Vector2.Zero);
            return true;
        }

        public override void SetDefaults()
        {
            SetElementalDefaults(73, 20, 12, ItemRarityID.Yellow, 15f);
            Item.channel = true;
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 60;
            Item.height = 60;
        }

        // No recipe: dropped during the Pirate Invasion.
    }
}
