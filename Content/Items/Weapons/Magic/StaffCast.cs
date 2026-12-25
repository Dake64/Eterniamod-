using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Magic
{
    // ONE CAST OF A STAFF (D-077, 2026-12-24): who casts it, from where, how hard, in which element, and
    // whether an Elementalist's infusion awakens it. A staff that fights in its own way is handed one in
    // place of firing the arsenal's bolt (ElementalStaff.Gesture), and sends its own spells with it. It
    // lives on the caster's client alone, like Shoot.
    public readonly struct StaffCast
    {
        public readonly Player Player;
        public readonly IEntitySource Source;
        public readonly Vector2 From;
        public readonly Vector2 Velocity;
        public readonly int Damage;
        public readonly float Knockback;
        public readonly int Element;
        public readonly bool Awakened;

        public StaffCast(Player player, IEntitySource source, Vector2 from, Vector2 velocity, int damage, float knockback, int element = 0, bool awakened = false)
        {
            Player = player;
            Source = source;
            From = from;
            Velocity = velocity;
            Damage = damage;
            Knockback = knockback;
            Element = element;
            Awakened = awakened;
        }

        public Vector2 Aim => Velocity.SafeNormalize(Vector2.UnitX * Player.direction);

        public bool Right => Player.altFunctionUse == 2;

        // The staff's head, unless it is in a wall.
        public Vector2 Head(float reach = 36f)
        {
            Vector2 head = From + Aim * reach;
            return Collision.CanHit(From, 0, 0, head, 0, 0) ? head : From;
        }

        // Where the cursor is, no further off than this.
        public Vector2 Cursor(float reach)
        {
            Vector2 to = Main.MouseWorld - Player.MountedCenter;
            return Player.MountedCenter + (to.Length() > reach ? Vector2.Normalize(to) * reach : to);
        }

        // Sends a spell (Projectiles.Mage.StaffSpell): its element in ai[0], its own state in ai[1],
        // awakened in ai[2].
        public Projectile Send<T>(Vector2 at, Vector2 velocity, float share = 1f, float state = 0f) where T : ModProjectile
        {
            int made = Projectile.NewProjectile(Source, at, velocity, ModContent.ProjectileType<T>(), Math.Max(1, (int)(Damage * share + 0.5f)),
                Knockback, Player.whoAmI, Element, state, Awakened ? 1f : 0f);

            return made >= 0 && made < Main.maxProjectiles ? Main.projectile[made] : null;
        }

        // The same for a spell of pure mana (Projectiles.Infinity.InfinitySpell): what each of the three numbers
        // that travel with it means is the spell's own business.
        public Projectile Cast<T>(Vector2 at, Vector2 velocity, float share = 1f, float first = 0f, float state = 0f, float third = 0f) where T : ModProjectile
        {
            int made = Projectile.NewProjectile(Source, at, velocity, ModContent.ProjectileType<T>(), Math.Max(1, (int)(Damage * share + 0.5f)),
                Knockback, Player.whoAmI, first, state, third);

            return made >= 0 && made < Main.maxProjectiles ? Main.projectile[made] : null;
        }

        // The speed that takes a thrown thing from here to there in this many ticks, falling by gravity a tick.
        public static Vector2 Lob(Vector2 from, Vector2 to, float ticks, float gravity) =>
            new Vector2((to.X - from.X) / ticks, (to.Y - from.Y) / ticks - gravity * (ticks + 1f) / 2f);
    }
}
