using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.Players;
using Eternia.Content.Projectiles.Guardian.Moves;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // First Hardmode shield (Hardmode ore). Aura inflicts Frostburn. Not subclass-locked.
    //
    // Signature -- RESONANCE: every pulse that lands in a row makes the next 5% harder, eight
    // times over (+40%); a pulse that lands on nothing breaks the streak (ShieldPlayer.
    // Resonance). The shield that rewards staying on the foe.
    //
    // Gesture -- CHORD (D-077): its top is cut like a tuning fork. Every blow it takes leaves it ringing,
    // and struck on the rim it sings it all at once, forward.
    public class MythrilBulwark : ShieldWeapon
    {
        public override int AuraPulseInterval => 16;
        public override float AuraRadius => 155f;
        public override Color AuraColor => new Color(120, 220, 170);

        public override string SignatureName => "RESONANCE";
        public override string SignatureText => $"every pulse that lands in a row makes the next {ResonancePerStack * 100:0}% harder ({ShieldPlayer.ResonanceMax} at most); one that misses breaks the streak";

        public const float ResonancePerStack = 0.05f;

        public override void SetDefaults()
        {
            Item.damage = 33;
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

        // ---- its gesture ------------------------------------------------------------------------

        public override string GestureName => "CHORD";
        public override string GestureText => $"each blow the raised shield takes leaves it ringing ({MostRings} at most); this lets it out ahead in one wave, {RingDamage:0.#}x damage for each, that throws foes back";

        public const int MostRings = 3;
        public const float RingDamage = 1.4f;
        public const int ChordTicks = 24;

        public override int GestureRest => 30;

        public override void OnBlowTaken(Player player, ShieldMovePlayer state, Player.HurtInfo info) => state.Store(this, MostRings);

        public override bool StartMove(Player player, ShieldMovePlayer state, Vector2 aim)
        {
            int rings = state.Spend(this);

            if (rings == 0)
            {
                return false;
            }

            ShieldMove.Spawn<ForkStrike>(player, Item, aim, RingDamage * rings, ChordTicks, rings, knockback: 4f + 2f * rings);
            return true;
        }

        // Its tines tremble as much as it rings.
        public override int HeldFrame(Player player) => player.GetModPlayer<ShieldMovePlayer>().Stored(this);

        // (a fork)
        public override string[] AuraMark => mark;

        private static readonly string[] mark =
        {
            "#...#",
            "#...#",
            "##.##",
            ".###.",
            "..#..",
            "..#..",
        };

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EmberShield>(1)
                .AddRecipeGroup("EterniaMythrilHalberd", 1)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
