using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Infinity
{
    // THE MANA SPARK'S LIGHTS (D-077, 2026-12-24): each cast leaves one lit over your head, four at most, in
    // their places on an arch like candles on a stand. They light the night as a torch does. The right button
    // throws them: one by one if they are few, and the four together as one great star (KindledStar).
    //
    // ai[0]: its place on the arch, 0 to 3. ai[1]: 0 waiting; over it, the ticks until it goes, plus one; under it, flying.
    public class KindledLight : InfinitySpell
    {
        protected override int Lasts => 60 * 60;

        protected override int Size => 12;

        public override bool Steered => State >= 0f;

        public override bool? CanDamage() => State < 0f ? null : false;

        // Those a player has waiting, in no order.
        public static List<Projectile> Of(Player player)
        {
            var lit = new List<Projectile>();
            int type = ModContent.ProjectileType<KindledLight>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.type == type && p.ai[1] == 0f)
                {
                    lit.Add(p);
                }
            }

            return lit;
        }

        public void Throw(int after)
        {
            State = 1f + after;
            Projectile.netUpdate = true;
        }

        private Vector2 Place
        {
            get
            {
                float angle = MathHelper.ToRadians(-90f + (Projectile.ai[0] - 1.5f) * 34f);
                return Owner.MountedCenter + new Vector2(0f, Owner.gfxOffY + 6f) + angle.ToRotationVector2() * (ManaSpark.Arch + 2f * (float)Math.Sin(Age * 0.07f + Projectile.ai[0] * 1.7f));
            }
        }

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.22f, Pitch = -0.1f + 0.2f * Projectile.ai[0] }, Projectile.Center);
            ShotFx.Twinkle(Place, PureMana.Blue[1], 4, 16);
        }

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, new Vector3(0.34f, 0.5f, 0.86f) * (State < 0f ? 0.7f : 0.85f));

            if (State >= 0f)
            {
                if (!Owner.active || Owner.dead)
                {
                    Projectile.Kill();
                    return;
                }

                Projectile.velocity = Vector2.Zero;
                Projectile.Center = Age < 14 ? Vector2.Lerp(Projectile.Center, Place, 0.3f) : Place;

                if (State > 0f && --State <= 0.5f && Mine)
                {
                    State = -1f;
                    Projectile.velocity = (Main.MouseWorld - Projectile.Center).SafeNormalize(Vector2.UnitX) * ManaSpark.LightSpeed;
                    Projectile.timeLeft = 90;
                    Projectile.tileCollide = true;
                    Projectile.netUpdate = true;
                    SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.5f, Pitch = 0.4f }, Projectile.Center);
                }

                return;
            }

            // it seeks a little
            Projectile.tileCollide = true;
            NPC foe = Nearest(Projectile.Center, 220f);

            if (foe != null)
            {
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, (foe.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * ManaSpark.LightSpeed, 0.12f);
            }

            if (!Main.dedServ && Age % 2 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center, -Projectile.velocity * 0.06f, PureMana.Blue[1], 16));
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= ManaSpark.LightShare;

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone) => Projectile.Kill();

        public override void OnKill(int timeLeft)
        {
            if (State < 0f)
            {
                ShotFx.Twinkle(Projectile.Center, PureMana.Blue[0], 6, 14);
                ParticleBursts.Sparks(Projectile.Center, PureMana.Blue[1], 6, 3f, 16);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // a small flame of mana, four points and a heart, that never burns quite the same
            float breath = 0.82f + 0.18f * (float)Math.Sin(Age * 0.21f + Projectile.ai[0] * 2f), r = (State < 0f ? 9f : 8f) * breath * MathHelper.Clamp(Age / 8f, 0.2f, 1f);
            ShotFx.Halo(Projectile.Center, PureMana.Blue[2], 1, 0.45f * breath);
            Star(Projectile.Center, r, State < 0f ? Age * 0.3f : 0f, PureMana.Blue, 1f);
            return false;
        }

        // A four pointed star: a heart of light, thin points.
        public static void Star(Vector2 at, float radius, float turn, Color[] tones, float opacity)
        {
            float cos = (float)Math.Cos(turn), sin = (float)Math.Sin(turn);
            Mage.SpellArt.Fill(at, radius, radius, (dx, dy) =>
            {
                float x = Math.Abs(dx * cos + dy * sin) / radius, y = Math.Abs(dy * cos - dx * sin) / radius;
                float d = (float)(Math.Sqrt(x) + Math.Sqrt(y));
                return d > 1f ? Color.Transparent : d < 0.62f ? tones[0] : d < 0.82f ? tones[1] : tones[2];
            }, opacity);
        }
    }
}
