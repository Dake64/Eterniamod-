using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Warrior;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Projectiles.Warrior.Moves
{
    // THE TITAN'S GUTCLEAVER FALLS (D-077): on the ground it chops, and heaves itself out of the hole it
    // made. The right click is the titan's fall: a leap if the feet are on the ground, then straight down
    // behind the blade, faster than anyone falls, and the higher it came from the wider the ground breaks
    // (Finishers.RuneQuake to both sides). The swordsman takes no harm from that fall.
    //
    // ai[0]: 0 the chop, 1 the heave, 2 the leap, 3 the fall, 4 the landing. velocity.X: how many tiles
    // it fell (the swordsman's client says it, the server throws the foes with it).
    public class TitanDrop : HeldMove
    {
        public const int Leap = 2, Fall = 3, Land = 4;

        private static readonly Color Rune = new Color(255, 190, 90);
        private static readonly Color Stone = new Color(150, 122, 92);

        private int Kind => (int)Projectile.ai[0];
        private float Fallen => Projectile.velocity.X;

        private int shown = -1;
        private int air;
        private bool landed;
        private float top;

        protected override bool Wields(Item item) => item.ModItem is TitansGutcleaver;

        protected override bool Waits => Kind == Leap || Kind == Fall;

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = Kind == 1 ? -0.4f : -0.6f }, Owner.Center);
            top = Owner.Bottom.Y;

            // off the ground: up first
            if (Kind == Leap && Projectile.owner == Main.myPlayer)
            {
                if (Owner.velocity.Y == 0f)
                {
                    Owner.velocity.Y = -TitansGutcleaver.LeapSpeed * Owner.gravDir;
                }
                else
                {
                    Turn(Fall);
                }
            }
        }

        private void Turn(int kind)
        {
            Projectile.ai[0] = kind;
            Projectile.netUpdate = true;
        }

        protected override void Move()
        {
            Reach = SwordReach;
            float back = -MathHelper.PiOver2 - Facing * 0.7f;

            switch (Kind)
            {
                case 0:
                {
                    float down = EaseOut(Span(0.34f, 0.6f));
                    Angle = back - Facing * 0.2f * Span(0f, 0.3f) + Facing * (0.2f + MathHelper.PiOver2 + 0.7f + 0.6f) * down;
                    Hand = Shoulder + new Vector2(Facing * MathHelper.Lerp(-2f, 12f, down), MathHelper.Lerp(-12f, 6f, down));
                    break;
                }

                case 1:
                {
                    // out of the ground, all back and legs
                    float up = Span(0.25f, 0.8f);
                    up *= up;
                    Angle = back + Facing * (MathHelper.PiOver2 + 0.7f + 0.6f) * (1f - up) + Facing * 0.05f * (float)Math.Sin(Age * 1.6f) * (1f - up);
                    Hand = Shoulder + new Vector2(Facing * MathHelper.Lerp(12f, -2f, up), MathHelper.Lerp(6f, -12f, up));
                    break;
                }

                case Leap:
                case Fall:
                    Airborne(back);
                    break;

                case Land:
                    if (!landed)
                    {
                        // the blow, on every client: what is left of the use is standing up from it
                        landed = true;
                        Projectile.localAI[0] = (float)Math.Ceiling(Duration * 0.4f);
                        Again();
                    }

                    Angle = MathHelper.PiOver2 - Facing * 0.35f;
                    Hand = Shoulder + new Vector2(Facing * 12f, 6f);
                    break;
            }
        }

        private void Airborne(float back)
        {
            air++;
            bool falls = Kind == Fall;
            float set = falls ? 1f : EaseOut(air / 14f);
            Angle = MathHelper.Lerp(back, back - Facing * 0.35f, set);
            Hand = Shoulder + new Vector2(-Facing * 2f, -14f);

            if (falls)
            {
                // the blade goes first
                Angle = MathHelper.PiOver2 - Facing * 0.12f;
                Hand = Shoulder + new Vector2(Facing * 6f, 10f);
            }

            if (Projectile.owner != Main.myPlayer)
            {
                return;
            }

            Owner.fallStart = (int)(Owner.position.Y / 16f);

            if (!falls)
            {
                if ((air > 4 && Owner.velocity.Y * Owner.gravDir >= -1f) || air > 45)
                {
                    top = Owner.Bottom.Y;
                    air = 0;
                    Turn(Fall);
                }

                return;
            }

            TitanDropPlayer drop = Owner.GetModPlayer<TitanDropPlayer>();
            drop.Fall();

            // the ground: it lands, and only now does the use run out
            if ((drop.Pushed && Owner.velocity.Y == 0f) || air > TitansGutcleaver.LongestFall)
            {
                Projectile.velocity.X = MathHelper.Clamp(Math.Abs(Owner.Bottom.Y - top) / 16f, 0f, 60f);
                Turn(Land);
                Move();
                Owner.itemAnimation = Owner.itemTime = Duration - Age + 1;
            }
        }

        protected override bool Cuts => Kind switch
        {
            0 => T >= 0.36f && T <= 0.75f,
            1 => T >= 0.45f && T <= 0.9f,
            Land => T <= 0.62f,
            _ => false,
        };

        protected override float Width => 36f;

        // The landing strikes all around the feet; the blade, along itself.
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            Kind == Land ? CircleHits(targetHitbox, Owner.Bottom, Crater) : BladeHits(targetHitbox);

        private float Crater => Math.Min(TitansGutcleaver.MostCrater, 56f + 4f * Fallen);

        // Stamped flat, or thrown up by the heave and by the landing.
        protected override Vector2? Throws(NPC target) => Kind == 1 || Kind == Land ? new Vector2(Facing * 2f, -8f) : null;

        protected override int StopTicks(NPC.HitInfo hit) => Kind == Land ? 0 : 5;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            if (Kind == Land)
            {
                modifiers.SourceDamage *= TitansGutcleaver.FallDamage(Fallen);
            }
        }

        protected override void Effects()
        {
            if (Kind == Fall)
            {
                for (int i = 0; i < 2; i++)
                {
                    ParticleSystem.Spawn(new PixelParticle(Owner.Bottom + Main.rand.NextVector2Circular(18f, 10f), new Vector2(0f, -4f), Rune, 14));
                }
            }

            if (Kind == 0 && Reaches(0.5f))
            {
                Quake(1, Point);
            }

            if (Kind == Land && shown != Land)
            {
                float hard = MathHelper.Clamp(Fallen / 25f, 0f, 1f);
                SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.5f, Volume = 0.8f }, Owner.Bottom);
                SoundEngine.PlaySound(SoundID.Item70 with { Pitch = -0.3f, Volume = 0.7f }, Owner.Bottom);
                ParticleBursts.Ring(Owner.Bottom, Rune, 10f, Crater + 14f, 20, 3);
                ParticleBursts.Puff(Owner.Bottom, Stone, 14, 44);
                ShotFx.Shards(Owner.Bottom, Stone, 22, 7f + 3f * hard, 0.3f, 44, glowing: false, size: 2);
                ShotFx.Shards(Owner.Bottom, Rune, 12, 6f, 0.2f, 34);
                ShotFx.Punch(Owner.Bottom, 6f + 4f * hard, 16);
                Quake(-1, Owner.Bottom);
                Quake(1, Owner.Bottom);
            }

            shown = Kind;
        }

        // The runes ahead; on the landing, to each side.
        private void Quake(int side, Vector2 at)
        {
            if (Projectile.owner != Main.myPlayer)
            {
                return;
            }

            float aim = Projectile.ai[2];

            if (Kind == Land)
            {
                Projectile.ai[2] = side > 0 ? 0f : MathHelper.Pi;       // a strike takes its side from the aim
            }

            HeldFinisher.Spawn<RuneQuake>(Owner, Projectile, at + new Vector2(Kind == Land ? side * 24f : 0f, 0f), (int)(Projectile.damage * TitansGutcleaver.QuakeShare + 0.5f));
            Projectile.ai[2] = aim;
        }

        protected override void DrawMove(Color light)
        {
            if (Kind == Fall)
            {
                // the weight of the sky behind it
                Vector2 at = Owner.Top - new Vector2(0f, 10f);
                float tall = Math.Min(120f, 24f + air * 14f);
                ArtCells.Begin();
                ArtCells.Strip(at, -Vector2.UnitY, tall, 22f, (s, b) =>
                {
                    float f = s / tall;
                    float off = Math.Abs(b) / (22f * (1f - 0.5f * f));
                    return off > 1f || ((int)(b / 4f) + 8) % 2 == 0 ? Color.Transparent : new Color(Rune.R, Rune.G, Rune.B, 0) * ((1f - f) * (1f - off) * 0.8f);
                });
                ArtCells.End(Color.White, Color.Transparent);
            }
            else if (Cuts)
            {
                DrawGhosts(Rune, 3, 0.18f, 0.35f);
            }

            DrawSword(light);

            if (Kind >= Leap)
            {
                DrawSword(new Color(Rune.R, Rune.G, Rune.B, 0), opacity: Kind == Fall ? 0.6f : 0.6f * (1f - T));
            }
        }
    }
}
