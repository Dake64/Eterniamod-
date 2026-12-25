using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Nebula Pillar drop -- not craftable. Your element (Element = -1), or each of the four in turn for
    // anyone else. THE COMET (D-077, 2026-12-24): held, a circle opens in the sky over the cursor, ring by ring
    // (Mage.CataclysmCircle); let go, a comet comes through it (Mage.CataclysmComet), worth the casts it took
    // and more, and its caster has to rest for as long as it was great. 190 damage since 2026-10-01.
    public class CataclysmStaff : ElementalStaff
    {
        public override int Element => -1;

        public override int Signature => ElementalSignature.Attuned;

        public const float FullUses = 7.5f;          // two seconds and a half, at the staff's own pace
        public const float RestShare = 0.3f;         // of the time it was held
        public const float Reach = 760f;
        public const float AwakenedHaste = 1.4f;     // the circle opens this much sooner...
        public const float AwakenedShare = 0.3f;     // ...and two lesser comets fall beside the first

        // What a comet is worth, in hits, for the casts it took; and how wide it bursts.
        public static float ShareOf(float uses) => System.Math.Max(1f, uses * (1.3f + 0.1f * uses / FullUses));

        public static float RadiusOf(float grown) => 60f + 150f * grown;

        protected override int CastType => ModContent.ProjectileType<CataclysmCircle>();

        // (the star in its crook swells with the circle in the sky)
        public override int HeldFrame(Player player) => (int)(((StaffSpell.Find<CataclysmCircle>(player)?.ModProjectile as CataclysmCircle)?.Grown ?? 0f) * 3f + 0.001f);

        protected override bool Gesture(in StaffCast cast)
        {
            cast.Send<CataclysmCircle>(cast.Cursor(Reach), Vector2.Zero);
            return true;
        }

        public override void SetDefaults()
        {
            SetElementalDefaults(190, 20, 14, ItemRarityID.Red);
            Item.channel = true;
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 64;
            Item.height = 64;
        }

        // No recipe: dropped by the Nebula Pillar.
    }
}
