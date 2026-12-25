using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

using Eternia.Content.Globals;

namespace Eternia.Content.Projectiles.Curses
{
    // THE INITIATE'S NAIL (D-077, 2026-12-24): black iron, square headed. It stays in the foe it strikes and hexes it,
    // five in one foe at most (the oldest falls out). It waits for the hammer (HexHammer).
    //
    // ai[1]: 0 flying; a foe's index plus one, driven into it (its velocity is then its place on the foe).
    public class HexNail : CurseSpell
    {
        private static readonly Color[] Iron = { new Color(214, 206, 226), new Color(128, 118, 146), new Color(66, 56, 84), new Color(22, 14, 32) };

        protected override int Lasts => InitiatesGrimoire.NailTicks;

        protected override int Size => 10;

        public bool In(NPC npc) => (int)State == npc.whoAmI + 1;

        private bool Stuck => State > 0f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        public override bool ShouldUpdatePosition() => !Stuck;

        public override bool? CanDamage() => Stuck ? false : null;

        // How many of a player's nails are in this foe.
        public static int CountIn(Player player, NPC npc)
        {
            int count = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                count += p.active && p.owner == player.whoAmI && p.ModProjectile is HexNail nail && nail.In(npc) ? 1 : 0;
            }

            return count;
        }

        // The most of them in one foe.
        public static int MostIn(Player player)
        {
            int most = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.ModProjectile is HexNail && FoeOf(p.ai[1]) is NPC host)
                {
                    most = Math.Max(most, CountIn(player, host));
                }
            }

            return most;
        }

        // The hammer has fallen: every nail in this foe goes in to the head. On its caster's client.
        public static void Sink(Player player, NPC npc)
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.ModProjectile is HexNail nail && nail.In(npc))
                {
                    p.Kill();
                }
            }
        }

        protected override void Lives()
        {
            if (Stuck)
            {
                NPC host = FoeOf(State);
                Projectile.tileCollide = false;

                if (host != null)
                {
                    Projectile.Center = host.Center + Projectile.velocity;
                    Projectile.gfxOffY = host.gfxOffY;
                }
                else if (Mine)
                {
                    Projectile.Kill();
                }

                return;
            }

            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.velocity.Y += Age > 26 ? 0.2f : 0f;

            if (!Main.dedServ && Age % 3 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center, -Projectile.velocity * 0.05f, CurseArt.Violet[1], 14));
            }
        }

        protected override void Curses(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.55f, Pitch = -0.1f }, Projectile.Center);
            ShotFx.Shards(Projectile.Center, CurseArt.Violet[1], 5, 2.6f, 0.12f, 18);

            if (Mine)
            {
                CurseMarkGlobalNPC.AddHex(target, Projectile.owner);
            }

            if (Stuck || target.life <= 0)
            {
                Projectile.timeLeft = Math.Min(Projectile.timeLeft, 2);
                return;
            }

            if (Mine && CountIn(Owner, target) >= InitiatesGrimoire.MostNails)
            {
                Oldest(target)?.Kill();
            }

            State = target.whoAmI + 1;
            Projectile.velocity = (Projectile.Center - target.Center) * 0.7f;
            Projectile.timeLeft = Lasts;
            Projectile.netUpdate = true;
        }

        private Projectile Oldest(NPC npc)
        {
            Projectile old = null;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == Projectile.owner && p.ModProjectile is HexNail nail && nail.In(npc) && (old == null || p.timeLeft < old.timeLeft))
                {
                    old = p;
                }
            }

            return old;
        }

        public override void OnKill(int timeLeft)
        {
            ShotFx.Shards(Projectile.Center, Stuck ? CurseArt.Violet[0] : Iron[1], 5, 2.6f, 0.14f, 20, glowing: Stuck);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 way = Projectile.rotation.ToRotationVector2();

            // the curse beats in it: once for each of them
            float beat = 0.5f + 0.5f * (float)Math.Sin(Age * 0.14f);
            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center - way * (Stuck ? 17f : 13f), way, Stuck ? 19f : 25f, 7f, (s, b) =>
            {
                float a = Math.Abs(b);

                if (s < 5f)
                {
                    return a > 6f ? Color.Transparent : s < 2f ? Iron[0] : b < 0f ? Iron[1] : Iron[2];
                }

                if (a > (Stuck ? 2.6f : 2.6f * Math.Min(1f, (26f - s) / 10f) + 0.6f))
                {
                    return Color.Transparent;
                }

                // a thread of hex down the middle of it
                return a < 1f && s > 7f && (s * 0.12f - Age * 0.05f) % 1f + 1f > 0.4f + beat * 0.8f ? CurseArt.Violet[1] : b < 0f ? Iron[1] : Iron[2];
            });
            ArtCells.End(LitAt(Projectile.Center, 0.65f), Iron[3]);
            return false;
        }
    }
}
