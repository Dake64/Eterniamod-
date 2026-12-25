using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Mage
{
    // THE MAGMA TOME'S GOUT (D-077, 2026-12-24): lava tipped out of the open book, in an arc to the cursor. It
    // scalds the foes it falls on, and where it lands it runs (MagmaFlow).
    public class MagmaPour : StaffSpell
    {
        private static readonly Color Hot = new Color(255, 238, 158);
        private static readonly Color Gold = new Color(255, 176, 58);
        private static readonly Color Red = new Color(226, 74, 26);
        private static readonly Color Dark = new Color(112, 26, 22);

        private readonly Vector2[] tail = new Vector2[12];

        protected override int Lasts => 180;

        protected override int Size => 16;

        protected override bool HasElement => false;    // its fire is Hellfire

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        protected override void Begins()
        {
            Array.Fill(tail, Projectile.Center);
        }

        protected override void Lives()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + MagmaTome.Gravity, 15f);
            Array.Copy(tail, 0, tail, 1, tail.Length - 1);
            tail[0] = Projectile.Center;
            Lighting.AddLight(Projectile.Center, 0.75f, 0.32f, 0.08f);

            if (!Main.dedServ && Age % 3 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2Circular(6f, 6f), Projectile.velocity * 0.3f, Main.rand.NextBool() ? Gold : Red, 26, 2) { Gravity = 0.22f });
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= MagmaTome.GoutShare;

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, ElementalSignature.HellfireTicks);
            ShotFx.Shards(target.Center, Gold, 7, 3.5f, 0.25f, 26);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Mine)
            {
                // the floor it fell on, or the foot of the wall it struck
                Vector2 at = Projectile.Center - (Projectile.velocity.X != oldVelocity.X ? new Vector2(Math.Sign(oldVelocity.X) * 8f, 0f) : Vector2.Zero);
                Spawn<MagmaFlow>(at, new Vector2(Math.Sign(oldVelocity.X) * 0.01f, 0f), MagmaTome.FlowShare, Projectile.velocity.X < 0f ? -1f : 1f);
            }

            return true;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item34 with { Volume = 0.5f, Pitch = -0.4f }, Projectile.Center);
            ShotFx.Shards(Projectile.Center, Gold, 9, 3.6f, 0.24f, 28, true, 2);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // a heavy head and the rope of lava it trails, thinner and darker the further back
            ArtCells.Begin();

            for (int i = tail.Length - 1; i > 0; i--)
            {
                float t = i / (float)tail.Length;
                float half = 7f * (1f - t) + 1f + (float)Math.Sin(Age * 0.5f + i);
                Vector2 from = tail[i], to = tail[i - 1];
                Vector2 along = (to - from).SafeNormalize(Vector2.UnitY);
                ArtCells.Strip(from, along, Vector2.Distance(from, to) + 2f, half + 1f, (s, b) =>
                    Math.Abs(b) > half ? Color.Transparent : Math.Abs(b) < half * 0.3f && t < 0.6f ? Hot : Math.Abs(b) < half * 0.68f ? Gold : Red);
            }

            Vector2 centre = Projectile.Center;
            SpellArt.Cells(centre, 11f, 11f, (dx, dy) =>
            {
                float away = (float)Math.Sqrt(dx * dx + dy * dy) / (8.4f + 1.4f * (float)Math.Sin(3f * Math.Atan2(dy, dx) + Age * 0.4f));
                return away > 1f ? Color.Transparent : away < 0.42f ? Hot : away < 0.75f ? Gold : Red;
            });
            ArtCells.End(Color.White, Dark);
            ShotFx.Halo(centre, Red, 1, 0.6f);
            return false;
        }
    }
}
