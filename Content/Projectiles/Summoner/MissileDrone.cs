using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner
{
    // The post-Plantera build (D-054, step 3): a launcher platform. Its missiles seek the nearest foe
    // and burst, throwing what the blast catches away (DroneMissile). Its suit is the shoulder
    // launcher (SuitWeapon).
    // THE CLOUD OF MISSILES (D-077, 2026-12-25; Itano's circus): it keeps its shots until it has MissileDroneKit.Salvo and
    // lets them all go at once, up and out; they cross in the air, each with its trail of smoke.
    public class MissileDrone : DroneMinion
    {
        public override SuitKind Suit => SuitKind.Missile;
        public override int ShotCooldown => 52;
        protected override Vector2 Bulk => new Vector2(60f, 48f);
        protected override float Slots => SummonSize.Large;
        public override float ShotSpeed => 7f;
        public override float Range => 720f;

        // As heavy as it looks: slow to start and slow to stop, and it sinks under its load and climbs again.
        protected override SummonHabit Habit => Manner;
        private static readonly SummonHabit Manner = new() { Far = 180f, Low = 40f, High = 165f, Pace = 1.5f, Loose = 44f, Least = 40, Most = 130, Floats = 0.8f };

        protected override int ShotType => ModContent.ProjectileType<DroneMissile>();

        private bool open;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 32;
            Projectile.height = 32;
        }

        protected override int Magazine => MissileDroneKit.Salvo;

        protected override float Banks(NPC target)
        {
            if (Antic == 0)
            {
                Projectile.velocity.Y += 1.5f;
            }

            return base.Banks(target);
        }

        protected override void Loads(Player player, NPC target) => Store(Magazine * 2);

        protected override void Flies(Player player, NPC target)
        {
            int side = player.Center.X < target.Center.X ? -1 : 1;
            Glide(player.Center + new Vector2(side * (34f + 62f * (Rank % 3)), -92f - 48f * (Rank / 3) + 5f * (float)Math.Sin(Main.GameUpdateCount * 0.05f + Rank)), MoveSpeed * 1.4f, 0.12f);

            if (!Mine)
            {
                return;
            }

            open |= Stored >= Magazine;

            if (open)
            {
                Unloads(target);
                open = Stored > 0;
            }
        }

        // One after another, each farther out than the last: up, and up behind, and up ahead.
        private void Unloads(NPC target)
        {
            if (!Unload(4))
            {
                return;
            }

            int way = target.Center.X >= Projectile.Center.X ? 1 : -1, n = Stored % MissileDroneKit.Salvo;
            float lean = way * (n == 0 ? 0.95f : n == 1 ? 0.2f : -0.6f) + 0.12f * (Rank % 3 - 1);
            Vector2 up = -Vector2.UnitY.RotatedBy(lean);
            Projectile shot = Shoot(Projectile.Center + up * 14f, up * (ShotSpeed + 2f));
            Projectile.velocity -= up * 1.4f;
            SoundEngine.PlaySound(SoundID.Item11 with { Pitch = -0.5f, Volume = 0.3f }, shot.Center);
            ParticleBursts.Puff(Projectile.Center + up * 12f, new Color(196, 190, 188), 2, 22);
        }
    }
}
