using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.NPCs;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Summoner.WhipMoves;
using Eternia.Content.Taming;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Beast Tamer's endgame whip: long reach, a heavy summon tag, and the deepest beast wound.
    public class AlphaWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 24;

        protected override float RangeMultiplier => 1.35f;

        protected override Color WhipColor => new Color(255, 140, 40);

        protected override int TagDamage => 26;

        protected override string RequiredSubclass => "Beast Tamer";

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            // A combat whip opens the beast wound (D-053 rule 8: the Bloodfang, the Feral, the Savage and
            // the Alpha's) -- the blood that fills Ferocity. Until 2026-12-09 this one, the last of them,
            // opened none (found writing the guide, step 10): the wound's longest, 8 s.
            if (Projectile.owner == Main.myPlayer)
            {
                BleedGlobalNPC.OpenBeastWound(Mod, target, Projectile.owner, PrimalFormRules.WoundMaxTicks);
            }
        }

        // THE ALPHA'S JAWS (D-077, 2026-12-25; Princess Mononoke): the end of the lash is the head of a ghost wolf (its sheet
        // from tools/weapons/SummonerWhips.js: jaws shut, ajar, wide, and the same three of a bigger one). ai[1]: which lash of the round this
        // is; on the last it is twice the size, bites harder and howls, and the pack leaps on the foe.
        private static readonly List<Projectile> Pack = new List<Projectile>();
        private static Asset<Texture2D> head;

        private bool Howls => (int)Projectile.ai[1] >= AlphasLash.HowlEvery;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            if (Howls)
            {
                modifiers.SourceDamage *= AlphasLash.BiteShare;
            }
        }

        protected override void AtTheCrack(Vector2 tip, Vector2 along)
        {
            if (!Howls || WhipPack.Quarry(Owner, tip, AlphasLash.PackReach * 0.5f) is not NPC foe)
            {
                return;
            }

            WhipPack.Near(Projectile.owner, foe.Center, AlphasLash.PackReach, AlphasLash.MostPack, Pack);

            for (int i = 0; i < Pack.Count; i++)
            {
                Send<CreatureLeap>(Pack[i].Center, Vector2.Zero, AlphasLash.PackShare, foe.whoAmI + 1, Pack[i].identity, CreatureLeap.Howl + 10 * (4 + i * 4));
            }
        }

        public override void Unload()
        {
            base.Unload();
            head = null;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            base.PreDraw(ref lightColor);
            List<Vector2> lash = Lash();

            if (lash.Count < 4)
            {
                return false;
            }

            head ??= ModContent.Request<Texture2D>("ETERNIA/Content/Projectiles/Summoner/WhipMoves/AlphaWolfHead");
            Vector2 tip = lash[lash.Count - 1], way = (tip - lash[lash.Count - 4]).SafeNormalize(Vector2.UnitX * Owner.direction);
            float swing = Swing, seen = MathHelper.Clamp(Math.Min(swing * 5f, (1f - swing) * 4f), 0f, 1f);
            int jaws = swing < 0.3f ? 1 : swing < 0.56f ? 2 : 0;
            Rectangle frame = head.Value.Frame(1, 6, 0, jaws + (Howls ? 3 : 0));
            bool left = way.X < 0f;
            Main.EntitySpriteDraw(head.Value, tip + way * 8f - Main.screenPosition, frame, (Howls ? new Color(255, 214, 190, 210) : new Color(255, 255, 255, 200)) * seen,
                left ? way.ToRotation() + MathHelper.Pi : way.ToRotation(), new Vector2(left ? frame.Width - 14f : 14f, frame.Height / 2f), 1f,
                left ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
            return false;
        }

        // Its own crack (D-065, 2026-12-13): the alpha's lash: golden sparks off the claw, and the
        // crack is a roar -- a wide ring.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ParticleSystem.Spawn(new SparkParticle(tip, motion * 0.1f, new Color(255, 208, 96), 10));
        }

        protected override void Crack(Vector2 tip)
        {
            ParticleBursts.Ring(tip, new Color(255, 208, 96), 4f, 30f, 14, 2);
            ParticleBursts.Sparks(tip, new Color(255, 160, 60), 6, 3f, 14);

            if (Howls)
            {
                // the howl: three rings one inside another
                SoundEngine.PlaySound(SoundID.NPCDeath10 with { Pitch = 0.5f, Volume = 0.45f }, tip);
                ParticleBursts.Ring(tip, new Color(255, 120, 70), 10f, 78f, 22, 3);
                ParticleBursts.Ring(tip, new Color(255, 208, 96), 6f, 54f, 26, 2);
            }
        }
    }
}
