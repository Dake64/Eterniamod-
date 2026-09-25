using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles
{
    // The Infinity arsenal's one bolt, tagged by its weapon's SIGNATURE in ai[0] (the Elemental
    // arsenal's pattern) -- one class, so every signature, the echo and the economy stay in one
    // place. Since 2026-09-25 every signature also has a LOOK of its own (owner: "trataste de
    // hacer que cada arma sea unica y especial en cuestion de proyectil?" -- it was one near-white
    // dart tinted seven ways, and in flight the Mana Spark and the Arcane Siphon were the same
    // shot in two colours). tools/gen_bolts.ps1 draws each as ManaBolt_<Look>.png:
    //
    //   Spark      (Mana Spark)          a crackling four-point spark, spinning and flickering;
    //                                    the fifth, free cast (ai[1] = 1) comes out KINDLED
    //   Star       (Starlit Wand)        a spinning gold star with a trail. STAR TITHE: a kill
    //                                    hands back 10 mana, and 4 Overflow -- you see it fly back
    //   Well       (Wellspring Tome)     a droplet of mana that wobbles; OVERFILL: ai[1] = 1 when
    //                                    cast at full mana (or brimming): bigger, and it pierces
    //                                    two foes more
    //   Siphon     (Arcane Siphon)       a violet claw. SIPHON: every hit hands back 2 mana and 1
    //                                    Overflow -- a thread of light runs back to you
    //   Recursion  (Recursion Scepter)   a tumbling crystal. RECURSION: a kill splits it into
    //                                    ai[1] shards at half damage
    //   Shard      (a recursion's shard) a small crystal that seeks the nearest foe; never splits
    //   Loop       (Loopstaff)           a spinning ring. LOOP: flies out, curves back through the
    //                                    foes to you; caught, it hands back ai[2] mana
    //   Infinite   (Codex of the Infinite) three runes, one glyph per bolt of the fan (ai[1]),
    //                                    standing upright -- the Codex's signature is its echo
    //   Page       (Infinity Tome)       a page of the well, fluttering: the promotion's tome
    //   Orb        (Boundless Orb)       a heavy swirling orb (it fired the Codex's bolt)
    //
    // An ECHO of a bolt (the Arcane Overload's second cast) strikes like the bolt but never PAYS:
    // no tithe, no siphon, no refund -- the economy would double otherwise -- and it is drawn as a
    // ghost of it. The mana and the Overflow move on the owner's client only.
    public class ManaBolt : ModProjectile
    {
        public const int Spark = 0;
        public const int Star = 1;
        public const int Well = 2;
        public const int Siphon = 3;
        public const int Recursion = 4;
        public const int Shard = 5;
        public const int Loop = 6;
        public const int Infinite = 7;
        public const int Page = 8;
        public const int Orb = 9;

        public const int StarTitheMana = 10;
        public const int StarTitheOverflow = 4;
        public const int SiphonMana = 2;
        public const int SiphonOverflow = 1;
        public const int OverfillPierce = 2;
        public const int LoopOutTicks = 28;

        // Each signature's look, indexed by signature (the Codex's runes apart: one per glyph).
        // Whole paths, so ResourceTexturePaths checks that every one of them exists.
        private static readonly string[] LookPaths =
        {
            "ETERNIA/Content/Projectiles/ManaBolt_Spark",
            "ETERNIA/Content/Projectiles/ManaBolt_Star",
            "ETERNIA/Content/Projectiles/ManaBolt_Well",
            "ETERNIA/Content/Projectiles/ManaBolt_Siphon",
            "ETERNIA/Content/Projectiles/ManaBolt_Recursion",
            "ETERNIA/Content/Projectiles/ManaBolt_Shard",
            "ETERNIA/Content/Projectiles/ManaBolt_Loop",
            null,
            "ETERNIA/Content/Projectiles/ManaBolt_Page",
            "ETERNIA/Content/Projectiles/ManaBolt_Orb",
        };
        private static readonly string[] RunePaths =
        {
            "ETERNIA/Content/Projectiles/ManaBolt_Rune0",
            "ETERNIA/Content/Projectiles/ManaBolt_Rune1",
            "ETERNIA/Content/Projectiles/ManaBolt_Rune2",
        };
        private static Asset<Texture2D>[] looks;
        private static Asset<Texture2D>[] runes;

        private int Signature => (int)Projectile.ai[0];

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 0;

            if (Main.dedServ)
            {
                return;
            }

            looks = new Asset<Texture2D>[LookPaths.Length];

            for (int i = 0; i < LookPaths.Length; i++)
            {
                if (LookPaths[i] != null)
                {
                    looks[i] = ModContent.Request<Texture2D>(LookPaths[i]);
                }
            }

            runes = new Asset<Texture2D>[RunePaths.Length];

            for (int i = 0; i < RunePaths.Length; i++)
            {
                runes[i] = ModContent.Request<Texture2D>(RunePaths[i]);
            }
        }

        public override void Unload()
        {
            looks = null;
            runes = null;
        }

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 1;
        }

        // The signature's shape, on the first tick of every client (OnSpawn runs only where the
        // bolt was cast; ai[] travels with the bolt, so every copy agrees).
        private void Setup()
        {
            switch (Signature)
            {
                case Well:
                    if (Projectile.ai[1] >= 1f)
                    {
                        Projectile.penetrate += OverfillPierce;
                    }
                    break;

                case Siphon:
                    Projectile.penetrate = 2;
                    break;

                case Loop:
                    // Out and back through the same foes: every pass may strike.
                    Projectile.penetrate = -1;
                    Projectile.usesLocalNPCImmunity = true;
                    Projectile.localNPCHitCooldown = 20;
                    Projectile.timeLeft = 300;
                    break;

                case Shard:
                    Projectile.timeLeft = 120;
                    break;
            }
        }

        private bool IsEcho => Projectile.GetGlobalProjectile<ArcaneEchoGlobalProjectile>().IsEcho;

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                Setup();
            }

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            switch (Signature)
            {
                case Loop:
                    LoopAI();
                    break;

                case Shard:
                    SeekAI();
                    break;
            }

            TrailDust();

            Lighting.AddLight(Projectile.Center, TintFor(Signature).ToVector3() * 0.35f);
        }

        // What each look sheds as it flies: sparks crackle, stars glitter, the droplet drips.
        private void TrailDust()
        {
            if (!Main.rand.NextBool(Signature == Spark ? 1 : 2))
            {
                return;
            }

            int dust = Signature switch
            {
                Spark => DustID.Electric,
                Star => DustID.GoldFlame,
                Siphon => DustID.PurpleTorch,
                _ => DustID.BlueTorch,
            };

            Color tint = dust == DustID.BlueTorch ? TintFor(Signature) : default;
            float scale = Signature == Spark ? 0.55f : 0.9f;

            Dust d = Dust.NewDustPerfect(Projectile.Center, dust, -Projectile.velocity * 0.15f + Main.rand.NextVector2Circular(0.6f, 0.6f), 0, tint, scale);
            d.noGravity = true;
        }

        // LOOP: out for a moment, then home on the owner through whatever is in the way; caught
        // within a body's reach, it ends -- and hands half its mana back (never an echo's).
        private void LoopAI()
        {
            Projectile.ai[1]++;

            if (Projectile.ai[1] < LoopOutTicks)
            {
                return;
            }

            Player owner = Main.player[Projectile.owner];

            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }

            Projectile.tileCollide = false;

            Vector2 toOwner = owner.Center - Projectile.Center;

            if (toOwner.Length() < 28f)
            {
                if (Projectile.owner == Main.myPlayer && !IsEcho && Projectile.ai[2] > 0f)
                {
                    int mana = System.Math.Min((int)Projectile.ai[2], owner.statManaMax2 - owner.statMana);

                    if (mana > 0)
                    {
                        owner.statMana += mana;
                        owner.ManaEffect(mana);
                    }
                }

                Projectile.Kill();
                return;
            }

            float speed = System.Math.Max(10f, Projectile.velocity.Length());

            Projectile.velocity = Vector2.Lerp(Projectile.velocity, toOwner.SafeNormalize(Vector2.UnitY) * speed, 0.12f);
        }

        // A recursion's shard: steer for the nearest foe in reach.
        private void SeekAI()
        {
            NPC target = null;
            float best = 480f;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.CanBeChasedBy(Projectile))
                {
                    continue;
                }

                float distance = Vector2.Distance(npc.Center, Projectile.Center);

                if (distance < best)
                {
                    best = distance;
                    target = npc;
                }
            }

            if (target == null)
            {
                return;
            }

            float speed = System.Math.Max(8f, Projectile.velocity.Length());
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * speed, 0.1f);
        }

        // A Loop that meets a wall turns home instead of dying; everything else ends there.
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Signature == Loop)
            {
                Projectile.ai[1] = System.Math.Max(Projectile.ai[1], LoopOutTicks);
                Projectile.velocity = -oldVelocity;
                return false;
            }

            return true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner != Main.myPlayer)
            {
                return;
            }

            Player owner = Main.player[Projectile.owner];
            var mage = owner.GetModPlayer<InfinityMagePlayer>();
            bool killed = target.life <= 0 && !target.SpawnedFromStatue && !target.friendly;

            switch (Signature)
            {
                // STAR TITHE: a kill hands back mana, and feeds the well.
                case Star when killed && !IsEcho:
                    GiveMana(owner, StarTitheMana);
                    mage.FeedOverflow(StarTitheOverflow);
                    FlyHome(target.Center, owner, DustID.GoldFlame, 7);
                    break;

                // SIPHON: every hit drinks.
                case Siphon when !IsEcho:
                    GiveMana(owner, SiphonMana);
                    mage.FeedOverflow(SiphonOverflow);
                    SiphonThread(target.Center, owner);
                    break;

                // RECURSION: a kill splits the bolt into shards that seek the next foes.
                case Recursion when killed:
                    Split((int)System.Math.Max(2f, Projectile.ai[1]));
                    break;

                // OVERFILL / a plain droplet: it splashes on every foe it passes through.
                case Well:
                    for (int i = 0; i < 6; i++)
                    {
                        Dust.NewDustPerfect(target.Center, DustID.Water, Main.rand.NextVector2Circular(3f, 3f) - Vector2.UnitY * 2f, 0, default, 1.2f);
                    }
                    break;
            }
        }

        // What a hit hands back, SEEN: sparks that leave the foe and fly home to you.
        private static void FlyHome(Vector2 from, Player owner, int dust, int count)
        {
            Vector2 home = (owner.Center - from).SafeNormalize(Vector2.UnitY);

            for (int i = 0; i < count; i++)
            {
                Dust d = Dust.NewDustPerfect(from + Main.rand.NextVector2Circular(8f, 8f), dust, home.RotatedByRandom(0.35f) * Main.rand.NextFloat(5f, 9f), 0, default, 1.2f);
                d.noGravity = true;
            }
        }

        // The siphon drawn: a thread of violet light from the foe back to your hand.
        private static void SiphonThread(Vector2 from, Player owner)
        {
            Vector2 to = owner.Center;
            Vector2 along = (to - from).SafeNormalize(Vector2.UnitY);

            for (int i = 0; i < 10; i++)
            {
                Dust d = Dust.NewDustPerfect(Vector2.Lerp(from, to, i / 14f), DustID.PurpleTorch, along * 4f, 0, default, 1.1f);
                d.noGravity = true;
            }
        }

        private void Split(int shards)
        {
            int damage = System.Math.Max(1, Projectile.damage / 2);
            float speed = System.Math.Max(8f, Projectile.velocity.Length());

            for (int i = 0; i < shards; i++)
            {
                float angle = MathHelper.TwoPi * i / shards + Main.rand.NextFloat(-0.3f, 0.3f);

                Projectile.NewProjectile(
                    Projectile.GetSource_FromThis("Recursion"),
                    Projectile.Center,
                    angle.ToRotationVector2() * speed,
                    Type,
                    damage,
                    Projectile.knockBack * 0.5f,
                    Projectile.owner,
                    Shard);
            }

            // The crystal breaks, where you can see it.
            for (int i = 0; i < 12; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.GemDiamond, Main.rand.NextVector2Circular(3.5f, 3.5f), 0, default, 1.1f);
                d.noGravity = true;
            }
        }

        private static void GiveMana(Player owner, int amount)
        {
            int mana = System.Math.Min(amount, owner.statManaMax2 - owner.statMana);

            if (mana > 0)
            {
                owner.statMana += mana;
                owner.ManaEffect(mana);
            }
        }

        public override Color? GetAlpha(Color lightColor) => TintFor(Signature) * Projectile.Opacity;

        // Each signature's colour: its light, its dust, and the fallback dart's tint.
        public static Color TintFor(int signature) => signature switch
        {
            Star => new Color(255, 230, 150),
            Well => new Color(110, 200, 255),
            Siphon => new Color(190, 140, 255),
            Recursion => new Color(130, 230, 255),
            Shard => new Color(180, 240, 255),
            Loop => new Color(120, 255, 210),
            Infinite => new Color(225, 235, 255),
            Page => new Color(205, 190, 255),
            Orb => new Color(90, 125, 255),
            _ => new Color(140, 180, 255),
        };

        // =================================================
        // THE LOOK: each signature drawn its own way
        // =================================================

        private Texture2D LookTexture()
        {
            if (Signature == Infinite)
            {
                return runes?[System.Math.Clamp((int)Projectile.ai[1], 0, 2)]?.Value;
            }

            return Signature >= 0 && looks != null && Signature < looks.Length ? looks[Signature]?.Value : null;
        }

        // Which looks leave a trail of fading copies behind them.
        private bool HasTrail => Signature is Star or Loop or Infinite or Orb or Siphon or Shard;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = LookTexture();

            if (texture == null)
            {
                return true;   // the plain dart, tinted (GetAlpha)
            }

            float time = Main.GlobalTimeWrappedHourly;
            float seed = Projectile.whoAmI * 0.7f;
            float rotation = Projectile.rotation;
            Vector2 scale = Vector2.One;
            Vector2 offset = Vector2.Zero;

            switch (Signature)
            {
                case Spark:
                    // It crackles: a fast spin and a flicker; the free cast comes out KINDLED.
                    rotation = time * 14f + seed;
                    scale *= Main.rand.NextFloat(0.85f, 1.15f) * (Projectile.ai[1] >= 1f ? 1.45f : 1f);
                    break;

                case Star:
                    rotation = time * 8f + seed;
                    break;

                case Well:
                    // A droplet wobbles as it flies; overfilled, it is a bigger drop.
                    float wobble = (float)System.Math.Sin(time * 12f + seed) * 0.12f;
                    scale = new Vector2(1f + wobble, 1f - wobble) * (Projectile.ai[1] >= 1f ? 1.35f : 1f);
                    break;

                case Recursion:
                    rotation = time * 5f + seed;
                    break;

                case Loop:
                    rotation = time * 14f + seed;
                    break;

                case Infinite:
                    // Runes stand upright and bob.
                    rotation = (float)System.Math.Sin(time * 3f + seed) * 0.12f;
                    offset.Y = (float)System.Math.Sin(time * 6f + seed) * 2f;
                    break;

                case Page:
                    // A page flutters.
                    rotation += (float)System.Math.Sin(time * 10f + seed) * 0.4f;
                    break;

                case Orb:
                    rotation = time * 3f + seed;
                    scale *= 1f + (float)System.Math.Sin(time * 6f + seed) * 0.06f;
                    break;
            }

            // Magic shines by itself; the ECHO is a ghost of the spell.
            Color color = Color.White * Projectile.Opacity;

            if (IsEcho)
            {
                color = Color.Lerp(color, InfinityOverflow.OverloadColor, 0.45f) * 0.55f;
            }

            Vector2 origin = texture.Size() / 2f;

            if (HasTrail)
            {
                for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
                {
                    if (Projectile.oldPos[k] == Vector2.Zero)
                    {
                        continue;
                    }

                    float fade = 1f - k / (float)Projectile.oldPos.Length;
                    Vector2 at = Projectile.oldPos[k] + Projectile.Size / 2f + offset - Main.screenPosition;

                    Main.EntitySpriteDraw(texture, at, null, color * (0.35f * fade), rotation, origin, scale * (0.6f + 0.4f * fade), SpriteEffects.None);
                }
            }

            // A kindled spark and an overfilled drop wear a glow behind them.
            if ((Signature == Spark || Signature == Well) && Projectile.ai[1] >= 1f)
            {
                Main.EntitySpriteDraw(texture, Projectile.Center + offset - Main.screenPosition, null, color * 0.35f, rotation, origin, scale * 1.5f, SpriteEffects.None);
            }

            Main.EntitySpriteDraw(texture, Projectile.Center + offset - Main.screenPosition, null, color, rotation, origin, scale, SpriteEffects.None);

            return false;
        }

        // Every look ends its own way (on every client: a bolt's death travels with it).
        public override void OnKill(int timeLeft)
        {
            switch (Signature)
            {
                case Spark:
                    Burst(DustID.Electric, 8, 2.5f, 0.6f, default);
                    break;

                case Star:
                    Burst(DustID.GoldFlame, 8, 2.5f, 1.1f, default);
                    break;

                case Well:
                    Burst(DustID.Water, 8, 3f, 1.2f, default);
                    break;

                case Siphon:
                    Burst(DustID.PurpleTorch, 7, 2.2f, 1.1f, default);
                    break;

                case Recursion:
                case Shard:
                    Burst(DustID.GemDiamond, Signature == Shard ? 4 : 7, 2.4f, 0.9f, default);
                    break;

                case Loop:
                    ParticleBursts.Ring(Projectile.Center, TintFor(Loop), 2f, 18f, 12, 1);
                    break;

                case Orb:
                    ParticleBursts.Ring(Projectile.Center, TintFor(Orb), 2f, 22f, 14, 1);
                    Burst(DustID.BlueTorch, 6, 2f, 1f, TintFor(Orb));
                    break;

                default:
                    Burst(DustID.BlueTorch, 6, 2f, 1f, TintFor(Signature));
                    break;
            }
        }

        private void Burst(int dust, int count, float speed, float scale, Color tint)
        {
            for (int i = 0; i < count; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, dust, Main.rand.NextVector2Circular(speed, speed), 0, tint, scale);
                d.noGravity = dust != DustID.Water;
            }
        }
    }
}
