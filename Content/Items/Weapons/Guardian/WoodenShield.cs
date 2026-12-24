using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.Players;
using Eternia.Content.Projectiles.Guardian.Moves;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // Start-tier shield: a basic physical Defensive Aura. Any class can use it (shields are
    // not subclass-locked).
    //
    // Signature -- SPLINTERS: every third pulse that lands throws three wooden splinters at
    // the nearest foes within twice the aura's reach, each worth half a pulse. A start shield
    // that can reach a little past the hug.
    //
    // Gesture -- SHOVE (D-077): planks and a boss, and the oldest thing a shield does: a step forward
    // and a push that opens room.
    public class WoodenShield : ShieldWeapon
    {
        public override int AuraPulseInterval => 20;      // ~0.33s between pulses
        public override float AuraRadius => 130f;
        public override Color AuraColor => new Color(150, 110, 70);

        public override string SignatureName => "SPLINTERS";
        public override string SignatureText => "every third pulse that lands throws three splinters at foes just out of reach";

        public const int PulsesPerVolley = 3;
        public const int Splinters = 3;

        public override void SetDefaults()
        {
            Item.damage = 9;
            SetShieldDefaults(size: 36, knockback: 3f, value: Item.buyPrice(silver: 20), rarity: ItemRarityID.White);
        }

        public override void OnAuraPulseResolved(Player owner, int landed)
        {
            if (landed <= 0 || owner.GetModPlayer<ShieldPlayer>().PulsesLanded % PulsesPerVolley != 0)
            {
                return;
            }

            var foes = FoesInReach(owner, AuraRadius * 2f);
            int damage = PulseDamage(owner) / 2;

            for (int i = 0; i < Splinters && i < foes.Count; i++)
            {
                Throw(owner, ProjectileID.WoodenArrowFriendly, foes[i].Center, 11f, damage, 2f);
            }
        }

        // ---- its gesture ------------------------------------------------------------------------

        public override string GestureName => "SHOVE";
        public override string GestureText => $"step in behind the shield and push away whoever is in front, for {ShoveDamage:0.#}x damage";

        public const float ShoveDamage = 2f;
        public const int ShoveTicks = 20;
        public const float ShoveStep = 7f;
        public const float ShovePush = 9f;

        public override int GestureRest => 120;

        public override bool StartMove(Player player, ShieldMovePlayer state, Vector2 aim)
        {
            ShieldMove.Spawn<ShieldShove>(player, Item, aim, ShoveDamage, ShoveTicks);
            return true;
        }

        // (a splinter)
        public override string[] AuraMark => mark;

        private static readonly string[] mark =
        {
            "..#",
            ".##",
            "##.",
            "#..",
        };

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Wood, 25)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
