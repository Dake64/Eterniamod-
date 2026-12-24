using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Globals;
using Eternia.Content.Items;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Systems;

namespace Eternia.Content.Projectiles.Held
{
    // A SWORD SWUNG BY HAND (D-069, 2026-12-16; the owner: "mejora las armas ... en todos los
    // aspectos"; Calamity's swords swing their own arcs, and anime's heavy blades wind up, cut and
    // follow through). A sword that is IHeldSwing hides vanilla's swing and this swings it instead:
    //
    //   * its own eased ARC: a breath of wind-up, a fast cut, a slow follow-through; the arm follows
    //     the hilt. Down, then up, then the FINISHER: from behind the head to the ground, slower,
    //     harder, bigger, and the sword's own strike where the blade crosses the aim, in front of
    //     the swordsman (IHeldSwing.Finisher).
    //   * its LIGHT: a ribbon of the sword's colour along the point, the blade's afterimages, motes.
    //   * its HIT in tiers: every hit sparks; a crit or the finisher also flashes (once a swing at
    //     most: no more than ~3 flashes a second) and the finisher kicks the camera.
    //   * its SOUND: a heavy whoosh, lower for the finisher.
    //
    // ai[0] the swing of the combo, ai[1] its length in ticks, ai[2] the aim (radians): sent with the
    // projectile, so every client swings the same arc. Its position is the blade's POINT (the ribbon
    // follows it); the hit is the line from the hand to the point. The owner's client decides the
    // hits, as for any player's projectile; the look and the sound are on every client.
    public class HeldSwing : ModProjectile
    {
        // It draws the sword it swings, never a texture of its own.
        public override string Texture => "ETERNIA/Content/Projectiles/Warrior/Slashes/Clean";

        private const int Afterimages = 4;

        // where the hand holds a sword on its frame: a diagonal sword, grip bottom-left
        private const float GripX = 0.2f, GripY = 0.8f;

        // from the hand to the point, in frame widths (the blade's diagonal, a little short of the tip)
        private const float ReachPerWidth = 1.05f;

        private readonly float[] pastAngles = new float[Afterimages];
        private float angle;
        private bool struck, flashed, punched;

        private int Step => (int)Projectile.ai[0];
        private int Duration => Math.Max(1, (int)Projectile.ai[1]);
        private float Aim => Projectile.ai[2];
        private int Facing => Math.Cos(Aim) >= 0.0 ? 1 : -1;
        private float Progress => MathHelper.Clamp(Projectile.localAI[0] / Duration, 0f, 1f);

