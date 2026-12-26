using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Souls;

namespace Eternia.Content.Projectiles.Summoner
{
    // THE MOLTEN LASH GOES ROUND (D-077): held, the whip spins over its owner's head and draws a ring of
    // fire that widens for a second and a half, burning whatever the ring's disc reaches every
    // HitEvery ticks. Let go -- its owner's client decides -- it leaves as the long lash
    // (MoltenWhipProjectile, ai[1] = 1) if it had RipeTicks to grow, or just stops. Once ripe it also leaves by itself
    // when nobody is near any more: it goes after them.
    //
    // It holds the use open while it turns, as a held drill does, so nothing else starts meanwhile.
    public class MoltenRing : ModProjectile
    {
        // The ring's burn and how often; the long lash that ends it, its length in uses; the ground fire.
        // Shares of the whip's damage and use time (tests/WeaponMovesSourceSmokeTest.ps1).
        public const float RingShare = 0.6f;
        public const int HitEvery = 20;
        public const int RipeTicks = 40;
        public const float LongShare = 1.6f;
        public const float LongTime = 1.2f;
        public const float FireShare = 0.1f;

        private const float Widest = 104f;
        private const float Flat = 0.42f;           // the disc is seen from its edge
        private const int GrowTicks = 70;

        private static readonly Color Pale = new Color(255, 243, 176);
        private static readonly Color Amber = new Color(255, 176, 58);
        private static readonly Color Flame = new Color(255, 106, 30);
        private static readonly Color Ember = new Color(154, 42, 16);
        private static readonly Color Hide = new Color(122, 58, 28);

        // Drawn cell by cell: the texture is never used.
        public override string Texture => "ETERNIA/Content/Projectiles/Held/RuneCircle";

        private Player Owner => Main.player[Projectile.owner];
        private int Age => (int)Projectile.localAI[0];
        private float Turn => Age * 0.32f * Owner.direction;

        private float Radius
        {
            get
            {
                float t = MathHelper.Clamp(Age / (float)GrowTicks, 0f, 1f);
                return MathHelper.Lerp(26f, Widest, 1f - (1f - t) * (1f - t));
            }
        }

        private Vector2 Middle => Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(0f, -20f);

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.SummonMeleeSpeed;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.ownerHitCheck = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = HitEvery;
        }

        public override bool ShouldUpdatePosition() => false;

        private bool OwnerCan()
        {
            EterniaPlayer soul = Owner.GetModPlayer<EterniaPlayer>();
            return Owner.active && !Owner.dead && Owner.HeldItem.ModItem is MoltenLash && soul.EffectiveSoul == SoulId.Summoner;
        }

        public override void AI()
        {
            if (!OwnerCan())
            {
                Projectile.Kill();
                return;
            }

            if (Projectile.owner == Main.myPlayer && (!Owner.channel || Owner.noItems || Owner.CCed || (Age >= RipeTicks && !FoeNear(Owner))))
            {
                Leave();
                return;
            }

            Projectile.timeLeft = 60;
            Projectile.Center = Middle;
            Owner.itemAnimation = Owner.itemTime = 2;
            Owner.heldProj = Projectile.whoAmI;
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full,
                (Hand - Owner.MountedCenter).ToRotation() - MathHelper.PiOver2);

            if (!Main.dedServ)
            {
                Burn();
            }

