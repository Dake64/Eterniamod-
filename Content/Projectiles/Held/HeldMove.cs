using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Globals;
using Eternia.Content.Items;
using Eternia.Content.Particles;
using Eternia.Content.Systems;

namespace Eternia.Content.Projectiles.Held
{
    // ONE MOVE OF A SWORD THAT FIGHTS ITS OWN WAY (IHeldMoves, D-077). The base takes care of what
    // every move shares, so a move only says how it goes:
    //
    //   * ai[1] is how long it lasts (ticks), ai[2] its aim; ai[0] is the move's own number. Spawned by
    //     its owner's client, it travels to every client, which play it the same way.
    //   * Move() poses it every tick: Hand, Angle and Reach say where the blade is; the arm follows.
    //   * The blade is the line from the hand to its point (Colliding), each foe once a move, only
    //     while Cuts says so. A hit is the sword's own (SwordIdentityGlobalItem) and bleeds like one.
    //   * WEIGHT: a hit stops the blade for a few ticks (Stop) -- the blade alone, on the screen of
    //     the one who strikes, never the world -- and it makes the time up afterwards, so the move
    //     still ends with the use.
    public abstract class HeldMove : ModProjectile
    {
        // The hand on a sword's sprite (HeldSwing's fractions of its frame).
        protected const float GripX = 0.2f, GripY = 0.8f;

        // Drawn from the sword's own sprite, or cell by cell: this texture is never used.
        public override string Texture => "ETERNIA/Content/Projectiles/Held/RuneCircle";

        protected Player Owner => Main.player[Projectile.owner];
        protected int Duration => Math.Max(1, (int)Projectile.ai[1]);
        protected float Aim => Projectile.ai[2];
        protected int Facing => Math.Cos(Aim) >= 0.0 ? 1 : -1;
        protected Color Tint { get; private set; } = Color.White;

        // Ticks into the move, and how far through it is (0 to 1).
        protected int Age => (int)Projectile.localAI[0];
        protected float T => MathHelper.Clamp(Age / (float)Duration, 0f, 1f);

        // The pose, set by Move() every tick.
        protected Vector2 Hand;
        protected float Angle;
        protected float Reach;

        private bool started;
        private int stopped;
        private int behind;

        // ---- what a move says ----------------------------------------------------------------------

        // Is this still the sword that made it?
        protected abstract bool Wields(Item item);

        // The first tick, on every client: its sound.
        protected virtual void Start() { }

        // Every tick, on every client: where the blade is.
        protected abstract void Move();

        // Every tick, on clients only: its light and particles.
        protected virtual void Effects() { }

        // Is the blade cutting now?
        protected abstract bool Cuts { get; }

        protected virtual float Width => 20f;

        protected virtual bool Over => Age > Duration;

        // A held button keeps a move where it is (the stretched sabre): the move does not go on, and
        // neither does the use, until the button is let go.
        protected virtual bool Waits => false;

        // Does this hit carry the sword's own bite (its on-hit identity)?
        protected virtual bool Bites(NPC target) => true;

        // How many ticks a hit stops the blade.
        protected virtual int StopTicks(NPC.HitInfo hit) => hit.Crit ? 4 : 2;

        // The move landed (its owner's client).
        protected virtual void Struck(NPC target, NPC.HitInfo hit) { }

        protected abstract void DrawMove(Color light);

        // ---- the base ------------------------------------------------------------------------------

        public static int Spawn<T>(Player player, Item item, Vector2 aim, int damage, float knockback, float own = 0f) where T : HeldMove
        {
            return Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, Vector2.Zero,
                ModContent.ProjectileType<T>(), Math.Max(1, damage), knockback, player.whoAmI,
                own, Math.Max(1, player.itemAnimationMax), aim.ToRotation());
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
            Projectile.localNPCHitCooldown = -1;    // each foe once a move
            Projectile.timeLeft = 600;
        }

        // It goes where the hand goes (velocity is free for a move's own use).
        public override bool ShouldUpdatePosition() => false;

        protected Vector2 Shoulder => Owner.RotatedRelativePoint(Owner.MountedCenter);

        protected virtual Vector2 Point => Hand + Angle.ToRotationVector2() * Reach;

        public sealed override void AI()
        {
            Player owner = Owner;

            if (!owner.active || owner.dead || !Wields(owner.HeldItem) || Over)
            {
                Projectile.Kill();
                return;
            }

            Projectile.scale = owner.GetAdjustedItemScale(owner.HeldItem);

            if (!started)
            {
                started = true;
                Last();
                Tint = owner.HeldItem.ModItem is IHeldSwing swing ? swing.SwingColor : Color.White;
                Move();
                Projectile.Center = Point;

                for (int i = 0; i < Projectile.oldPos.Length; i++)
                {
                    Projectile.oldPos[i] = Projectile.position;    // a ribbon starts at the blade, not the body
                }

                Start();
            }

            Move();
            Projectile.Center = Point;
            Projectile.rotation = Angle;
            Projectile.spriteDirection = Facing;

            owner.ChangeDir(Facing);
            owner.heldProj = Projectile.whoAmI;
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (Hand - Shoulder).LengthSquared() > 4f
                ? (Hand - Shoulder).ToRotation() - MathHelper.PiOver2
                : Angle - MathHelper.PiOver2);

