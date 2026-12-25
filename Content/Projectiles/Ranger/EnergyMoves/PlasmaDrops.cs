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
    // THE PLASMA CARBINE'S DROPS (D-077, 2026-12-25): they do not go out on the foe they strike. They stay on it, one more
    // with each hit, and with the tenth all of them go together.
    //
    // ai[0] the foe (index plus one), ai[1] how many are on it.
    public class PlasmaDrops : EnergyMove
    {
        private static readonly Color White = new Color(248, 255, 236);
        private static readonly Color Lime = new Color(190, 255, 122);
        private static readonly Color Green = new Color(74, 208, 92);
        private static readonly Color Deep = new Color(16, 74, 52);

        private float seen;

        protected override int Lasts => PlasmaCarbine.DropTicks;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        // One more on it. On the shooter's client.
        public static void Splash(Projectile bolt, NPC foe)
        {
            int type = ModContent.ProjectileType<PlasmaDrops>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == bolt.owner && p.type == type && (int)p.ai[0] == foe.whoAmI + 1)
                {
                    p.ai[1]++;
                    p.damage = bolt.damage;
                    p.timeLeft = PlasmaCarbine.DropTicks;
                    p.netUpdate = true;
                    return;
                }
            }

            Projectile.NewProjectile(bolt.GetSource_FromThis(), foe.Center, Vector2.Zero, type, bolt.damage, bolt.knockBack, bolt.owner, foe.whoAmI + 1f, 1f);
        }

        protected override void Lives()
        {
            NPC foe = FoeOf(Projectile.ai[0]);

            if (foe == null)
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = foe.Center;
            Lighting.AddLight(foe.Center, 0.02f * State, 0.05f * State, 0.02f * State);

            if (seen != State)
            {
                seen = State;
                SoundEngine.PlaySound(SoundID.Drip with { Volume = 0.5f, Pitch = -0.4f + 0.12f * State, MaxInstances = 3 }, foe.Center);
            }

            if (Mine && State >= PlasmaCarbine.Drops)
            {
                Send<EnergyBlast>(foe.Center, Vector2.Zero, PlasmaCarbine.PopShare, PlasmaCarbine.PopReach, EnergyBlast.Plasma);
                SoundEngine.PlaySound(SoundID.Item95 with { Volume = 0.8f, Pitch = -0.2f }, foe.Center);
                Projectile.Kill();
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (FoeOf(Projectile.ai[0]) is not NPC foe)
            {
                return false;
            }

            float old = Math.Min(1f, Projectile.timeLeft / 30f);
            bool about = State >= PlasmaCarbine.Drops - 2 && Age % 20 < 7;

            for (int i = 0; i < (int)Math.Min(State, PlasmaCarbine.Drops); i++)
            {
                Vector2 at = foe.position + new Vector2(foe.width * (0.12f + 0.76f * Hash(i * 3 + 1)), foe.height * (0.1f + 0.7f * Hash(i * 5 + 2)));
                float r = 4.2f + 2.4f * Hash(i * 7 + 3), swell = i == (int)State - 1 ? 1.25f : 1f, hang = 4f + 5f * Hash(i * 11) * (0.6f + 0.4f * (float)Math.Sin(Age * 0.08f + i));
                ArtCells.Begin();
                SpellArt.Cells(at, r * 1.5f, r * 1.5f + hang, (dx, dy) =>
                {
                    float x = dx / (r * swell), y = dy / (r * swell);
                    bool drop = dy > 0f && Math.Abs(dx) < Math.Max(1f, r * 0.55f * (1f - dy / (r + hang))) && dy < r + hang;

                    if (x * x + y * y > 1f && !drop)
                    {
                        return Color.Transparent;
                    }

                    return about ? White : x + y < -0.55f ? White : x + y < 0.35f && !(dy > r) ? Lime : Green;
                });
                ArtCells.End(Color.White, Deep, old);
            }

            return false;
        }
    }
}
