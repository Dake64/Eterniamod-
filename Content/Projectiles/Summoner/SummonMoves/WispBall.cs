using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Summoner.SummonMoves
{
    // THE BALL OF WISPS (Wisp Lantern, held right click; D-077, 2026-12-25; the will-o'-the-wisps, and every ball of
    // power held over a head). Your wisps leave what they were doing and gather in one fire over you, which grows with
    // each that comes in. Let go and it flies to the cursor through all in its way, and breaks open there; the wisps
    // come out of it. It strikes for as many of them as were in it. ai[0]: how many. ai[1], ai[2]: where it goes.
    public class WispBall : HeldSpell
    {
        private const int BurstTicks = 18;
        private const float Speed = 24f;

        private int breaks = -1;

        protected override bool HasElement => false;
        protected override bool Costs => false;
        protected override int Lasts => 900;
        protected override int AtLeast => 10;
        protected override int AtMost => WispLantern.BallTicks + 60;
        protected override int Size => 34;

        protected override bool Holds(Item item) => item.ModItem is WispLantern;
        protected override bool Down(Player owner) => owner.controlUseTile;

        private int Wisps => (int)Projectile.ai[0];
        private Vector2 Goal => new Vector2(Projectile.ai[1], Projectile.ai[2]);
        private bool Broken => breaks >= 0;
        private float Radius => 9f + 3.2f * (float)Math.Sqrt(Math.Max(1f, Wisps)) + 5f * Grown;
        private float Blast => 44f + 4f * Math.Min(Wisps, 12);

        // From the first moment to full, 0 to 1.
        private float Grown => MathHelper.Clamp(HeldTicks / (float)WispLantern.BallTicks, 0f, 1f);

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Type] = true;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Summon;
        }

        public override bool? CanDamage() => !Held && (!Broken || breaks < 3) ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Broken ? Blast : Radius + 6f);

        protected override void Goes()
        {
            if (Held)
            {
                Projectile.velocity = Owner.MountedCenter + new Vector2(0f, -66f - Radius) - Projectile.Center;

                if (HeldTicks <= 1)
                {
                    Projectile.Center += Projectile.velocity;
                    Projectile.velocity = Vector2.Zero;
                }

                Owner.GetModPlayer<LegionMinionPlayer>().Ball = Projectile;
                Gather();
            }
            else if (!Broken)
            {
                Owner.GetModPlayer<LegionMinionPlayer>().Ball = Projectile;

                if (Vector2.DistanceSquared(Projectile.Center, Goal) < Speed * Speed || Projectile.timeLeft < BurstTicks)
                {
                    Break();
                }
            }
            else if (++breaks > BurstTicks)
            {
                Projectile.Kill();
            }

            Lighting.AddLight(Projectile.Center, WispMinion.Green.ToVector3() * (0.5f + 0.5f * Grown));
        }

        // How many of them are in it by now.
        private void Gather()
        {
            LegionMinionPlayer legion = Owner.GetModPlayer<LegionMinionPlayer>();
            int type = ModContent.ProjectileType<WispMinion>(), all = legion.CountOf(type), here = 0;

            for (int i = 0; i < all; i++)
            {
                Projectile wisp = legion.Member(type, i);
                here += wisp != null && Vector2.DistanceSquared(wisp.Center, Projectile.Center) < 70f * 70f ? 1 : 0;
            }

            if (!Main.dedServ && here > Wisps)
            {
                SoundEngine.PlaySound(SoundID.Item8 with { Pitch = Math.Min(0.8f, 0.08f * here), Volume = 0.35f }, Projectile.Center);
                ParticleBursts.Flash(Projectile.Center, WispMinion.Pale, 1, 2, 7);
            }

            Projectile.ai[0] = here;

            if (!Main.dedServ && HeldTicks == WispLantern.BallTicks)
            {
                SoundEngine.PlaySound(SoundID.MaxMana with { Pitch = 0.2f, Volume = 0.6f }, Projectile.Center);
                ParticleBursts.Ring(Projectile.Center, WispMinion.Pale, Radius + 26f, Radius, 12, 2);
            }

            if (Wisps == 0 && HeldTicks > 40 || all == 0)
            {
                Projectile.Kill();
            }
        }

        protected override void LetGo()
        {
            if (!Mine)
            {
                return;
            }

            // each of them strikes with it: once, up to its full share as it grows, with the swarm's own bonus
            float swarm = 1f + Math.Min((Owner.GetModPlayer<LegionMinionPlayer>().LegionCount - 1) * LegionMinion.SwarmBonusPer, LegionMinion.SwarmBonusCap);
            float share = MathHelper.Lerp(WispLantern.BallFrom, WispLantern.BallShare, Grown);
            Projectile.damage = Math.Max(1, (int)(Projectile.damage * Math.Max(1, Wisps) * share * Math.Max(1f, swarm) + 0.5f));

            Vector2 to = Main.MouseWorld, way = to - Projectile.Center;
            float far = Math.Min(way.Length(), WispLantern.BallReach);
            way = way.SafeNormalize(Vector2.UnitX);
            to = Projectile.Center + way * far;
            Projectile.ai[1] = to.X;
            Projectile.ai[2] = to.Y;
            Projectile.velocity = way * Speed;
            Projectile.timeLeft = (int)(far / Speed) + 3 + BurstTicks;
            Projectile.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Item20 with { Pitch = -0.2f, Volume = 0.8f }, Projectile.Center);
        }

        private void Break()
        {
            breaks = 0;
            Projectile.velocity = Vector2.Zero;
            Projectile.timeLeft = BurstTicks + 4;

            if (Main.dedServ)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.3f, Volume = 0.55f }, Projectile.Center);
            ParticleBursts.Flash(Projectile.Center, WispMinion.Pale, 2, 5, 10);
            ParticleBursts.Ring(Projectile.Center, WispMinion.Green, 12f, Blast, 16, 3);
            ParticleBursts.Sparks(Projectile.Center, WispMinion.Pale, 6 + Wisps, 6f, 24);
            ShotFx.Punch(Projectile.Center, 1.5f + 0.3f * Wisps, 9);
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, WispMinion.SparkTicks);

        public override bool PreDraw(ref Color lightColor)
        {
            if (Broken)
            {
                float t = breaks / (float)BurstTicks;
                SpellArt.Blast(Projectile.Center, Blast, t, Projectile.identity, Fire);
                return false;
            }

            Ball(Projectile.Center, Radius * Math.Min(1f, Age / 8f), Age, Held ? new Vector2(0f, -1f) : -Projectile.velocity.SafeNormalize(Vector2.UnitY), Held ? 1.1f : 2.6f);
            return false;
        }

        private static readonly Color[] Fire = { WispMinion.Pale, WispMinion.Green, new Color(62, 184, 150), WispMinion.Deep, new Color(16, 54, 66) };

        // A round fire whose flames lean one way: up over you, back as it flies.
        private static void Ball(Vector2 at, float radius, float time, Vector2 lean, float tail)
        {
            ShotFx.Halo(at, WispMinion.Green, Math.Max(1, (int)(radius / 6f)), 0.5f);
            ArtCells.Begin();
            float reach = radius * (1f + tail);
            Vector2 middle = at + lean * radius * tail * 0.5f;
            SpellArt.Cells(middle, reach, reach, (x, y) =>
            {
                Vector2 from = new Vector2(x, y) + middle - at;
                float along = Vector2.Dot(from, lean), across = from.X * -lean.Y + from.Y * lean.X;
                float past = Math.Max(0f, along) / (radius * (1f + tail));
                float wide = radius * (float)Math.Sqrt(Math.Max(0f, 1f - past)) * (1f + 0.22f * past * (float)Math.Sin(across * 0.3f + along * 0.22f - time * 0.5f));
                float d = along <= 0f ? from.Length() / radius : (float)Math.Abs(across + 2.4f * past * (float)Math.Sin(along * 0.16f - time * 0.45f)) / Math.Max(1f, wide) + past * 0.75f;

                if (d > 1f)
                {
                    return Color.Transparent;
                }

                float swirl = 0.16f * (float)Math.Sin(Math.Atan2(from.Y, from.X) * 3f + from.Length() * 0.24f - time * 0.3f);
                float heat = d + swirl;
                return heat < 0.42f ? Fire[0] : heat < 0.68f ? Fire[1] : heat < 0.86f ? Fire[2] : Fire[3];
            });
            ArtCells.End(Color.White, Fire[4]);
        }
    }
}
