using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Ranger.GunMoves
{
    // THE STORM MINIGUN'S STORM (D-077, 2026-12-24): barrels that spin gather a cloud over the one who spins them. It
    // throws its bolts where they aim; whole, an eye opens in it, and letting go of the gun lets it fall
    // all at once on whoever is under the cursor.
    //
    // ai[0] how much of it there is (0 to 1); ai[1] 1 once it has broken.
    public class EyeOfTheStorm : GunSpell
    {
        private static readonly Color Pale = new Color(214, 236, 250);
        private static readonly Color Light1 = new Color(132, 162, 196);
        private static readonly Color Mid = new Color(74, 92, 138);
        private static readonly Color Deep = new Color(38, 42, 84);
        private static readonly Color Yellow = new Color(255, 236, 120);

        private uint fedAt;
        private int sinceBolt;
        private float shown;

        protected override int Lasts => 60;

        protected override int Size => 40;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        public float Charge => Projectile.ai[0];

        public bool Whole => Charge >= 1f;

        // The barrels turned once more (and fired: a bolt may fall). On the shooter's client.
        public void Feed(float much, bool fires, int damage)
        {
            bool was = Whole;
            Projectile.ai[0] = Math.Min(1f, Charge + much);
            Projectile.damage = damage;
            fedAt = Main.GameUpdateCount;

            if (Whole && !was)
            {
                SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.5f, Pitch = -0.4f }, Projectile.Center);
                ParticleBursts.Ring(Projectile.Center, Yellow, 20f, 96f, 18, 2);
            }

            if (++sinceBolt >= StormMinigun.BoltEvery)
            {
                sinceBolt = 0;
                Projectile.netUpdate = true;

                if (fires && Charge >= 0.3f)
                {
                    Bolt(StormMinigun.BoltShare * Charge, 0f);
                }
            }
        }

        private void Bolt(float share, float great)
        {
            Vector2 from = Projectile.Center + new Vector2((Hash(Age) - 0.5f) * 70f * Charge, 12f);
            NPC foe = Nearest(Main.MouseWorld, StormMinigun.BoltReach) ?? Nearest(Main.MouseWorld, StormMinigun.BoltReach * 2f);

            if (foe == null)
            {
                return;
            }

            Spawn<CloudBolt>(from, foe.Center + new Vector2(0f, foe.height * 0.3f) - from, share, great, false);
        }

        protected override void Lives()
        {
            Vector2 over = Owner.Top - new Vector2(Owner.velocity.X * 3f, 92f);
            Projectile.Center = Age <= 1 ? over : Vector2.Lerp(Projectile.Center, over, 0.12f);
            shown = MathHelper.Lerp(shown, State == 1f ? 0f : Charge, 0.12f);
            Lighting.AddLight(Projectile.Center, 0.1f * shown, 0.14f * shown, 0.22f * shown);

            if (!Main.dedServ && shown > 0.3f && Age % 9 == 0 && State == 0f)
            {
                Vector2 at = Projectile.Center + new Vector2(Main.rand.NextFloat(-60f, 60f) * shown, Main.rand.NextFloat(4f, 14f));
                ParticleSystem.Spawn(new PixelParticle(at, new Vector2(0f, 6f), Light1, 18));
            }

            if (!Mine || State == 1f)
            {
                return;
            }

            if (Owner.dead || Owner.HeldItem.ModItem is not StormMinigun)
            {
                Projectile.ai[0] = 0f;
            }
            else if (Main.GameUpdateCount - fedAt > StormMinigun.LetGoTicks)
            {
                if (Whole)
                {
                    // it breaks: all of it, at once
                    Bolt(StormMinigun.BreakShare, 1f);
                    State = 1f;
                    Projectile.timeLeft = 24;
                    Projectile.netUpdate = true;
                    return;
                }

                Projectile.ai[0] -= 0.012f;
            }

            Projectile.timeLeft = 60;

            if (Charge <= 0f)
            {
                Projectile.Kill();
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (shown < 0.05f)
            {
                return false;
            }

            float wide = 34f + 62f * shown, tall = 15f + 19f * shown;
            float open = MathHelper.Clamp((shown - 0.82f) / 0.16f, 0f, 1f);
            int seed = Projectile.identity;
            float time = Age * 0.022f;
            bool lit = Age % 47 < 3 && shown > 0.5f;
            SpellArt.Fill(Projectile.Center, wide * 1.15f, tall * 1.5f, (dx, dy) =>
            {
                // turned on itself: a wheel of cloud seen nearly from its edge
                float x = dx / wide, y = dy / tall;
                float r = (float)Math.Sqrt(x * x + y * y), angle = (float)Math.Atan2(y, x);
                float edge = 0.78f + 0.3f * SpellArt.Lumps(angle, seed, time * 2f);

                if (r > edge)
                {
                    return Color.Transparent;
                }

                // the eye: clear, and something looks out of it
                float hole = 0.3f * open;

                if (r < hole)
                {
                    return r > hole * 0.8f ? Pale : r > hole * 0.56f ? Veil(new Color(18, 16, 44), 0.9f) : Math.Abs(x) < 0.035f ? new Color(60, 30, 40) : r > hole * 0.4f ? new Color(255, 190, 60) : Yellow;
                }

                float arm = (float)Math.Sin(angle * 2f + r * 7f - time * 9f);
                float tone = arm * 0.32f - y * 0.55f + (lit ? 0.4f : 0f) + (r > edge - 0.12f && y < 0f ? 0.5f : 0f);
                return Veil(tone > 0.55f ? Pale : tone > 0.12f ? Light1 : tone > -0.35f ? Mid : Deep, 0.55f + 0.4f * shown);
            }, State == 1f ? Projectile.timeLeft / 24f : 1f);
            return false;
        }
    }
}
