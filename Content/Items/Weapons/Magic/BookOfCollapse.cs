using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Very high damage, and a big power spike once Corruption passes 150 -- it rewards
    // wearing a load that rides the edge of the Cursed Collapse. COLLAPSE (D-077, 2026-12-23): it is a
    // book, and it closes: two giant pages rise at the sides of the foe nearest the cursor and clap
    // shut on it (Projectiles.CollapsePages); the foes around are struck and pulled in. One blow a
    // cast, as before, for the same Energy: what changed is that nothing flies.
    public class BookOfCollapse : CurseWeapon
    {
        public override int EnergyCost => 14;
        public override int Signature => CurseSignatures.Collapse;
        protected override bool HeldAsStaff => false; // a tome, held as drawn (D-060)

        // How far from the cursor a foe is found, and how far from the reader the pages open.
        private const float Search = 200f;
        private const float Reach = 800f;

        protected override void SpawnCurse(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int damage, float knockback)
        {
            Vector2 aim = Main.MouseWorld - player.MountedCenter;

            if (aim.Length() > Reach)
            {
                aim = Vector2.Normalize(aim) * Reach;
            }

            Vector2 at = player.MountedCenter + aim;
            NPC foe = null;
            float best = Search * Search;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.CanBeChasedBy())
                {
                    continue;
                }

                // from the edge of a big foe, not its middle
                float distance = Vector2.DistanceSquared(Vector2.Clamp(at, npc.TopLeft, npc.BottomRight), at);

                if (distance < best && Collision.CanHitLine(player.MountedCenter, 1, 1, npc.position, npc.width, npc.height))
                {
                    best = distance;
                    foe = npc;
                }
            }

            FireBolt(player, source, foe?.Center ?? at, Vector2.Zero, damage, knockback, foe == null ? 0f : foe.whoAmI + 1f);
        }

        protected override float CorruptionDamageMultiplier(int corruption) =>
            corruption > 150 ? 1.5f : 1f;

        public override void SetDefaults()
        {
            SetCurseDefaults(80, 24, ItemRarityID.Yellow);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 52;
            Item.height = 44;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<TomeOfTheAbyss>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 10)
                .AddIngredient(ItemID.SoulofFright, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
