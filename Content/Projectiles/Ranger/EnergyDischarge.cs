using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles.Ranger
{
    // THE DISCHARGE (D-051): the Energy Gunner's class skill. All the heat leaves the gun at once as
    // a RAY that pierces everything in a line for about a second; EnergyShooterPlayer.TryDischarge
    // spawns it with what the heat stored, already split into strikes (EnergyDischargeRules).
    //
    //   ai[0]  the ray's ticks
    //   ai[1]  the heat it spent, in percent (how hard it lands: the flash, the shake, the sound)
    //   ai[2]  flags: 1 = an OVERLOAD (from Plantera, at the red line: its line keeps burning after
    //          the ray, ScorchTicks), 2 = it SWEEPS toward the cursor (from the Moon Lord), and the
    //          Energy branch's: 4 a third wider (Focused Lens), 8 sets foes on fire (Scorch),
    //          16 through walls (Plasma Conduits), 32 the burning line twice as long and hot
    //          (Burning Ground), 64 the thin second ray (Twin Coils: half as wide, no line, it does
    //          not hold the gunner's arm)
    //
    // The owner aims and strikes; every client draws it from the same ai[] and the owner's centre,
    // and the owner syncs the direction while it sweeps (netUpdate). velocity is only the ray's
    // direction (a unit vector): the ray never moves on its own (ShouldUpdatePosition).
    public class EnergyDischarge : ModProjectile
    {
        public const int OverloadFlag = 1;
        public const int SweepFlag = 2;
        public const int WideFlag = 4;
        public const int FireFlag = 8;
        public const int ConduitsFlag = 16;
        public const int BurningGroundFlag = 32;
        public const int ThinFlag = 64;

        private const int Frames = 4;
        private const float Muzzle = 20f;
        private const float TurnPerTick = 0.06f;   // a sweep turns ~200 degrees a second, never snaps

        private static readonly Color RayColor = new Color(120, 230, 255);
        private static readonly Color OverloadColor = new Color(255, 120, 60);

        // LaserScan's samples, reused (no garbage every tick).
        private static readonly float[] Samples = new float[3];

        private int age;
        private int syncTimer;

        private int RayTicks => Math.Max(1, (int)Projectile.ai[0]);
        private float HeatSpent => Projectile.ai[1];
        private int Flags => (int)Projectile.ai[2];
        private bool Overload => (Flags & OverloadFlag) != 0;
        private bool Sweeps => (Flags & SweepFlag) != 0;
        private bool Fire => (Flags & FireFlag) != 0;
        private bool Conduits => (Flags & ConduitsFlag) != 0;
        private bool BurningGround => (Flags & BurningGroundFlag) != 0;
        private bool Thin => (Flags & ThinFlag) != 0;
        private bool Scorching => age >= RayTicks;

        private float WidthMult =>
            ((Flags & WideFlag) != 0 ? EnergyDischargeRules.FocusedLensWidth : 1f) * (Thin ? 0.5f : 1f);

        // An Overload's line keeps burning after the ray (Burning Ground: twice as long). The thin
        // second ray never leaves one.
        private int ScorchLife =>
            Overload && !Thin
                ? (int)(EnergyDischargeRules.ScorchTicks * (BurningGround ? EnergyDischargeRules.BurningGroundMult : 1f))
                : 0;

        // How far the ray reaches this tick (it stops at walls).
        private float Length
        {
            get => Projectile.localAI[1];
            set => Projectile.localAI[1] = value;
        }

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = Frames;
            // It is long: draw it while any of it can be on screen, not only its centre.
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = (int)EnergyDischargeRules.RayLength + 64;
        }

        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600; // it ends itself (RayTicks + the scorch)
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = EnergyDischargeRules.HitTicks;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];

            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }

            int life = RayTicks + ScorchLife;

            if (age >= life)
            {
                Projectile.Kill();
                return;
            }

            Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX * owner.direction);

            if (!Scorching)
            {
                // The Moon Lord's ray follows the cursor -- the owner turns it, everyone else is told.
                if (Sweeps && Projectile.owner == Main.myPlayer)
                {
                    Vector2 want = (Main.MouseWorld - owner.MountedCenter).SafeNormalize(dir);
                    float angle = dir.ToRotation().AngleTowards(want.ToRotation(), TurnPerTick);
                    Vector2 turned = angle.ToRotationVector2();

                    if (Vector2.Dot(turned, dir) < 0.99995f && ++syncTimer >= 3)
                    {
                        syncTimer = 0;
                        Projectile.netUpdate = true;
                    }

                    dir = turned;
                }

                // The ray stays in the gunner's hands: it moves with them and holds their arm out
                // (the thin second ray leaves the arm to the first).
                Projectile.velocity = dir;
                Projectile.Center = owner.MountedCenter + dir * Muzzle;

                if (!Thin)
                {
                    owner.ChangeDir(dir.X >= 0f ? 1 : -1);
                    owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, dir.ToRotation() - MathHelper.PiOver2);
                }

                // It stops at the first wall (Plasma Conduits: it goes through them).
                if (Conduits)
                {
                    Length = EnergyDischargeRules.RayLength;
                }
                else
                {
                    Collision.LaserScan(Projectile.Center, dir, EnergyDischargeRules.RayWidth * WidthMult, EnergyDischargeRules.RayLength, Samples);
                    Length = (Samples[0] + Samples[1] + Samples[2]) / 3f;
                }

                if (age == 0)
                {
                    Burst(owner, dir);
                }
            }
            else if (age == RayTicks && Projectile.owner == Main.myPlayer)
            {
                // The OVERLOAD's line keeps burning where the ray was: a tenth of a strike, every
                // half second, to whatever stands on it (Burning Ground: twice that).
                float share = EnergyDischargeRules.ScorchShare * (BurningGround ? EnergyDischargeRules.BurningGroundMult : 1f);
                Projectile.damage = Math.Max(1, (int)Math.Round(Projectile.damage * share));
                Projectile.localNPCHitCooldown = EnergyDischargeRules.ScorchHitTicks;
            }

            Glow(dir);

            Projectile.frame = age / 3 % Frames;
            age++;
        }

        // The press, felt: a flash at the muzzle, a ring, sparks, a sound and -- for the gunner -- a
        // kick that grows with the heat spent. An OVERLOAD is all of it, louder and red.
        private void Burst(Player owner, Vector2 dir)
        {
            if (Main.dedServ)
            {
                return;
            }

            float spent = MathHelper.Clamp(HeatSpent / 100f, 0.3f, 1.2f);
            Color color = Overload ? OverloadColor : RayColor;

            // The thin second ray leaves its own small spark; the press is the first ray's.
            if (Thin)
            {
                ParticleBursts.Sparks(Projectile.Center, color, 5, 2.5f);
                return;
            }

            ParticleBursts.Flash(Projectile.Center, color, 1, Overload ? 5 : 3, 14);
            ParticleBursts.Ring(Projectile.Center, color, 6f, 24f + 30f * spent, 20, 2);
            ParticleBursts.Sparks(Projectile.Center, color, 6 + (int)(10 * spent), 3f + 3f * spent);

            SoundEngine.PlaySound(SoundID.Item72 with { Pitch = -0.35f, Volume = 0.6f + 0.4f * spent }, Projectile.Center);

            if (Overload)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.7f, Pitch = 0.2f }, Projectile.Center);
            }

            if (Projectile.owner == Main.myPlayer)
            {
                Main.instance.CameraModifiers.Add(new PunchCameraModifier(
                    owner.Center, -dir, 2f + 5f * spent + (Overload ? 3f : 0f), 6f, 12 + (int)(10 * spent), 1000f, "EnergyDischarge"));
            }
        }

        // Light along the ray and a few sparks on it (local, cheap: a handful of calls a tick).
        private void Glow(Vector2 dir)
        {
            if (Main.dedServ || Length <= 0f)
            {
                return;
            }

            Color color = Overload ? OverloadColor : RayColor;
            Vector3 light = color.ToVector3() * (Scorching ? 0.35f : 0.8f);

            for (float d = 0f; d < Length; d += 64f)
            {
                Lighting.AddLight(Projectile.Center + dir * d, light);
            }

            if (!Scorching)
            {
                Vector2 at = Projectile.Center + dir * Main.rand.NextFloat(Length);
                Dust d = Dust.NewDustPerfect(at, DustID.Electric, dir.RotatedByRandom(0.8f) * Main.rand.NextFloat(1f, 3f), 100, default, 0.8f);
                d.noGravity = true;
            }
            else if (Main.rand.NextBool(2))
            {
                Vector2 at = Projectile.Center + dir * Main.rand.NextFloat(Length);
                Dust d = Dust.NewDustPerfect(at, DustID.Torch, new Vector2(0f, -Main.rand.NextFloat(0.5f, 1.5f)), 100, default, 1.2f);
                d.noGravity = true;
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (Length <= 0f)
            {
                return false;
            }

            Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            float width = EnergyDischargeRules.RayWidth * WidthMult * (Scorching ? 0.6f : 1f);
            float point = 0f;

            return Collision.CheckAABBvLineCollision(
                targetHitbox.TopLeft(), targetHitbox.Size(),
                Projectile.Center, Projectile.Center + dir * Length,
                width, ref point);
        }

        // OnHitNPC runs where the hit is decided: on the owner's client.
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Chain Reaction: a foe the Discharge kills gives back some heat (the player checks the node).
            if (target.life <= 0)
            {
                Main.player[Projectile.owner].GetModPlayer<Players.EnergyShooterPlayer>().OnDischargeKill();
            }

            if (Scorching)
            {
                target.AddBuff(BuffID.OnFire, 240);
                return;
            }

            // Scorch: the ray sets what it hits on fire.
            if (Fire)
            {
                target.AddBuff(BuffID.OnFire, EnergyDischargeRules.ScorchBurnTicks);
            }

            if (!Main.dedServ)
            {
                ParticleBursts.Sparks(target.Center, Overload ? OverloadColor : RayColor, 4, 2.5f, 16);
            }
        }

        // The ray: its segment (tools/gen_bolts.ps1, a cross-section that tiles end to end) drawn
        // along its length, glowing (alpha 0 adds light), with a white-hot core on top. It swells
        // in, holds, and thins out; the OVERLOAD's burning line is a low red flicker after it.
        public override bool PreDraw(ref Color lightColor)
        {
            if (Length <= 0f)
            {
                return false;
            }

            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int frameHeight = texture.Height / Frames;
            Rectangle frame = new Rectangle(0, Projectile.frame * frameHeight, texture.Width, frameHeight);
            Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            float rotation = dir.ToRotation();
            Vector2 origin = new Vector2(0f, frameHeight / 2f);

            float thickness;
            Color body;
            Color core;

            if (!Scorching)
            {
                float swell = MathHelper.Clamp(age / 5f, 0.3f, 1f);
                float fade = MathHelper.Clamp((RayTicks - age) / 8f, 0.15f, 1f);
                thickness = swell * fade * WidthMult;
                body = (Overload ? OverloadColor : RayColor) with { A = 0 };
                core = Color.White with { A = 0 };
            }
            else
            {
                float left = 1f - (age - RayTicks) / (float)Math.Max(1, ScorchLife);
                thickness = 0.35f + 0.08f * (float)Math.Sin(age * 0.6f);
                body = OverloadColor with { A = 0 } * (0.6f * left);
                core = new Color(255, 200, 120, 0) * (0.5f * left);
            }

            for (float d = 0f; d < Length; d += texture.Width)
            {
                Rectangle piece = frame;
                piece.Width = (int)Math.Min(texture.Width, Length - d);
                Vector2 at = Projectile.Center + dir * d - Main.screenPosition;

                Main.EntitySpriteDraw(texture, at, piece, body, rotation, origin, new Vector2(1f, thickness), SpriteEffects.None, 0);
                Main.EntitySpriteDraw(texture, at, piece, core, rotation, origin, new Vector2(1f, thickness * 0.4f), SpriteEffects.None, 0);
            }

            return false;
        }
    }
}
