using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Bosses.Loot;
using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Boss;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Bosses;

namespace Eternia.Content.NPCs.Bosses
{
    // PROTOTYPE-02, THE VESSEL REPAIRED. The Failed Vessel rebuilt for Hardmode: every crack mended
    // with gold, crowned and haloed, its chains reforged into wings, a sword in one hand and an orb
    // of light in the other (the owner: "rediseña el 02 reparado y que se vea mas majestuoso",
    // D-057; the art is in tools/gen_bosses.ps1). Sturdier, faster, and its core already ruptures
    // in phase 2. Same brain as Prototype-01 (in PrototypeBoss); this version only turns the dials
    // up and drops Hardmode-tier salvage.
    [AutoloadBossHead]
    public class Prototype02 : PrototypeBoss
    {
        protected override int BaseLife => 24000;
        protected override int BaseContactDamage => 70;
        protected override int Phase3ContactDamage => 108;
        protected override int BaseDefense => 34;
        protected override int GoldValue => 20;

        protected override float ProjectileDamageScale => 1.7f;
        protected override float SpeedScale => 1.15f;
        protected override int ExtraDrones => 2;
        protected override bool VentsInPhase2 => true;

        // Its energy is gold, never 01's violet; broken, its gold and ivory tarnish toward bronze.
        protected override Color TintBroken => new Color(190, 140, 110);
        protected override Color CoreColor => new Color(255, 205, 95);

        // 01's layout at 1.15x, lifted the same 32 art px so the body is centred in its frame.
        protected override float ArtScale => 1.15f;
        protected override float CoreLift => 64f;

        // Its body, measured round NPC.Center on its sheets: crown to the hem of its cape,
        // -178..182 px high, the cape +-72 (the wing blades reach +-128 but are not body).
        protected override int HitboxWidth => 150;
        protected override int HitboxHeight => 350;

        // Its shots burn gold, like its core (PrototypeShotColors).
        protected override float ShotColour => PrototypeShotColors.Repaired;

        // Gold dust falls from where the sprite shines: the tips of its wing blades, its halo and
        // the orb in its raised hand (layout units from the core; see tools/gen_bosses.ps1).
        private static readonly Vector2[] GlitterSpots =
        {
            new Vector2(-59f, -21f), new Vector2(-56f, -40f), new Vector2(-38f, -48f), new Vector2(-21f, -45f),
            new Vector2(59f, -21f), new Vector2(56f, -40f), new Vector2(38f, -48f), new Vector2(21f, -45f),
            new Vector2(0f, -40f), new Vector2(-15f, -25f), new Vector2(15f, -25f), new Vector2(-11f, -36f),
            new Vector2(11f, -36f), new Vector2(-34.5f, -18f), new Vector2(-34.5f, -18f),
        };

        // Phase 3: its gold CRACKS. Shards of the halo and the crown burst from its head, gold
        // sparks fly from its cracking chest, and the halo's glass-like ring rings out.
        // Where its halo hangs over its head.
        private Vector2 Halo => Core + new Vector2(0f, -6f - 25f * ArtScale * 2f);

        protected override void BreakApart(Vector2 soul)
        {
            Vector2 halo = Halo;
            Color gold = new Color(255, 205, 95);

            ParticleBursts.Sparks(halo, gold, 30, 10f, 36);
            ParticleBursts.Ring(halo, gold, 30f, 140f, 22, 2);
            ParticleBursts.Sparks(soul, new Color(255, 245, 210), 20, 8f, 28);

            for (int i = 0; i < 16; i++)
            {
                Dust d = Dust.NewDustDirect(halo - new Vector2(30f), 60, 60, DustID.GoldCoin, 0f, -3f, 0, default, 1.2f);
                d.velocity += Main.rand.NextVector2Circular(4f, 4f);
            }

            SoundEngine.PlaySound(SoundID.Shatter with { Pitch = 0.2f }, halo);
            SoundEngine.PlaySound(SoundID.NPCHit4 with { Pitch = 0.4f }, Core);
        }

        // ------------------------------------------------------------------------------
        // ITS DEATH: THE LIGHT BREAKS OUT OF IT. The vessel that was mended and crowned is not burnt
        // up like 01 -- it is overfilled. It rises slowly, rays of gold light break out of its core
        // one by one and lengthen, its cracks blaze, a rising chime counts it down; its halo breaks
        // off; its whole body fills with light -- and it shatters into shards of ivory, gold,
        // crimson and steel.
        protected override int DeathTicks => 140;
        private const int HaloBreaks = 70;
        private const int FillStart = 50;

