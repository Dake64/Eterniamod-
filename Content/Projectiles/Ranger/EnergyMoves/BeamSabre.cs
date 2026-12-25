using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;

namespace Eternia.Content.Projectiles.Ranger.EnergyMoves
{
    // THE BEAM PISTOL, UP CLOSE (D-077, 2026-12-25): with somebody on top of its shooter the beam does not leave. It stays at
    // the muzzle, a blade, and cuts everything in front, down and then up. Every foe past the first feeds
    // the heat, as every foe its spearhead goes through does.
    //
    // Its velocity is where it is aimed; ai[0] which way it cuts (1 down, -1 up).
    public class BeamSabre : EnergyMove
    {
        private const float Sweep = 2.7f;
        private const float Hilt = 34f;

        private static readonly Color White = new Color(244, 254, 255);
        private static readonly Color Pale = new Color(160, 240, 255);
        private static readonly Color Cyan = new Color(64, 176, 226);
        private static readonly Color Deep = new Color(26, 74, 126);

        protected override int Lasts => 13;

        protected override int MostFoes => 8;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.ownerHitCheck = true;                       // (no wall is cut through)
        }

        private int Side => Projectile.velocity.X < 0f ? -1 : 1;

        private float Way => Projectile.ai[0] * Side;

        // Fast, and it slows at its end.
        private static float At(float age) => 1f - (float)Math.Pow(1f - MathHelper.Clamp(age / 9f, 0f, 1f), 2.4);

        private float Turn(float age) => Projectile.velocity.ToRotation() + Way * Sweep * (At(age) - 0.5f);

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Age <= 9 ? null : false;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item15 with { Volume = 0.8f, Pitch = 0.35f }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.6f, Pitch = 0.5f }, Projectile.Center);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float at = 0f;

            for (float back = 0f; back <= 1f; back += 0.25f)
            {
                Vector2 blade = Turn(Age - back).ToRotationVector2();

                if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Shoulder, Shoulder + blade * BeamPistol.SabreReach, 20f, ref at))
                {
                    return true;
                }
            }

            return false;
        }

        protected override void Lives()
        {
            Projectile.Center = Shoulder;
            Moves.TakeGun();
            Owner.ChangeDir(Side);
            float turn = Turn(Age);
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, turn - MathHelper.PiOver2);
            Lighting.AddLight(Shoulder + turn.ToRotationVector2() * 60f, 0.4f, 0.8f, 1f);
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ParticleBursts.Sparks(target.Center, Pale, 6, 5f, 16);
            ShotFx.Twinkle(target.Center, White, 5, 10, diagonal: true);

            if (Mine && StruckFoes > 1)
            {
                Owner.GetModPlayer<EnergyShooterPlayer>().FeedFromHit(EnergySignatureRules.SpearheadHeat, Projectile.damage);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float turn = Turn(Age), first = Turn(0f), gone = Math.Abs(MathHelper.WrapAngle(turn - first)), fade = Math.Min(1f, Projectile.timeLeft / 5f);

            // what it leaves in the air
            if (Math.Abs(At(Age)) > 0.05f)
            {
                float tail = Math.Min(Sweep * At(Age), 2.1f);
                ArtCells.Begin();
                ArtCells.Band(Shoulder, Hilt + 10f, BeamPistol.SabreReach, turn, turn - Way * tail, (s, b) =>
                    s > 0.25f + 0.75f * b ? Color.Transparent : b > 0.9f ? Glow(Pale, 0.9f) : b > 0.62f ? Glow(Cyan, 0.7f * (1f - s)) : Glow(Deep, 0.7f * (1f - s)));
                ArtCells.End(Color.White, Color.Transparent, fade);
            }

            // the pistol, and the blade out of it
            Vector2 way = turn.ToRotationVector2();
            DrawGun(Owner.HeldItem, Shoulder + way * 6f, turn, (Owner.HeldItem.ModItem as EnergyWeapon)?.HeldGrip ?? new Vector2(10f, 16f), LitAt(Shoulder, 0.3f), 3, 1f, Side < 0);
            float hum = Age % 2 == 0 ? 0.6f : 0f, long1 = (BeamPistol.SabreReach - Hilt) * Math.Min(1f, Projectile.timeLeft / 4f);
            ArtCells.Begin();
            ArtCells.Strip(Shoulder + way * Hilt, way, long1, 5.5f, (s, b) =>
            {
                float half = 5f + hum - Math.Max(0f, s - long1 + 9f) * 0.5f, a = Math.Abs(b);
                return a > half ? Color.Transparent : a < half * 0.45f ? White : a < half * 0.75f ? Pale : Cyan;
            });
            ArtCells.End(Color.White, Deep);
            return false;
        }
    }
}
