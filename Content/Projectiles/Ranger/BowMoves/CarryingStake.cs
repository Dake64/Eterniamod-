using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // A STAKE OF REVENITE (D-077, 2026-12-24): it takes the first light foe it meets along with it and nails it to the
    // wall behind; there it drives in, and that is the second blow. What it cannot carry -- a boss, anything
    // that stands fast -- it stays in, and drives in where it is.
    //
    // ai[0] the foe it carries (index plus one), ai[1] 0 flying, 1 nailed.
    public class CarryingStake : BowSpell
    {
        private int nailed;

        protected override int Lasts => 150;

        protected override int Size => 14;

        private bool Nailed => State == 1f;

        private NPC Carried => FoeOf(Projectile.ai[0]);

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        public override bool ShouldUpdatePosition() => !Nailed;

        protected override void Begins() => ShotFx.Cone(Projectile.Center, Projectile.velocity, new Color(150, 240, 170), 8, 5f, 0.5f);

        protected override void Lives()
        {
            NPC foe = Carried;

            if (!Nailed)
            {
                Projectile.rotation = Projectile.velocity.ToRotation();
                Projectile.velocity.Y += 0.06f;

                if (foe != null && Light(foe))
                {
                    foe.Center = Projectile.Center + Projectile.velocity;
                    foe.velocity = Projectile.velocity * 0.5f;
                    foe.netUpdate |= Age % 4 == 0;
                }

                return;
            }

            nailed++;

            if (foe != null)
            {
                if (Light(foe))
                {
                    foe.velocity = Vector2.Zero;
                    foe.Center = Vector2.Lerp(foe.Center, Projectile.Center, 0.5f);
                    foe.netUpdate |= nailed % 10 == 0;
                }
                else
                {
                    Projectile.Center = foe.Center + Projectile.velocity;
                }
            }

            if (nailed == ReveniteLongbow.DriveDelay)
            {
                Anew();
                SoundEngine.PlaySound(SoundID.Item37 with { Volume = 0.8f, Pitch = -0.2f }, Projectile.Center);
                ParticleBursts.Sparks(Projectile.Center, new Color(255, 140, 120), 8, 4f, 16);
                ParticleBursts.Ring(Projectile.Center, new Color(150, 240, 170), 4f, 34f, 14, 2);
                ShotFx.Punch(Projectile.Center, 2.5f, 8);
            }
        }

        // Nailed, the second blow is the one that drives it in; it is not struck again after it.
        public override bool? CanDamage() => !Nailed || nailed == ReveniteLongbow.DriveDelay ? null : false;

        public override bool? CanHitNPC(NPC target) => Carried is NPC foe && foe.whoAmI != target.whoAmI ? false : null;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= Nailed ? ReveniteLongbow.DriveShare / ReveniteLongbow.StakeShare : 1f;
            modifiers.Knockback *= 0f;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[0] != 0f || !Mine)
            {
                return;
            }

            Projectile.ai[0] = target.whoAmI + 1f;

            // (too heavy to carry: it stays there)
            if (target.boss || target.knockBackResist <= 0f || target.realLife >= 0)
            {
                Nail(Projectile.Center - target.Center);
            }

            Projectile.netUpdate = true;
        }

        private void Nail(Vector2 stays)
        {
            State = 1f;
            Projectile.velocity = stays;
            Projectile.tileCollide = false;
            Projectile.timeLeft = ReveniteLongbow.PinTicks;
            Projectile.netUpdate = true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Nailed)
            {
                return false;
            }

            SoundEngine.PlaySound(SoundID.Dig with { Volume = 1f, Pitch = -0.3f }, Projectile.Center);
            Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
            Projectile.rotation = oldVelocity.ToRotation();
            Nail(Vector2.Zero);
            return false;
        }

        public override void OnKill(int timeLeft) => ShotFx.Shards(Projectile.Center, new Color(110, 200, 140), 6, 2.6f, 0.2f, 24, glowing: false);

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 way = Projectile.rotation.ToRotationVector2();
            float fade = Math.Min(1f, Projectile.timeLeft / 12f);

            if (!Nailed)
            {
                ArtCells.Begin();
                ArtCells.Strip(Projectile.Center - way * 20f, -way, 90f, 5f, (s, b) => Math.Abs(b) < 4.6f * (1f - s / 90f) ? Glow(new Color(110, 230, 150), 0.55f * (1f - s / 90f)) : Color.Transparent);
                ArtCells.End(Color.White, Color.Transparent);
            }

            // red head with two barbs, a square green shaft with rings, plates for a fletching
            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center + way * 20f, -way, 66f, 9f, (s, b) =>
            {
                float a = Math.Abs(b);

                if (s < 16f)
                {
                    return a < s * 0.5f && !(s > 11f && a < 2f && s > 14f) ? (b < -1f ? new Color(255, 190, 170) : b < 2f ? new Color(224, 70, 62) : new Color(130, 24, 40)) : Color.Transparent;
                }

                if (s > 52f && a < 8f - (66f - s) * 0.16f && a > 1f)
                {
                    return b < 0f ? new Color(168, 236, 178) : new Color(48, 118, 82);
                }

                return a < (s % 14f < 3f ? 4f : 2.8f) ? (b < -0.8f ? new Color(158, 226, 168) : b < 1.4f ? new Color(84, 168, 112) : new Color(38, 92, 72)) : Color.Transparent;
            });
            ArtCells.End(LitAt(Projectile.Center, 0.3f), new Color(14, 28, 26), fade);
            return false;
        }
    }
}