        private static readonly Color Gold = new Color(255, 205, 95);

        protected override Vector2 DeathDrift => new Vector2(0f, -0.4f);

        // Its silhouette in white, made from its frame as it starts to die (the frame holds still):
        // the light it fills with. Light ADDED over its own colours would only brighten them, and
        // its crimson cape went pink; over the silhouette every part of it fills with the same gold.
        // Freed in DeathBurst. Only clients draw.
        private Texture2D silhouette;

        private Texture2D Silhouette(Texture2D body, Rectangle src)
        {
            if (silhouette == null)
            {
                Color[] pixels = new Color[src.Width * src.Height];
                body.GetData(0, src, pixels, 0, pixels.Length);

                for (int i = 0; i < pixels.Length; i++)
                {
                    pixels[i] = pixels[i].A > 0 ? Color.White : Color.Transparent;
                }

                silhouette = new Texture2D(Main.instance.GraphicsDevice, src.Width, src.Height);
                silhouette.SetData(pixels);
            }

            return silhouette;
        }

        protected override void DeathFx(int t)
        {
            Vector2 soul = Core + new Vector2(0f, -6f);
            float rise = t / (float)DeathTicks;

            // The chime that counts it down, a step higher each time.
            if (t % 30 == 0)
            {
                SoundEngine.PlaySound(SoundID.Item4 with { Pitch = -0.6f + t / 30 * 0.3f, Volume = 0.8f }, Core);
            }

            // Sparks break out of its cracks, faster as it fills.
            if (t % System.Math.Max(1, 4 - (int)(rise * 3f)) == 0)
            {
                Vector2 at = NPC.Center + new Vector2(Main.rand.NextFloat(-0.4f, 0.4f) * NPC.width, Main.rand.NextFloat(-0.45f, 0.45f) * NPC.height);
                ParticleBursts.Sparks(at, Gold, 3, 3f + 5f * rise, 16);
            }

            if (Main.rand.NextBool(2))
            {
                Vector2 at = soul + Main.rand.NextVector2Circular(60f, 90f);
                ParticleSystem.Spawn(new PixelParticle(at, new Vector2(0f, -Main.rand.NextFloat(0.6f, 1.6f)), Color.Lerp(Gold, Color.White, 0.5f), Main.rand.Next(30, 50)) { Drag = 0.98f });
            }

            // Its halo breaks off.
            if (t == HaloBreaks)
            {
                SoundEngine.PlaySound(SoundID.Shatter with { Pitch = 0.5f, Volume = 0.7f }, Halo);
                ParticleBursts.Sparks(Halo, Gold, 26, 8f, 30);
                ParticleBursts.Ring(Halo, Color.White, 10f, 90f, 18, 2);

                for (int i = 0; i < 12; i++)
                {
                    Dust.NewDustDirect(Halo - new Vector2(30f, 10f), 60, 20, DustID.GoldCoin, Main.rand.NextFloat(-3f, 3f), -2f, 0, default, 1.2f);
                }
            }

            // The light is drawn into it before it shatters.
            if (t >= DeathTicks - 20)
            {
                for (int i = 0; i < 3; i++)
                {
                    Vector2 at = soul + Main.rand.NextVector2CircularEdge(90f, 90f);
                    ParticleSystem.Spawn(new PixelParticle(at, (soul - at) * 0.07f, Color.White, 14) { Drag = 1f });
                }
            }
        }

