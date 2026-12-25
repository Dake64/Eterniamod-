using System;
using System.IO;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Infinity
{
    // THE LOOPSTAFF'S RING (D-077, 2026-12-24): it flies out through the foes and comes back through them, and it
    // does not come back to you: it comes down a step from where you are, where you are walking or, if you stand, to one side and then the other, and
    // the place is marked. Be there, and you catch it: half its mana back, and the next ring goes hotter.
    // Miss it, and it lies there a moment and is gone, and the heat with it.
    //
    // ai[0]: its heat, 0 to MostHeat. ai[1]: over 0, the ticks it still goes out; -1 coming down; -2 lying there. ai[2]:
    // the mana a catch hands back.
    public class LoopRing : InfinitySpell
    {
        private const int LieTicks = 26;

        private Vector2 mark;

        protected override int Lasts => 240;

        protected override int Size => 30;

        private int Heat => Math.Clamp((int)Projectile.ai[0], 0, Loopstaff.MostHeat);

        private float Speed => Loopstaff.RingSpeed * (1f + 0.12f * Heat);

        private bool Out => State > 0f;

        private bool Lying => State == -2f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        public override bool? CanDamage() => Lying ? false : null;

        protected override void Lives()
        {
            Projectile.rotation += 0.42f * (Projectile.velocity.X < 0f ? -1f : 1f);
            Lighting.AddLight(Projectile.Center, new Vector3(0.2f, 0.7f, 0.58f) * (0.7f + 0.2f * Heat));

            if (Out)
            {
                if (--State <= 0f)
                {
                    State = 0.5f;       // (every client waits for the caster's word)

                    if (Mine)
                    {
                        Turns();
                    }
                }

                Trail();
                return;
            }

            Projectile.tileCollide = false;

            if (State == -1f)
            {
                Vector2 to = mark - Projectile.Center;
                float speed = Math.Min(Speed * 1.15f, Math.Max(6f, to.Length()));
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, to.SafeNormalize(Vector2.UnitY) * speed, 0.2f);
                Trail();

                if (Mine && (to.Length() < 24f || Catches() && Vector2.Distance(Projectile.Center, Owner.Center) < 40f))
                {
                    if (Catches())
                    {
                        Caught();
                    }
                    else
                    {
                        State = -2f;
                        Projectile.Center = mark;
                        Projectile.velocity = Vector2.Zero;
                        Projectile.timeLeft = LieTicks;
                        Projectile.netUpdate = true;
                        SoundEngine.PlaySound(SoundID.Item56 with { Volume = 0.4f, Pitch = -0.3f }, Projectile.Center);
                    }
                }

                return;
            }

            Projectile.velocity = Vector2.Zero;

            if (Mine && Lying)
            {
                if (Catches())
                {
                    Caught();
                }
                else if (Projectile.timeLeft <= 2)
                {
                    (Owner.HeldItem.ModItem as Loopstaff)?.Missed();
                }
            }
        }

        // It strikes them all again on the way back, and says where it will come down.
        private void Turns()
        {
            float step = Math.Abs(Owner.velocity.X) > 1.5f ? MathHelper.Clamp(Owner.velocity.X * 24f, -Loopstaff.MarkFar, Loopstaff.MarkFar) : ((Owner.HeldItem.ModItem as Loopstaff)?.NextSide() ?? Owner.direction) * Loopstaff.MarkStep;
            mark = Owner.Center + new Vector2(step, 0f);

            if (!Collision.CanHitLine(Owner.Center, 0, 0, mark, 0, 0))
            {
                mark = Owner.Center;
            }

            State = -1f;
            Anew();
            Projectile.netUpdate = true;
        }

        private bool Catches() => Owner.active && !Owner.dead && Math.Abs(Owner.Center.X - mark.X) < Loopstaff.CatchReach && Math.Abs(Owner.Center.Y - mark.Y) < Loopstaff.CatchReach * 1.6f;

        private void Caught()
        {
            PureMana.GiveBack(Owner, (int)Projectile.ai[2], 0f);
            (Owner.HeldItem.ModItem as Loopstaff)?.Caught();
            Projectile.localAI[2] = 1f;
            SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.55f, Pitch = -0.2f + 0.25f * Heat }, Owner.Center);
            ParticleBursts.Ring(Owner.Center, PureMana.Green[1], 36f, 10f, 14, 2);
            ParticleBursts.Sparks(Owner.Center, PureMana.Green[0], 10, 4f, 18);
            Projectile.Kill();
        }

        private void Trail()
        {
            if (!Main.dedServ && Age % 2 == 0)
            {
                Vector2 off = Projectile.rotation.ToRotationVector2() * 13f;
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + off, -Projectile.velocity * 0.06f, Heat > 1 && Main.rand.NextBool() ? PureMana.Gold[1] : PureMana.Green[1], 18));
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Out)
            {
                State = Math.Min(State, 1f);
                Projectile.velocity = -oldVelocity * 0.5f;
            }

            return false;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= 1f + Loopstaff.HeatShare * Heat;

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone) => ShotFx.Shards(target.Center, PureMana.Green[1], 6, 3.4f, 0.1f, 20);

        public override void SendExtraAI(BinaryWriter writer) => writer.WriteVector2(mark);

        public override void ReceiveExtraAI(BinaryReader reader) => mark = reader.ReadVector2();

        public override void OnKill(int timeLeft)
        {
            if (Projectile.localAI[2] == 0f)
            {
                ShotFx.Shards(Projectile.Center, PureMana.Green[2], 10, 2.4f, 0.1f, 26);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (State < 0f)
            {
                Mark();
            }

            Vector2 at = Projectile.Center;
            float fade = Lying ? MathHelper.Clamp(Projectile.timeLeft / 12f, 0f, 1f) : 1f, turn = Projectile.rotation, r = 14f + Heat;
            Color hot = Heat == 0 ? PureMana.Green[1] : Color.Lerp(PureMana.Green[1], PureMana.Gold[1], Heat / (float)Loopstaff.MostHeat);
            ShotFx.Halo(at, Heat > 1 ? PureMana.Gold[2] : PureMana.Green[2], 1 + Heat / 2, 0.35f * fade);
            ArtCells.Begin();
            Mage.SpellArt.Cells(at, r + 5f, r + 5f, (dx, dy) =>
            {
                float away = (float)Math.Sqrt(dx * dx + dy * dy), angle = (float)Math.Atan2(dy, dx) - turn;

                // two strands that wind round each other, all the way round: a ring with no end
                float twist = 3f * (float)Math.Sin(angle * 4f), a = Math.Abs(away - r - twist), b = Math.Abs(away - r + twist);

                if (Math.Min(a, b) > 2.3f)
                {
                    return Color.Transparent;
                }

                bool over = Math.Cos(angle * 4f) > 0f ? a <= 2.3f : b > 2.3f;
                float d = over ? a : b;
                return d < 0.9f ? PureMana.Green[0] : over ? hot : PureMana.Green[2];
            });
            ArtCells.End(Color.White, PureMana.Green[3], fade);
            return false;
        }

        // Where it will come down: a hoop of light on the ground that closes as it comes.
        private void Mark()
        {
            float far = Lying ? 0f : MathHelper.Clamp(Vector2.Distance(Projectile.Center, mark) / 320f, 0f, 1f);
            Vector2 foot = mark + new Vector2(0f, Owner.height / 2f - 3f);
            Color tone = Lying ? PureMana.Gold[1] : PureMana.Green[1];
            ArtCells.Begin();

            for (int hoop = 0; hoop < 2; hoop++)
            {
                float wide = hoop == 0 ? Loopstaff.CatchReach * 0.62f : Loopstaff.CatchReach * (0.62f + 1.1f * far);

                for (int i = 0; i < 72; i++)
                {
                    if (hoop == 1 && i % 6 > 2)
                    {
                        continue;
                    }

                    float a = MathHelper.TwoPi * i / 72f + (hoop == 1 ? Age * 0.06f : 0f);
                    ArtCells.Dot(foot + new Vector2((float)Math.Cos(a) * wide, (float)Math.Sin(a) * wide * 0.24f), hoop == 0 ? PureMana.Green[0] : tone);
                }
            }

            // an arrow over it, nodding
            Vector2 tip = foot - new Vector2(0f, 16f + 3f * (float)Math.Sin(Age * 0.3f));

            for (int i = 0; i < 4; i++)
            {
                ArtCells.Line(tip + new Vector2(-i * 2f, -i * 2f), tip + new Vector2(i * 2f, -i * 2f), tone);
            }

            ArtCells.End(Color.White, PureMana.Green[3], 0.85f);
        }
    }
}
