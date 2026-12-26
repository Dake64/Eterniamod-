using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Summoner.SummonMoves
{
    // AT YOUR SIDE (the long whistle; D-077, 2026-12-25): your tamed creatures leave the fight and come to you, however far
    // they are; while it lasts they keep by you, half on each side, and nothing hurts them (BeastTamingPlayer.Heeling).
    // It strikes nothing.
    public class WhistleHeel : StaffSpell
    {
        private readonly List<Projectile> pack = new List<Projectile>();
        private bool arrived;

        protected override bool HasElement => false;
        protected override int Lasts => TamerWhistle.HeelTicks;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        protected override void Lives()
        {
            Player player = Owner;

            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = player.Center;
            player.GetModPlayer<BeastTamingPlayer>().Heel();
            pack.Clear();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile creature = Main.projectile[i];

                if (creature.active && creature.owner == Projectile.owner && creature.ModProjectile is TamedCreatureMinion)
                {
                    pack.Add(creature);
                }
            }

            // each in its place, by its identity: the same on every client
            pack.Sort((a, b) => a.identity.CompareTo(b.identity));
            bool all = pack.Count > 0;

            for (int i = 0; i < pack.Count; i++)
            {
                Projectile creature = pack[i];
                int side = i % 2 == 0 ? -1 : 1;
                Vector2 place = new Vector2(player.Center.X + side * (34f + 30f * (i / 2) + creature.width / 2f), player.Bottom.Y - creature.height / 2f);
                Vector2 way = place - creature.Center;
                float far = way.Length();
                all &= far < 60f;

                if (far > 24f && !Main.dedServ && Age % 2 == 0)
                {
                    ParticleSystem.Spawn(new PixelParticle(creature.Center + Main.rand.NextVector2Circular(8f, 8f), -way * 0.01f, WhistleBreath.Note, 20));
                }

                // from the other end of the world it is there in a third of a second
                creature.Center += far > 4f ? way * Math.Min(1f, Math.Max(0.2f, 14f / far)) : way;
                creature.velocity = new Vector2(0f, Math.Min(0f, player.velocity.Y));
            }

            if (all && !arrived)
            {
                arrived = true;
                ParticleBursts.Ring(player.Center, WhistleBreath.Note, 14f, 70f, 18, 2);
            }
        }

        // Over each, a small shield of the whistle's green.
        public override bool PreDraw(ref Color lightColor)
        {
            float strong = MathHelper.Clamp(Math.Min(Age / 10f, Projectile.timeLeft / 20f), 0f, 1f);

            // (its last half second it blinks: they will be hurt again)
            if (Projectile.timeLeft < 40 && Projectile.timeLeft / 6 % 2 == 0)
            {
                strong *= 0.4f;
            }

            ArtCells.Begin();

            foreach (Projectile creature in pack)
            {
                float wide = creature.width / 2f + 9f, tall = creature.height / 2f + 8f;

                for (int i = 0; i < 40; i++)
                {
                    float a = MathHelper.TwoPi * i / 40f, run = (i + Age / 2) % 20 / 20f;
                    ArtCells.Dot(creature.Center + new Vector2((float)Math.Cos(a) * wide, (float)Math.Sin(a) * tall), Glow(run < 0.2f ? Color.White : WhistleBreath.Note, strong * (run < 0.2f ? 0.9f : 0.45f)));
                }
            }

            ArtCells.End(Color.White, Color.Transparent);
            return false;
        }
    }
}
