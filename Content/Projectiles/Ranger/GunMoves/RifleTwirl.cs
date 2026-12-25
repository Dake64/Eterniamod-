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
    // THE HELLFIRE REPEATER, TWIRLED (D-077, 2026-12-24): the lever is thrown and the rifle goes once round the hand,
    // trailing fire that burns whoever stands near. It comes to rest with a coal in the chamber: the next
    // shot bursts (HellBlast).
    public class RifleTwirl : GunSpell
    {
        private static readonly Color White = new Color(255, 246, 200);
        private static readonly Color Gold = new Color(255, 190, 72);
        private static readonly Color Fire = new Color(250, 108, 32);
        private static readonly Color Ember = new Color(150, 36, 24);

        protected override int Lasts => HellfireRepeater.TwirlTicks;

        protected override int Size => 40;

        public override bool ShouldUpdatePosition() => false;

        private float T => MathHelper.Clamp(Age / (float)HellfireRepeater.TwirlTicks, 0f, 1f);

        private int Way => Projectile.velocity.X < 0f ? -1 : 1;

        private float From => Projectile.velocity.ToRotation();

        // Slow, fast, slow; once round and a little, against the way it kicks.
        private float Turn => From - Way * MathHelper.TwoPi * (T * T * (3f - 2f * T));

        private Vector2 Hand => Shoulder + new Vector2(Way * 10f, 2f);

        protected override void Begins() => SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.3f }, Projectile.Center);

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Hand, HellfireRepeater.TwirlReach);

        public override bool? CanDamage() => T > 0.15f && T < 0.9f ? null : false;

        protected override void Lives()
        {
            Projectile.Center = Hand;
            Moves.TakeGun();
            Owner.ChangeDir(Way);
            float arm = Turn - MathHelper.PiOver2;
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.ThreeQuarters, From - MathHelper.PiOver2 + 0.35f * Way * (float)Math.Sin(arm));
            Lighting.AddLight(Hand, 0.8f, 0.36f, 0.1f);

            if (!Main.dedServ && Age % 2 == 0)
            {
                Vector2 tip = Hand + Turn.ToRotationVector2() * 46f;
                ParticleSystem.Spawn(new PixelParticle(tip, Turn.ToRotationVector2().RotatedBy(-Way * MathHelper.PiOver2) * 2f + new Vector2(0f, -0.6f), Main.rand.NextBool() ? Gold : Fire, 24));
            }

            if (Age == HellfireRepeater.TwirlTicks - 3)
            {
                SoundEngine.PlaySound(SoundID.Item149 with { Volume = 0.6f, Pitch = -0.3f }, Hand);
                ShotFx.Twinkle(Hand + From.ToRotationVector2() * 20f, White, 5, 14);
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, HellfireRepeater.BurnTicks);
            ParticleBursts.Sparks(target.Center, Gold, 6, 4f, 16);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // the ring of fire its muzzle leaves
            float turned = Math.Abs(Turn - From), tail = Math.Min(turned, 3.4f);

            if (tail > 0.1f)
            {
                float fade = 1f - Math.Max(0f, (T - 0.75f) * 3f);
                ArtCells.Begin();
                ArtCells.Band(Hand, 34f, HellfireRepeater.TwirlReach, Turn, Turn + Way * tail, (s, b) =>
                {
                    float lick = 0.5f + 0.5f * (float)Math.Sin(s * 19f + b * 5f - Age * 0.7f);
                    float edge = (1f - s) * (0.62f + 0.38f * lick);
                    float mid = Math.Abs(b - 0.42f) * 2f;
                    return mid > edge ? Color.Transparent : mid < edge * 0.28f ? Glow(White, 0.95f) : mid < edge * 0.6f ? Glow(Gold, 0.85f) : mid < edge * 0.85f ? Glow(Fire, 0.8f) : Glow(Ember, 0.7f);
                });
                ArtCells.End(Color.White, Color.Transparent, fade);
            }

            // (held by the lever while it goes round)
            Item gun = Owner.HeldItem;
            DrawGun(gun, Hand, Turn, new Vector2(24f, 16f), Lighting.GetColor(Hand.ToTileCoordinates()), Owner.HeldItem.ModItem is HellfireRepeater ? 2 + Age / 4 % 2 : 0, 1f, Way < 0);
            return false;
        }
    }
}
