using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Summons a homing Doom Orb that hits harder the more Corruption you carry. The orb struck
    // every half second for five seconds, through anything: ten strikes a cast (2026-09-30). It
    // strikes three times now, 42 -> 32 each: Chlorophyte opens it after the mechanical bosses,
    // the Magical Harp's stage, not the Shadowbeam Staff's.
    public class DoomOrb : CurseWeapon
    {
        public override int EnergyCost => 12;
        public override int Signature => CurseSignatures.Doom;

        public override void SetDefaults()
        {
            SetCurseDefaults(32, 30, ItemRarityID.Yellow, 9f);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 56;
            Item.height = 56;
        }

        protected override void SpawnCurse(
            Player player,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int damage,
            float knockback)
        {
            Projectile.NewProjectile(
                source,
                position,
                velocity,
                ModContent.ProjectileType<Eternia.Content.Projectiles.CurseOrb>(),
                damage,
                knockback,
                player.whoAmI);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 12)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
