using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;

namespace Eternia.Content.Projectiles.Ranger.EnergyMoves
{
    // A BURST OF ONE OF THE REACTOR'S MATTERS (D-077, 2026-12-25): ten drops of plasma that go together, a small sun shot,
    // a star that falls in on itself. ai[0] how far it reaches; ai[1] which matter; ai[2] a foe that had its
    // share already (index plus one).
    public class EnergyBlast : EnergyMove
    {
        public const float Plasma = 0f;
        public const float Sun = 1f;
        public const float Neutron = 2f;
        public const float Lightning = 3f;

        private static readonly Color[][] Matters =
        {
            new[] { new Color(248, 255, 236), new Color(190, 255, 122), new Color(66, 198, 88), new Color(16, 74, 52) },
            new[] { new Color(255, 252, 226), new Color(255, 214, 96), new Color(246, 122, 34), new Color(132, 34, 30) },
            new[] { new Color(250, 254, 255), new Color(176, 226, 255), new Color(84, 142, 236), new Color(30, 40, 104) },
            new[] { new Color(252, 254, 255), new Color(186, 222, 255), new Color(96, 146, 255), new Color(38, 48, 130) },
        };

        private Color[] Tones => Matters[Math.Clamp((int)State, 0, Matters.Length - 1)];

        private float Reach => Projectile.ai[0];

        protected override int Lasts => 26;

        protected override int MostFoes => 8;

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Age <= 3 ? null : false;

        public override bool? CanHitNPC(NPC target) => target.whoAmI + 1 == (int)Projectile.ai[2] ? false : base.CanHitNPC(target);

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Reach);

        protected override void Begins()
        {
            float strong = Math.Min(1f, Reach / 170f);
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.35f + 0.5f * strong, Pitch = 0.35f - 0.7f * strong, MaxInstances = 4 }, Projectile.Center);
            ParticleBursts.Ring(Projectile.Center, Tones[1], 8f, Reach * 1.15f, 18, 2);
            ParticleBursts.Sparks(Projectile.Center, Tones[1], 6 + (int)(12f * strong), 5f + 4f * strong, 22);
            ShotFx.Shards(Projectile.Center, Tones[2], 5 + (int)(8f * strong), 4.4f, 0.2f, 32);
            ShotFx.Punch(Projectile.Center, 1.4f + 3.6f * strong, 10);
        }

        protected override void Lives()
        {
            float fade = Projectile.timeLeft / (float)Lasts;
            Lighting.AddLight(Projectile.Center, Tones[1].ToVector3() * fade);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            SpellArt.Blast(Projectile.Center, Reach * 1.05f, Age / (float)Lasts, Projectile.identity * 11, Tones);
            return false;
        }
    }
}