            if (!Main.dedServ)
            {
                Effects();
            }

            if (Waits)
            {
                Projectile.timeLeft = Math.Max(Projectile.timeLeft, 120);
                owner.itemAnimation = Math.Max(owner.itemAnimation, Math.Max(2, Duration - Age + 1));
                owner.itemTime = owner.itemAnimation;
                stopped = behind = 0;
                return;
            }

            // stopped by a hit, then making the time up
            if (stopped > 0)
            {
                stopped--;
                behind++;
            }
            else
            {
                Projectile.localAI[0]++;

                if (behind > 0)
                {
                    behind--;
                    Projectile.localAI[0]++;
                }
            }
        }

        // One blade at a time: the move before this one ends where this one begins.
        private void Last()
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];

                if (other.active && other.owner == Projectile.owner && other.whoAmI != Projectile.whoAmI && other.ModProjectile is HeldMove)
                {
                    other.Kill();
                }
            }
        }

        public override bool? CanDamage() => Cuts ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            LineHits(targetHitbox, Hand, Point, Width * Projectile.scale);

        protected static bool LineHits(Rectangle target, Vector2 from, Vector2 to, float width)
        {
            float point = 0f;
            return Collision.CheckAABBvLineCollision(target.TopLeft(), target.Size(), from, to, width, ref point);
        }

        public override void CutTiles()
        {
            DelegateMethods.tilecut_0 = Terraria.Enums.TileCuttingContext.AttackProjectile;
            Utils.PlotTileLine(Hand, Point, Width * Projectile.scale, DelegateMethods.CutTiles);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.Center.X < Owner.Center.X ? -1 : 1;

            if (Owner.HeldItem.ModItem is IBleedWeapon)
            {
                ModContent.GetInstance<SwordIdentityGlobalItem>().ModifyHitNPC(Owner.HeldItem, Owner, target, ref modifiers);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Owner.HeldItem.ModItem is IBleedWeapon && Bites(target))
            {
                ModContent.GetInstance<SwordIdentityGlobalItem>().OnHitNPC(Owner.HeldItem, Owner, target, hit, damageDone);
            }

            stopped = Math.Max(stopped, StopTicks(hit));

            Vector2 at = Vector2.Clamp(Point, target.TopLeft, target.BottomRight);
            ParticleBursts.Sparks(at, Tint, hit.Crit ? 9 : 5, hit.Crit ? 4.5f : 3f, 18);

            if (hit.Crit)
            {
                ShotFx.Twinkle(at, Color.White, 4, 14);
            }

            Struck(target, hit);
        }

        public sealed override bool PreDraw(ref Color lightColor)
        {
            if (started && Wields(Owner.HeldItem))
            {
                DrawMove(Lighting.GetColor(Owner.Center.ToTileCoordinates()));
            }

            return false;
        }

        // ---- drawing ---------------------------------------------------------------------------------

        protected static float EaseOut(float t) => 1f - (float)Math.Pow(1f - MathHelper.Clamp(t, 0f, 1f), 3);

        // How far t is from one moment of the move to another, 0 to 1.
        protected float Span(float from, float to) => MathHelper.Clamp((T - from) / Math.Max(0.001f, to - from), 0f, 1f);

        // The sword's sprite, its hand on Hand, pointing along Angle. frame: which of its frames (-1: the
        // one its animation shows). hilt: only the bottom-left square of that many texture pixels -- the
        // grip and the guard -- for a sword whose blade is drawn some other way.
        protected void DrawSword(Color light, int frame = -1, int hilt = 0, float opacity = 1f)
        {
            Item item = Owner.HeldItem;
            Texture2D texture = WeaponGlow.Sprite(item, out Rectangle source);

            if (frame >= 0)
            {
                source.Y = frame * item.height;
                source.Height = item.height;
            }

            Vector2 grip = new Vector2(item.width * GripX, item.height * GripY);

            if (hilt > 0)
            {
                source.Y += item.height - hilt;
                source.Height = hilt;
                source.Width = hilt;
                grip.Y -= item.height - hilt;
            }

            if (Facing < 0)
            {
                grip.X = source.Width - grip.X;
            }

            float turn = Facing > 0 ? MathHelper.PiOver4 : MathHelper.PiOver4 * 3f;
            SpriteEffects effects = Facing > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 at = Hand - Main.screenPosition;

            Main.EntitySpriteDraw(texture, at, source, light * opacity, Angle + turn, grip, Projectile.scale, effects, 0);

            Texture2D glow = WeaponGlow.For(item);

            if (glow != null)
            {
                Main.EntitySpriteDraw(glow, at, source, Color.White * opacity, Angle + turn, grip, Projectile.scale, effects, 0);
            }
        }
    }
}
