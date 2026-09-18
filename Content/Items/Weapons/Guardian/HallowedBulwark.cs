using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // Hardmode biome tier (Hallow, post-mech). Aura inflicts Cursed Inferno. Not
    // subclass-locked. Also a bonus drop from the mechanical bosses (ShieldDropsGlobalNPC).
    //
    // Signature -- RADIANCE: every pulse that lands fires a star at the FARTHEST foe within
    // twice the aura's reach, worth a pulse -- the shield that answers what keeps its distance.
    public class HallowedBulwark : ShieldWeapon
    {
        public override int AuraPulseInterval => 16;
        public override float AuraRadius => 162f;
        public override Color AuraColor => new Color(255, 200, 240);

        public override string SignatureName => "RADIANCE";
        public override string SignatureText => "Cursed Inferno; every pulse that lands fires a star at the farthest foe within twice the reach";

        public override void SetDefaults()
        {
            Item.damage = 41;
            SetShieldDefaults(size: 40, knockback: 3f, value: Item.sellPrice(gold: 6), rarity: ItemRarityID.Lime);
        }

        public override void OnAuraHit(Player owner, NPC target)
        {
            target.AddBuff(BuffID.CursedInferno, 240);
        }

        public override void OnAuraPulseResolved(Player owner, int landed)
        {
            if (landed <= 0)
            {
                return;
            }

            var foes = FoesInReach(owner, AuraRadius * 2f);

            if (foes.Count == 0)
            {
                return;
            }

            // Nearest first, so the last is the farthest.
            Throw(owner, ProjectileID.HallowStar, foes[foes.Count - 1].Center, 14f, PulseDamage(owner), 4f);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HallowedBar, 14)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
