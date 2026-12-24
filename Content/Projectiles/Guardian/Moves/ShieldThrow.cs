using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Guardian.Moves
{
    // THROW (the Iron Shield, D-077): it leaves the arm spinning, goes from foe to foe and comes home. While
    // it is out there is no shield, and no aura. On the way back it can strike each of them once more.
    //
    // ai[0]: where it goes -- 0 straight along the aim, a foe's number + 1, or -1: back to the arm. Its
    // owner's client decides each turn; where it is travels with it.
    public class ShieldThrow : ShieldMove
    {
        private const float Home = -1f;

        private static readonly Color Steel = new Color(214, 224, 240);

        private Vector2 at;
        private Vector2 was;
        private bool flying;
        private float flown;
        private int struck;
        private bool[] met;

        protected override bool LeavesArm => true;

        protected override Vector2 Point => flying ? at : Shoulder;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 14;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.ownerHitCheck = false;       // it is not in the hand
        }

        protected override void Start() => SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing with { Volume = 0.8f, Pitch = 0.3f }, Owner.Center);

        protected override void Move()
        {
            Vector2 way = Aim.ToRotationVector2();

            if (!flying)
            {
                flying = true;
                at = Shoulder + way * 12f;
            }

            Angle = Aim;
            Reach = 0f;
            Hand = Shoulder + (at - Shoulder).SafeNormalize(way) * 12f;
            Lean = 0.12f * (1f - Span(0f, 0.12f));

            NPC foe = Projectile.ai[0] > 0f ? Main.npc[(int)Projectile.ai[0] - 1] : null;
            Vector2 to = Projectile.ai[0] == Home ? Shoulder : foe != null ? foe.Center : at + way * 200f;
            Vector2 step = to - at;
            float far = step.Length();
            float speed = IronShield.ThrowSpeed * (Projectile.ai[0] == Home ? 1.15f : 1f);
            was = at;
            at += far > speed ? step * (speed / far) : step;
            flown += speed;

            if (Projectile.owner != Main.myPlayer)
            {
                return;
            }

            if (Projectile.ai[0] == Home)
            {
                if (far <= speed + 6f)
                {
                    Caught();
                }

                return;
            }

            bool blocked = Projectile.ai[0] == 0f && Collision.SolidCollision(at - new Vector2(8f), 16, 16);

            if (blocked || (Projectile.ai[0] == 0f && flown > IronShield.ThrowRange) || (foe != null && !foe.CanBeChasedBy()) || Age > Duration - 60)
            {
                if (blocked)
                {
                    SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.8f, Pitch = -0.2f }, at);
                    ParticleBursts.Sparks(at, Steel, 8, 4f, 18);
                }

                Turn(Home);
            }
        }

        // The next one it goes to (its owner's client); going home, each of them can be struck again.
        private void Turn(float to)
        {
            Projectile.ai[0] = to;
            Projectile.netUpdate = true;

            if (to == Home)
            {
                Again();
            }
        }

        private void Caught()
        {
            SoundEngine.PlaySound(SoundID.NPCHit4 with { Volume = 0.6f, Pitch = 0.2f }, Owner.Center);
            ParticleBursts.Sparks(Shoulder + Aim.ToRotationVector2() * 10f, Steel, 6, 3f, 16);
            Projectile.Kill();
        }

        protected override bool Cuts => flying;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => LineHits(targetHitbox, was, at, 34f);

        protected override int StopTicks(NPC.HitInfo hit) => 0;

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            SoundEngine.PlaySound(SoundID.NPCHit4 with { Volume = 0.7f, Pitch = 0.1f + 0.15f * struck }, target.Center);
            ParticleBursts.Ring(target.Center, Steel, 6f, 34f, 12, 2);
            ShotFx.Twinkle(target.Center, Color.White, 5, 12, true);

            if (Projectile.ai[0] == Home)
            {
                return;
            }

            met ??= new bool[Main.maxNPCs];
            met[target.whoAmI] = true;
            struck++;
            NPC next = null;

            for (int i = 0; struck < IronShield.ThrowFoes && i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (npc.CanBeChasedBy() && !met[i] && Vector2.Distance(npc.Center, at) < IronShield.BounceRange &&
                    (next == null || Vector2.DistanceSquared(npc.Center, at) < Vector2.DistanceSquared(next.Center, at)) &&
                    Collision.CanHitLine(at, 1, 1, npc.position, npc.width, npc.height))
                {
                    next = npc;
                }
            }

            Turn(next != null ? next.whoAmI + 1 : Home);
        }

        public override void SendExtraAI(System.IO.BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.WriteVector2(at);
        }

        public override void ReceiveExtraAI(System.IO.BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            at = reader.ReadVector2();
        }

        protected override void Effects()
        {
            Lighting.AddLight(at, 0.25f, 0.28f, 0.34f);

            if (Age % 12 == 6)
            {
                SoundEngine.PlaySound(SoundID.Item7 with { Volume = 0.45f, Pitch = 0.3f }, at);
            }
        }

        protected override void DrawMove(Color light)
        {
            Color there = Lighting.GetColor(at.ToTileCoordinates());
            float spin = Age * 0.55f * Facing;

            // two edges of light, trailing off its rim
            ShotFx.Ribbon(Projectile, Color.White, Steel, 3, 0.8f, 130f, offset: 11f);
            ShotFx.Ribbon(Projectile, Color.White, Steel, 3, 0.8f, 130f, offset: -11f);

            // the disc, and the whirl of its rim
            DrawShield(at, spin, there);
            ArtCells.Begin();

            for (int i = 0; i < 2; i++)
            {
                float from = spin + MathHelper.Pi * i;
                ArtCells.Band(at, Half - 1f, Half + 4f, from, from + 1.5f, (t, a) => Color.White with { A = 0 } * (0.8f * (1f - t)));
            }

            ArtCells.End(Color.White, Color.Transparent);
        }
    }
}
