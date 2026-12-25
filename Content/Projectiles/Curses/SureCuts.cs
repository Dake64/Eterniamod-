using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Curses
{
    // A CURSE THAT DOES NOT MISS (D-077, 2026-12-24): inside the Necronomicon's domain nothing flies; the foe is simply cut,
    // three times across. What it kills rises as a wraith, as with the book's own bolt. ai[1] the foe's index plus one.
    public class SureCuts : CurseSpell
    {
        private const int Cuts = 3;
        private const int Lands = 4;

        protected override int Lasts => 18;

        protected override int Size => 20;

        protected override int MostFoes => 1;

        public override bool ShouldUpdatePosition() => false;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item71 with { Volume = 0.45f, Pitch = 0.4f, MaxInstances = 3 }, Projectile.Center);
        }

        protected override void Lives()
        {
            if (FoeOf(State) is NPC foe)
            {
                Projectile.Center = foe.Center;
            }

            if (Age == Lands)
            {
                ParticleBursts.Sparks(Projectile.Center, CurseArt.Ghost[0], 8, 6f, 18);
            }
        }

        public override bool? CanDamage() => Age is >= Lands and <= Lands + 2 ? null : false;

        public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)State - 1 ? base.CanHitNPC(target) : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => true;

        protected override void Curses(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Mine && target.life <= 0 && !target.friendly && !target.SpawnedFromStatue)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, -Vector2.UnitY * 4f, ModContent.ProjectileType<CurseBolt>(),
                    Math.Max(1, (int)(Projectile.damage * CurseSignatures.WraithShare)), 1f, Projectile.owner, CurseSignatures.Wraith);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            NPC foe = FoeOf(State);
            float reach = MathHelper.Clamp(((foe?.width ?? 30) + (foe?.height ?? 40)) * 0.42f + 26f, 40f, 130f);
            Color[] g = CurseArt.Ghost;

            for (int i = 0; i < Cuts; i++)
            {
                float t = (Age - i * 2f) / 11f;

                if (t is <= 0f or >= 1f)
                {
                    continue;
                }

                float angle = -0.7f + i * 1.15f + (Hash(Projectile.identity * 3 + i) - 0.5f) * 0.7f;
                Vector2 way = angle.ToRotationVector2();
                float drawn = Math.Min(1f, t * 3f), thin = 1f - t;
                ArtCells.Begin();
                ArtCells.Strip(Projectile.Center - way * reach, way, reach * 2f * drawn, 8f, (s, b) =>
                {
                    float half = 6.5f * thin * (float)Math.Sin(MathHelper.Clamp(s / (reach * 2f), 0f, 1f) * MathHelper.Pi), a = Math.Abs(b);
                    return a > half ? Color.Transparent : a < half * 0.4f ? CurseArt.Black : a < half * 0.75f ? g[0] : g[1];
                });
                ArtCells.End(Color.White, Color.Transparent);
            }

            return false;
        }
    }
}
