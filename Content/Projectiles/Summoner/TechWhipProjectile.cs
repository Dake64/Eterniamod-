using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Summoner.WhipMoves;
using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner
{
    public class TechWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 22;

        protected override float RangeMultiplier => 1.15f;

        protected override Color WhipColor => Color.Cyan;

        protected override int TagDamage => 12;

        protected override string RequiredSubclass => "Tech Summoner";

        // THE CLAW (D-077, 2026-12-25; Doctor Octopus): its end picks up the scrap it passes over and tears a piece off a foe
        // now and then; the next lash throws all of it (WhipMoves.HurledScrap). ai[1]: the pieces in it, for every
        // client to see.
        private bool struck;
        private bool threw;

        public override void OnSpawn(IEntitySource source)
        {
            base.OnSpawn(source);

            if (Mine)
            {
                Projectile.ai[1] = Owner.GetModPlayer<WhipMovePlayer>().Scrap;
                Projectile.netUpdate = true;
            }
        }

        protected override void Flies()
        {
            // only on its owner's screen, where the scrap lies
            if (!Mine || Main.dedServ || Swing < ThrowsAt || !OwnerCanUseProjectile())
            {
                return;
            }

            if (!threw)
            {
                Throws();
            }

            var memory = Owner.GetModPlayer<WhipMovePlayer>();

            if (memory.Scrap >= TechWhip.MostScrap)
            {
                return;
            }

            List<Vector2> lash = Lash();
            int taken = ScrapSystem.Take(lash[lash.Count - 1], 30f, TechWhip.MostScrap - memory.Scrap);

            if (taken > 0)
            {
                memory.Scrap += taken;
                memory.Gathered += taken;
                SoundEngine.PlaySound(SoundID.Item37 with { Pitch = 0.5f, Volume = 0.4f }, lash[lash.Count - 1]);
            }
        }

        // As the arm comes over the shoulder it opens.
        private void Throws()
        {
            threw = true;
            var memory = Owner.GetModPlayer<WhipMovePlayer>();

            if (memory.Scrap <= 0)
            {
                return;
            }

            List<Vector2> lash = Lash();
            Vector2 tip = lash[lash.Count - 1], along = Projectile.velocity.SafeNormalize(Vector2.UnitX * Owner.direction);
            Vector2 aim = (Main.MouseWorld - tip).SafeNormalize(along);
            aim = Vector2.Dot(aim, along) < 0.2f ? along : aim;

            for (int i = 0; i < memory.Scrap; i++)
            {
                float turn = (i - (memory.Scrap - 1) / 2f) * 0.13f;
                Send<HurledScrap>(tip, aim.RotatedBy(turn) * (15f - i), TechWhip.HurlShare, i + Main.rand.Next(3), i < memory.Gathered ? 1f : 0f);
            }

            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.2f }, tip);
            memory.Scrap = memory.Gathered = 0;
            Projectile.ai[1] = 0f;
            Projectile.netUpdate = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            if (struck || !Mine)
            {
                return;
            }

            struck = true;
            var memory = Owner.GetModPlayer<WhipMovePlayer>();

            if (memory.Next(Type, TechWhip.TearEvery) == TechWhip.TearEvery && memory.Scrap < TechWhip.MostScrap)
            {
                torn = true;
                ParticleBursts.Sparks(target.Center, new Color(255, 214, 130), 8, 4.5f, 18);
                SoundEngine.PlaySound(SoundID.Item37 with { Pitch = -0.1f, Volume = 0.6f }, target.Center);
            }
        }

        // What it tore off it holds from the next lash on: this one may still have pieces to throw.
        private bool torn;

        public override void OnKill(int timeLeft)
        {
            if (torn && Mine)
            {
                Owner.GetModPlayer<WhipMovePlayer>().Scrap++;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            base.PreDraw(ref lightColor);
            int held = (int)Projectile.ai[1];
            List<Vector2> lash = Lash();

            for (int i = 0; i < held && lash.Count > 1; i++)
            {
                HurledScrap.Piece(lash[lash.Count - 1] + new Vector2(0f, -7f * i), i, Projectile.ai[0] * 0.1f + i, lightColor);
            }

            return false;
        }

        // Its own crack (D-065, 2026-12-13): a banded cable: no trail, and the crack arcs cyan.
        // No trail: only the crack.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
        }

        protected override void Crack(Vector2 tip)
        {
            ShotFx.Crackle(tip, new Color(64, 224, 255), 3, 20f, 8);
        }
    }
}