        protected override void DrawDeath(SpriteBatch spriteBatch, Texture2D body, Texture2D glow, Rectangle src,
            Vector2 origin, Vector2 pos, Color tint, SpriteEffects fx, int t)
        {
            float rise = MathHelper.Clamp(t / (float)DeathTicks, 0f, 1f);
            float fill = MathHelper.Clamp((t - FillStart) / (float)(DeathTicks - FillStart), 0f, 1f);
            pos += Main.rand.NextVector2Circular(0.5f + 2.5f * rise, 0.5f + 2.5f * rise);

            // Rays of its light break out of the core behind it, one by one, turning slowly and
            // lengthening: each a dim wide beam, a brighter narrow one, and a white thread.
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Rectangle one = new Rectangle(0, 0, 1, 1);
            Vector2 core = pos + new Vector2(0f, -6f);
            float rays = 3f + 9f * rise;

            for (int i = 0; i < 12; i++)
            {
                float appear = MathHelper.Clamp(rays - i, 0f, 1f);

                if (appear <= 0f)
                {
                    break;
                }

                float angle = i * 2.39996f + t * 0.008f;
                float length = (70f + 330f * rise) * (0.65f + 0.35f * ((i * 37) % 10) / 10f) * appear;
                float width = 2f + 5f * rise;

                spriteBatch.Draw(pixel, core, one, Additive(Gold, 0.3f + 0.3f * rise), angle, new Vector2(0f, 0.5f), new Vector2(length, width), SpriteEffects.None, 0f);
                spriteBatch.Draw(pixel, core, one, Additive(Gold, 0.5f + 0.4f * rise), angle, new Vector2(0f, 0.5f), new Vector2(length * 0.6f, width * 0.5f), SpriteEffects.None, 0f);
                spriteBatch.Draw(pixel, core, one, Additive(Color.White, 0.8f), angle, new Vector2(0f, 0.5f), new Vector2(length * 0.3f, 2f), SpriteEffects.None, 0f);
            }

            // Its body, filling with gold light from within until it is more light than vessel, and
            // white at the very end.
            // Its own colours fade as the gold takes their place (gold over crimson alone is orange).
            spriteBatch.Draw(body, pos, src, Color.Lerp(tint, Color.White, fill) * (1f - 0.8f * fill), 0f, origin, 1f, fx, 0f);

            if (fill > 0f)
            {
                Texture2D white = Silhouette(body, src);
                spriteBatch.Draw(white, pos, null, Additive(Gold, 0.95f * fill), 0f, origin, 1f, fx, 0f);
                spriteBatch.Draw(white, pos, null, Additive(Color.White, 0.6f * fill * fill * fill), 0f, origin, 1f, fx, 0f);
            }

            DrawLights(spriteBatch, glow, src, origin, pos, fx, 1f + 2.2f * rise);
            DrawCore(spriteBatch, pos, 1f + 1.6f * rise);
        }

        // The shatter: shards of every colour it was made of fly out and fall, gold dust with them.
        protected override void DeathBurst(Vector2 soul)
        {
            silhouette?.Dispose();
            silhouette = null;

            SoundEngine.PlaySound(SoundID.Shatter with { Pitch = -0.2f }, soul);
            SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.3f }, soul);
            ParticleBursts.Sparks(soul, Color.White, 40, 13f, 34);

            Color[] made = { new Color(232, 222, 200), new Color(240, 190, 80), new Color(150, 32, 48), new Color(74, 68, 104) };

            for (int i = 0; i < 70; i++)
            {
                Vector2 at = NPC.Center + new Vector2(Main.rand.NextFloat(-0.45f, 0.45f) * NPC.width, Main.rand.NextFloat(-0.45f, 0.45f) * NPC.height);
                Vector2 velocity = (at - soul).SafeNormalize(Vector2.UnitY) * Main.rand.NextFloat(3f, 11f) + new Vector2(0f, -2f);
                ParticleSystem.Spawn(new PixelParticle(at, velocity, made[Main.rand.Next(made.Length)], Main.rand.Next(50, 85), Main.rand.Next(1, 3))
                {
                    Glowing = false,
                    Gravity = 0.25f,
                    Drag = 0.98f,
                });
            }

            for (int i = 0; i < 30; i++)
            {
                Dust.NewDustPerfect(soul, DustID.GoldCoin, Main.rand.NextVector2Circular(8f, 8f), 0, default, 1.3f);
            }
        }

        protected override void EmberSpot(out Vector2 offset, out Vector2 velocity)
        {
            offset = GlitterSpots[Main.rand.Next(GlitterSpots.Length)] + Main.rand.NextVector2Circular(2f, 2f);

            // The sprite turns to face the player; the orb's hand turns with it.
            if (NPC.spriteDirection == 1)
            {
                offset.X = -offset.X;
            }

            velocity = new Vector2(Main.rand.NextFloat(-0.25f, 0.25f), Main.rand.NextFloat(0.2f, 0.7f));
        }

        public override int BagType => ModContent.ItemType<Prototype02Bag>();
        public override int MaskType => ModContent.ItemType<Prototype02Mask>();
        public override int TrophyType => ModContent.ItemType<Prototype02Trophy>();
        public override int RelicType => ModContent.ItemType<Prototype02Relic>();

        public override IItemDropRule[] Spoils() => new IItemDropRule[]
        {
            ItemDropRule.Common(ModContent.ItemType<RefinedPrototypeCore>(), 1, 10, 18),
            ItemDropRule.Common(ModContent.ItemType<SoulAlloy>(), 1, 4, 7),
            ItemDropRule.Common(ModContent.ItemType<SoulforgedGreatsaber>()),
        };
    }
}
