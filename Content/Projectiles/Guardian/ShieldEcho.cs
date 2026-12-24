using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.DamageClasses;
using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Guardian
{
    // WHAT A SHIELD'S GESTURE LETS OUT (D-077, the shields): a wave, a dome, a wall. It is drawn cell by
    // cell, deals the shield's damage, strikes each foe once unless it says otherwise (Every), and its
    // first blow builds Guard and every one carries the shield's bite, like the gesture's own.
    public abstract class ShieldEcho : ModProjectile
    {
        // Drawn cell by cell: the texture is never used.
        public override string Texture => "ETERNIA/Content/Projectiles/Held/RuneCircle";

        protected Player Owner => Main.player[Projectile.owner];

        protected int Age => (int)Projectile.localAI[0];

        // Ticks it lasts, and between two blows on the same foe (-1: one, and no more).
        protected abstract int Lasts { get; }
        protected virtual int Every => -1;

        // Does its blow build Guard and bite as the shield does?
        protected virtual bool Bites => true;

        private int landed;

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<ShieldDamage>();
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

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Bites)
            {
                ShieldMove.Bite(Owner, target, landed++ == 0);
            }

            Struck(target, hit);
        }

        protected virtual void Struck(NPC target, NPC.HitInfo hit) { }

        protected static bool CircleHits(Rectangle target, Vector2 centre, float radius)
        {
            Vector2 nearest = Vector2.Clamp(centre, target.TopLeft(), target.BottomRight());
            return Vector2.DistanceSquared(nearest, centre) <= radius * radius;
        }

        // Light added to what is behind, and colour laid over it (it keeps its hue over a bright sky).
        protected static Color Glow(Color color, float strength) => color with { A = 0 } * strength;

        protected static Color Veil(Color color, float strength) => color * MathHelper.Clamp(strength, 0f, 1f);

        // The one of this kind a player has out, or null.
        protected static Projectile Find(Player player, int type)
        {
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
    }
}
