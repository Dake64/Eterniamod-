using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Eternia.Content.Globals;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // THE MOLTEN LONGBOW'S CURTAIN (D-077, 2026-12-24): an arrow in the ground opens it, and a sheet of fire stands up. It
    // burns whoever stands in it; and any arrow of yours that goes through comes out alight, hits harder
    // and bursts where it lands. Two at a time.
    public class FireCurtain : BowSpell
    {
        private static readonly Color[] Tones = { new Color(255, 246, 190), new Color(255, 190, 70), new Color(246, 104, 32), new Color(150, 30, 32) };

        protected override int Lasts => MoltenLongbow.CurtainTicks;

        protected override int Every => MoltenLongbow.CurtainEvery;

        protected override int Size => 26;

        private float Grown => MathHelper.Clamp(Age / 14f, 0f, 1f) * MathHelper.Clamp(Projectile.timeLeft / 24f, 0f, 1f);

        // (its centre is the crack in the ground)
        private Rectangle Body => new Rectangle((int)Projectile.Center.X - 13, (int)(Projectile.Center.Y - MoltenLongbow.CurtainTall * Grown), 26, (int)(MoltenLongbow.CurtainTall * Grown) + 4);

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => Body.Intersects(targetHitbox);

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item34 with { Volume = 0.7f, Pitch = -0.3f }, Projectile.Center);
            ParticleBursts.Flash(Projectile.Center, Tones[1], 1, 4, 10);

            // the oldest goes out
            Projectile oldest = null;
            int lit = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == Projectile.owner && p.type == Type && p.timeLeft > 24)
                {
                    lit++;
                    oldest = oldest == null || p.timeLeft < oldest.timeLeft ? p : oldest;
                }
            }

            if (lit > MoltenLongbow.Curtains && oldest != null)
            {
                oldest.timeLeft = 24;
            }
        }

        protected override void Lives()
        {
            Rectangle body = Body;
            Lighting.AddLight(body.Center.ToVector2(), 0.9f * Grown, 0.45f * Grown, 0.12f * Grown);

            if (!Main.dedServ && Age % 4 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(new Vector2(Main.rand.Next(body.Left, body.Right), body.Top + Main.rand.Next(20)), new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), -1.4f), Tones[1], 26));
            }

            if (!Mine)
            {
                return;
            }

            // (a fast arrow crosses it between two ticks: its way is looked at, not where it is)
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (!p.active || p.owner != Projectile.owner || !p.arrow || !p.TryGetGlobalProjectile(out ArcherBowGlobalProjectile shot) || shot.bowType < 0 || shot.signatureShot)
                {
                    continue;
                }

                float at = 0f;

                if (Collision.CheckAABBvLineCollision(body.TopLeft(), body.Size(), p.Center - p.velocity, p.Center + p.velocity, 8f, ref at))
                {
                    shot.signatureShot = true;
                    p.damage = (int)(p.damage * (1f + MoltenLongbow.AlightBonus));
                    GunRoundLook.MarkHeavy(p);
                    ParticleBursts.Sparks(p.Center, Tones[0], 8, 4f, 16);
                    SoundEngine.PlaySound(SoundID.Item20 with { Volume = 0.5f, Pitch = 0.3f }, p.Center);
                }
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.Knockback *= 0f;

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 180);

        public override bool PreDraw(ref Color lightColor)
        {
            float tall = MoltenLongbow.CurtainTall * Grown;

            if (tall < 6f)
            {
                return false;
            }

            float time = Age * 0.13f;
            SpellArt.Fill(Projectile.Center - new Vector2(0f, tall * 0.5f), 26f, tall * 0.5f + 12f, (dx, dy) =>
            {
                float up = (tall * 0.5f - dy) / tall;                  // 0 the ground, 1 the top

                if (up < -0.06f)
                {
                    return Color.Transparent;
                }

                if (up < 0.02f)
                {
                    return Math.Abs(dx) < 22f - Math.Abs(dy - tall * 0.5f) * 3f ? Tones[Math.Abs(dx) < 10f ? 0 : 1] : Color.Transparent;
                }

                // a sheet in folds: tongues of it break off at the top
                float fold = (float)Math.Sin(dx * 0.2f + up * 5f - time * 1.3f) * 4f * up;
                float wide = 15f - 5f * up + 3f * (float)Math.Sin(up * 13f - time * 2.4f + dx * 0.02f);
                float a = Math.Abs(dx + fold);
                float tongue = 0.66f + 0.34f * (float)Math.Sin(dx * 0.42f + time * 1.7f) * (float)Math.Cos(dx * 0.17f - time);

                if (a > wide || up > tongue)
                {
                    return Color.Transparent;
                }

                float heat = (1f - a / wide) * 0.75f + (1f - up / tongue) * 0.6f + 0.13f * (float)Math.Sin(dx * 0.6f + up * 22f - time * 5f);
                return heat > 1.02f ? Tones[0] : heat > 0.72f ? Tones[1] : heat > 0.36f ? Tones[2] : Veil(Tones[3], 0.8f);
            }, 0.94f);
            return false;
        }
    }
}
