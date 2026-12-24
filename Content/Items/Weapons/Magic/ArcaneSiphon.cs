using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles;

namespace Eternia.Content.Items.Weapons.Magic
{
    // THE INFINITY ARSENAL, 4/8 -- the first souls of hardmode. A staff that drinks what it
    // strikes. SIPHON: every hit hands back 4 mana -- and, to an Infinity Mage, 1 Overflow. Its
    // bolt passes through one foe to strike a second.
    public class ArcaneSiphon : InfinityWeapon
    {
        public override string Texture => "ETERNIA/Content/Items/Weapons/Magic/ArcaneSiphon";

        public override string SignatureName => "Siphon";
        public override string SignatureText => "every hit hands back 4 mana (Infinity Mage: and 1 Overflow); strikes two foes";

        protected override int Signature => ManaBolt.Siphon;

        public override void SetDefaults()
        {
            Item.damage = 49;
            SetInfinityDefaults(useTime: 20, mana: 16, rare: ItemRarityID.LightRed, shootSpeed: 12f, staff: true);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddIngredient(ItemID.CrystalShard, 12)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
