using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles.Mage
{
    // THE SEALS (D-077, 2026-12-24): the elements of the Grimoire's last casts hang over its reader in the order they were
    // cast, four at most. The fifth cast spends them, and the ORDER decides what comes.
    //
    // ai[1]: the seals, a digit each in base five (the element plus one), the first cast first.
    public class GrimoireSeals : StaffSpell
    {
        public const int Four = 4;

        // What an order of four makes.
        public const int Colossus = 0;    // all the same
        public const int Collision = 1;   // two and two: A A B B
        public const int Mirror = 2;      // there and back: A B B A
        public const int Helix = 3;       // by turns: A B A B
        public const int Quarters = 4;    // the four, each once
        public const int Scatter = 5;     // any other

        public static readonly string[] Names = { "Colossus", "Collision", "Mirror", "Helix", "Quarters", "Scatter" };

        protected override int Lasts => 60;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        public static int CountOf(int code)
        {
            int count = 0;

            for (; code > 0; code /= 5)
            {
                count++;
            }

            return count;
        }

        // The element of a seal, the first cast being 0.
        public static int At(int code, int seal)
        {
            for (int i = CountOf(code) - 1; i > seal; i--)
            {
                code /= 5;
            }

            return code % 5 - 1;
        }

        public static int KindOf(int code)
        {
            int a = At(code, 0), b = At(code, 1), c = At(code, 2), d = At(code, 3);

            if (a == b && b == c && c == d)
            {
                return Colossus;
            }

            if (a == b && c == d)
            {
                return Collision;
            }

            if (a == d && b == c)
            {
                return Mirror;
            }

            if (a == c && b == d)
            {
                return Helix;
            }

            return a != b && a != c && a != d && b != c && b != d && c != d ? Quarters : Scatter;
        }

        public int Code => (int)State;

        // On its reader's client: one more, or none.
        public void Seal(int element)
        {
            State = Code * 5 + element + 1;
            Projectile.localAI[1] = 0f;
            Projectile.netUpdate = true;
        }

        public void Break()
        {
            State = 0f;
            Projectile.netUpdate = true;
        }

        protected override void Lives()
        {
            Projectile.Center = Owner.MountedCenter - new Vector2(0f, 52f);
            Projectile.localAI[1]++;

            if (Owner.active && !Owner.dead && Owner.HeldItem.ModItem is GrimoireOfFiveElements)
            {
                Projectile.timeLeft = 20;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            int count = CountOf(Code);
            float fade = Math.Min(1f, Projectile.timeLeft / 20f);

            for (int i = 0; i < Four && count > 0; i++)
            {
                Vector2 at = Projectile.Center + new Vector2((i - 1.5f) * 24f, -5f * (float)Math.Cos((i - 1.5f) * 0.6f) + (count == Four ? 2f * (float)Math.Sin(Age * 0.18f + i) : 0f));

                if (i < count)
                {
                    float pop = i == count - 1 ? Math.Max(0f, 1f - Projectile.localAI[1] / 8f) * 5f : 0f;
                    SpellArt.Sign(at, 11f + pop, At(Code, i), fade);
                }
                else
                {
                    SpellArt.Sign(at, 3f, -1, fade * 0.6f);
                }
            }

            return false;
        }
    }
}
