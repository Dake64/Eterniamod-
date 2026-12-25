using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Curses;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Piercing bolts, medium cost. Each foe pierced refunds energy, so cutting through a
    // line makes the next cast effectively cheaper. VOID (D-077, 2026-12-24): it pierces three and drags them along
    // its way, and the right click opens a mouth of the void where you point, two at most: what goes into one
    // comes out of the other, turned on the nearest foe (Projectiles.Curses.VoidBolt, VoidMouth). (17 -> 20: it
    // sat at 0.71x the Space Gun, under its stage's other two.)
    public class VoidRod : CurseWeapon
    {
        public override int EnergyCost => 6;
        protected override int RefundOnHit => 2;
        public override int Signature => CurseSignatures.Void;

        // How long a mouth stays, how far one opens, and what a bolt is worth once it has come through (each can
        // go through one pair, once).
        public const int MouthTicks = 1200;
        public const float ThroughShare = 0.8f;
        public const float SeekReach = 460f;
        private const float Reach = 640f;

        protected override float SecondUsePace => 0.6f;

        // (the hole at its tip: whole, or one mouth out, or both)
        public override int HeldFrame(Player player) => StaffSpell.Count<VoidMouth>(player) switch { 0 => (int)(Main.GameUpdateCount / 8 % 4), 1 => 4, _ => 5 };

        protected override bool SecondUse(Player player) => true;

        protected override bool Gesture(in StaffCast cast)
        {
            if (!cast.Right)
            {
                Curse<VoidBolt>(cast, cast.Head(28f), cast.Velocity);
                return true;
            }

            Vector2 at = cast.Cursor(Reach);

            if (Collision.SolidCollision(at - new Vector2(10f, 14f), 20, 28))
            {
                return true;
            }

            // two at most: the older one shuts
            Projectile old = null;
            int open = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == cast.Player.whoAmI && p.ModProjectile is VoidMouth)
                {
                    open++;
                    old = old == null || p.timeLeft < old.timeLeft ? p : old;
                }
            }

            if (open >= 2)
            {
                old.Kill();
            }

            cast.Cast<VoidMouth>(at, Vector2.Zero);
            return true;
        }

        public override void SetDefaults()
        {
            SetCurseDefaults(20, 24, ItemRarityID.Blue, 12f);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 48;
            Item.height = 48;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaEvilBar", 8)
                .AddIngredient(ItemID.Cobweb, 15)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
