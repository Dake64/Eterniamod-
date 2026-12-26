using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.Players;
using Eternia.Content.Projectiles.Guardian.Moves;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // Underworld tier: the aura sets the enemies it touches On Fire! Not subclass-locked.
    //
    // Signature -- ERUPTION: every fourth pulse that lands hurls five embers up and out of the
    // shield, which fall burning around you -- the aura reaching past its own edge.
    //
    // Gesture -- SLAM (D-077): a furnace door. Every blow it takes stokes it, and driven into the ground
    // it lets the fire out: a ring as wide as what it has been through.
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
            SetShieldDefaults(size: 40, knockback: 3f, value: Item.buyPrice(gold: 1, silver: 50), rarity: ItemRarityID.Orange);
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

        // ---- its gesture ------------------------------------------------------------------------

        public override string GestureName => "SLAM";
        public override string GestureText => $"drive it into the ground: a ring of fire for {SlamDamage:0.#}x damage; each blow the raised shield took ({MostBlows} at most) widens it and adds {PerBlow:0.#}x";

        public const float SlamDamage = 1.6f;
        public const float PerBlow = 1f;
        public const int MostBlows = 3;
        public const float SlamRadius = 104f;
        public const float RadiusPerBlow = 44f;
        public const int SlamTicks = 30;

        public override int GestureRest => 120;

        public override void OnBlowTaken(Player player, ShieldMovePlayer state, Player.HurtInfo info) => state.Store(this, MostBlows);

        public override bool StartMove(Player player, ShieldMovePlayer state, Vector2 aim)
        {
            int blows = state.Spend(this);
            ShieldMove.Spawn<ShieldSlam>(player, Item, aim, SlamDamage + PerBlow * blows, SlamTicks, blows);
            return true;
        }

        // The grate glows with what it holds.
        public override int HeldFrame(Player player) => player.GetModPlayer<ShieldMovePlayer>().Stored(this);

        // (a flame)
        public override string[] AuraMark => mark;

        private static readonly string[] mark =
        {
            "..#..",
            "..##.",
            ".###.",
            "##+##",
            "#+++#",
            ".###.",
        };

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<IronShield>(1)
                .AddIngredient(ItemID.HellstoneBar, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