            Projectile.localAI[0]++;
        }

        // Is there a foe the ring reaches, or soon will?
        public static bool FoeNear(Player player)
        {
            // the ring at its widest (Colliding), and a step more
            Vector2 middle = player.MountedCenter + new Vector2(0f, -6f), wide = new Vector2(Widest + 24f, Widest * Flat + 40f);

            foreach (NPC foe in Main.ActiveNPCs)
            {
                if (foe.CanBeChasedBy() && ((Vector2.Clamp(middle, foe.TopLeft, foe.BottomRight) - middle) / wide).LengthSquared() <= 1f)
                {
                    return true;
                }
            }

            return false;
        }

        // Let go: the owner's client.
        private void Leave()
        {
            if (Age >= RipeTicks)
            {
                Vector2 aim = (Main.MouseWorld - Owner.MountedCenter).SafeNormalize(Vector2.UnitX * Owner.direction);

                Owner.ChangeDir(aim.X < 0f ? -1 : 1);
                Owner.itemAnimation = Owner.itemAnimationMax;       // the lash stretches it itself (LongTime)

                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Owner.MountedCenter, aim * Owner.HeldItem.shootSpeed,
                    ModContent.ProjectileType<MoltenWhipProjectile>(), (int)(Projectile.damage * LongShare + 0.5f), Projectile.knockBack * 1.4f,
                    Projectile.owner, 0f, 1f);
                SoundEngine.PlaySound(SoundID.Item152 with { Pitch = -0.35f }, Owner.Center);
                SoundEngine.PlaySound(SoundID.Item20 with { Pitch = -0.2f, Volume = 0.7f }, Owner.Center);
            }

            Projectile.Kill();
        }

        private Vector2 Hand => Middle + new Vector2((float)Math.Cos(Turn) * 4f, -6f);

        private Vector2 On(float angle, float radius) => Middle + new Vector2((float)Math.Cos(angle) * radius, (float)Math.Sin(angle) * radius * Flat);

        private void Burn()
        {
            if (Age % 20 == 0)
            {
                SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.5f + 0.4f * Radius / Widest, Volume = 0.55f, MaxInstances = 3 }, Owner.Center);
            }

            if (Age % 40 == 0)
            {
                SoundEngine.PlaySound(SoundID.Item34 with { Pitch = 0.1f, Volume = 0.22f }, Owner.Center);
            }

            if (Age == RipeTicks)
            {
                ParticleBursts.Ring(Middle, Amber, 10f, Radius, 14, 1);
            }

            Vector2 tip = On(Turn, Radius);
            ParticleSystem.Spawn(new PixelParticle(tip, new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), -Main.rand.NextFloat(0.4f, 1.4f)), Main.rand.NextBool() ? Amber : Flame, 24));

            for (int i = 0; i < 4; i++)
            {
                Lighting.AddLight(On(i * MathHelper.PiOver2, Radius), 0.7f, 0.35f, 0.08f);
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= RingShare;
            modifiers.HitDirectionOverride = target.Center.X < Owner.Center.X ? -1 : 1;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Owner.MinionAttackTargetNPC = target.whoAmI;
            target.AddBuff(BuffID.OnFire, 180);
            ShotFx.Shards(target.Center, Amber, 5, 2.4f, -0.03f, 22);
        }

        // The whole disc, a body's height thick: from the ring's height down to the feet.
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 middle = Middle + new Vector2(0f, 14f);
            Vector2 near = Vector2.Clamp(middle, targetHitbox.TopLeft(), targetHitbox.BottomRight());
            Vector2 off = (near - middle) / new Vector2(Radius + 8f, Radius * Flat + 26f);
            return off.LengthSquared() <= 1f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Age < 1)
            {
                return false;
            }

            float radius = Radius;
            float length = MathHelper.Lerp(1.5f, 6f, MathHelper.Clamp(Age / 40f, 0f, 1f));
            int cells = (int)(length * radius / 4f);
            int way = Owner.direction;

            // the fire it has drawn, oldest first
            ArtCells.Begin();

            for (int i = cells; i >= 0; i--)
            {
                float k = i / (float)Math.Max(1, cells);
                float wild = Hash(i * 7 + Age / 3);
                float at = Turn - way * k * length;
                Vector2 point = On(at, radius * (0.98f + 0.04f * wild));
                int thick = k < 0.3f ? 3 : k < 0.7f ? 2 : 1;

                // a tongue licks up from it here and there, shorter where it is going out
                for (int up = (int)(wild * wild * 6f * (1f - k)); up > 0; up--)
                {
                    ArtCells.Dot(point - new Vector2(0f, (thick / 2 + up) * 2f), k < 0.5f ? Flame : Ember);
                }

                ArtCells.Dot(point, k < 0.12f ? Pale : k < 0.36f ? Amber : k < 0.7f ? Flame : Ember, thick);
            }

            ArtCells.End(Color.White, Color.Transparent, 0.95f);

            // the whip itself, curling out from the hand to its point
            ArtCells.Begin();
            Vector2 last = Hand;

            for (int i = 1; i <= 16; i++)
            {
                float q = i / 16f;
                Vector2 on = On(Turn - way * (1f - q) * 1.1f, radius);
                Vector2 point = Vector2.Lerp(Hand, on, q);
                ArtCells.Line(last, point, i % 4 == 0 ? new Color(Amber.R, Amber.G, Amber.B, (byte)0) : Hide, i < 11 ? 2 : 1);
                last = point;
            }

            ArtCells.End(new Color(Math.Max(lightColor.R, (byte)150), Math.Max(lightColor.G, (byte)110), Math.Max(lightColor.B, (byte)90)), new Color(40, 16, 10));
            ShotFx.Halo(last, Amber, 1, 0.6f);
            return false;
        }

        private static float Hash(int i)
        {
            float s = (float)Math.Sin(i * 127.1f + 11.7f) * 43758.547f;
            return s - (float)Math.Floor(s);
        }
    }
}
