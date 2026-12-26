using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Globals;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // D-065: every gun fires its own round. A round is two things:
    //   - a plain bullet with a vanilla Bullet's numbers (4x4, one hit, two updates a tick, ten
    //     seconds), fired by a gun that converts its ammo: the ammo adds its damage, knockback and
    //     speed, nothing more. ai[2] = 1 marks the gun's heavy round (GunnerGun.Shoot).
    //   - a LOOK -- Fly, Paint, Burst -- written against any projectile, so a gun that keeps its
    //     ammo's effect dresses the ammo's own bullet in it (GunRoundLook), the ammo's colour on top.
    // The plain look: a ribbon of Hue fading to Tail, a white core line, a halo, the round's own
    // four-frame sprite head first, a muzzle flash, and sparks where it ends. Each round sets its
    // colours and sizes and adds what makes it its own. Sprites: tools/gen_gun_rounds.ps1.
    public abstract class GunRound : ModProjectile
    {
        // The round's colour, the ribbon's far end and its core line.
        protected abstract Color Hue { get; }
        protected virtual Color Tail => Hue * 0.3f;
        protected virtual Color Core => Color.White;

        // The ribbon: width at the head (art pixels) and length (screen pixels); the core line's width.
        protected virtual int Width => 2;
        protected virtual float Length => 80f;
        protected virtual int CoreWidth => 1;

        protected virtual float HaloOpacity => 0.25f;

        // Updates a frame (two updates a tick), the trail kept, how much bigger a heavy round is drawn.
        protected virtual int TicksPerFrame => 4;
        protected virtual int Trail => 10;
        protected virtual float Grow => 1.35f;

        // The light it gives (Lighting.AddLight).
        protected virtual float Glow => 0.35f;

        // A flash at the barrel as it leaves (a gun's; a bow has none), and the tick where it ends.
        protected virtual bool Flash => true;
        protected virtual SoundStyle KillSound => SoundID.Item10;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, Trail);
        }

        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
            Projectile.extraUpdates = 1;
        }

        // It strikes along the line it has just flown, not only where it is: a fast round's step is longer than itself and a
        // small foe together, and the Vortex Ripper's (28 pixels) went past one that stood at the wrong distance every
        // time (2026-12-26, tools/engine-bench.ps1).
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            Projectile.velocity.LengthSquared() > 256f && Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
                Projectile.Center - Projectile.velocity, Projectile.Center) ? true : null;

        // The heavy round: ai[2] on a bullet round (GunnerGun.Shoot), or marked on an arrow, which flies
        // vanilla's arrow AI and keeps its ai free (GunRoundLook.MarkHeavy: a Perfect Shot).
        protected bool Heavy => Projectile.ai[2] > 0f ||
            (Projectile.TryGetGlobalProjectile(out GunRoundLook look) && look.Heavy);

        // Updates since it was fired, for the look only (its own field: an arrow's vanilla AI may use
        // localAI, and nothing here needs syncing).
        private int age;

        public override void AI()
        {
            if (Projectile.velocity != Vector2.Zero)
            {
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            }

            Fly(Projectile, age++, Heavy, Color.Transparent);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Paint(Projectile, age, Heavy, Color.Transparent);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            Burst(Projectile, Heavy, Color.Transparent);

            // A bullet's end, as vanilla's: dust off what it struck, and its tick.
            Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
            SoundEngine.PlaySound(KillSound, Projectile.position);
        }

        // --- The look, on any projectile: this round, or an ammo's bullet wearing it -----------------
        // age counts updates; ammo is the ammo's colour (transparent on the round itself).

        public virtual void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            if (age == 0 && Flash)
            {
                ShotFx.Muzzle(p, Hue, heavy ? 6 : 3, 22f);
            }

            float glow = Glow * (heavy ? 1.4f : 1f);
            Lighting.AddLight(p.Center, Hue.R / 255f * glow, Hue.G / 255f * glow, Hue.B / 255f * glow);
        }

        public virtual void Paint(Projectile p, int age, bool heavy, Color ammo)
        {
            Accent(p, ammo);
            ShotFx.Ribbon(p, Hue, Tail, heavy ? Width + 1 : Width, 0.8f, Length);
            ShotFx.Ribbon(p, Core, Hue, CoreWidth, 0.8f, Length * 0.5f);

            if (HaloOpacity > 0f)
            {
                ShotFx.Halo(p.Center, Hue, heavy ? 2 : 1, HaloOpacity);
            }

            Body(p, age, Color.White, heavy ? Grow : 1f);
        }

        public virtual void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Flash(p.Center, Hue, 1, 2, 6);
            ShotFx.Cone(p.Center, -p.velocity, ammo.A > 0 ? ammo : Hue, heavy ? 6 : 3, 3f, 0.9f);
        }

        // The ammo's colour as a wider, fainter ribbon under the round's own.
        protected void Accent(Projectile p, Color ammo)
        {
            if (ammo.A > 0)
            {
                ShotFx.Ribbon(p, ammo, ammo * 0.3f, Width + 2, 0.45f, Length * 0.8f);
            }
        }

        // This round's sprite on p (which may be another projectile), head first, at its frame.
        protected void Body(Projectile p, int age, Color color, float scale = 1f, Vector2 offset = default)
        {
            if (Main.dedServ)
            {
                return;
            }

            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int frames = Main.projFrames[Type];
            int height = texture.Height / frames;
            Rectangle frame = new(0, (age / TicksPerFrame % frames) * height, texture.Width, height);
            Vector2 origin = new(texture.Width / 2f, Math.Min(height / 2f, 4f));

            Main.EntitySpriteDraw(texture, p.Center + offset - Main.screenPosition, frame, color, p.rotation,
                origin, scale, SpriteEffects.None, 0);
        }

        // The direction p flies (or the way it faces, if it has stopped).
        protected static Vector2 Forward(Projectile p) =>
            p.velocity.SafeNormalize((p.rotation - MathHelper.PiOver2).ToRotationVector2());
    }
}
