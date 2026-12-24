using System;
using System.IO;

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
        protected virtual int Duration => Math.Max(1, (int)Projectile.ai[1]);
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
        private bool[] thrown;

        // Where the blade was a tick ago: a fast one is felt all the way it came (Colliding).
        private Vector2 wasHand;
        private float wasAngle;
        private float wasReach;
        private int wasAge = -1;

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

        // The button this move listens to while it goes on (None: it plays through): left or right. Its
        // owner's client reads it, and every client knows whether it is still down (Pressed).
        protected enum Button { None, Left, Right }

        protected virtual Button Listens => Button.None;

        protected bool Pressed { get; private set; }

        // Where the blade throws a foe it reaches, or null for the blow's own knockback. Asked once a foe,
        // by the side that moves NPCs (the server); never of a boss or of one that shrugs off knockback.
        protected virtual Vector2? Throws(NPC target) => null;

        // Does this hit carry the sword's own bite (its on-hit identity)?
        protected virtual bool Bites(NPC target) => true;

        // How many ticks a hit stops the blade.
        protected virtual int StopTicks(NPC.HitInfo hit) => hit.Crit ? 4 : 2;

        // How far the front arm stretches to the hand (a bent elbow: a quarter).
        protected virtual Player.CompositeArmStretchAmount Stretch => Player.CompositeArmStretchAmount.Full;

        // The move landed (its owner's client).
        protected virtual void Struck(NPC target, NPC.HitInfo hit) { }

        protected abstract void DrawMove(Color light);

        // Its light: a sword's own colour.
        protected virtual Color TintOf(Item item) => item.ModItem is IHeldSwing swing ? swing.SwingColor : Color.White;

        // Every tick, on every client, once the front arm follows the hand: the rest of the body (a fist's
        // other hand, its lean).
        protected virtual void Posed(Player owner) { }

        // ---- the base ------------------------------------------------------------------------------

        // carry: a place, from the swordsman, for a move that strikes away from the hand (Projectile.velocity).
        public static int Spawn<T>(Player player, Item item, Vector2 aim, int damage, float knockback, float own = 0f, Vector2 carry = default) where T : HeldMove
        {
            return Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, carry,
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
                Tint = TintOf(owner.HeldItem);
                Move();
                Projectile.Center = Point;
                Remember();

                for (int i = 0; i < Projectile.oldPos.Length; i++)
                {
                    Projectile.oldPos[i] = Projectile.position;    // a ribbon starts at the blade, not the body
                }

                Start();
            }

            if (Listens != Button.None && Projectile.owner == Main.myPlayer)
            {
                bool down = (Listens == Button.Left ? owner.controlUseItem : owner.controlUseTile) && !owner.noItems && !owner.CCed;

                if (down != Pressed)
                {
                    Pressed = down;
                    Projectile.netUpdate = true;
                }
            }

            Remember();
            Move();
            ThrowFoes();
            Projectile.Center = Point;
            Projectile.rotation = Angle;
            Projectile.spriteDirection = Facing;

            owner.ChangeDir(Facing);
            owner.heldProj = Projectile.whoAmI;
            // (an arm is drawn turned with the body: what the body leans is taken off)
            owner.SetCompositeArmFront(true, Stretch, ((Hand - Shoulder).LengthSquared() > 4f
                ? (Hand - Shoulder).ToRotation() - MathHelper.PiOver2
                : Angle - MathHelper.PiOver2) - owner.fullRotation);
            Posed(owner);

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
                wasAge = Age;
                return;
            }

            wasAge = Age;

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

        // The side that moves NPCs throws the foes the blade reaches (Throws), each once a move.
        private void ThrowFoes()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || !Cuts)
            {
                return;
            }

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly || npc.boss || npc.dontTakeDamage || npc.knockBackResist <= 0f ||
                    (thrown != null && thrown[i]) || (Projectile.ownerHitCheck && !Owner.CanHit(npc)) || Colliding(Projectile.Hitbox, npc.Hitbox) == false)
                {
                    continue;
                }

                if (Throws(npc) is not Vector2 way)
                {
                    continue;
                }

                thrown ??= new bool[Main.maxNPCs];
                thrown[i] = true;
                npc.velocity = way * MathHelper.Clamp(npc.knockBackResist, 0.25f, 1f);
                npc.netUpdate = true;
            }
        }

        // Every foe can be struck again: a saw's next tooth, a spin's next turn.
        protected void Again()
        {
            Array.Clear(Projectile.localNPCImmunity, 0, Projectile.localNPCImmunity.Length);

            if (thrown != null)
            {
                Array.Clear(thrown, 0, thrown.Length);
            }
        }

        public override void SendExtraAI(BinaryWriter writer) => writer.Write(Pressed);

        public override void ReceiveExtraAI(BinaryReader reader) => Pressed = reader.ReadBoolean();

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

        private void Remember()
        {
            wasHand = Hand;
            wasAngle = Angle;
            wasReach = Reach;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => BladeHits(targetHitbox);

        // The blade now, and where it passed since the last tick: a swing can turn half a circle in three
        // ticks, and what stands between two of them is cut too.
        protected bool BladeHits(Rectangle target)
        {
            float width = Width * Projectile.scale;

            if (LineHits(target, Hand, Point, width))
            {
                return true;
            }

            float turned = MathHelper.WrapAngle(Angle - wasAngle);
            int steps = (int)(Math.Abs(turned) / 0.22f);

            for (int i = 1; i <= steps; i++)
            {
                float back = i / (steps + 1f);
                Vector2 hand = Vector2.Lerp(Hand, wasHand, back);
                Vector2 way = (Angle - turned * back).ToRotationVector2();

                if (LineHits(target, hand, hand + way * MathHelper.Lerp(Reach, wasReach, back), width))
                {
                    return true;
                }
            }

            return false;
        }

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

        // A move that follows the cursor away from the hand: its owner's client says where it is wanted
        // (Projectile.velocity, from the swordsman, no further than range), a few times a second.
        protected Vector2 Wanted => Shoulder + Projectile.velocity;

        protected void Follow(float range)
        {
            if (Projectile.owner != Main.myPlayer)
            {
                return;
            }

            Vector2 to = Main.MouseWorld - Shoulder;
            float far = to.Length();
            to = far > range ? to * (range / far) : to;

            if (Vector2.DistanceSquared(to, sent) > 36f && Main.GameUpdateCount % 5 == 0)
            {
                sent = to;
                Projectile.netUpdate = true;
            }

            Projectile.velocity = to;
        }

        private Vector2 sent;

        protected static bool CircleHits(Rectangle target, Vector2 centre, float radius)
        {
            Vector2 nearest = Vector2.Clamp(centre, target.TopLeft(), target.BottomRight());
            return Vector2.DistanceSquared(nearest, centre) <= radius * radius;
        }

        // ---- drawing ---------------------------------------------------------------------------------

        protected static float EaseOut(float t) => 1f - (float)Math.Pow(1f - MathHelper.Clamp(t, 0f, 1f), 3);

        // ---- poses, for a move to build on ---------------------------------------------------------

        // How far the sword's own sprite reaches from the hand.
        protected float SwordReach => Owner.HeldItem.width * 1.05f * Projectile.scale;

        // A cut across the aim: a breath of wind-up, then from one angle to the other (radians from the
        // aim, + clockwise as the player faces), over by `end`. hand: how far out the hand is.
        protected void Cut(float from, float to, float windup = 0.16f, float end = 1f, float hand = 8f)
        {
            float swept = T < windup ? -0.07f * (float)Math.Sin(T / Math.Max(0.01f, windup) * MathHelper.Pi) : EaseOut(Span(windup, end));
            Angle = Aim + Facing * MathHelper.Lerp(from, to, swept);
            Hand = Shoulder + Angle.ToRotationVector2() * hand;
            Reach = SwordReach;
        }

        // A thrust: drawn back until `windup`, in by `full`, kept there until `until`, let go. Returns how far
        // out it is (-0.4 to 1). push: how far the hand goes; off: radians off the aim.
        protected float Thrust(float windup, float full, float until, float push, float off = 0f)
        {
            float deep = T < windup ? -0.4f * (float)Math.Sin(Span(0f, windup) * MathHelper.PiOver2)
                : T < full ? MathHelper.Lerp(-0.4f, 1f, EaseOut(Span(windup, full)))
                : T < until ? 1f
                : 1f - Span(until, 1f);

            Angle = Aim + Facing * off;
            Hand = Shoulder + Angle.ToRotationVector2() * (8f + deep * push);
            Reach = SwordReach;
            return deep;
        }

        // Is this the tick the move gets to that share of it (or that tick)? Once, even when the blade makes
        // time up after a hit and jumps over it.
        protected bool Reaches(float share) => ReachesTick((int)Math.Ceiling(Duration * share));

        protected bool ReachesTick(int tick) => wasAge < tick && Age >= tick;

        // How far t is from one moment of the move to another, 0 to 1.
        protected float Span(float from, float to) => MathHelper.Clamp((T - from) / Math.Max(0.001f, to - from), 0f, 1f);

        // The sword's sprite, its hand on Hand, pointing along Angle. frame: which of its frames (-1: the
        // one its animation shows). hilt: the grip and the guard alone (its _Hilt picture, D-078), for a sword
        // whose blade is drawn some other way.
        // slid: that many pixels further along the blade's way.
        protected void DrawSword(Color light, int frame = -1, bool hilt = false, float opacity = 1f, float slid = 0f, float turned = 0f)
        {
            Item item = Owner.HeldItem;
            Texture2D texture = WeaponGlow.Sprite(item, out Rectangle source);
            Texture2D glow = WeaponGlow.For(item);

            if (frame >= 0)
            {
                source.Y = frame * item.height;
                source.Height = item.height;
            }

            if (hilt && WeaponGlow.Hilt(item, out Texture2D hiltGlow) is Texture2D alone)
            {
                texture = alone;
                glow = hiltGlow;
                source = alone.Frame();
            }

            Vector2 grip = new Vector2(item.width * GripX, item.height * GripY);

            if (Facing < 0)
            {
                grip.X = source.Width - grip.X;
            }

            float turn = Facing > 0 ? MathHelper.PiOver4 : MathHelper.PiOver4 * 3f;
            SpriteEffects effects = Facing > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            float angle = Angle + turned;
            Vector2 at = Hand + angle.ToRotationVector2() * slid - Main.screenPosition;

            Main.EntitySpriteDraw(texture, at, source, light * opacity, angle + turn, grip, Projectile.scale, effects, 0);

            if (glow != null)
            {
                Main.EntitySpriteDraw(glow, at, source, Color.White * opacity, angle + turn, grip, Projectile.scale, effects, 0);
            }
        }

        // The sword again in light: afterimages behind a cut (step radians apart), or a blade lit from within
        // (one, on the blade itself).
        protected void DrawGhosts(Color color, int count, float step, float opacity)
        {
            for (int i = count; i >= 1; i--)
            {
                DrawSword(new Color(color.R, color.G, color.B, 0), opacity: opacity * (1f - (i - 1f) / count), turned: -Facing * step * i);
            }
        }
    }
}
