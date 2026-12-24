using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Held
{
    // A held sword's OWN STRIKE (D-069): what lands when its combo's finisher comes down
    // (IHeldSwing.Finisher). Every sword has its own -- a saw that grinds, a rift that pulls, a bell
    // that tolls -- each in its own file under Projectiles/Warrior/Finishers, all built on this:
    //
    //   * it is spawned by the sword's owner (HeldSwing calls Finisher on the owner's client only)
    //     and travels to every client as a projectile; ai[0] is the swing's aim, ai[1] and ai[2]
    //     are the strike's own;
    //   * it is drawn in light and particles only, in the sword's colour (IHeldSwing.SwingColor,
    //     read once when it appears), and it sounds on every client where it lands;
    //   * it hits each foe once unless it says otherwise (HitCooldown), and whatever it does to ONE
    //     foe is the sword's FinisherExtra (tests/SwordDpsSourceSmokeTest.ps1 counts it).
    public abstract class HeldFinisher : ModProjectile
    {
        // Drawn in light: the texture is never used.
        public override string Texture => "ETERNIA/Content/Projectiles/Held/RuneCircle";

        protected virtual int Life => 30;

        // -1: each foe once. A number: ticks before the same foe can be hit again.
        protected virtual int HitCooldown => -1;

        protected int Age => (int)Projectile.localAI[0];
        protected float Aim => Projectile.ai[0];
        protected int Facing => Math.Cos(Aim) >= 0.0 ? 1 : -1;
        protected Player Owner => Main.player[Projectile.owner];
        protected Color Tint { get; private set; } = Color.White;

        // The owner's client starts a strike at the point where the finisher lands.
        public static int Spawn<T>(Player player, Projectile swing, Vector2 at, int damage, float ai1 = 0f, float ai2 = 0f)
            where T : HeldFinisher
        {
            return Projectile.NewProjectile(swing.GetSource_FromThis(), at, Vector2.Zero, ModContent.ProjectileType<T>(),
                Math.Max(1, damage), swing.knockBack, player.whoAmI, swing.ai[2], ai1, ai2);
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
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = HitCooldown;
            Projectile.timeLeft = Life;
        }

        public sealed override void AI()
        {
            if (Age == 0 && Owner.HeldItem.ModItem is IHeldSwing swing)
            {
                Tint = swing.SwingColor;
            }

            if (Age == 0)
            {
                Start();
            }

            Behave();

            if (!Main.dedServ)
            {
                Effects();
            }

            Projectile.localAI[0]++;
        }

        // The first tick, on every client (a sound, a burst).
        protected virtual void Start() { }

        // Every tick, on every client: where it is and what it does.
        protected virtual void Behave() { }

        // Every tick, on clients only: its particles and light.
        protected virtual void Effects() { }

        // Its light, drawn every frame.
        protected virtual void DrawStrike() { }

        public override bool PreDraw(ref Color lightColor)
        {
            DrawStrike();
            return false;
        }

        // Thrown away from the swordsman, as the blade throws.
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.Center.X < Owner.Center.X ? -1 : 1;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ParticleBursts.Sparks(target.Center, Tint, hit.Crit ? 8 : 5, hit.Crit ? 4f : 3f, 18);
        }

        // ---- helpers ------------------------------------------------------------------------------

        protected static bool LineHits(Rectangle target, Vector2 from, Vector2 to, float width)
        {
            float point = 0f;
            return Collision.CheckAABBvLineCollision(target.TopLeft(), target.Size(), from, to, width, ref point);
        }

        protected static bool CircleHits(Rectangle target, Vector2 centre, float radius)
        {
            Vector2 nearest = Vector2.Clamp(centre, target.TopLeft(), target.BottomRight());
            return Vector2.DistanceSquared(nearest, centre) <= radius * radius;
        }

        protected static bool RingHits(Rectangle target, Vector2 centre, float inner, float outer)
        {
            float far = Math.Max(Vector2.Distance(centre, target.TopLeft()), Math.Max(Vector2.Distance(centre, target.BottomRight()),
                Math.Max(Vector2.Distance(centre, target.TopRight()), Vector2.Distance(centre, target.BottomLeft()))));
            return CircleHits(target, centre, outer) && far >= inner;
        }

        // The top of the ground under a point (the first solid tile within `tiles` down), or the
        // point itself over a pit. The world is the same on every client, so is the answer.
        protected static Vector2 Ground(Vector2 at, int tiles = 10)
        {
            Point tile = at.ToTileCoordinates();

            for (int y = tile.Y; y <= tile.Y + tiles; y++)
            {
                if (WorldGen.InWorld(tile.X, y) && WorldGen.SolidTile(tile.X, y))
                {
                    return new Vector2(at.X, y * 16f);
                }
            }

            return at;
        }

        // A light line drawn now (PreDraw): a straight one when jag is 0.
        protected void Line(Vector2 from, Vector2 to, Color color, float opacity, int width = 1, float jag = 0f, int seed = 0)
        {
            ShotFx.Arc(from, to, color, jag, seed, opacity, width);
        }

        // How far along a span of ticks the strike is, 0 to 1.
        protected float Span(int from, int to) => MathHelper.Clamp((Age - from) / (float)Math.Max(1, to - from), 0f, 1f);

        // Server or single player: the side that moves NPCs.
        protected static bool MovesNpcs => Main.netMode != NetmodeID.MultiplayerClient;
    }
}
