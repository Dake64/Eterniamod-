using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.NPCs;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Summoner.WhipMoves;

namespace Eternia.Content.Projectiles.Summoner
{
    // Evil-biome whip. Tears wounds open -- tagged foes bleed.
    public class BloodfangWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 20;

        protected override float RangeMultiplier => 1.05f;

        protected override Color WhipColor => Color.Crimson;

        protected override int TagDamage => 7;

        // IT BITES GOING AND TEARS COMING BACK (D-077, 2026-12-25; the twin snakes): it goes through a whole row, and at
        // its full reach the fang stays hooked in the farthest one -- the end of the lash sticks to it, on every client:
        // ai[1], the foe plus one -- and as the whip is pulled home every foe it struck is torn (WhipMoves.FangTear).
        private const float HooksAt = 0.62f;
        private const float TearsAt = 0.76f;
        private readonly int[] bitten = new int[BloodfangWhip.MostBitten];
        private int bites;
        private bool torn;

        protected override void Bend(List<Vector2> points)
        {
            int foe = (int)Projectile.ai[1] - 1;

            if (foe < 0 || foe >= Main.maxNPCs || !Main.npc[foe].active || Swing > TearsAt + 0.06f)
            {
                return;
            }

            // the teeth hold: the end stays in it and the cord follows, straighter and straighter
            float pulled = MathHelper.Clamp((Swing - HooksAt) * 14f, 0f, 1f);
            Vector2 hold = (Main.npc[foe].Center - points[points.Count - 1]) * pulled;

            for (int i = 1; i < points.Count; i++)
            {
                float k = i / (float)(points.Count - 1);
                points[i] = Vector2.Lerp(points[i] + hold * k * k, Vector2.Lerp(points[0], Main.npc[foe].Center, k), pulled * 0.8f);
            }
        }

        protected override void Flies()
        {
            if (Mine && bites > 0 && Projectile.ai[1] == 0f && Swing >= HooksAt)
            {
                Projectile.ai[1] = Farthest() + 1;
                Projectile.netUpdate = true;
            }

            if (torn || Swing < TearsAt || bites == 0 || !Mine || !OwnerCanUseProjectile())
            {
                return;
            }

            torn = true;

            for (int i = 0; i < bites; i++)
            {
                NPC foe = Main.npc[bitten[i]];

                if (foe.active)
                {
                    Send<FangTear>(foe.Center, Vector2.Zero, BloodfangWhip.TearShare, foe.whoAmI + 1, (Owner.MountedCenter - foe.Center).ToRotation());
                }
            }
        }

        private int Farthest()
        {
            int far = bitten[0];

            for (int i = 1; i < bites; i++)
            {
                if (Vector2.DistanceSquared(Owner.Center, Main.npc[bitten[i]].Center) > Vector2.DistanceSquared(Owner.Center, Main.npc[far].Center))
                {
                    far = bitten[i];
                }
            }

            return far;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
            modifiers.SourceDamage *= BloodfangWhip.BiteShare;
            modifiers.Knockback *= 0.2f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            if (Mine && bites < bitten.Length)
            {
                bitten[bites++] = target.whoAmI;
            }

            // A real wound (BleedGlobalNPC.OpenBeastWound, 6 a second): until 2026-12-06 this was
            // vanilla's Bleeding, a PLAYER debuff -- on a foe the icon showed and nothing bled.
            if (Projectile.owner == Main.myPlayer)
            {
                BleedGlobalNPC.OpenBeastWound(Mod, target, Projectile.owner, 300);
            }
        }

        // Its own crack (D-065, 2026-12-13): a sinew with a fang: it drips blood, and the crack
        // splashes it.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ShotFx.Shards(tip, new Color(200, 30, 50), 1, 0.3f, 0.18f, 22, glowing: false);
        }

        protected override void Crack(Vector2 tip)
        {
            ShotFx.Shards(tip, new Color(200, 30, 50), 6, 2.5f, 0.2f, 24, glowing: false);
            ParticleBursts.Flash(tip, new Color(255, 96, 112), 1, 2, 6);
        }
    }
}
