using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Curses;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Early Hardmode. Cheap, and refunds energy on hit -- an easy introduction to the
    // two-resource game. SIN: the bolt leaps to two more foes, each leap at 60%; and (D-077, 2026-12-24) each hit turns
    // the wheel over your head to the next of the seven sins, and the right click commits the one on top
    // (Projectiles.Curses.SinWheel, SinDeed).
    public class GrimoireOfSin : CurseWeapon
    {
        public override int EnergyCost => 6;
        protected override int RefundOnHit => 3;
        public override int Signature => CurseSignatures.Sin;
        protected override bool HeldAsStaff => false; // a tome, held as drawn (D-060)
        protected override float SignatureParam => CurseSignatures.SinLeaps;

        // What the sins are worth: shares of the hit, life, Energy, and Pride's next bolt.
        public const float WrathShare = 3f;
        public const float EnvyShare = 1.2f;
        public const float LesserShare = 0.6f;
        public const float PrideShare = 3f;
        public const int GluttonHeal = 12;
        public const int GreedEnergy = 30;
        private const float Reach = 620f;

        // The next bolt is Pride's (its caster's own).
        private bool proud;

        protected override float SecondUsePace => 0.7f;

        private static SinWheel Wheel(Player player) => StaffSpell.Find<SinWheel>(player)?.ModProjectile as SinWheel;

        // (the eye on its cover is the colour of the sin on top)
        public override int HeldFrame(Player player) => Wheel(player)?.Sin ?? 0;

        protected override bool SecondUse(Player player) => Wheel(player)?.Ready ?? false;

        protected override bool Gesture(in StaffCast cast)
        {
            SinWheel wheel = Wheel(cast.Player);

            if (wheel == null && !cast.Right)
            {
                Curse<SinWheel>(cast, cast.Player.MountedCenter, Vector2.Zero);
            }

            if (cast.Right)
            {
                if (wheel != null)
                {
                    cast.Cast<SinDeed>(cast.Cursor(Reach), Vector2.Zero, 1f, 0f, wheel.Sin);
                    proud = wheel.Sin == SinWheel.Pride;
                    wheel.Projectile.ai[2] = 0f;
                    wheel.Projectile.netUpdate = true;
                }

                return true;
            }

            cast.Cast<CurseBolt>(cast.From, cast.Velocity, proud ? PrideShare : 1f, Signature, RefundOnHit, SignatureParam);
            proud = false;
            return true;
        }

        public override void SetDefaults()
        {
            SetCurseDefaults(51, 20, ItemRarityID.LightRed, 12f);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 50;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<InitiatesGrimoire>(1)
                .AddRecipeGroup("EterniaMythril", 10)
                .AddIngredient(ItemID.SoulofNight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
