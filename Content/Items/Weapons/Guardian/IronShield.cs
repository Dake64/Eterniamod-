using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // Iron tier: a stronger physical aura. Not subclass-locked.
    //
    // Signature -- TEMPER: every pulse that lands hardens you: +1 defense while the shield
    // stays up, eight at most (ShieldPlayer.Temper). Lower the shield and it is gone.
    public class IronShield : ShieldWeapon
    {
        public override int AuraPulseInterval => 20;
        public override float AuraRadius => 140f;
        public override Color AuraColor => new Color(170, 175, 185);

        public override string SignatureName => "TEMPER";
        public override string SignatureText => $"every pulse that lands adds 1 defense while the shield is up, {ShieldPlayer.TemperMax} at most";

        public override void SetDefaults()
        {
            Item.damage = 21;
            SetShieldDefaults(size: 36, knockback: 3f, value: Item.buyPrice(silver: 45), rarity: ItemRarityID.White);
        }

        public override void OnAuraPulseResolved(Player owner, int landed)
        {
            if (landed <= 0)
            {
                return;
            }

            var shield = owner.GetModPlayer<ShieldPlayer>();
            shield.Temper = System.Math.Min(ShieldPlayer.TemperMax, shield.Temper + 1);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("IronBar", 12)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
