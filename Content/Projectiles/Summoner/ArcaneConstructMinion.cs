using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Globals;
using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Guardian;

namespace Eternia.Content.Projectiles.Summoner
{
    // A soldier fused with a wisp and bound into matter. The last pre-Hardmode legionnaire.
    // BALLAST: slower, but its blows weigh the foe down -- 2 s of the mod's chill.
    // THE STONE THAT FALLS (D-077, 2026-12-25; every ground pound since Mario's): it goes up over the foe, hangs there a
    // moment and drops with all its weight; the ground quakes where it lands (ConstructCore.QuakeReach), and a row of them
    // comes down one after another.
    public class ArcaneConstructMinion : LegionMinion
    {
        public const int AttackTicks = 36;
        public const int BallastTicks = 120;

        private const float Height = 128f;
        private const float FallSpeed = 26f;
        private const int LongestFall = 20;
        private const int Rests = 7;
        private const int QuakeShows = 20;

        public static readonly Color Pale = new Color(222, 250, 255);
        public static readonly Color Cyan = new Color(104, 214, 244);

        private bool falling;
        private int landed;
        private int shows;
        private Vector2 crater;

        public override int AttackInterval => AttackTicks;
        protected override Vector2 Bulk => new Vector2(48f, 50f);
        public override float MoveSpeed => 8.5f;
        public override float Inertia => 13f;

        protected override float OwnLight => 0.3f;

        // A stone with somewhere to be: slowly along the ground, and a hop now and then, that ends in a little dust.
        protected override SummonHabit Habit => Manner;
        private static readonly SummonHabit Manner = new() { OnFoot = true, Far = 160f, High = 10f, Pace = 1.4f, Loose = 20f, Least = 40, Most = 130 };
        private const int HopTicks = 22;

        protected override Vector2 Shift => new Vector2(0f, -30f * (float)Math.Sin(MathHelper.Pi * Through(HopTicks)));

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 34;
            Projectile.height = 34;
        }

        protected override void Fight(Player player, NPC target)
        {
            if (falling)
            {
                Projectile.velocity = new Vector2(MathHelper.Clamp((target.Center.X - Projectile.Center.X) * 0.25f, -7f, 7f), FallSpeed);
                float ground = ShieldGround.Floor(Projectile.Center.X, target.Bottom.Y - 4f, 2, 5) ?? target.Bottom.Y + 6f;

                if (Projectile.Bottom.Y + FallSpeed >= ground)
                {
                    Land(ground);
                }

                return;
            }

            if (landed > 0)
            {
                landed--;
                Projectile.velocity = Vector2.Zero;
                return;
            }

            // over it, side by side with the others
            Vector2 over = target.Top + new Vector2((Rank - (Ranks - 1) / 2f) * Math.Min(34f, 130f / Ranks), -Height - 18f * (Rank % 2));
            Glide(over, 21f, 0.34f);

            if (Ready && Math.Abs(Projectile.Center.X - over.X) < 30f && Projectile.Center.Y < target.Top.Y - Height * 0.45f)
            {
                falling = true;
                Strike(LongestFall);
            }
        }

        private void Land(float ground)
        {
            falling = false;
            landed = Rests;
            shows = QuakeShows;
            Projectile.velocity = Vector2.Zero;
            Projectile.position.Y = ground - Projectile.height;
            crater = new Vector2(Projectile.Center.X, ground);
            Ends(3);

            if (Main.dedServ)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.3f, Volume = 0.35f }, crater);
            SoundEngine.PlaySound(SoundID.Tink with { Pitch = -0.6f, Volume = 0.7f }, crater);
            ParticleBursts.Puff(crater, new Color(150, 160, 176), 3, 26);
            ShotFx.Shards(crater - new Vector2(0f, 6f), Cyan, 5, 4.5f, 0.24f, 24);
            ShotFx.Punch(crater, 1.4f, 6);
        }

        protected override void Spent()
        {
            falling = false;
            Projectile.velocity *= 0.35f;
        }

        protected override float Lean => 0f;

        // Landed, it strikes all along the ground it shook.
        public override void ModifyDamageHitbox(ref Rectangle hitbox)
        {
            if (landed > 0)
            {
                hitbox.Inflate((int)ConstructCore.QuakeReach - hitbox.Width / 2, 6);
            }
        }

        protected override void LegionAI(NPC target)
        {
            shows = Math.Max(0, shows - 1);

            if (Antic == HopTicks && !Main.dedServ)
            {
                ParticleBursts.Puff(Projectile.Bottom + new Vector2(0f, 6f), new Color(150, 160, 176), 2, 18);
            }
            Lighting.AddLight(Projectile.Center, Cyan.ToVector3() * 0.3f);
        }

        // As it drops, the air it leaves over it; on the ground, the crack it opened running out to both sides.
        protected override void Behind(Color light)
        {
            if (falling)
            {
                for (int i = 3; i > 0; i--)
                {
                    Sheet(Projectile.Center - new Vector2(0f, 20f * i), light * (0.42f - 0.11f * i), Projectile.frame);
                }

                ArtCells.Begin();

                for (int i = -2; i <= 2; i++)
                {
                    float top = 60f + 26f * ((i * 7 + 14) % 3);
                    ArtCells.Line(Projectile.Top + new Vector2(i * 7f, 2f), Projectile.Top + new Vector2(i * 7f, -top), (i % 2 == 0 ? Pale : Cyan) with { A = 0 } * 0.5f);
                }

                ArtCells.End(Color.White, Color.Transparent);
            }

            if (shows <= 0)
            {
                return;
            }

            float t = 1f - shows / (float)QuakeShows, far = ConstructCore.QuakeReach * (1f - (1f - t) * (1f - t));
            ArtCells.Begin();

            for (int side = -1; side <= 1; side += 2)
            {
                for (float s = 10f; s <= far; s += 2f)
                {
                    int cell = (int)(s / 2f);
                    float heave = 9f * (float)Math.Exp(-Math.Abs(s - far) * 0.07f) * (1f - t);
                    float up = heave + 2f * ((cell * 5 + side + 3) % 3 == 0 ? 1f : 0f);
                    ArtCells.Line(crater + new Vector2(side * s, 0f), crater + new Vector2(side * s, -up), cell % 7 < 2 ? Pale : Cyan);
                }
            }

            ArtCells.End(Color.White, new Color(24, 52, 84), 1f - t * t);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // The mod's own chill (40% less movement, bosses 15%): until 2026-12-06 this was
            // vanilla's Slow, a PLAYER debuff that did nothing to a foe.
            ElementalStatusGlobalNPC.Chill(target, deep: false, BallastTicks);
        }
    }
}
