using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.Players;
using Eternia.Content.Projectiles.Guardian.Moves;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // Iron tier: a stronger physical aura. Not subclass-locked.
    //
    // Signature -- TEMPER: every pulse that lands hardens you: +1 defense while the shield
    // stays up, eight at most (ShieldPlayer.Temper). Lower the shield and it is gone.
    //
    // Gesture -- THROW (D-077): a round of tempered iron with an edge. It flies, goes from one foe to the
    // next and comes back to the arm; while it is out there is no aura -- reach, or the wall.
    public class IronShield : ShieldWeapon
    {
        public override int AuraPulseInterval => 20;
        public override float AuraRadius => 140f;
        public override Color AuraColor => new Color(170, 175, 185);

        public override string SignatureName => "TEMPER";
        public override string SignatureText => $"every pulse that lands adds 1 defense while the shield is up, {ShieldPlayer.TemperMax} at most";

        public override void SetDefaults()
        {
            Item.damage = 12;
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

        // ---- its gesture ------------------------------------------------------------------------

        public override string GestureName => "THROW";
        public override string GestureText => $"it flies, bounces between {ThrowFoes} foes for {ThrowDamage:0.#}x damage each and comes back to your arm; no aura until it does";

        public const float ThrowDamage = 1.5f;
        public const int ThrowFoes = 3;
        public const float ThrowSpeed = 17f;
        public const float ThrowRange = 440f;
        public const float BounceRange = 320f;
        public const int LongestThrow = 150;

        public override int GestureRest => 20;
        public override bool NeedsFeet => true;

        public override bool StartMove(Player player, ShieldMovePlayer state, Vector2 aim)
        {
            ShieldMove.Spawn<ShieldThrow>(player, Item, aim, ThrowDamage, LongestThrow);
            return true;
        }

        // The stud shows how far it is tempered: straw, bronze, purple, blue.
        public override int HeldFrame(Player player)
        {
            int temper = player.GetModPlayer<ShieldPlayer>().Temper;
            return temper >= ShieldPlayer.TemperMax ? 3 : temper * 3 / ShieldPlayer.TemperMax;
        }

        // (a stud)
        public override string[] AuraMark => mark;

        private static readonly string[] mark =
        {
            ".###.",
            "#+++#",
            "#+#+#",
            "#+++#",
            ".###.",
        };

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<WoodenShield>(1)
                .AddRecipeGroup("IronBar", 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
