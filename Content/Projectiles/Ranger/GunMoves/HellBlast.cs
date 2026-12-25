using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Ranger.GunMoves
{
    // THE HOT ROUND BURSTS (D-077, 2026-12-24): what the Hellfire Repeater's twirl put in the chamber.
    public class HellBlast : GunSpell
    {
        protected override int Lasts => 26;

        protected override int Size => 12;

        protected override int MostFoes => 6;

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Age <= 3 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, HellfireRepeater.BlastReach);

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f, Pitch = 0.1f }, Projectile.Center);
            ParticleBursts.Sparks(Projectile.Center, SpellArt.Fire[1], 12, 6f, 24);
            ShotFx.Shards(Projectile.Center, SpellArt.Fire[1], 8, 4f, -0.03f, 34);
            ShotFx.Punch(Projectile.Center, 2.6f, 8);
        }

        protected override void Lives() => Lighting.AddLight(Projectile.Center, 0.9f, 0.45f, 0.12f);

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, HellfireRepeater.BurnTicks);

        public override bool PreDraw(ref Color lightColor)
        {
            SpellArt.Blast(Projectile.Center, HellfireRepeater.BlastReach * 1.12f, Age / (float)Lasts, Projectile.identity * 7, SpellArt.Fire);
            return false;
        }
    }
}
