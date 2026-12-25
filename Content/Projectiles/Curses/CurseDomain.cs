using System.Collections.Generic;
using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Curses
{
    // THE DOMAIN (D-077, 2026-12-24): the Necronomicon's right click, for a Mage who carries enough Corruption. A dome of
    // the dead shuts round you for a few seconds; whoever is inside is struck by every curse the book casts,
    // wherever they stand (SureCuts). It hurts nobody by itself.
    public class CurseDomain : CurseSpell
    {
        private const int Opens = 18;

        protected override int Lasts => NecronomiconOfEternia.DomainTicks;

        protected override int Size => 40;

        private float Radius
        {
            get
            {
                float open = MathHelper.Clamp(Age / (float)Opens, 0f, 1f), shut = MathHelper.Clamp(Projectile.timeLeft / 14f, 0f, 1f);
                return NecronomiconOfEternia.DomainReach * (1f - (float)Math.Pow(1f - open, 3)) * shut;
            }
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.hide = true;                 // (drawn behind everybody: DrawBehind)
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI) =>
            behindNPCs.Add(index);

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => false;

        public static bool Holds(Projectile domain, NPC npc) => Vector2.Distance(domain.Center, npc.Center) < NecronomiconOfEternia.DomainReach;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item119 with { Volume = 0.8f, Pitch = -0.5f }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Item103 with { Volume = 0.7f, Pitch = -0.6f }, Projectile.Center);
            ShotFx.Punch(Projectile.Center, 6f, 16);
        }

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, 0.25f, 0.6f, 0.4f);

            if (Projectile.timeLeft == 14)
            {
                SoundEngine.PlaySound(SoundID.Shatter with { Volume = 0.6f, Pitch = -0.6f }, Projectile.Center);
            }

            if (Main.dedServ)
            {
                return;
            }

            // souls going up inside it
            for (int i = 0; i < 2; i++)
            {
                Vector2 off = Main.rand.NextVector2Circular(1f, 1f) * Radius;
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + off, new Vector2(0f, -Main.rand.NextFloat(0.8f, 2f)), CurseArt.Ghost[Main.rand.Next(1, 3)], 40));
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float r = Radius;

            if (r < 10f)
            {
                return false;
            }

            Color[] g = CurseArt.Ghost;
            CurseArt.Disc(Projectile.Center, r, new Color(8, 4, 20) * 0.58f);
            CurseArt.Disc(Projectile.Center, r * 0.72f, new Color(16, 40, 44) * 0.3f);

            // what looks down on it
            float seen = MathHelper.Clamp((Age - Opens) / 30f, 0f, 1f) * MathHelper.Clamp(Projectile.timeLeft / 14f, 0f, 1f);
            CurseArt.Skull(Projectile.Center - new Vector2(0f, 176f), 104f, 0.35f + 0.15f * (float)Math.Sin(Age * 0.03f), 0, new[] { g[2], g[3], new Color(8, 36, 44), CurseArt.Black }, g[1], 0.5f * seen);

            // the wall: two lines of light and the signs between them, turning
            ArtCells.Begin();
            float spin = Age * 0.004f;
            ArtCells.Band(Projectile.Center, r - 15f, r, 0f, MathHelper.TwoPi, (t, o) =>
            {
                if (o is < 0.16f or > 0.84f)
                {
                    return o > 0.84f ? g[1] : g[2];
                }

                float at = (t + spin) * 96f, x = at - (float)Math.Floor(at);
                int sign = (int)Math.Floor(at) % 96;
                return x < 0.72f && Hash(sign * 97 + (int)(x * 7f) * 13 + (int)(o * 6f) * 5) > 0.5f ? g[1] : Color.Transparent;
            });
            ArtCells.End(Color.White, Color.Transparent);

            // seven skulls on the wall, each looking in
            for (int i = 0; i < 7; i++)
            {
                Vector2 at = Projectile.Center + (MathHelper.TwoPi * i / 7f - MathHelper.PiOver2 + spin * 3f).ToRotationVector2() * (r - 8f);
                CurseArt.Skull(at, 13f, 0.1f, at.X < Projectile.Center.X ? 1 : -1, CurseArt.Bone, g[1]);
            }

            return false;
        }
    }
}
