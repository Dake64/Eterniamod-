using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Items.Weapons.Summoner;

namespace Eternia.Content.Projectiles.Summoner.WhipMoves
{
    // THE PACK COMES BACK AND STANDS ROUND YOU (Beastcaller Whip cracked at the ground; D-077, 2026-12-25). For a while
    // your creatures circle you: they bite what comes near -- the more of them, the harder -- and take a share of
    // every blow meant for you (WhipMovePlayer.Cover, on every client).
    public class PackGuard : WhipSpell
    {
        private const float Ring = 54f;
        private const float Bite = 30f;

        private static readonly Color Call = new Color(190, 236, 120);
        private readonly List<Projectile> pack = new List<Projectile>();

        protected override string Subclass => "Beast Tamer";
        protected override int Lasts => BeastcallerWhip.GuardTicks;
        protected override int Every => 30;
        protected override bool Marks => false;

        public override bool ShouldUpdatePosition() => false;

        protected override void Lives()
        {
            if (!Owner.active || Owner.dead)
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = Owner.Center;
            WhipPack.Near(Projectile.owner, Owner.Center, BeastcallerWhip.OrderReach, BeastcallerWhip.MostCreatures, pack);

            if (pack.Count == 0)
            {
                return;
            }

            // each in its place on the ring, by its identity: the same on every client
            pack.Sort((a, b) => a.identity.CompareTo(b.identity));
            Moves.Cover(2);

            for (int i = 0; i < pack.Count; i++)
            {
                float angle = MathHelper.TwoPi * i / pack.Count + Age * 0.05f;
                Vector2 place = Owner.Center + new Vector2((float)Math.Cos(angle) * Ring, (float)Math.Sin(angle) * Ring * 0.6f - 4f);
                Vector2 way = place - pack[i].Center;
                pack[i].Center += way.Length() > 30f ? Vector2.Normalize(way) * Math.Min(way.Length(), 26f) : way * 0.5f;
                pack[i].velocity = way * 0.05f;
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            foreach (Projectile creature in pack)
            {
                if (creature.active && CircleHits(targetHitbox, creature.Center, Bite))
                {
                    return true;
                }
            }

            return false;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= Math.Max(1, pack.Count);
            modifiers.Knockback *= 1.5f;
            modifiers.HitDirectionOverride = target.Center.X < Owner.Center.X ? -1 : 1;
        }

        // The ring they walk: a broken line of the call's green, going round with them.
        public override bool PreDraw(ref Color lightColor)
        {
            if (pack.Count == 0)
            {
                return false;
            }

            float strength = MathHelper.Clamp(Math.Min(Age / 10f, Projectile.timeLeft / 20f), 0f, 1f) * 0.75f;
            ArtCells.Begin();

            for (int i = 0; i < 44; i++)
            {
                if ((i + Age / 4) % 11 > 6)
                {
                    continue;
                }

                float a = MathHelper.TwoPi * i / 44f + Age * 0.05f;
                ArtCells.Dot(Owner.Center + new Vector2((float)Math.Cos(a) * Ring, (float)Math.Sin(a) * Ring * 0.6f - 4f), Glow(Call, strength), (float)Math.Sin(a) > 0f ? 2 : 1);
            }

            ArtCells.End(Color.White, Color.Transparent);
            return false;
        }
    }
}
