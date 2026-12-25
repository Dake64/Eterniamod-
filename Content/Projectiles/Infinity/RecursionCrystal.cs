using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Infinity
{
    // THE RECURSION SCEPTER'S CRYSTAL (D-077, 2026-12-24): a diamond with a diamond in it, and another in that. The
    // right button splits every one in the air in two, smaller, and again, and again: one, two, four,
    // eight. Each leaves the line it flew behind it for a while, so what you draw is a tree.
    //
    // ai[0]: how many times it has been split. ai[1]: 1 when it is done, and only its branch is left. ai[2]: which way
    // it was thrown aside (for the few ticks before it seeks).
    public class RecursionCrystal : InfinitySpell
    {
        private const int FadeTicks = 26;
        private const int MostPoints = 60;

        private readonly Vector2[] branch = new Vector2[MostPoints];
        private int points;

        protected override int Lasts => 100;

        protected override int Size => 14;

        protected override int MostFoes => 1;

        private int Depth => (int)Projectile.ai[0];

        private bool Done => State > 0f;

        private float Radius => 13f * (float)Math.Pow(0.8f, Depth);

        private static readonly List<Projectile> flying = new();

        // A player's crystals that can be split once more.
        public static List<Projectile> Of(Player player)
        {
            flying.Clear();
            int type = ModContent.ProjectileType<RecursionCrystal>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.type == type && p.ai[1] == 0f && p.ai[0] < RecursionScepter.MostDepth)
                {
                    flying.Add(p);
                }
            }

            return flying;
        }

        // On the caster's client: this one is two.
        public void Split(float share)
        {
            float speed = Math.Max(11f, Projectile.velocity.Length());

            for (int side = -1; side <= 1; side += 2)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis("Recursion"), Projectile.Center, Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(side * RecursionScepter.Fork) * speed, Type,
                    Math.Max(1, (int)(Projectile.damage * share + 0.5f)), Projectile.knockBack * 0.7f, Projectile.owner, Depth + 1, 0f, side);
            }

            Finish();
        }

        private void Finish()
        {
            if (Done)
            {
                return;
            }

            State = 1f;
            Projectile.velocity = Vector2.Zero;
            Projectile.timeLeft = FadeTicks;
            Projectile.netUpdate = true;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        public override bool? CanDamage() => Done ? false : null;

        protected override void Begins()
        {
            Remember();

            if (Depth > 0)
            {
                ShotFx.Twinkle(Projectile.Center, PureMana.Rose[0], 7 - Depth, 12, diagonal: true);
                ParticleBursts.Sparks(Projectile.Center, PureMana.Rose[1], 5, 3f, 14);
            }
        }

        private void Remember()
        {
            if (points < MostPoints)
            {
                branch[points++] = Projectile.Center;
            }
        }

        protected override void Lives()
        {
            if (Done)
            {
                if (Projectile.localAI[1]++ == 0f)
                {
                    Remember();
                    Projectile.timeLeft = FadeTicks;
                }

                return;
            }

            if (Age % 2 == 0)
            {
                Remember();
            }

            // thrown aside, then round to the nearest foe, tighter and tighter
            if (Depth > 0 && Age > 5)
            {
                NPC foe = Nearest(Projectile.Center, 560f);

                if (foe != null)
                {
                    float most = MathHelper.Clamp((Age - 5) * 0.022f, 0f, 0.34f);
                    float turn = MathHelper.WrapAngle((foe.Center - Projectile.Center).ToRotation() - Projectile.velocity.ToRotation());
                    Projectile.velocity = Projectile.velocity.RotatedBy(MathHelper.Clamp(turn, -most, most));
                }
            }

            Projectile.rotation += 0.12f * (Projectile.ai[2] == 0f ? 1f : Projectile.ai[2]);
            Lighting.AddLight(Projectile.Center, new Vector3(0.75f, 0.3f, 0.62f) * (1f - 0.18f * Depth));
        }

        // (a whole crystal breaks on a wall; a piece glances off it, for a while)
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Done)
            {
                return false;
            }

            if (Depth == 0 || Age > 70)
            {
                Breaks();
                return false;
            }

            if (Projectile.velocity.X != oldVelocity.X)
            {
                Projectile.velocity.X = -oldVelocity.X;
            }

            if (Projectile.velocity.Y != oldVelocity.Y)
            {
                Projectile.velocity.Y = -oldVelocity.Y;
            }

            Remember();
            ParticleBursts.Sparks(Projectile.Center, PureMana.Rose[1], 3, 2.4f, 10);
            return false;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone) => Breaks();

        private void Breaks()
        {
            SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.4f, Pitch = 0.1f + 0.2f * Depth, MaxInstances = 4 }, Projectile.Center);
            ShotFx.Shards(Projectile.Center, PureMana.Rose[1], 7 - Depth, 3.4f, 0.12f, 24);
            Finish();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // its branch
            float left = Done ? Projectile.timeLeft / (float)FadeTicks : 1f;
            ArtCells.Begin();

            for (int i = 1; i < points; i++)
            {
                ArtCells.Line(branch[i - 1], branch[i], PureMana.Rose[2], Depth == 0 ? 2 : 1);
            }

            if (!Done && points > 0)
            {
                ArtCells.Line(branch[points - 1], Projectile.Center, PureMana.Rose[1], Depth == 0 ? 2 : 1);
            }

            ArtCells.End(Color.White, Color.Transparent, 0.75f * left);

            if (Done)
            {
                return false;
            }

            // diamonds within diamonds: as many as it has splits left, and its heart
            float r = Radius, cos = (float)Math.Cos(Projectile.rotation), sin = (float)Math.Sin(Projectile.rotation);
            int rings = RecursionScepter.MostDepth - Depth;
            ShotFx.Halo(Projectile.Center, PureMana.Rose[2], 1, 0.4f);
            ArtCells.Begin();
            Mage.SpellArt.Cells(Projectile.Center, r * 1.5f, r * 1.5f, (dx, dy) =>
            {
                float x = Math.Abs(dx * cos + dy * sin), y = Math.Abs(dy * cos - dx * sin);
                float d = (x + y) / (r * 1.36f);

                if (d > 1f)
                {
                    return Color.Transparent;
                }

                if (d < 0.24f || rings == 0)
                {
                    return PureMana.Rose[0];
                }

                // a facet of light, a facet of glass
                float ring = d * (rings + 0.5f) % 1f;
                bool lit = dx + dy < 0f;
                return ring > 0.55f ? (lit ? PureMana.Rose[0] : PureMana.Rose[1]) : lit ? PureMana.Rose[2] : Color.Lerp(PureMana.Rose[2], PureMana.Rose[3], 0.6f);
            });
            ArtCells.End(Color.White, PureMana.Rose[3]);
            return false;
        }
    }
}
