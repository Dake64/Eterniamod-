using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Projectiles
{
    // The Infinity arsenal's one bolt, tagged by its weapon's SIGNATURE in ai[0] (the Elemental
    // arsenal's pattern). A dart of pure mana, drawn near-white and tinted per signature:
    //
    //   Spark      (Mana Spark)          plain -- its signature is the item's (every fifth cast free)
    //   Star       (Starlit Wand)        STAR TITHE: a kill hands back 10 mana, and 4 Overflow
    //   Well       (Wellspring Tome)     OVERFILL: ai[1] = 1 when cast at full mana (or brimming):
    //                                    it pierces two foes more
    //   Siphon     (Arcane Siphon)       SIPHON: every hit hands back 2 mana, and 1 Overflow
    //   Recursion  (Recursion Scepter)   RECURSION: a kill splits it into ai[1] shards at half damage
    //   Shard      (a recursion's shard) seeks the nearest foe; never splits again
    //   Loop       (Loopstaff)           LOOP: flies out, curves back through the foes to you;
    //                                    caught, it hands back ai[2] mana
    //   Infinite   (Codex of the Infinite) plain, radiant -- the Codex's signature is its echo
    //
    // An ECHO of a bolt (the Arcane Overload's second cast) strikes like the bolt but never PAYS:
    // no tithe, no siphon, no refund -- the economy would double otherwise. The mana and the
    // Overflow move on the owner's client only.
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

        public const int StarTitheMana = 10;
        public const int StarTitheOverflow = 4;
        public const int SiphonMana = 2;
        public const int SiphonOverflow = 1;
        public const int OverfillPierce = 2;
        public const int LoopOutTicks = 28;

        private int Signature => (int)Projectile.ai[0];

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

            if (Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueTorch, -Projectile.velocity * 0.15f, 0, TintFor(Signature), 0.9f);
                d.noGravity = true;
            }

            Lighting.AddLight(Projectile.Center, TintFor(Signature).ToVector3() * 0.35f);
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
                    break;

                // SIPHON: every hit drinks.
                case Siphon when !IsEcho:
                    GiveMana(owner, SiphonMana);
                    mage.FeedOverflow(SiphonOverflow);
                    break;

                // RECURSION: a kill splits the bolt into shards that seek the next foes.
                case Recursion when killed:
                    Split((int)System.Math.Max(2f, Projectile.ai[1]));
                    break;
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

            for (int i = 0; i < 10; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueTorch, Main.rand.NextVector2Circular(3f, 3f), 0, TintFor(Recursion), 1.2f);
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

        // Each signature's colour on the near-white dart.
        public static Color TintFor(int signature) => signature switch
        {
            Star => new Color(255, 230, 150),
            Well => new Color(110, 200, 255),
            Siphon => new Color(190, 140, 255),
            Recursion => new Color(130, 230, 255),
            Shard => new Color(180, 240, 255),
            Loop => new Color(120, 255, 210),
            Infinite => new Color(225, 235, 255),
            _ => new Color(140, 180, 255),
        };

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 6; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueTorch, Main.rand.NextVector2Circular(2f, 2f), 0, TintFor(Signature), 1f);
                d.noGravity = true;
            }
        }
    }
}
