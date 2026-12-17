using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Warrior
{
    // The Molten Gutripper's FINISHER (D-069, 2026-12-16): where the overhead blow lands, the ground
    // splits and the Underworld's heat breaks through -- a crack of magma seven tiles wide that erupts
    // twice and sets what stands on it ablaze (Hellfire). Spawned by its owner on the ground under the
    // point (MoltenGutripper.Finisher); its burst, its glow and its sound play on every client.
    //
    // Each foe takes at most one hit an eruption (local immunity); what the two eruptions add is
    // counted in the sword's DPS (MoltenGutripper.FinisherExtra, tests/SwordDpsSourceSmokeTest.ps1).
    public class MoltenFissure : ModProjectile
    {
        public const int Life = 40;
        private const int SecondEruption = 20;
        private const int EruptionTicks = 6;
        private const int Frames = 4;

        private static readonly Color Lava = new Color(255, 110, 30);

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = Frames;
        }

        public override void SetDefaults()
        {
            Projectile.width = 112;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = SecondEruption - 2;
            Projectile.timeLeft = Life;
        }

        private int Age => Life - Projectile.timeLeft;

        // It burns only while it erupts.
        public override bool? CanDamage()
        {
            int age = Age;
            return age < EruptionTicks || (age >= SecondEruption && age < SecondEruption + EruptionTicks) ? null : false;
        }

        public override void AI()
        {
            int age = Age;
            bool erupting = age < 4 || (age >= SecondEruption && age < SecondEruption + 4);
            Projectile.frame = erupting ? 0 : 1 + (age / 4) % (Frames - 1);    // frame 0 is the eruption
            Lighting.AddLight(Projectile.Bottom - new Vector2(0f, 6f), new Vector3(1f, 0.45f, 0.1f) * (Projectile.Opacity * 1.2f));

            if (age > Life - 12)
            {
                Projectile.Opacity = Projectile.timeLeft / 12f;
            }

            if (Main.dedServ)
            {
                return;
            }

            if (age == 0)
            {
                Erupt(true);
            }
            else if (age == SecondEruption)
            {
                Erupt(false);
            }
            else if (Main.rand.NextBool(3))
            {
                // the crack smoulders between the eruptions
                Vector2 at = new Vector2(Projectile.position.X + Main.rand.NextFloat(Projectile.width), Projectile.Bottom.Y - 4f);
                ParticleSystem.Spawn(new PixelParticle(at, new Vector2(0f, -Main.rand.NextFloat(0.6f, 1.6f)), Lava, 22));
            }
        }

        // Lava thrown up along the crack; the first is the blow landing (a flash, a ring, the camera).
        private void Erupt(bool first)
        {
            Vector2 ground = Projectile.Bottom - new Vector2(0f, 4f);

            for (int i = 0; i < (first ? 14 : 9); i++)
            {
                Vector2 at = new Vector2(Projectile.position.X + Main.rand.NextFloat(Projectile.width), ground.Y);
                ShotFx.Shards(at, Lava, 1, Main.rand.NextFloat(3f, first ? 7f : 5f), 0.2f, 30);
            }

            ParticleBursts.Puff(ground, new Color(70, 50, 50), first ? 8 : 4, 40);

            if (first)
            {
                ParticleBursts.Flash(ground, Lava, 2, 5, 12);
                ParticleBursts.Ring(ground, Lava, 8f, 60f, 18, 2);
                ShotFx.Punch(ground, 5f, 14);
                SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.4f, Volume = 0.9f }, ground);
                SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.2f, Volume = 0.7f }, ground);
            }
            else
            {
                SoundEngine.PlaySound(SoundID.Item74 with { Pitch = 0.1f, Volume = 0.5f }, ground);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 180);
        }

        // The crack, lying on the ground along the bottom of the hitbox, glowing at full strength.
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle frame = texture.Frame(1, Frames, 0, Projectile.frame);
            Vector2 at = Projectile.Bottom - Main.screenPosition + new Vector2(0f, 2f);
            Main.EntitySpriteDraw(texture, at, frame, Color.White * Projectile.Opacity, 0f, new Vector2(frame.Width / 2f, frame.Height), 1f, SpriteEffects.None, 0);
            return false;
        }
    }
}
