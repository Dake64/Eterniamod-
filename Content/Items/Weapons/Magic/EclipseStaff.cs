using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Magic
{
    // A rapid, low-cost stream (a "continuous beam" approximated as fast auto-fire) that
    // drains Cursed Energy gradually while you hold it. Teaches sustained management.
    // ECLIPSE: every sixth bolt is a black sun, twice the size and the blow (8 every 8 ticks ->
    // 7 every 9: the suns count in MagicDps, and it already sat at the Space Gun's 1.0x).
    public class EclipseStaff : CurseWeapon
    {
        public override int EnergyCost => 2;
        public override int Signature => CurseSignatures.Eclipse;

        public override void SetDefaults()
        {
            SetCurseDefaults(7, 9, ItemRarityID.Green, 14f);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 48;
            Item.height = 48;
        }

        // The sixth bolt of the stream is the black sun (the count lives on the caster).
        protected override void SpawnCurse(
            Player player,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int damage,
            float knockback)
        {
            var cursed = player.GetModPlayer<CursedMagePlayer>();
            bool sun = ++cursed.EclipseCasts % CurseSignatures.EclipseEvery == 0;

            FireBolt(player, source, position, velocity, sun ? (int)(damage * CurseSignatures.EclipseMult) : damage, knockback, sun ? 1f : 0f);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaEvilBar", 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
