using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // THE MYTHRIL PRECISION BOW'S NAIL (D-077, 2026-12-24): your arrow stays where it struck. Put the next one on the same
    // spot and it drives the first deeper, and hits harder for every one before it; put it anywhere else
    // and you begin again there. The fifth on the spot sends it out through the other side, and through
    // whoever is behind.
    //
    // ai[0] the foe (0: it went through), ai[1] how deep, ai[2] the way it points.
    public class DrivenArrow : StuckSpell
    {
        private static readonly Color Bright = new Color(196, 255, 232);
        private static readonly Color Mythril = new Color(92, 222, 182);
        private static readonly Color Dark = new Color(34, 112, 108);

        private int rung;

        protected override int Lasts => MythrilPrecisionBow.NailTicks;

        protected override int Size => 16;

        private bool Through => Projectile.ai[0] == 0f;

        // Is this blow on the spot?
        public bool OnTheSpot(Vector2 at) => Vector2.Distance(at, Projectile.Center) <= MythrilPrecisionBow.Spot;

        public int Depth => (int)State;

        // Where an arrow that strikes a foe goes in.
        public static Vector2 EntryOf(Projectile arrow, NPC foe) => Vector2.Clamp(arrow.Center, foe.position + new Vector2(4f), foe.BottomRight - new Vector2(4f));

        // Deeper; the last one, and out. On the archer's client.
        public void Drive(int damage, float way)
        {
            rung = 12;
            Projectile.damage = damage;
            Projectile.ai[2] = way;
            Feed(MythrilPrecisionBow.Deepest);

            if (Depth < MythrilPrecisionBow.Deepest)
            {
                return;
            }

            Projectile.ai[0] = 0f;
            Projectile.damage = Math.Max(1, (int)(damage * MythrilPrecisionBow.ThroughShare + 0.5f));
            Projectile.timeLeft = 40;
            Projectile.velocity = way.ToRotationVector2() * 26f;
            Projectile.netUpdate = true;
            Anew();
        }

        // Somewhere else: it starts over there. On the archer's client.
        public void MoveTo(NPC foe, Vector2 at, float way)
        {
            State = 1f;
            Projectile.velocity = at - foe.Center;
            Projectile.ai[2] = way;
            Projectile.timeLeft = Lasts;
            Projectile.netUpdate = true;
        }

        public override bool ShouldUpdatePosition() => Through;

        public override bool? CanDamage() => Through ? null : false;

        public override bool? CanHitNPC(NPC target) => null;

        protected override void Begins() => rung = 8;

        protected override void Rides(NPC foe) => rung = Math.Max(0, rung - 1);

        // Out the other side.
        protected override void Lost()
        {
            if (!Through)
            {
                Projectile.Kill();
                return;
            }

            if (rung > 0)
            {
                rung = 0;
                SoundEngine.PlaySound(SoundID.Item40 with { Volume = 0.6f, Pitch = 0.4f }, Projectile.Center);
                ParticleBursts.Ring(Projectile.Center, Bright, 4f, 44f, 14, 2);
                ShotFx.Cone(Projectile.Center, Projectile.velocity, Mythril, 12, 7f, 0.5f);
                ShotFx.Punch(Projectile.Center, 2f, 7);
            }

            Lighting.AddLight(Projectile.Center, 0.16f, 0.5f, 0.42f);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.ArmorPenetration += MythrilPrecisionBow.ThroughArmorPen;

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 way = Projectile.ai[2].ToRotationVector2();

            if (Through)
            {
                float fade = Math.Min(1f, Projectile.timeLeft / 10f);
                ArtCells.Begin();
                ArtCells.Strip(Projectile.Center + way * 20f, -way, 150f, 6f, (s, b) =>
                {
                    float half = s < 12f ? s * 0.45f : 5.4f * (1f - (s - 12f) / 138f), a = Math.Abs(b);
                    return a > half ? Color.Transparent : s < 30f ? (a < half * 0.4f ? Color.White with { A = 0 } : Glow(Bright, 1f)) : Glow(a < half * 0.4f ? Bright : Mythril, 1f - s / 150f);
                });
                ArtCells.End(Color.White, Color.Transparent, fade);
                return false;
            }

            // the shaft still showing: less of it, the deeper it is; a ring for the spot, a tick on it for each arrow
            float left = 30f - Depth * 5f;
            float ring = MythrilPrecisionBow.Spot + (rung > 0 ? rung * 0.8f : 0f);
            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center, -way, left, 5f, (s, b) => s > left - 11f && Math.Abs(b) < 1.4f + (s - left + 11f) * 0.3f ? (b < 0f ? Bright : Mythril) : Math.Abs(b) < 1.3f ? (b < 0f ? new Color(214, 226, 232) : new Color(120, 140, 156)) : Color.Transparent);
            ArtCells.End(LitAt(Projectile.Center, 0.4f), new Color(12, 40, 44));
            ArtCells.Begin();

            for (int i = 0; i < MythrilPrecisionBow.Deepest; i++)
            {
                float from = -MathHelper.PiOver2 + MathHelper.TwoPi * i / MythrilPrecisionBow.Deepest + 0.14f;
                bool done = i < Depth;
                ArtCells.Band(Projectile.Center, ring - 3f, ring, from, from + MathHelper.TwoPi / MythrilPrecisionBow.Deepest - 0.28f, (along, across) => done ? Glow(rung > 6 ? Color.White : Bright, 1f) : Glow(Dark, 0.7f));
            }

            ArtCells.End(Color.White, Color.Transparent, Math.Min(1f, Projectile.timeLeft / 20f));
            return false;
        }
    }
}
