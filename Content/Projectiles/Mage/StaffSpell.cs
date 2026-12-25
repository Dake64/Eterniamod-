using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles.Mage
{
    // WHAT A STAFF CASTS WHEN IT IS NOT A BOLT (D-077, 2026-12-24): the dust that waits for a snap, the
    // lances that hang round you, the tornado you steer... One class each, over this. Every one is a Magic
    // hit of its caster's, so the class, the infusion (ElementalAffinityGlobalProjectile) and the Link treat
    // it as any spell. ai[0] its element, ai[1] its own state, ai[2] = 1 awakened: they travel to every
    // client; it strikes as its element does for anyone (ElementalArsenalBolt.Touch).
    //
    // Drawn cell by cell on the art grid (ArtCells), lit by the world or by itself.
    public abstract class StaffSpell : ModProjectile
    {
        // The texture is never used.
        public override string Texture => "ETERNIA/Content/Projectiles/Held/RuneCircle";

        protected Player Owner => Main.player[Projectile.owner];

        protected bool Mine => Projectile.owner == Main.myPlayer;

        protected int Age => (int)Projectile.localAI[0];

        protected int Element => Math.Clamp((int)Projectile.ai[0], 0, ElementalAttunement.Count - 1);

        protected ref float State => ref Projectile.ai[1];

        protected bool Awakened => Projectile.ai[2] == 1f;

        // Ticks it lasts, and between two blows on the same foe (-1: one, and no more).
        protected abstract int Lasts { get; }
        protected virtual int Every => -1;
        protected virtual int Size => 16;

        // Does it strike as its element does? (Not every wand has one.)
        protected virtual bool HasElement => true;

        // The cursor, or its own path, moves it: the Cyclone's seeking leaves it alone.
        public virtual bool Steered => true;

        public override void SetDefaults()
        {
            Projectile.width = Size;
            Projectile.height = Size;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = Every;
            Projectile.timeLeft = Lasts;
        }

        public sealed override void AI()
        {
            if (Projectile.localAI[0]++ == 0f)
            {
                Begins();
            }

            Lives();
        }

        // The first tick, and every tick, on every client.
        protected virtual void Begins() { }
        protected abstract void Lives();

        public sealed override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (HasElement)
            {
                ElementalArsenalBolt.Touch(target, damageDone, Element, Mine);
            }

            StruckFoes++;
            Struck(target, hit, damageDone);
        }

        // How many foes one blow of it reaches at most (0: all it touches). A blast strikes the few it finds
        // first, or a worm would take it on every segment.
        protected virtual int MostFoes => 0;

        protected int StruckFoes { get; private set; }

        public override bool? CanHitNPC(NPC target) => MostFoes > 0 && StruckFoes >= MostFoes ? false : null;

        // It may strike them all again: a throw back, a last burst.
        protected void Anew()
        {
            StruckFoes = 0;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                Projectile.localNPCImmunity[i] = 0;
            }
        }

        // A foe a spell can drag about: no boss, nothing that stands fast. Only the server moves it.
        protected static bool Light(NPC npc) => Main.netMode != NetmodeID.MultiplayerClient && npc.CanBeChasedBy() && !npc.boss && npc.knockBackResist > 0f && npc.realLife < 0;

        protected virtual void Struck(NPC target, NPC.HitInfo hit, int damageDone) { }

        // Another spell out of this one, a share of its blow.
        protected Projectile Spawn<T>(Vector2 at, Vector2 velocity, float share, float state = 0f, bool? awakened = null) where T : ModProjectile
        {
            int made = Projectile.NewProjectile(Projectile.GetSource_FromThis(), at, velocity, ModContent.ProjectileType<T>(),
                Math.Max(1, (int)(Projectile.damage * share + 0.5f)), Projectile.knockBack, Projectile.owner, Projectile.ai[0], state, (awakened ?? Awakened) ? 1f : 0f);

            return made >= 0 && made < Main.maxProjectiles ? Main.projectile[made] : null;
        }

        // The one of this kind a player has out, or null; and how many.
        public static Projectile Find<T>(Player player) where T : ModProjectile
        {
            int type = ModContent.ProjectileType<T>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.type == type)
                {
                    return p;
                }
            }

            return null;
        }

        public static int Count<T>(Player player) where T : ModProjectile
        {
            int type = ModContent.ProjectileType<T>(), count = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                count += p.active && p.owner == player.whoAmI && p.type == type ? 1 : 0;
            }

            return count;
        }

        // The foe nearest a point, from its edge (a big foe is reached at its side), or null.
        protected static NPC Nearest(Vector2 at, float reach, Predicate<NPC> also = null)
        {
            NPC best = null;
            float near = reach * reach;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.CanBeChasedBy())
                {
                    continue;
                }

                float distance = Vector2.DistanceSquared(Vector2.Clamp(at, npc.TopLeft, npc.BottomRight), at);

                if (distance < near && (also == null || also(npc)))
                {
                    near = distance;
                    best = npc;
                }
            }

            return best;
        }

        // A foe by its place in the list plus one, as a shot carries it (0: none); null when it is gone.
        protected static NPC FoeOf(float index)
        {
            int i = (int)index - 1;
            return i >= 0 && i < Main.maxNPCs && Main.npc[i].active && !Main.npc[i].dontTakeDamage ? Main.npc[i] : null;
        }

        // The same, for a weapon that looks for one before it casts.
        public static NPC NearestTo(Vector2 at, float reach, Predicate<NPC> also = null) => Nearest(at, reach, also);

        protected static bool CircleHits(Rectangle target, Vector2 centre, float radius)
        {
            Vector2 nearest = Vector2.Clamp(centre, target.TopLeft(), target.BottomRight());
            return Vector2.DistanceSquared(nearest, centre) <= radius * radius;
        }

        // Light added to what is behind, and colour laid over it (it keeps its hue over a bright sky).
        protected static Color Glow(Color color, float strength) => color with { A = 0 } * strength;

        protected static Color Veil(Color color, float strength) => color * MathHelper.Clamp(strength, 0f, 1f);

        // A number from 0 to 1 that is always the same for the same seed.
        protected static float Hash(int i)
        {
            float s = (float)Math.Sin(i * 127.1f + 11.7f) * 43758.547f;
            return s - (float)Math.Floor(s);
        }

        // The world's light there, no darker than a floor: what glows a little is always seen.
        protected static Color LitAt(Vector2 world, float own) => Color.Lerp(Lighting.GetColor(world.ToTileCoordinates()), Color.White, own);
    }
}
