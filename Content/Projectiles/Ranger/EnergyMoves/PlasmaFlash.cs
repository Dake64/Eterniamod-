using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;

namespace Eternia.Content.Projectiles.Ranger.EnergyMoves
{
    // THE PLASMA SHOTGUN'S FLASH (D-077, 2026-12-25): it is so hot that the foes' shots in front of it are simply gone; and
    // what it ate goes in the next blast.
    //
    // Its velocity is the way it opens; ai[0] how many it ate, as its shooter saw it.
    public class PlasmaFlash : EnergyMove
    {
        private static readonly Color White = new Color(255, 244, 255);
        private static readonly Color Pink = new Color(246, 164, 255);
        private static readonly Color Violet = new Color(190, 72, 236);
        private static readonly Color Deep = new Color(74, 24, 104);

        // Its tongues: where they point, how long and how wide.
        private static readonly Vector3[] Tongues =
        {
            new Vector3(-0.84f, 0.5f, 0.15f), new Vector3(-0.58f, 0.78f, 0.16f), new Vector3(-0.33f, 0.62f, 0.12f), new Vector3(-0.13f, 0.95f, 0.15f),
            new Vector3(0.07f, 0.72f, 0.1f), new Vector3(0.24f, 1f, 0.15f), new Vector3(0.49f, 0.66f, 0.13f), new Vector3(0.74f, 0.82f, 0.14f), new Vector3(0.95f, 0.44f, 0.12f),
        };

        protected override int Lasts => 14;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        public static bool Eats(Vector2 from, Vector2 aim, Projectile p)
        {
            Vector2 to = p.Center - from;
            return Loose(p) && to.Length() < PlasmaShotgun.EatReach + p.width / 2f && Vector2.Dot(to.SafeNormalize(aim), aim) > 0.72f;
        }

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center + Projectile.velocity * 50f, 0.9f, 0.4f, 1f);

            if (Age > 5)
            {
                return;
            }

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (!Eats(Projectile.Center, Projectile.velocity, p))
                {
                    continue;
                }

                ShotFx.Twinkle(p.Center, White, 5, 12);
                ParticleBursts.Motes(p.Center, Pink, 5, 10f, 22);

                // (a foe's shot is the server's to end)
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    p.Kill();
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // a burst of torn tongues with a hollow heart, out and gone
            float t = Age / (float)Lasts, reach = PlasmaShotgun.EatReach * (1f - (float)Math.Pow(1f - Math.Min(1f, t * 1.8f), 3)), turn = Projectile.velocity.ToRotation();
            Vector2 from = Muzzle(Projectile.velocity), middle = from + Projectile.velocity * reach * 0.5f;
            bool fed = Projectile.ai[0] > 0f;
            SpellArt.Fill(middle, reach * 0.8f, reach * 0.8f, (dx, dy) =>
            {
                Vector2 at = new Vector2(dx, dy) + middle - from;
                float away = at.Length() / Math.Max(1f, reach), side = MathHelper.WrapAngle(at.ToRotation() - turn);
                float edge = 0.34f * (1f - Math.Abs(side) * 0.5f), hole = Math.Max(0f, t - 0.3f) * 1.4f;

                // (each leans a little, and flickers on its own)
                for (int i = 0; i < Tongues.Length; i++)
                {
                    Vector3 one = Tongues[i];
                    float lean = side - one.X - 0.1f * (float)Math.Sin(away * 7f + i * 2.1f) * away;
                    edge = Math.Max(edge, one.Y * (0.9f + 0.1f * (float)Math.Sin(Age * 1.7f + i * 3f)) * (1f - (float)Math.Pow(Math.Min(1f, Math.Abs(lean) / (one.Z * 1.25f)), 1.6)));
                }

                if (Math.Abs(side) > 1.1f || away > edge || away < hole)
                {
                    return Color.Transparent;
                }

                float deep = away / Math.Max(0.05f, edge) + t * 0.8f;
                return deep < 0.45f ? White : deep < 0.8f ? (fed ? White : Pink) : deep < 1.2f ? Violet : Deep;
            }, Math.Min(1f, Projectile.timeLeft / 5f));
            return false;
        }
    }
}
