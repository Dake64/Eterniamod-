using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Buffs;
using Eternia.Content.Globals;
using Eternia.Content.Players;
using Eternia.Content.Progression;

using S = Eternia.Content.Progression.EnergySignatureRules;

namespace Eternia.Content.Projectiles.Ranger
{
    // What an energy bolt's SIGNATURE does (D-051, step 5; the numbers and the list are
    // EnergySignatureRules'). The four energy bolts -- EnergyBolt, EnergyPlasmaBolt, EnergyChainBolt,
    // EnergyHomingBolt -- call in here from their own AI, ModifyHitNPC and OnHitNPC, so a signature
    // works whichever bolt its weapon fires. The bolt carries it in ai[1] and the heat it was fired
    // at in ai[2]; vanilla syncs ai[], so every client and the server read the same bolt.
    //
    // Who decides (D-037): a hit, its bonus and what it leaves (a burn, a charge, a star, a well) are
    // the OWNER's -- player projectiles strike on their owner's client, and NPC.AddBuff and
    // SimpleStrikeNPC sync on their own. A tug of gravity moves NPCs, so only the SERVER (or a single
    // player) applies it: an NPC's state is the server's to write.
    public static class EnergyBoltSignatures
    {
        public static int Of(Projectile bolt) => (int)bolt.ai[1];

        public static float HeatOf(Projectile bolt) => bolt.ai[2];

        // Every client and the server, every update.
        public static void AI(Projectile bolt)
        {
            switch (Of(bolt))
            {
                case S.Star:
                    // A star falls through the ground to its mark, and does not linger after it.
                    bolt.tileCollide = false;

                    if (bolt.timeLeft > 60)
                    {
                        bolt.timeLeft = 60;
                    }

                    if (!Main.dedServ && Main.rand.NextBool(2))
                    {
                        Dust d = Dust.NewDustPerfect(bolt.Center, DustID.YellowStarDust, -bolt.velocity * 0.2f, 100, default, 1.1f);
                        d.noGravity = true;
                    }

                    break;

                case S.Gravity:
                    Tug(bolt.Center, S.GravityRange, 0.25f);

                    if (!Main.dedServ && Main.rand.NextBool(3))
                    {
                        Vector2 from = bolt.Center + Main.rand.NextVector2CircularEdge(S.GravityRange * 0.5f, S.GravityRange * 0.5f);
                        Dust d = Dust.NewDustPerfect(from, DustID.Vortex, (bolt.Center - from) * 0.06f, 100, default, 0.9f);
                        d.noGravity = true;
                    }

                    break;
            }
        }

        // The colour a signature paints its bolt (null: the bolt's own).
        public static Color? Tint(Projectile bolt)
        {
            return Of(bolt) switch
            {
                S.Star => new Color(255, 230, 140, 180),
                S.StarCaller => new Color(255, 240, 190, 180),
                S.HotRound => new Color(255, 150, 80, 170),
                S.WellOpener => new Color(150, 90, 255, 180),
                _ => null,
            };
        }

        // The owner's client, as the bolt strikes: its bonus on THIS foe.
        public static void ModifyHit(Projectile bolt, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (bolt.owner != Main.myPlayer)
            {
                return;
            }

            switch (Of(bolt))
            {
                case S.PointBlank:
                    // Point-blank: within six tiles the pellet bursts on the target too.
                    if (Vector2.DistanceSquared(Main.player[bolt.owner].Center, target.Center) <= S.PointBlankRange * S.PointBlankRange)
                    {
                        modifiers.SourceDamage *= S.PointBlankMult;
                    }

                    break;

                case S.Nova:
                    // The nova's blast strikes the target too, for a third.
                    modifiers.SourceDamage *= 1f + S.NovaTargetShare;
                    break;
            }

            // The Ion Rifle's charges: every energy bolt of yours strikes a charged foe harder.
            if (target.HasBuff(ModContent.BuffType<IonCharge>()))
            {
                modifiers.SourceDamage *= S.IonMult(target.GetGlobalNPC<EnergySignatureGlobalNPC>().IonStacks);
            }
        }

