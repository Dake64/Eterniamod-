using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Taming;

namespace Eternia.Content.Projectiles.Summoner.WhipMoves
{
    // A FLOWER OF THE WILDMEND LASH (D-077, 2026-12-25; Orihime): it opens where the lash cracks. A creature of yours
    // that passes over it is healed, and it closes for a second; the lash that passes over it bursts it, and its petals
    // cut the foes round it. ai[1]: 0 open, 1 bursting. ai[2]: which of the three kinds it is.
    public class WildmendFlower : WhipSpell
    {
        private const int RestTicks = 60;
        private const int BurstTicks = 18;
        private const float Touch = 34f;

        private static readonly Color[][] Petals =
        {
            new[] { new Color(255, 214, 226), new Color(244, 150, 186), new Color(190, 84, 134) },
            new[] { new Color(255, 246, 206), new Color(250, 210, 112), new Color(196, 140, 48) },
            new[] { new Color(232, 222, 255), new Color(178, 150, 240), new Color(112, 84, 184) },
        };

        private static readonly Color Leaf = new Color(96, 184, 92);
        private static readonly Color Stem = new Color(50, 118, 62);
        private static readonly Color Rim = new Color(34, 48, 32);

        private int rest;
        private int burst;

        protected override string Subclass => "Beast Tamer";
        protected override int Lasts => WildmendLash.FlowerTicks;
        protected override int MostFoes => 5;

        private bool Bursting => State == 1f;
        private Color[] Tones => Petals[(int)Projectile.ai[2] % Petals.Length];
        private Vector2 Heart => Projectile.Center + new Vector2((float)Math.Sin(Age * 0.04f + Projectile.identity) * 1.5f, -6f);

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Bursting && burst <= 4 ? base.CanDamage() : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Heart, WildmendLash.PetalReach);

        // The lash went over it (its owner's client).
        public void Burst()
        {
            State = 1f;
            Projectile.netUpdate = true;
        }

        public bool Ripe => State == 0f && Age > 24;

        protected override void Lives()
        {
            if (Age == 1 && !Main.dedServ)
            {
                ParticleBursts.Motes(Projectile.Center, Leaf, 4, 8f, 26);
            }

            Lighting.AddLight(Heart, Tones[1].ToVector3() * 0.25f);

            if (Bursting)
            {
                if (burst++ == 0)
                {
                    Projectile.timeLeft = BurstTicks;
                    Bursts();
                }

                return;
            }

            rest = Math.Max(0, rest - 1);

            if (Mine && rest == 0 && Age % 6 == 0)
            {
                Mends();
            }

            if (!Main.dedServ && Main.rand.NextBool(26))
            {
                ParticleSystem.Spawn(new PixelParticle(Heart + Main.rand.NextVector2Circular(10f, 6f), new Vector2(Main.rand.NextFloat(-0.2f, 0.2f), -0.3f), Tones[0], 44));
            }
        }

        // One of your creatures on it: its owner's client keeps their life (BeastTamingPlayer).
        private void Mends()
        {
            var taming = Owner.GetModPlayer<BeastTamingPlayer>();
            int type = ModContent.ProjectileType<TamedCreatureMinion>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile creature = Main.projectile[i];

                if (!creature.active || creature.owner != Projectile.owner || creature.type != type || !CircleHits(creature.Hitbox, Heart, Touch))
                {
                    continue;
                }

                TamedCreature kept = taming.FindCreature((int)creature.ai[1]);

                if (kept == null || kept.Fainted || !kept.Wounded)
                {
                    continue;
                }

                taming.Heal(kept, WildmendLash.FlowerHeal, creature);
                rest = RestTicks;
                ParticleBursts.Motes(creature.Center, Tones[0], 6, 16f, 34);
                return;
            }
        }

        private void Bursts()
        {
            if (Main.dedServ)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.Grass with { Pitch = 0.4f, Volume = 0.8f }, Heart);
            SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 0.7f, Volume = 0.25f }, Heart);
            ParticleBursts.Flash(Heart, Tones[0], 1, 3, 8);

            for (int i = 0; i < 10; i++)
            {
                Vector2 way = (MathHelper.TwoPi * i / 10f + 0.2f).ToRotationVector2();
                ParticleSystem.Spawn(new PixelParticle(Heart + way * 20f, way * 2.6f + new Vector2(0f, -0.4f), Tones[i % 2], 34, 2));
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color[] tones = Tones;
            float open = MathHelper.Clamp(Age / 20f, 0f, 1f) * (rest > 0 ? 0.45f + 0.55f * (1f - rest / (float)RestTicks) : 1f);
            float going = MathHelper.Clamp(Projectile.timeLeft / 30f, 0f, 1f);
            Vector2 heart = Heart;

            if (Bursting)
            {
                // ten petals fly out as blades and turn as they go
                float t = MathHelper.Clamp(burst / (float)BurstTicks, 0f, 1f), far = WildmendLash.PetalReach * (1f - (1f - t) * (1f - t));
                ArtCells.Begin();

                for (int i = 0; i < 10; i++)
                {
                    float a = MathHelper.TwoPi * i / 10f + t * 0.9f;
                    Vector2 at = heart + a.ToRotationVector2() * far, way = (a + 0.9f).ToRotationVector2();
                    Color tone = tones[i % 2];
                    ArtCells.Strip(at - way * 9f, way, 18f, 5f, (u, v) => Math.Abs(v) > 4.6f * (float)Math.Sin(MathHelper.Pi * u / 18f) ? Color.Transparent : v < 0f ? tone : tones[2]);
                }

                ArtCells.End(Color.White, Color.Transparent, 1f - t * t);
                return false;
            }

            Vector2 foot = Projectile.Center + new Vector2(0f, 14f);
            ArtCells.Begin();
            Petal(heart, open, tones);
            ArtCells.Line(foot, heart + new Vector2(0f, 4f), Stem, 2);
            ArtCells.Line(foot - new Vector2(0f, 6f), foot + new Vector2(-9f, -11f), Leaf, 2);
            ArtCells.Line(foot - new Vector2(0f, 4f), foot + new Vector2(8f, -9f), Leaf, 2);
            ArtCells.End(LitAt(Projectile.Center, 0.55f), Rim, going);
            return false;
        }

        // Five petals round a golden heart, opening from a bud.
        private static void Petal(Vector2 heart, float open, Color[] tones)
        {
            ArtCells.Dot(heart, new Color(255, 236, 150), 3);

            for (int i = 0; i < 5; i++)
            {
                float a = MathHelper.Lerp(-MathHelper.PiOver2, -MathHelper.PiOver2 + MathHelper.TwoPi * i / 5f, open);
                Vector2 way = a.ToRotationVector2();
                float length = MathHelper.Lerp(8f, 13f, open);
                ArtCells.Strip(heart + way * 2f, way, length, 6f, (u, v) =>
                {
                    float wide = 5.4f * (float)Math.Sin(MathHelper.Pi * MathHelper.Clamp(0.16f + 0.84f * u / length, 0f, 1f)) * MathHelper.Lerp(0.6f, 1f, open);
                    return Math.Abs(v) > wide ? Color.Transparent : u < length * 0.3f ? tones[2] : way.X * -v + way.Y * 0.5f < 0.6f ? tones[0] : tones[1];
                });
            }
        }
    }
}
