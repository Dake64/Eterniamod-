using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // First Hardmode shield (Hardmode ore). Aura inflicts Frostburn. Not subclass-locked.
    //
    // Signature -- RESONANCE: every pulse that lands in a row makes the next 5% harder, eight
    // times over (+40%); a pulse that lands on nothing breaks the streak (ShieldPlayer.
    // Resonance). The shield that rewards staying on the foe.
    public class MythrilBulwark : ShieldWeapon
    {
        public override int AuraPulseInterval => 16;
        public override float AuraRadius => 129f;
        public override Color AuraColor => new Color(120, 220, 170);

        public override string SignatureName => "RESONANCE";
        public override string SignatureText => $"every pulse that lands in a row makes the next {ResonancePerStack * 100:0}% harder ({ShieldPlayer.ResonanceMax} at most); one that misses breaks the streak";

        public const float ResonancePerStack = 0.05f;

        public override void SetDefaults()
        {
            Item.damage = 60;
            SetShieldDefaults(size: 40, knockback: 3f, value: Item.sellPrice(gold: 4), rarity: ItemRarityID.LightRed);
        }

        public override float PulseDamageMult(Player owner) =>
            1f + owner.GetModPlayer<ShieldPlayer>().Resonance * ResonancePerStack;

        public override void OnAuraHit(Player owner, NPC target)
        {
            target.AddBuff(BuffID.Frostburn, 240);
        }

        public override void OnAuraPulseResolved(Player owner, int landed)
        {
            var shield = owner.GetModPlayer<ShieldPlayer>();

            shield.Resonance = landed > 0
                ? System.Math.Min(ShieldPlayer.ResonanceMax, shield.Resonance + 1)
                : 0;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaMythril", 14)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
