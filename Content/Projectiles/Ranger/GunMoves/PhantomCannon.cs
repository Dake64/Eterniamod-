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
    // THE SINGULARITY BARRAGE'S WALL (D-077, 2026-12-24): keep it firing and holes open behind you, one each second, five
    // at most, and a barrel comes out of each and fires with you. The right button calls them all to the
    // cursor, and they fall into one (GrandCollapse).
    //
    // ai[0] its place in the wall, ai[1] where it aims, ai[2] 1 called in.
    public class PhantomCannon : GunSpell
    {
        private static readonly Color White = new Color(250, 236, 255);
        private static readonly Color Violet = new Color(184, 110, 255);
        private static readonly Color Orange = new Color(255, 176, 92);
        private static readonly Color Deep = new Color(74, 36, 140);
        private static readonly Color Void = new Color(10, 6, 22);

        // Where each stands round the shooter: behind, and over the head.
        private static readonly Vector2[] Places = { new Vector2(-46f, -20f), new Vector2(-30f, -58f), new Vector2(-62f, 14f), new Vector2(8f, -76f), new Vector2(-70f, -50f) };

        private int kick;
        private int alone;

        protected override int Lasts => 60;

        protected override int Size => 24;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        private int Place => Math.Clamp((int)Projectile.ai[0], 0, Places.Length - 1);

        private bool Called => Projectile.ai[2] == 1f;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item117 with { Volume = 0.45f, Pitch = 0.1f * Place }, Projectile.Center);
            Projectile.Center = Stand();
            ParticleBursts.Ring(Projectile.Center, Violet, 34f, 6f, 14, 2);
        }

        private Vector2 Stand()
        {
            Vector2 place = Places[Place];
            return Owner.MountedCenter + new Vector2(place.X * Owner.direction, place.Y + 3f * (float)Math.Sin(Age * 0.06f + Place * 1.3f));
        }

        // Into the one place: they get there together. On the shooter's client.
        public void Call(Vector2 to)
        {
            Projectile.ai[2] = 1f;
            Projectile.velocity = to - Projectile.Center;
            Projectile.timeLeft = SingularityBarrage.CallTicks;
            Projectile.netUpdate = true;
        }

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, 0.3f, 0.16f, 0.44f);
            kick = Math.Max(0, kick - 1);

            if (Called)
            {
                // (its velocity is the whole way: each tick takes its share, slow and then not)
                float t = 1f - Projectile.timeLeft / (float)SingularityBarrage.CallTicks, before = Math.Max(0f, t - 1f / SingularityBarrage.CallTicks);
                Projectile.Center += Projectile.velocity * (t * t - before * before);
                return;
            }

            Projectile.Center = Vector2.Lerp(Projectile.Center, Stand(), 0.2f);

            if (!Mine)
            {
                return;
            }

            // it stays while the gun is in hand and has been silent only a little
            bool fires = Owner.HeldItem.ModItem is SingularityBarrage && Owner.itemAnimation > 0;
            alone = fires ? 0 : alone + 1;

            if (alone < SingularityBarrage.CannonWaits + Place * 6 && !Owner.dead)
            {
                Projectile.timeLeft = Math.Max(Projectile.timeLeft, 20);
            }

            float aim = (Main.MouseWorld - Projectile.Center).ToRotation();

            if (Age % 5 == 0 && Math.Abs(MathHelper.WrapAngle(aim - State)) > 0.05f)
            {
                State = aim;
                Projectile.netUpdate = true;
            }

            if (fires && Age > 12 && (Age + Place * 4) % SingularityBarrage.CannonEvery == 0)
            {
                Vector2 way = aim.ToRotationVector2();
                State = aim;
                kick = 6;
                Projectile.damage = ((SingularityBarrage)Owner.HeldItem.ModItem).Blow;
                Spawn<Guns.CollapseRound>(Projectile.Center + way * 26f, way.RotatedByRandom(0.03) * 14f, SingularityBarrage.CannonShare, 0f, false);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float grown = Math.Min(1f, Age / 14f), fade = Math.Min(1f, Projectile.timeLeft / 12f);
            float turn = State;
            Vector2 way = turn.ToRotationVector2(), at = Projectile.Center;
            float radius = 15f * grown;

            // the hole, seen a little from its side: a ring of light that goes round it
            SpellArt.Fill(at, 24f, 24f, (dx, dy) =>
            {
                float s = (dx * way.X + dy * way.Y) * 2f, b = dy * way.X - dx * way.Y;
                float r = (float)Math.Sqrt(s * s + b * b);

                if (r > radius)
                {
                    return Color.Transparent;
                }

                if (r < radius * 0.62f)
                {
                    return Void;
                }

                float run = (float)Math.Sin((float)Math.Atan2(b, s) * 2f - Age * 0.24f);
                return run > 0.55f ? White : run > -0.1f ? Orange : run > -0.7f ? Violet : Deep;
            }, fade);

            if (grown < 1f || Called)
            {
                return false;
            }

            // the barrel out of it
            Vector2 root = at - way * kick * 0.8f;
            ArtCells.Begin();
            ArtCells.Strip(root, way, 28f, 6f, (s, b) =>
            {
                float half = s > 23f ? 5.4f : s > 8f && s < 12f ? 5f : 3.6f;
                return Math.Abs(b) > half ? Color.Transparent : s > 26f ? Void : Math.Abs(b) < 0.9f && s > 12f && s < 23f ? White : b < -half * 0.3f ? Violet : Deep;
            });
            ArtCells.End(Color.White, Void, fade * 0.92f);

            if (kick > 2)
            {
                ShotFx.Flare(root + way * 34f, Violet, kick, 0.9f);
            }

            return false;
        }
    }
}
