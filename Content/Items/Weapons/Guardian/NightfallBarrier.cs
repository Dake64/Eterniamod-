using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // Hardmode event tier (Solar Eclipse -> Broken Hero Sword). Aura coats foes in Ichor
    // (lowers their defense). Not subclass-locked. Also a bonus drop from Mothron.
    //
    // Signature -- ECLIPSE: at night the aura reaches a quarter further and every pulse hits
    // a fifth harder. The shield that fights best in the dark.
    public class NightfallBarrier : ShieldWeapon
    {
        public override int AuraPulseInterval => 15;
        public override float AuraRadius => 138f;
        public override Color AuraColor => new Color(120, 90, 200);

        public override string SignatureName => "ECLIPSE";
        public override string SignatureText => "Ichor; at night the aura reaches 25% further and hits 20% harder";

        public const float NightRadiusMult = 1.25f;
        public const float NightDamageMult = 1.2f;

        public override void SetDefaults()
        {
            Item.damage = 88;
            SetShieldDefaults(size: 42, knockback: 3.5f, value: Item.sellPrice(gold: 8), rarity: ItemRarityID.Yellow);
        }

        public override float AuraRadiusMult(Player owner) => Main.dayTime ? 1f : NightRadiusMult;
        public override float PulseDamageMult(Player owner) => Main.dayTime ? 1f : NightDamageMult;

        public override void OnAuraHit(Player owner, NPC target)
        {
            target.AddBuff(BuffID.Ichor, 300);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.BrokenHeroSword, 1)
                .AddIngredient(ItemID.HallowedBar, 12)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
