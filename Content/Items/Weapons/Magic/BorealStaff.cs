using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Water, frozen: Ice's until Ice became Water (2026-10-01). Obtention: Ice-biome chests (see
    // ElementalChestLoot) -- not craftable. LANCES: they hang behind you while you hold, and fly when you let
    // go (Mage.FrostLance); each soaks, chills and slows, and breaks into two shards that fly on.
    public class BorealStaff : ElementalStaff
    {
        public override int Element => 1;

        // Awakened (the Elementalist's infusion): each lance breaks into four icicles.
        public override int Signature => ElementalSignature.Shards;

        // THE FAN OF LANCES (D-077, 2026-12-24): while the button is down each cast hangs a lance of ice behind
        // you; let go, and they all fly at the cursor (Mage.FrostLance). A volley strikes harder by this much
        // for every lance past the first.
        public const int MostLances = 6;
        public const float LanceBonus = 0.05f;
        public const float LanceSpeed = 17f;

        public static float VolleyShare(int lances) => 1f + LanceBonus * (Math.Clamp(lances, 1, MostLances) - 1);

        protected override bool Gesture(in StaffCast cast)
        {
            // the first empty place; with none, the oldest goes and leaves its own
            int type = ModContent.ProjectileType<FrostLance>(), taken = 0;
            Projectile oldest = null;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == cast.Player.whoAmI && p.type == type && p.ai[1] >= 0f)
                {
                    taken |= 1 << (int)p.ai[1];
                    oldest = oldest == null || p.timeLeft < oldest.timeLeft ? p : oldest;
                }
            }

            int place = 0;

            while (place < MostLances && (taken & 1 << place) != 0)
            {
                place++;
            }

            if (place == MostLances && oldest?.ModProjectile is FrostLance gone)
            {
                place = (int)oldest.ai[1];
                gone.Fly();
            }

            cast.Send<FrostLance>(cast.Player.MountedCenter, Vector2.Zero, 1f, place);
            return true;
        }

        public override void SetDefaults()
        {
            SetElementalDefaults(21, 26, 6, ItemRarityID.Blue);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 48;
            Item.height = 48;
        }

        // No recipe: found in Ice-biome chests.
    }
}
