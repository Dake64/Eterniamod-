using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // Underworld tier: the aura sets the enemies it touches On Fire! Not subclass-locked.
    //
    // Signature -- ERUPTION: every fourth pulse that lands hurls five embers up and out of the
    // shield, which fall burning around you -- the aura reaching past its own edge.
    public class EmberShield : ShieldWeapon
    {
        public override int AuraPulseInterval => 16;
        public override float AuraRadius => 169f;
        public override Color AuraColor => new Color(255, 140, 60);

        public override string SignatureName => "ERUPTION";
        public override string SignatureText => "sets foes On Fire; every fourth pulse that lands hurls five embers that fall burning around you";

        public const int PulsesPerEruption = 4;
        public const int Embers = 5;

        public override void SetDefaults()
        {
            Item.damage = 20;
            SetShieldDefaults(size: 38, knockback: 3f, value: Item.buyPrice(gold: 1, silver: 50), rarity: ItemRarityID.Orange);
        }

        public override void OnAuraHit(Player owner, NPC target)
        {
            target.AddBuff(BuffID.OnFire, 180); // 3s
        }

        public override void OnAuraPulseResolved(Player owner, int landed)
        {
            if (landed <= 0 || owner.GetModPlayer<ShieldPlayer>().PulsesLanded % PulsesPerEruption != 0)
            {
                return;
            }

            int damage = PulseDamage(owner) / 2;

            for (int i = 0; i < Embers; i++)
            {
                // Up and out, a fan across the shield's front and back.
                float angle = MathHelper.Lerp(-2.6f, -0.5f, i / (float)(Embers - 1));
                Vector2 velocity = angle.ToRotationVector2() * Main.rand.NextFloat(6f, 9f);

                Throw(owner, ProjectileID.BallofFire, owner.Center + velocity, velocity.Length(), damage, 3f);
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HellstoneBar, 12)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
