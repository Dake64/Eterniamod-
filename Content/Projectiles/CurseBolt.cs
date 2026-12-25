using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Globals;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles
{
    // The curse arsenal's one bolt, tagged by its weapon's SIGNATURE in ai[0] (CurseSignatures: the
    // Infinity and Elemental arsenals' pattern) -- one class, so every signature and the economy
    // stay in one place. ai[1] = the Cursed Energy a hit hands back; ai[2] = the signature's own
    // number (the Eclipse's black sun, the leaps Sin has left). Until 2026-09-30 it was one purple
    // ball for eleven weapons, told apart only by their numbers, and every hit set Shadowflame --
    // the Ritualist's now. What a signature leaves behind (a pool, a flame, a shard, a wraith) is
    // a CurseBolt too, spawned from this one (a Parent source): a curse spell like its parent.
    //
    // The shape of a signature is set on the first tick of EVERY client (ai travels with the bolt;
    // OnSpawn runs only where it was cast); the economy and the children move on the owner's.
    public class CurseBolt : ModProjectile
    {
        private static readonly string[] LookPaths =
        {
            "ETERNIA/Content/Projectiles/CurseBolt_Hex",
            "ETERNIA/Content/Projectiles/CurseBolt_Void",
            "ETERNIA/Content/Projectiles/CurseBolt_Eclipse",
            "ETERNIA/Content/Projectiles/CurseBolt_Forbidden",
            "ETERNIA/Content/Projectiles/CurseBolt_Abyss",
            "ETERNIA/Content/Projectiles/CurseBolt_Sin",
            "ETERNIA/Content/Projectiles/CurseBolt_Blaze",
            "ETERNIA/Content/Projectiles/CurseBolt_Rift",
            "ETERNIA/Content/Projectiles/CurseBolt_Collapse",
            "ETERNIA/Content/Projectiles/CurseBolt_Necro",
            "ETERNIA/Content/Projectiles/CurseBolt_Sentence",
            null, // Doom: the Doom Orb fires its own orb (CurseOrb)
            "ETERNIA/Content/Projectiles/CurseBolt_Pool",
            "ETERNIA/Content/Projectiles/CurseBolt_Flame",
            "ETERNIA/Content/Projectiles/CurseBolt_Shard",
            "ETERNIA/Content/Projectiles/CurseBolt_Wraith",
        };
        private const string BlackSunPath = "ETERNIA/Content/Projectiles/CurseBolt_BlackSun";

        private static Asset<Texture2D>[] looks;
        private static Asset<Texture2D> blackSun;

        private int Signature => (int)Projectile.ai[0];
        private bool IsBlackSun => Signature == CurseSignatures.Eclipse && Projectile.ai[2] >= 1f;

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

            blackSun = ModContent.Request<Texture2D>(BlackSunPath);
        }

        public override void Unload()
        {
            looks = null;
            blackSun = null;
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.ignoreWater = true;
        }

        private void Setup()
        {
            Projectile.penetrate = CurseSignatures.PierceOf(Signature, IsBlackSun);

            switch (Signature)
            {
                case CurseSignatures.Eclipse when IsBlackSun:
                    Projectile.Resize(26, 26);
                    break;

                case CurseSignatures.Abyss:
                    Projectile.Resize(18, 18);
                    break;

                case CurseSignatures.Pool:
                    // A pool on the ground: it stays, and burns whoever stands in it.
                    Projectile.Resize(48, 14);
                    Projectile.velocity = Vector2.Zero;
                    Projectile.penetrate = -1;
                    Projectile.usesLocalNPCImmunity = true;
                    Projectile.localNPCHitCooldown = CurseSignatures.PoolCooldown;
                    Projectile.timeLeft = CurseSignatures.PoolTicks;
                    Projectile.tileCollide = false;
                    break;

                case CurseSignatures.Flame:
                    Projectile.timeLeft = CurseSignatures.FlameTicks;
                    Projectile.tileCollide = false;
                    break;

                case CurseSignatures.Shard:
                    Projectile.timeLeft = 120;
                    break;

                case CurseSignatures.Collapse:
                    // Two pages that close on a foe (CollapsePages): it stays, strikes once, and the
                    // pages are seen a moment longer than the blow.
                    Projectile.Resize(44, 84);
                    Projectile.velocity = Vector2.Zero;
                    Projectile.penetrate = -1;
                    Projectile.usesLocalNPCImmunity = true;
                    Projectile.localNPCHitCooldown = -1;
                    Projectile.timeLeft = CollapsePages.Life;
                    Projectile.tileCollide = false;
                    Projectile.ownerHitCheck = Projectile.ai[2] == 0f;      // at the cursor: not through a wall
                    break;

                case CurseSignatures.Wraith:
                    Projectile.timeLeft = 180;
                    Projectile.tileCollide = false;
                    break;
            }
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                Setup();
            }

            if (Projectile.velocity != Vector2.Zero)
            {
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            }

            if (Signature == CurseSignatures.Collapse)
            {
                CollapsePages.Tick(Projectile, CurseSignatures.TintOf(Signature));
                return;
            }

            switch (Signature)
            {
                case CurseSignatures.Abyss:
                    // The skull grows with the flight (localAI[1] = how far it has come).
                    Projectile.localAI[1] += Projectile.velocity.Length();
                    Projectile.scale = 1f + 0.6f * AbyssReached;
                    break;

                case CurseSignatures.Blaze:
                    if (Projectile.owner == Main.myPlayer && ++Projectile.localAI[2] % CurseSignatures.BlazeFlameEvery == 0)
                    {
                        Spawn(CurseSignatures.Flame, Projectile.Center, Main.rand.NextVector2Circular(0.4f, 0.4f) - Vector2.UnitY * 0.3f, CurseSignatures.FlameShare, 0f);
                    }
                    break;

                case CurseSignatures.Flame:
                    Projectile.velocity *= 0.94f;
                    Projectile.Opacity = Projectile.timeLeft / (float)CurseSignatures.FlameTicks;
                    break;

                case CurseSignatures.Pool:
                    Projectile.Opacity = System.Math.Min(1f, Projectile.timeLeft / 20f);
                    break;

                case CurseSignatures.Shard:
                case CurseSignatures.Wraith:
                    Seek(Signature == CurseSignatures.Wraith ? 9f : 10f);
                    break;
            }

            // What it sheds as it flies (CurseBoltLook, D-065).
            CurseBoltLook.Fly(Projectile, Signature, IsBlackSun);

            Lighting.AddLight(Projectile.Center, CurseSignatures.TintOf(Signature).ToVector3() * (IsBlackSun ? 0.6f : 0.35f));
        }

        // How far along its 25 tiles the Abyss skull has flown (0 to 1).
        private float AbyssReached => System.Math.Min(1f, Projectile.localAI[1] / CurseSignatures.AbyssReach);

        // A shard or a wraith steers for the nearest foe in reach.
        private void Seek(float speed)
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

            if (target != null)
            {
                speed = System.Math.Max(speed, Projectile.velocity.Length());
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * speed, 0.1f);
            }
        }

        // The Book's pages strike when they meet, and only then.
        public override bool? CanDamage() =>
            Signature == CurseSignatures.Collapse && !CollapsePages.Strikes(Projectile) ? false : null;

        // Sin's leap never strikes back the foe it leapt from (localAI[1] = that foe + 1). The Book's
        // pages close on ONE foe -- the one they rose for while it lives (localAI[2]: they have struck).
        public override bool? CanHitNPC(NPC target)
        {
            if (Signature == CurseSignatures.Collapse &&
                (Projectile.localAI[2] != 0f || (CollapsePages.Foe(Projectile) is NPC foe && foe.whoAmI != target.whoAmI)))
            {
                return false;
            }

            if (Signature == CurseSignatures.Sin && Projectile.localAI[1] == target.whoAmI + 1)
            {
                return false;
            }

            return null;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            switch (Signature)
            {
                case CurseSignatures.Abyss:
                    modifiers.SourceDamage *= 1f + CurseSignatures.AbyssBonus * AbyssReached;
                    break;

                case CurseSignatures.Void:
                    // The void drags them along its way.
                    modifiers.Knockback.Base += CurseSignatures.VoidKnockback;
                    modifiers.HitDirectionOverride = Projectile.velocity.X < 0f ? -1 : 1;
                    break;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner != Main.myPlayer)
            {
                return;
            }

            var cursed = Main.player[Projectile.owner].GetModPlayer<CursedMagePlayer>();
            int refund = (int)Projectile.ai[1];

            if (refund > 0 && cursed.IsActiveMage())
            {
                cursed.GainEnergy(refund);
            }

            if (Signature == CurseSignatures.Collapse)
            {
                Projectile.localAI[2] = 1f;
            }

            bool killed = target.life <= 0 && !target.friendly && !target.SpawnedFromStatue;

            switch (Signature)
            {
                case CurseSignatures.Hex:
                    CurseMarkGlobalNPC.AddHex(target, Projectile.owner);
                    break;

                case CurseSignatures.Forbidden:
                    Blast(target, damageDone, cursed, 0f);
                    Spawn(CurseSignatures.Pool, target.Bottom - new Vector2(0f, 7f), Vector2.Zero, CurseSignatures.PoolShare, 0f);
                    break;

                case CurseSignatures.Sin when Projectile.ai[2] > 0f:
                    Leap(target);

                    // (the bolt itself turns the wheel; its leaps do not)
                    if (Projectile.ai[2] >= CurseSignatures.SinLeaps)
                    {
                        Curses.SinWheel.Struck(Main.player[Projectile.owner]);
                    }
                    break;

                case CurseSignatures.Blaze:
                case CurseSignatures.Flame:
                    target.AddBuff(BuffID.CursedInferno, CurseSignatures.InfernoTicks);
                    break;

                case CurseSignatures.Rift:
                    Blast(target, damageDone, cursed, 0f);

                    for (int i = 0; i < CurseSignatures.RiftShards; i++)
                    {
                        float angle = MathHelper.TwoPi * i / CurseSignatures.RiftShards + Main.rand.NextFloat(-0.4f, 0.4f);
                        Spawn(CurseSignatures.Shard, target.Center, angle.ToRotationVector2() * 7f, CurseSignatures.ShardShare, 0f);
                    }
                    break;

                case CurseSignatures.Collapse:
                    // It implodes: the foes around are struck and pulled toward the blow.
                    Blast(target, damageDone, cursed, CurseSignatures.CollapseKnockback);
                    break;

                case CurseSignatures.Necro when killed:
                    Spawn(CurseSignatures.Wraith, target.Center, -Vector2.UnitY * 4f, CurseSignatures.WraithShare, 0f);
                    break;

                case CurseSignatures.Sentence:
                    CurseMarkGlobalNPC.AddSentence(target, Projectile.owner, damageDone * CurseSignatures.SentenceShare);
                    break;
            }
        }

        // The foes around the blow take half of it. Forbidden and Rift burst outward and hand back a
        // point of Cursed Energy a foe caught; the Collapse pulls them in instead (knockback toward the
        // blow, so a boss -- which knockback never moves -- stays where it is).
        private void Blast(NPC target, int damageDone, CursedMagePlayer cursed, float pull)
        {
            bool collapse = pull > 0f;
            float range = collapse ? CurseSignatures.CollapseRange : CurseSignatures.BlastRange;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly || npc.dontTakeDamage || npc.whoAmI == target.whoAmI ||
                    Vector2.Distance(target.Center, npc.Center) > range)
                {
                    continue;
                }

                int direction = npc.Center.X < target.Center.X ? 1 : -1;
                npc.SimpleStrikeNPC(System.Math.Max(1, (int)(damageDone * CurseSignatures.BlastShare)), collapse ? direction : -direction, false, pull, DamageClass.Magic);
                cursed.TitheFor(npc);

                if (!collapse && cursed.IsActiveMage())
                {
                    cursed.GainEnergy(1);
                }
            }

            int dust = collapse ? DustID.Shadowflame : Signature == CurseSignatures.Forbidden ? DustID.CursedTorch : DustID.PurpleTorch;

            for (int i = 0; i < 18; i++)
            {
                Vector2 dir = Main.rand.NextVector2CircularEdge(1f, 1f);
                Vector2 at = collapse ? target.Center + dir * range * 0.6f : target.Center;
                Vector2 velocity = collapse ? -dir * 7f : dir * Main.rand.NextFloat(3f, 6f);
                Dust d = Dust.NewDustPerfect(at, dust, velocity, 0, default, 1.3f);
                d.noGravity = true;
            }
        }

        // SIN: the bolt leaps from this foe to the nearest other one, weaker, one leap fewer.
        private void Leap(NPC from)
        {
            NPC next = null;
            float best = CurseSignatures.SinRange;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (npc.whoAmI == from.whoAmI || !npc.CanBeChasedBy(Projectile))
                {
                    continue;
                }

                float distance = Vector2.Distance(npc.Center, from.Center);

                if (distance < best)
                {
                    best = distance;
                    next = npc;
                }
            }

            if (next == null)
            {
                return;
            }

            float speed = System.Math.Max(10f, Projectile.velocity.Length());
            int p = Spawn(CurseSignatures.Sin, from.Center, (next.Center - from.Center).SafeNormalize(Vector2.UnitX) * speed, CurseSignatures.SinShare, Projectile.ai[2] - 1f);

            if (p >= 0)
            {
                Main.projectile[p].localAI[1] = from.whoAmI + 1;
            }

            // The sin's thread, from one foe to the next.
            for (int i = 0; i < 10; i++)
            {
                Dust d = Dust.NewDustPerfect(Vector2.Lerp(from.Center, next.Center, i / 10f), DustID.RedTorch, Vector2.Zero, 0, default, 1f);
                d.noGravity = true;
            }
        }

        // A child of this bolt: a CurseBolt of `signature`, a share of this one's damage, no refund.
        private int Spawn(int signature, Vector2 at, Vector2 velocity, float share, float param)
        {
            return Projectile.NewProjectile(
                Projectile.GetSource_FromThis(),
                at,
                velocity,
                Type,
                System.Math.Max(1, (int)(Projectile.damage * share)),
                Projectile.knockBack * 0.5f,
                Projectile.owner,
                signature,
                0f,
                param);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;

        // =================================================
        // THE LOOK: each signature drawn its own way
        // =================================================

        private Texture2D LookTexture()
        {
            if (IsBlackSun)
            {
                return blackSun?.Value;
            }

            return Signature >= 0 && looks != null && Signature < looks.Length ? looks[Signature]?.Value : null;
        }

        // What spins instead of pointing its way; the spinning looks also leave fading copies of
        // themselves over their ribbon.
        private bool Spins => Signature is CurseSignatures.Void or CurseSignatures.Collapse or CurseSignatures.Rift or CurseSignatures.Shard || IsBlackSun;
        private bool Upright => Signature is CurseSignatures.Hex or CurseSignatures.Pool or CurseSignatures.Flame or CurseSignatures.Wraith or CurseSignatures.Abyss;
        private bool HasTrail => Spins;

        public override bool PreDraw(ref Color lightColor)
        {
            // The Book's pages, with the seal of the collapse turning between them until they meet.
            if (Signature == CurseSignatures.Collapse)
            {
                float near = MathHelper.Clamp(CollapsePages.Age(Projectile) / (float)CollapsePages.Clap, 0f, 1f);
                Texture2D seal = LookTexture();

                if (seal != null && near < 1f)
                {
                    Main.EntitySpriteDraw(seal, Projectile.Center - Main.screenPosition, null, Color.White * (0.85f * near),
                        Main.GlobalTimeWrappedHourly * -9f, seal.Size() / 2f, 0.6f + 0.9f * near, SpriteEffects.None);
                }

                CollapsePages.Draw(Projectile);
                return false;
            }

            // Each curse's own ribbon, under its sprite (CurseBoltLook, D-065).
            CurseBoltLook.Paint(Projectile, Signature, IsBlackSun);

            Texture2D texture = LookTexture();

            if (texture == null)
            {
                return true;
            }

            float time = Main.GlobalTimeWrappedHourly;
            float seed = Projectile.whoAmI * 0.7f;
            float rotation = Projectile.rotation;
            Vector2 scale = Vector2.One * Projectile.scale;
            SpriteEffects effects = SpriteEffects.None;

            if (Spins)
            {
                rotation = time * (Signature == CurseSignatures.Collapse ? -9f : 7f) + seed;
            }
            else if (Upright)
            {
                // A hex, a skull, a wraith, a flame and a pool stand upright; they face their way.
                rotation = Signature == CurseSignatures.Hex ? (float)System.Math.Sin(time * 5f + seed) * 0.25f : 0f;
                effects = Projectile.velocity.X < 0f ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            }

            switch (Signature)
            {
                case CurseSignatures.Flame:
                    scale *= new Vector2(1f, 1f + (float)System.Math.Sin(time * 20f + seed) * 0.15f);
                    break;

                case CurseSignatures.Pool:
                    scale *= new Vector2(1f + (float)System.Math.Sin(time * 4f + seed) * 0.05f, 1f);
                    break;

                case CurseSignatures.Wraith:
                    scale *= 1f + (float)System.Math.Sin(time * 8f + seed) * 0.08f;
                    break;
            }

            Color color = Color.White * Projectile.Opacity;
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
                    Vector2 at = Projectile.oldPos[k] + Projectile.Size / 2f - Main.screenPosition;

                    Main.EntitySpriteDraw(texture, at, null, color * (0.3f * fade), rotation, origin, scale * (0.6f + 0.4f * fade), effects);
                }
            }

            // The black sun wears its corona behind it.
            if (IsBlackSun)
            {
                Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, color * 0.35f, -rotation, origin, scale * 1.35f, effects);
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, color, rotation, origin, scale, effects);

            return false;
        }

        // Every look ends its own way (on every client: a bolt's death travels with it):
        // CurseBoltLook, D-065.
        public override void OnKill(int timeLeft)
        {
            if (Signature != CurseSignatures.Collapse)      // the pages end at their clap
            {
                CurseBoltLook.Burst(Projectile, Signature, IsBlackSun);
            }
        }
    }
}
