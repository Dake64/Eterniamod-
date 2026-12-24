using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Guardian.Moves
{
    // SLED (the Glacial Shield, D-077): thrown down, stood on, and away. It runs while the button is held
    // (and no longer than SledTicks), rams whoever is ahead, and stops against a wall. The ice it leaves
    // is a FrostPath of its own.
    public class ShieldSled : ShieldMove
    {
        private static readonly Color Ice = new Color(176, 232, 255);
        private static readonly Color Snow = new Color(240, 250, 255);

        private float lastX;
        private int still;
        private bool listened;

        protected override bool LeavesArm => true;

        protected override Button Listens => Button.Right;

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item28 with { Volume = 0.8f, Pitch = -0.2f }, Owner.Center);
            lastX = Owner.position.X - 100f;
        }

        protected override void Move()
        {
            Angle = Facing > 0 ? 0f : MathHelper.Pi;
            Hand = Owner.Bottom + new Vector2(Facing * 4f, -5f * Owner.gravDir);
            Reach = 26f;
            Lean = -0.3f * EaseOut(Span(0f, 0.12f)) + 0.05f * (float)Math.Sin(Age * 0.4f);
            Legs = 5;

            if (Projectile.owner != Main.myPlayer)
            {
                return;
            }

            Owner.GetModPlayer<ShieldMovePlayer>().Cover(3);
            float speed = GlacialShield.SledSpeed * (1f - 0.35f * T);
            Owner.velocity.X = Facing * Math.Max(Math.Abs(Owner.velocity.X) * 0.98f, speed);
            Owner.fallStart = (int)(Owner.position.Y / 16f);
            still = Age > 3 && Math.Abs(Owner.position.X - lastX) < 1f ? still + 1 : 0;
            lastX = Owner.position.X;

            if (still >= 3 || (listened && !Pressed && Age > 14))
            {
                // off it: some of the speed stays in the legs
                Owner.velocity.X *= still >= 3 ? -0.3f : 0.6f;
                Projectile.Kill();
                return;
            }

            listened = true;
        }

        protected override bool Cuts => true;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Rectangle body = Owner.Hitbox;
            body.Inflate(8, 2);
            body.X += Facing * 16;
            return targetHitbox.Intersects(body);
        }

        protected override Vector2? Throws(NPC target) => new Vector2(Facing * 7f, -6.5f);

        protected override int StopTicks(NPC.HitInfo hit) => 0;

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.8f }, target.Center);
            ShotFx.Shards(target.Center, Ice, 12, 5f, 0.2f, 30);
            ShotFx.Punch(target.Center, 3f, 8);
        }

        protected override void Effects()
        {
            bool grounded = Owner.velocity.Y == 0f;

            if (grounded)
            {
                Vector2 tail = Owner.Bottom - new Vector2(Facing * 16f, 3f);
                ParticleBursts.Puff(tail, Snow, 1, 22);
                ShotFx.Cone(tail, new Vector2(-Facing, -0.7f), Ice, 2, 4f, 0.5f, 16);
            }

            if (Age % 9 == 0)
            {
                SoundEngine.PlaySound(SoundID.Item50 with { Volume = 0.35f, Pitch = 0.2f + 0.3f * T }, Owner.Center);
            }

            Lighting.AddLight(Hand, 0.2f, 0.34f, 0.44f);
        }

        // Laid flat and seen from its side: its prow (the top of the drawing) goes first.
        protected override void DrawMove(Color light)
        {
            float bump = 0.06f * (float)Math.Sin(Age * 0.9f);
            DrawShield(Hand + new Vector2(Facing * 6f, 2f), Facing * (MathHelper.PiOver2 - 0.1f + bump), light, squeeze: new Vector2(0.55f, 1.15f));

            // the snow it cuts, thrown up at the prow
            float up = 0.5f + 0.5f * (float)Math.Sin(Age * 1.3f);
            ArtCells.Begin();
            Vector2 prow = Hand + new Vector2(Facing * 26f, 4f);

            for (int i = 0; i < 4; i++)
            {
                float a = MathHelper.PiOver2 * -1f - Facing * (0.35f + 0.3f * i);
                ArtCells.Line(prow, prow + a.ToRotationVector2() * (9f + 5f * up + 3f * (i % 2)), (i % 2 == 0 ? Snow : Ice) with { A = 0 } * 0.8f);
            }

            ArtCells.End(Color.White, Color.Transparent);
        }
    }
}
