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
    // THE SPECTRAL SHREDDER'S OTHER HAND (D-077, 2026-12-24): what you leave behind you. It stands where you stood, hat
    // over its eyes, and shoots where you shoot when you do. Call it again and you are where it was, and it
    // is where you were.
    //
    // ai[0] where it aims, ai[1] the shots it has fired; ai[2] 1 once places were changed.
    public class GhostGunner : GunSpell
    {
        private static readonly Color Pale = new Color(226, 252, 255);
        private static readonly Color Spirit = new Color(130, 222, 246);
        private static readonly Color Blue = new Color(62, 134, 200);
        private static readonly Color Deep = new Color(30, 56, 120);

        private float seen;
        private int kick;

        protected override int Lasts => SpectralShredder.GhostTicks;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        public bool Spent => Projectile.ai[2] == 1f;

        private Vector2 Aim => Projectile.ai[0].ToRotationVector2();

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.NPCDeath6 with { Volume = 0.5f, Pitch = 0.3f }, Projectile.Center);
            ParticleBursts.Motes(Projectile.Center, Spirit, 14, 20f, 40);
        }

        // The gun fired there: so does the ghost of it. On the shooter's client.
        public void Echo(Vector2 at, float speed, int damage)
        {
            Vector2 from = Projectile.Center - new Vector2(0f, 4f);
            Vector2 way = (at - from).SafeNormalize(Vector2.UnitX);
            Projectile.damage = damage;
            Projectile.ai[0] = way.ToRotation();
            State++;
            Projectile.netUpdate = true;

            if (Spawn<Guns.PhantomRound>(from + way * 30f, way * speed, SpectralShredder.GhostShare, 0f, false) is Projectile round)
            {
                round.tileCollide = false;
            }
        }

        // You there, it here. On the shooter's client.
        public void Trade()
        {
            Player player = Owner;
            Vector2 there = Projectile.Center - new Vector2(player.width, player.height) / 2f, here = player.Center;
            Wisp(here);
            player.Teleport(there, SpectralShredder.TradeStyle);
            player.velocity = Vector2.Zero;
            player.fallStart = (int)(player.position.Y / 16f);

            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                NetMessage.SendData(MessageID.TeleportEntity, -1, -1, null, 0, player.whoAmI, there.X, there.Y, SpectralShredder.TradeStyle);
            }

            Projectile.Center = here;
            Projectile.ai[2] = 1f;
            Projectile.netUpdate = true;
            Wisp(player.Center);
            SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.9f, Pitch = 0.4f }, player.Center);
        }

        private static void Wisp(Vector2 at)
        {
            ParticleBursts.Ring(at, Spirit, 6f, 44f, 16, 2);
            ParticleBursts.Motes(at, Pale, 12, 18f, 34);
        }

        protected override void Lives()
        {
            if (Age == 1 && Mine)
            {
                Projectile.ai[0] = (Main.MouseWorld - Projectile.Center).ToRotation();
            }

            if (seen != State)
            {
                seen = State;
                kick = 7;
            }

            kick = Math.Max(0, kick - 1);
            Lighting.AddLight(Projectile.Center, 0.14f, 0.3f, 0.36f);

            if (!Main.dedServ && Age % 8 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Bottom + new Vector2(Main.rand.NextFloat(-9f, 9f), 14f), new Vector2(0f, -0.8f), Spirit, 28));
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float fade = 0.8f * Math.Min(1f, Projectile.timeLeft / 20f) * Math.Min(1f, Age / 10f);
            int look = Aim.X < 0f ? -1 : 1;
            float bob = 1.6f * (float)Math.Sin(Age * 0.09f);
            Vector2 at = Projectile.Center + new Vector2(0f, bob);

            // a coat with nobody in it, torn at the hem; a hat; two lights under the brim
            SpellArt.Fill(at, 24f, 32f, (dx, dy) =>
            {
                float x = dx * look;

                if (dy < -21f && dy > -30f && Math.Abs(x) < 6.6f - (dy < -28f ? 2f : 0f))
                {
                    return dy > -23.4f ? Deep : x < -1f ? Spirit : Blue;                                   // the crown, its band
                }

                if (dy >= -21f && dy < -17.6f && Math.Abs(x) < 14f - Math.Abs(dy + 19f))
                {
                    return dy < -19.4f ? Spirit : Deep;                                                       // the brim
                }

                if (dy >= -17.6f && dy < -8f && Math.Abs(x) < 6f)
                {
                    return dy > -15f && dy < -12.6f && (Math.Abs(x - 1f) < 1.1f || Math.Abs(x - 5f) < 1.1f) ? Color.White : Veil(Deep, 0.9f);
                }

                float down = (dy + 9f) / 34f;

                if (down < 0f || down > 1f)
                {
                    return Color.Transparent;
                }

                float half = 7f + 8f * down, wave = 2.4f * down * (float)Math.Sin(dy * 0.22f - Age * 0.1f);
                float hem = 0.8f + 0.2f * (float)Math.Sin((x + wave) * 0.9f + Age * 0.07f);

                if (Math.Abs(x - wave) > half || down > hem)
                {
                    return Color.Transparent;
                }

                float fold = (float)Math.Sin((x - wave) * 0.75f);
                return Veil(Math.Abs(x - wave) > half - 2f ? Pale : fold > 0.4f ? Spirit : fold > -0.5f ? Blue : Deep, 1f - 0.45f * down);
            }, fade);

            Item gun = ContentSamples.ItemsByType[ModContent.ItemType<SpectralShredder>()];
            DrawGun(gun, at + new Vector2(look * 5f, -1f) - Aim * kick * 0.7f, Aim.ToRotation() - look * kick * 0.02f, new Vector2(21f, 19f), Pale with { A = 90 } * fade, 0);
            return false;
        }
    }
}
