using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Warrior;

namespace Eternia.Content.Projectiles.Guardian
{
    // THE RAY (the Hallowed Bulwark's mirror, D-077): a shot that met its face, gone on as light. It takes the
    // shot out of the game of whoever keeps it (ReturnedShot.TakeAway), breaks into its colours as it
    // goes, and passes through three foes. ai[0], ai[1], ai[2]: the shot's type, identity and owner.
    public class MirrorRay : ShieldEcho
    {
        private const float Speed = 14f;
        private const int Through = 3;

        private static readonly Color[] Prism = { new Color(255, 120, 170), new Color(255, 220, 110), new Color(120, 240, 190), new Color(120, 190, 255) };

        protected override int Lasts => 60;

        public static void Send(Player player, Item item, Projectile shot, int damage)
        {
            Vector2 way = (Main.MouseWorld - shot.Center).SafeNormalize(new Vector2(player.direction, 0f));
            Projectile.NewProjectile(player.GetSource_ItemUse(item), shot.Center, way * Speed, ModContent.ProjectileType<MirrorRay>(), damage, 3f,
                player.whoAmI, shot.type, shot.identity, shot.owner);

            // gone here at once: it is not turned twice, nor hits its turner while the news travels
            shot.active = false;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 14;
            Projectile.penetrate = Through;
            Projectile.extraUpdates = 2;
            Projectile.tileCollide = true;
        }

        protected override void Begins()
        {
            ReturnedShot.TakeAway((int)Projectile.ai[0], (int)Projectile.ai[1], (int)Projectile.ai[2]);
            SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.5f, Pitch = 0.6f }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.NPCHit5 with { Volume = 0.5f, Pitch = 0.5f }, Projectile.Center);

            if (!Main.dedServ)
            {
                ParticleBursts.Ring(Projectile.Center, Prism[0], 4f, 26f, 12, 2);
                ShotFx.Twinkle(Projectile.Center, Color.White, 8, 16);
            }
        }

        protected override void Lives()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Lighting.AddLight(Projectile.Center, 0.5f, 0.45f, 0.5f);
        }

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            for (int i = 0; i < Prism.Length; i++)
            {
                ParticleBursts.Sparks(target.Center, Prism[i], 3, 4.5f, 18);
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
            {
                ShotFx.Twinkle(Projectile.Center, Color.White, 6, 12);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float fade = MathHelper.Clamp(Projectile.timeLeft / 12f, 0f, 1f);
            Vector2 way = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            float tail = Math.Min(190f, Age * Speed);

            // white where it leads; behind, its colours come apart side by side
            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center, -way, tail, 13f, (s, b) =>
            {
                float back = s / 190f, wide = 2.5f + 10f * back;

                if (Math.Abs(b) > wide || s < Math.Abs(b) * 1.6f)
                {
                    return Color.Transparent;
                }

                if (back < 0.16f)
                {
                    return Color.White;
                }

                int band = Math.Clamp((int)((b + wide) / (2f * wide) * Prism.Length), 0, Prism.Length - 1);
                float strength = 1f - (float)Math.Pow(back, 1.5);
                return Veil(Color.Lerp(Color.White, Prism[band], MathHelper.Clamp((back - 0.16f) * 5f, 0f, 1f)), strength);
            });
            ArtCells.End(Color.White, Color.Transparent, fade);
            ShotFx.Flare(Projectile.Center, Color.White, 7, fade);
            return false;
        }
    }
}
