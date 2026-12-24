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
    // CHORD (the Mythril Bulwark, D-077): the knuckles on its rim, as a fork is struck, and everything that
    // rings in it goes out ahead (ResonanceWave). own: how many blows were ringing in it.
    public class ForkStrike : ShieldMove
    {
        private const float Struck1 = 0.34f;

        private static readonly Color Note = new Color(150, 246, 200);

        private int Rings => (int)Projectile.ai[0];

        protected override void Start() => SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.35f, Pitch = 0.5f }, Owner.Center);

        protected override void Move()
        {
            float push = T < Struck1 ? -0.4f * Span(0f, Struck1) : 1f - Span(0.6f, 1f);
            Angle = Ahead(0.9f);
            Hand = Shoulder + Angle.ToRotationVector2() * (11f + 7f * push);
            Reach = 10f;

            // the other hand comes round and strikes it
            float round = T < Struck1 ? MathHelper.Lerp(2.2f, 0.25f, EaseOut(Span(0f, Struck1))) : 0.25f + 1.2f * Span(Struck1, 0.8f);
            Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, Angle - Facing * round - MathHelper.PiOver2);

            if (Projectile.owner == Main.myPlayer && Reaches(Struck1))
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Hand + Angle.ToRotationVector2() * 14f, Aim.ToRotationVector2() * ResonanceWave.Speed,
                    ModContent.ProjectileType<ResonanceWave>(), Projectile.damage, Projectile.knockBack, Projectile.owner, Rings);
            }

            if (Reaches(Struck1))
            {
                for (int i = 0; i < Rings; i++)
                {
                    SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.7f, Pitch = -0.3f + 0.28f * i }, Owner.Center);
                }

                if (!Main.dedServ)
                {
                    ParticleBursts.Ring(Hand, Note, 6f, 30f + 12f * Rings, 16, 2);
                    ShotFx.Punch(Owner.Center, 1.5f + Rings, 8);
                }
            }
        }

        protected override bool Cuts => false;

        protected override void DrawMove(Color light)
        {
            // it shakes until it has sung
            float shake = T >= Struck1 ? (1f - Span(Struck1, 1f)) * 2.4f : 0.8f;
            Vector2 off = new Vector2((float)Math.Sin(Age * 2.9f), 0f) * shake;
            DrawShield(Hand + off, Upright(Angle), light, T < Struck1 ? Rings : 0);
            DrawShield(Hand - off, Upright(Angle), new Color(Note.R, Note.G, Note.B, 0), T < Struck1 ? Rings : 0, opacity: 0.35f);
        }
    }
}
