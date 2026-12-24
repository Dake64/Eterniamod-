using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner
{
    // What the long lash of the Molten Lash leaves (D-077): a tongue of fire on the ground, a second and
    // a half. A line of them is one fire: whoever stands in it burns once every BurnEvery ticks, however
    // many tongues touch (the immunity is the fire's, not the tongue's). ai[0]: ticks before it catches.
    public class MoltenLashFire : ModProjectile
    {
        public const int Ticks = 90;
        public const int BurnEvery = 30;

        private static readonly Color Amber = new Color(255, 200, 90);
        private static readonly Color Flame = new Color(255, 106, 30);
        private static readonly Color Ember = new Color(170, 44, 16);

        public override string Texture => "ETERNIA/Content/Projectiles/Held/RuneCircle";

        private int Age => (int)Projectile.localAI[0];
        private bool Lit => Age > Projectile.ai[0];

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.SummonMeleeSpeed;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Ticks;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = false;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = BurnEvery;
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Lit ? null : false;

        public override void AI()
        {
            if (Age == 0 && !Settle())
            {
                Projectile.Kill();
                return;
            }

            Projectile.localAI[0]++;

            if (Main.dedServ || !Lit)
            {
                return;
            }

            Lighting.AddLight(Projectile.Center, 0.6f, 0.3f, 0.07f);

            if (Main.rand.NextBool(7))
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Bottom + new Vector2(Main.rand.NextFloat(-12f, 12f), -6f), new Vector2(0f, -Main.rand.NextFloat(0.6f, 1.5f)), Amber, 26));
            }
        }

        // Down to the ground under where the lash passed; over a pit, no fire.
        private bool Settle()
        {
            Point tile = Projectile.Center.ToTileCoordinates();

            for (int i = 0; i < 10; i++)
            {
                if (WorldGen.InWorld(tile.X, tile.Y + i, 2) && WorldGen.SolidTile(tile.X, tile.Y + i) && !WorldGen.SolidTile(tile.X, tile.Y + i - 1))
                {
                    Projectile.Bottom = new Vector2(Projectile.Center.X, (tile.Y + i) * 16f);
                    return true;
                }
            }

            return false;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.Knockback *= 0f;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 180);

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Lit)
            {
                return false;
            }

            float up = MathHelper.Clamp((Age - Projectile.ai[0]) / 6f, 0f, 1f) * MathHelper.Clamp(Projectile.timeLeft / 26f, 0f, 1f);
            ArtCells.Begin();

            for (int i = 0; i < 15; i++)
            {
                float middle = 1f - Math.Abs(i - 7) / 8.5f;
                float lick = 0.6f + 0.4f * (float)Math.Sin(Age * 0.22f + i * 1.7f + Projectile.identity * 2.1f) * (float)Math.Cos(Age * 0.13f + i * 0.9f);
                int tall = (int)Math.Round((3f + 9f * middle * lick) * up);

                for (int y = 0; y < tall; y++)
                {
                    float k = y / (float)Math.Max(1, tall);
                    Color color = k < 0.35f && middle > 0.35f ? Amber : k < 0.75f ? Flame : Ember;
                    ArtCells.Dot(Projectile.BottomLeft + new Vector2(i * 2f + 1f, -1f - y * 2f), color);
                }
            }

            ArtCells.End(Color.White, Color.Transparent, 0.95f);
            return false;
        }
    }
}
