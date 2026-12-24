using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Warrior;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Warrior
{
    // THE RIPPER'S MAW, set in the ground (D-077): it lies open, breathing cursed fire, until a foe comes
    // over it; then it shuts. One bite, and Cursed Inferno. Two at most: setting a third shuts the oldest
    // on nothing. It falls to the floor under where it is set, so it can be thrown a few tiles away.
    //
    // ai[0]: 0 open, 1 it has bitten (its owner's client sees the foe; the others learn it from there).
    public class CorruptMaw : ModProjectile
    {
        public const int Wide = 56;

        private const int Shut = 24;                // ticks from the bite to its end
        private const float Throw = 160f;           // how far from the swordsman it can be set

        private static readonly Color Flesh = new Color(110, 58, 138);
        private static readonly Color Deep = new Color(54, 26, 78);
        private static readonly Color Tooth = new Color(214, 238, 160);
        private static readonly Color Fire = new Color(165, 250, 80);

        public override string Texture => "ETERNIA/Content/Projectiles/Held/RuneCircle";

        private bool Bitten => Projectile.ai[0] > 0f;
        private int Age => (int)Projectile.localAI[0];

        public static void Set(Player player, Projectile move)
        {
            Vector2 at = Main.MouseWorld - player.Center;
            at = player.Center + (at.Length() > Throw ? at.SafeNormalize(Vector2.UnitX) * Throw : at);
            int type = ModContent.ProjectileType<CorruptMaw>();
            Projectile oldest = null;
            int set = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.type == type && p.ai[0] == 0f)
                {
                    set++;
                    oldest = oldest == null || p.timeLeft < oldest.timeLeft ? p : oldest;
                }
            }

            if (set >= CorruptorsRipper.MostMaws)
            {
                oldest.Kill();
            }

            Projectile.NewProjectile(move.GetSource_FromThis(), at, new Vector2(0f, 2f), type,
                Math.Max(1, (int)(move.damage * CorruptorsRipper.MawDamage + 0.5f)), 0f, player.whoAmI);
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = CorruptorsRipper.MawTicks;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity = Vector2.Zero;
            return false;
        }

        // Falls through nothing: a platform holds it too.
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = false;
            return true;
        }

        private Rectangle Jaws => new Rectangle((int)Projectile.Center.X - Wide / 2, (int)Projectile.Bottom.Y - 44, Wide, 46);

        public override void AI()
        {
            Projectile.localAI[0]++;
            Projectile.velocity.Y = Math.Min(12f, Projectile.velocity.Y + 0.5f);

            if (Bitten)
            {
                if (Projectile.localAI[1]++ == 0f && !Main.dedServ)
                {
                    SoundEngine.PlaySound(SoundID.NPCHit2 with { Pitch = -0.5f, Volume = 0.9f }, Projectile.Center);
                    SoundEngine.PlaySound(SoundID.Item20 with { Pitch = 0.1f, Volume = 0.5f }, Projectile.Center);
                    ParticleBursts.Sparks(Projectile.Bottom - new Vector2(0f, 20f), Fire, 14, 4f, 22);
                }

                Projectile.timeLeft = Math.Min(Projectile.timeLeft, Shut);
                return;
            }

            // its owner's client watches for a foe; it opens only once it has settled
            if (Projectile.owner == Main.myPlayer && Age > 20)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC npc = Main.npc[i];

                    if (npc.active && npc.CanBeChasedBy(Projectile) && Jaws.Intersects(npc.Hitbox))
                    {
                        Projectile.ai[0] = 1f;
                        Projectile.netUpdate = true;
                        break;
                    }
                }
            }

            if (!Main.dedServ && Main.rand.NextBool(6))
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Bottom + new Vector2(Main.rand.NextFloat(-18f, 18f), -6f), new Vector2(0f, -0.8f), Fire, 26));
            }

            Lighting.AddLight(Projectile.Center, Fire.ToVector3() * 0.25f);
        }

        public override bool? CanDamage() => Bitten && Projectile.localAI[1] <= 4f ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => Jaws.Intersects(targetHitbox);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.CursedInferno, 300);

        // Two jaws of teeth: flat on the ground while it waits, up and shut when it bites.
        public override bool PreDraw(ref Color lightColor)
        {
            float shut = Bitten ? MathHelper.Clamp(Projectile.localAI[1] / 4f, 0f, 1f) : 0f;
            float open = MathHelper.Clamp(Age / 14f, 0f, 1f) * (1f - MathHelper.Clamp((Projectile.localAI[1] - 14f) / 10f, 0f, 1f));
            float lean = MathHelper.Lerp(1.25f + 0.06f * (float)Math.Sin(Age * 0.09f), 0.06f, shut);
            Vector2 root = Projectile.Bottom + new Vector2(0f, 2f);
            ArtCells.Begin();

            for (int side = -1; side <= 1; side += 2)
            {
                Vector2 way = new Vector2(side * (float)Math.Sin(lean), -(float)Math.Cos(lean));
                float tall = 40f * open;
                int s0 = side;
                ArtCells.Strip(root + new Vector2(side * 3f, 0f), way, tall, 9f, (s, b) =>
                {
                    // b + is to the right of the way it points: the inner side is toward the other jaw
                    float inner = b * -s0;
                    float f = s / 40f;
                    float half = 7f * (float)Math.Sin(MathHelper.Clamp(0.25f + f * 0.75f, 0f, 1f) * MathHelper.Pi) + 1f;

                    if (inner > half - 2f)
                    {
                        return s > 8f && inner < half + 3f && (int)(s / 4f) % 2 == 0 ? Tooth : Color.Transparent;
                    }

                    return inner < -half ? Color.Transparent : inner > half - 4f ? Deep : Flesh;
                });
            }

            ArtCells.End(lightColor, new Color(22, 10, 32));

            if (!Bitten && open >= 1f)
            {
                ShotFx.Halo(root - new Vector2(0f, 8f), Fire, 1, 0.3f + 0.12f * (float)Math.Sin(Age * 0.12f));
            }

            return false;
        }
    }
}