        // Starts a swing of the held sword (its owner's client, from Shoot).
        public static void Spawn(Player player, IEntitySource source, Item item, IHeldSwing swing, Vector2 aim, int damage, float knockback)
        {
            int ticks = Math.Max(1, player.itemAnimationMax);
            int step = player.GetModPlayer<HeldSwingPlayer>().Advance(item, swing, ticks);
            bool finisher = swing.ComboLength > 1 && step == swing.ComboLength - 1;

            if (finisher)
            {
                damage = (int)Math.Round(damage * swing.FinisherDamage);
                knockback *= 1.5f;
            }

            Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, ModContent.ProjectileType<HeldSwing>(),
                damage, knockback, player.whoAmI, step, ticks, aim.ToRotation());
        }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.ownerHitCheck = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;    // each foe once a swing
            Projectile.timeLeft = 600;
        }

        // The arc of a swing to the right (a swing to the left mirrors it): where the blade starts and
        // ends against the aim, in radians (down is positive), and how much of it is wind-up.
        private static void Arc(int step, bool finisher, out float from, out float to, out float windup)
        {
            if (finisher)
            {
                from = -2.7f; to = 1.75f; windup = 0.3f;        // overhead, from behind the head to the ground
            }
            else if (step % 2 == 0)
            {
                from = -1.9f; to = 1.4f; windup = 0.15f;        // down
            }
            else
            {
                from = 1.4f; to = -1.9f; windup = 0.15f;        // up
            }
        }

        // A breath of wind-up (the blade drawn back a little), then a fast cut easing into the
        // follow-through.
        private static float Ease(float t, float windup)
        {
            if (t < windup)
            {
                return -0.06f * (float)Math.Sin(t / windup * MathHelper.Pi);
            }

            float u = (t - windup) / (1f - windup);
            return 1f - (float)Math.Pow(1f - u, 3);
        }

        private bool Finisher(IHeldSwing swing) => swing.ComboLength > 1 && Step == swing.ComboLength - 1;

        private static Vector2 Shoulder(Player owner) => owner.RotatedRelativePoint(owner.MountedCenter);

        private Vector2 Hand(Player owner, float a) => Shoulder(owner) + a.ToRotationVector2() * 8f;

        // Where the blade's point crosses the aim: the finisher's strike lands there.
        private Vector2 StrikePoint(Player owner, float reach) => Hand(owner, Aim) + Aim.ToRotationVector2() * reach;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];

            if (!owner.active || owner.dead || owner.HeldItem.ModItem is not IHeldSwing swing || Projectile.localAI[0] > Duration)
            {
                Projectile.Kill();
                return;
            }

            bool finisher = Finisher(swing);
            Arc(Step, finisher, out float from, out float to, out float windup);
            float t = Progress;

            for (int i = Afterimages - 1; i > 0; i--)
            {
                pastAngles[i] = pastAngles[i - 1];
            }

            pastAngles[0] = angle;
            angle = Aim + Facing * MathHelper.Lerp(from, to, Ease(t, windup));

            Projectile.scale = owner.GetAdjustedItemScale(owner.HeldItem) * (finisher ? 1.15f : 1f);
            float reach = owner.HeldItem.width * ReachPerWidth * Projectile.scale;
            Projectile.Center = Hand(owner, angle) + angle.ToRotationVector2() * reach;
            Projectile.rotation = angle;
            Projectile.spriteDirection = Facing;

            owner.ChangeDir(Facing);
            owner.heldProj = Projectile.whoAmI;
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, angle - MathHelper.PiOver2);

            if (Projectile.localAI[0] == 0f)
            {
                // the first update: the afterimages and the ribbon start at the blade, not the body
                for (int i = 0; i < Afterimages; i++)
                {
                    pastAngles[i] = angle;
                }

                for (int i = 0; i < Projectile.oldPos.Length; i++)
                {
                    Projectile.oldPos[i] = Projectile.position;
                }

                SoundEngine.PlaySound(finisher
                    ? SoundID.Item71 with { Pitch = -0.35f, Volume = 0.9f }
                    : SoundID.Item1 with { Pitch = -0.3f + 0.12f * Step, PitchVariance = 0.08f }, owner.Center);
            }

            // The finisher's strike, the moment the blade crosses the aim, at the point on the aim line
            // (its owner decides it, once): in front of the swordsman, where they point. The blade
            // goes on to the ground, but striking where it ends put every strike in the floor
            // (2026-12-19, the owner: the Revenite's heartbeat "siempre sale abajo").
            if (finisher && !struck && MathHelper.Lerp(from, to, Ease(t, windup)) >= 0f && Projectile.owner == Main.myPlayer)
            {
                struck = true;
                int baseDamage = (int)Math.Round(Projectile.damage / Math.Max(0.01f, swing.FinisherDamage));
                swing.Finisher(owner, Projectile, StrikePoint(owner, reach), baseDamage);
            }

            if (!Main.dedServ && t > windup && t < 0.85f)
            {
                Color color = swing.SwingColor;
                Lighting.AddLight(Projectile.Center, color.ToVector3() * 0.6f);

                if (Main.rand.NextBool(finisher ? 1 : 2))
                {
                    Vector2 along = (angle + Facing * MathHelper.PiOver2).ToRotationVector2();
                    ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2Circular(6f, 6f), along * Main.rand.NextFloat(1f, 2.5f), color, 18));
                }
            }

            Projectile.localAI[0]++;
        }

        // It cuts while the blade is moving, not while it is drawn back or settling.
        public override bool? CanDamage()
        {
            Player owner = Main.player[Projectile.owner];

            if (owner.HeldItem.ModItem is not IHeldSwing swing)
            {
                return false;
            }

            Arc(Step, Finisher(swing), out _, out _, out float windup);
            float t = Progress;
            return t >= windup && t <= 0.9f ? null : false;
        }

        // The blade is the line from the hand to the point.
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Player owner = Main.player[Projectile.owner];
            float point = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Hand(owner, angle), Projectile.Center, 22f * Projectile.scale, ref point);
        }

        // Grass and pots fall to it as to any sword.
        public override void CutTiles()
        {
            DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
            Player owner = Main.player[Projectile.owner];
            Utils.PlotTileLine(Hand(owner, angle), Projectile.Center, 22f * Projectile.scale, DelegateMethods.CutTiles);
        }

        // The sword bites as it does by hand: its own identity on a hit (SwordIdentityGlobalItem), the
        // foe thrown away from the swordsman.
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            Player owner = Main.player[Projectile.owner];
            modifiers.HitDirectionOverride = target.Center.X < owner.Center.X ? -1 : 1;

            if (owner.HeldItem.ModItem is IBleedWeapon)
            {
                ModContent.GetInstance<SwordIdentityGlobalItem>().ModifyHitNPC(owner.HeldItem, owner, target, ref modifiers);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player owner = Main.player[Projectile.owner];

            if (owner.HeldItem.ModItem is not IHeldSwing swing)
            {
                return;
            }

            if (owner.HeldItem.ModItem is IBleedWeapon)
            {
                ModContent.GetInstance<SwordIdentityGlobalItem>().OnHitNPC(owner.HeldItem, owner, target, hit, damageDone);
            }

            // the hit, in tiers: sparks always; a crit or the finisher flashes; the finisher kicks
            bool finisher = Finisher(swing);
            Color color = swing.SwingColor;
            Vector2 at = Vector2.Lerp(target.Center, Projectile.Center, 0.35f);

            ParticleBursts.Sparks(at, color, hit.Crit || finisher ? 9 : 5, hit.Crit || finisher ? 4.5f : 3f, 18);

            if ((hit.Crit || finisher) && !flashed)
            {
                flashed = true;
                ParticleBursts.Flash(at, color, 1, finisher ? 4 : 3, 10);
                ShotFx.Twinkle(at, Color.White, finisher ? 5 : 4, 14);
            }

            if (finisher && !punched)
            {
                punched = true;
                ShotFx.Punch(at, 3f, 10);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player owner = Main.player[Projectile.owner];
            Item item = owner.HeldItem;

            if (item.ModItem is not IHeldSwing swing || Projectile.localAI[0] <= 0f)
            {
                return false;
            }

            Color color = swing.SwingColor;
            bool finisher = Finisher(swing);

            // the ribbon of light along the point
            ShotFx.Ribbon(Projectile, color, color * 0.4f, finisher ? 4 : 3, 0.8f, 150f);

            Texture2D texture = WeaponGlow.Sprite(item, out Rectangle frame);
            Vector2 origin = new Vector2(frame.Width * (Facing > 0 ? GripX : 1f - GripX), frame.Height * GripY);
            SpriteEffects effects = Facing > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            float turn = Facing > 0 ? MathHelper.PiOver4 : MathHelper.PiOver4 * 3f;

            // the afterimages, fading behind the blade
            for (int i = Afterimages - 1; i >= 0; i--)
            {
                float fade = (1f - (i + 1f) / (Afterimages + 1f)) * 0.5f;
                Main.EntitySpriteDraw(texture, Hand(owner, pastAngles[i]) - Main.screenPosition, frame, ShotFx.Light(color) * fade,
                    pastAngles[i] + turn, origin, Projectile.scale, effects, 0);
            }

            // the blade, lit by the world at the hand, and its glow at full strength
            Color light = Lighting.GetColor(owner.Center.ToTileCoordinates());
            WeaponGlow.Draw(item, Hand(owner, angle) - Main.screenPosition, light, angle + turn, origin, Projectile.scale, effects);
            return false;
        }
    }
}
