using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Infinity
{
    // THE CODEX OF THE INFINITE'S GATES (D-077, 2026-12-24): held, golden gates open behind you, one after
    // another, nine at most, and out of each looks the head of a weapon of pure mana -- all of the arsenal, the
    // Codex its last page. Let go, and they rain on the cursor. With the nine open, holding on lets them go
    // one at a time, and the gate fills again.
    public class InfiniteGates : HeldSpell
    {
        // Where each opens, from your shoulder: behind you and above.
        private static readonly Vector2[] Places =
        {
            new(-44f, -34f), new(-26f, -86f), new(-84f, -62f), new(-66f, -118f), new(-104f, -10f),
            new(-126f, -92f), new(-22f, -140f), new(-106f, -148f), new(-150f, -44f),
        };

        private readonly int[] opened = new int[CodexOfTheInfinite.MostGates];
        private int thrown;

        protected override bool HasElement => false;

        protected override int Lasts => 60;

        protected override int Size => 16;

        // (a tap is one whole use, and two gates)
        protected override int AtLeast => Beat;

        protected override bool Holds(Item item) => item.ModItem is CodexOfTheInfinite;

        private int Loosed => (int)Projectile.localAI[1];

        // How many stand open: one every half use; the first opens as you begin, but counts when it is whole.
        private int Open => Math.Min(CodexOfTheInfinite.MostGates, (int)(Uses / CodexOfTheInfinite.GateUses));

        public int Gates => Open;

        public override bool? CanDamage() => false;

        private Vector2 PlaceOf(int i)
        {
            Vector2 place = Places[i];
            return Owner.MountedCenter + new Vector2(place.X * Owner.direction, place.Y + 3f * (float)Math.Sin(Age * 0.06f + i * 1.3f));
        }

        protected override void Goes()
        {
            Projectile.Center = Owner.MountedCenter;
            Projectile.velocity = Vector2.Zero;
            int open = Open;

            for (int i = 0; i < opened.Length; i++)
            {
                bool there = i <= open && (Held || i < open);

                if (there && opened[i]++ == 0 && !Main.dedServ)
                {
                    SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.3f, Pitch = -0.4f + 0.09f * i }, PlaceOf(i));
                }

                if (opened[i] > 0)
                {
                    Lighting.AddLight(PlaceOf(i), new Vector3(0.7f, 0.5f, 0.2f));
                }
            }

            if (Held)
            {
                // nine, and still held: one goes at every third of a beat
                if (open >= CodexOfTheInfinite.MostGates && ++Projectile.localAI[2] >= Math.Max(1f, Beat / (float)CodexOfTheInfinite.HeldThrows))
                {
                    Projectile.localAI[2] = 0f;
                    Throw(thrown++ % CodexOfTheInfinite.MostGates, 1f);
                }

                return;
            }

            // let go: all of them, a breath apart
            if (Projectile.localAI[1]++ % CodexOfTheInfinite.RainGap == 0f)
            {
                int i = (Loosed - 1) / CodexOfTheInfinite.RainGap;

                if (i >= open)
                {
                    Projectile.Kill();
                    return;
                }

                Throw(i, CodexOfTheInfinite.RainShare(open));
            }
        }

        private void Throw(int i, float share)
        {
            Vector2 from = PlaceOf(i);
            opened[i] = Held ? -4 : -999;
            ParticleBursts.Ring(from, PureMana.Gold[1], 6f, 26f, 12, 2);

            if (Mine)
            {
                Vector2 to = Main.MouseWorld + new Vector2(Hash(Loosed + i * 13) - 0.5f, Hash(Loosed + i * 29) - 0.5f) * 40f - from;
                int made = Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, to.SafeNormalize(Vector2.UnitX) * CodexOfTheInfinite.ArmSpeed, Terraria.ModLoader.ModContent.ProjectileType<GateArm>(),
                    Math.Max(1, (int)(Projectile.damage * share + 0.5f)), Projectile.knockBack, Projectile.owner, i);
                _ = made;
            }

            SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.55f, Pitch = 0.2f + 0.05f * i, MaxInstances = 6 }, from);
        }

        protected override void LetGo()
        {
            Projectile.timeLeft = CodexOfTheInfinite.MostGates * CodexOfTheInfinite.RainGap + 10;
            SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.4f, Pitch = 0.3f }, Owner.Center);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 way = Aim;

            for (int i = 0; i < opened.Length; i++)
            {
                float grown = MathHelper.Clamp(opened[i] / 11f, 0f, 1f);

                if (grown > 0f)
                {
                    Gate(PlaceOf(i), way, grown, i);
                }
            }

            return false;
        }

        // A gate seen edge on to the way it throws: rings of gold that run outward like water, a bright eye, and the
        // weapon looking out of it.
        private void Gate(Vector2 at, Vector2 way, float grown, int i)
        {
            Vector2 side = way.RotatedBy(MathHelper.PiOver2);
            float tall = 25f * grown, thin = tall * 0.42f;
            Color[] gold = PureMana.Gold;
            SpellArt.Fill(at, tall + 2f, tall + 2f, (dx, dy) =>
            {
                float s = (dx * way.X + dy * way.Y) / thin, b = (dx * side.X + dy * side.Y) / tall, d = (float)Math.Sqrt(s * s + b * b);

                if (d > 1f)
                {
                    return Color.Transparent;
                }

                float ring = (float)Math.Sin(d * 13f - Age * 0.24f - i);
                return d > 0.88f ? gold[1] : d < 0.2f ? gold[0] : ring > 0.8f ? gold[0] : ring > 0f ? gold[1] : Veil(gold[2], 0.85f);
            }, 0.95f * grown);
            GateArm.Draw(i, at + way * (16f * grown - 4f), way.ToRotation(), MathHelper.Clamp(opened[i] / 20f, 0f, 1f), 0.5f + 0.35f * grown);
        }
    }
}
