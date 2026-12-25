using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // A WASP OUT OF THE HIVE (D-077, 2026-12-24): it finds somebody, stings through the armour, and that is its life.
    public class HiveWasp : BowSpell
    {
        protected override int Lasts => 150;

        protected override int Size => 10;

        protected override int MostFoes => 1;

        // (out of the hive first: it does not sting the moment it is born)
        public override bool? CanDamage() => Age > 12 ? null : false;

        protected override void Lives()
        {
            NPC foe = Nearest(Projectile.Center, 380f);

            if (foe != null && Age > 8)
            {
                Vector2 to = foe.Center - Projectile.Center;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, to.SafeNormalize(Vector2.Zero) * 9f, 0.12f);
            }

            Projectile.velocity += new Vector2((float)Math.Sin(Age * 0.7f + Projectile.identity), (float)Math.Cos(Age * 0.9f + Projectile.identity * 2f)) * 0.35f;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.ArmorPenetration += JungleStinger.StingArmorPen;
            modifiers.Knockback *= 0.1f;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Poisoned, 240);
            Projectile.timeLeft = Math.Min(Projectile.timeLeft, 1);
        }

        public override void OnKill(int timeLeft) => ParticleBursts.Sparks(Projectile.Center, new Color(255, 220, 90), 3, 2f, 12);

        public override bool PreDraw(ref Color lightColor)
        {
            int look = Projectile.velocity.X < 0f ? -1 : 1;
            Vector2 at = Projectile.Center;
            bool up = Age / 2 % 2 == 0;
            ArtCells.Begin();

            // a body of three bands and a sting, a head, two wings that blur
            for (int i = -3; i <= 2; i++)
            {
                Color band = i == -3 ? new Color(40, 24, 24) : i % 2 == 0 ? new Color(255, 206, 58) : new Color(58, 34, 26);
                ArtCells.Dot(at + new Vector2(i * 2f * look, 0f), band);

                if (i > -3)
                {
                    ArtCells.Dot(at + new Vector2(i * 2f * look, 2f), i % 2 == 0 ? new Color(214, 146, 34) : new Color(40, 22, 22));
                }
            }

            ArtCells.Dot(at + new Vector2(6f * look, 0f), new Color(206, 60, 40));
            ArtCells.Dot(at + new Vector2(0f, up ? -4f : -2f), new Color(230, 240, 250));
            ArtCells.Dot(at + new Vector2(-2f * look, up ? -6f : -2f), new Color(230, 240, 250));
            ArtCells.Dot(at + new Vector2(2f * look, up ? -4f : -2f), new Color(200, 216, 236));
            ArtCells.End(LitAt(at, 0.35f), new Color(34, 18, 20));
            return false;
        }
    }
}