        // The owner's client, after the bolt struck: what it leaves.
        public static void OnHit(Projectile bolt, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (bolt.owner != Main.myPlayer)
            {
                return;
            }

            Player owner = Main.player[bolt.owner];

            // what the weapon itself makes of it (D-077): a drop that sticks, a mark, a charge
            Items.Weapons.Ranger.EnergyWeapon.Of(bolt)?.OnBoltHit(bolt, target, owner, damageDone);

            switch (Of(bolt))
            {
                case S.HotRound:
                    target.AddBuff(BuffID.OnFire, S.HotRoundBurnTicks);
                    break;

                case S.Spearhead:
                    // Every foe it pierces feeds the heat a point, and stores the bolt's damage.
                    owner.GetModPlayer<EnergyShooterPlayer>().FeedFromHit(S.SpearheadHeat, bolt.damage);
                    break;

                case S.IonCharge:
                {
                    var state = target.GetGlobalNPC<EnergySignatureGlobalNPC>();
                    int type = ModContent.BuffType<IonCharge>();
                    state.IonStacks = target.HasBuff(type) ? System.Math.Min(S.IonMaxStacks, state.IonStacks + 1) : 1;
                    target.AddBuff(type, S.IonTicks);
                    break;
                }

                case S.Electrify:
                    target.AddBuff(ModContent.BuffType<Electrified>(), S.ElectrifyTicks);
                    break;

                case S.StarCaller:
                    CallStar(bolt, target);
                    bolt.ai[1] = S.None; // one star a shot, even if the bolt goes on
                    break;

                case S.WellOpener:
                    Projectile.NewProjectile(
                        bolt.GetSource_FromThis(), target.Center, Vector2.Zero,
                        ModContent.ProjectileType<SingularityWell>(), bolt.damage, 0f, bolt.owner);
                    bolt.ai[1] = S.None; // one well a shot, though the bolt pierces on
                    break;

                case S.StellarTrail:
                    // The trail it leaves strikes again, for half.
                    if (target.active && !target.dontTakeDamage)
                    {
                        int direction = bolt.velocity.X < 0f ? -1 : 1;
                        target.SimpleStrikeNPC(System.Math.Max(1, (int)(bolt.damage * S.StellarTrailShare)), direction, false, 0f, DamageClass.Ranged);

                        if (!Main.dedServ)
                        {
                            for (int i = 0; i < 8; i++)
                            {
                                Dust d = Dust.NewDustPerfect(target.Center, DustID.YellowStarDust, Main.rand.NextVector2Circular(3f, 3f), 100, default, 1.1f);
                                d.noGravity = true;
                            }
                        }
                    }

                    break;
            }
        }

        // The Celestial Beam's starfall: a star twice the shot, from high above the foe, at it.
        private static void CallStar(Projectile bolt, NPC target)
        {
            Vector2 from = target.Center + new Vector2(Main.rand.NextFloat(-120f, 120f), -S.StarHeight);
            Vector2 velocity = (target.Center - from).SafeNormalize(Vector2.UnitY) * 16f;

            Projectile.NewProjectile(
                bolt.GetSource_FromThis(), from, velocity,
                ModContent.ProjectileType<Energy.CelestialStar>(), // its own star (D-065)
                System.Math.Max(1, (int)(bolt.damage * S.StarDamage)),
                bolt.knockBack, bolt.owner, 0f, S.Star, HeatOf(bolt));
        }

        // A tug of gravity toward a point: the SERVER moves the NPCs (or the game, alone). Nothing a
        // knockback can't move -- a boss, a worm's body, a statue -- is moved.
        public static void Tug(Vector2 centre, float range, float strength)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            float rangeSq = range * range;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly || npc.dontTakeDamage || npc.boss || npc.knockBackResist <= 0f)
                {
                    continue;
                }

                Vector2 to = centre - npc.Center;
                float distanceSq = to.LengthSquared();

                if (distanceSq > rangeSq || distanceSq < 256f)
                {
                    continue;
                }

                // Never pull a foe from behind a wall (the cheap distance check runs first).
                if (!Collision.CanHitLine(centre, 1, 1, npc.position, npc.width, npc.height))
                {
                    continue;
                }

                npc.velocity += to / (float)System.Math.Sqrt(distanceSq) * strength * npc.knockBackResist;

                if (Main.GameUpdateCount % 10 == 0)
                {
                    npc.netUpdate = true;
                }
            }
        }
    }
}
