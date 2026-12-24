using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Fighter;
using Eternia.Content.Particles;
using Eternia.Content.Players;

namespace Eternia.Content.Projectiles.Fighter
{
    // THE FIVE POINTS of the Plaguebringer Fists (D-077): each touch lights one on the foe. The fifth
    // closes the figure, and nothing happens... until Fuse ticks later, when it all bursts from within.
    //
    // ai[0]: the foe; ai[1]: how many points are lit. Its owner's client lights them and, being the one
    // that owns it, deals the burst.
    public class PressurePoints : ModProjectile
    {
        public const int Points = 5;

        private const int Open = 80;            // ticks an unfinished figure waits for the next touch
        private const int After = 14;

        private static readonly Color Sick = new Color(178, 255, 92);
        private static readonly Color Violet = new Color(186, 92, 232);

        private int lit;
        private int since;                      // ticks since the last point was lit
        private bool burst;

        public override string Texture => "ETERNIA/Content/Projectiles/Held/RuneCircle";

        private int Lit => (int)Projectile.ai[1];
        private bool Closed => Lit >= Points;

        private NPC Foe
        {
            get
            {
                int i = (int)Projectile.ai[0];
                return i >= 0 && i < Main.maxNPCs && Main.npc[i].active ? Main.npc[i] : null;
            }
        }

        // A touch landed (its owner's client): the next point of the figure open on that foe, or the
        // first of a new one.
        public static void Touch(Player owner, NPC foe, int damage)
        {
            if (owner.whoAmI != Main.myPlayer)
            {
                return;
            }

            int type = ModContent.ProjectileType<PressurePoints>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];

                if (other.active && other.owner == owner.whoAmI && other.type == type && (int)other.ai[0] == foe.whoAmI && (int)other.ai[1] < Points)
                {
                    other.ai[1]++;
                    other.damage = Math.Max(other.damage, damage);
                    other.netUpdate = true;
                    return;
                }
            }

            Projectile.NewProjectile(owner.GetSource_FromThis(), foe.Center, Vector2.Zero, type, damage, 0f, owner.whoAmI, foe.whoAmI, 1f);
        }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.hide = true;             // drawn by DrawBehind
        }

        public override bool ShouldUpdatePosition() => false;

        // Where a point is on a foe: a five-pointed figure, as big as it is.
        public static Vector2 At(NPC foe, int i)
        {
            float wide = Math.Min(foe.width * 0.36f, 44f), tall = Math.Min(foe.height * 0.36f, 44f);
            float way = -MathHelper.PiOver2 + MathHelper.TwoPi * (i * 2 % Points) / Points;
            return foe.Center + new Vector2((float)Math.Cos(way) * Math.Max(wide, 9f), (float)Math.Sin(way) * Math.Max(tall, 9f));
        }

        public override void AI()
        {
            if (Foe is not NPC foe || (!Closed && since > Open) || (burst && since > After))
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = foe.Center;

            if (lit != Lit)
            {
                lit = Lit;
                since = 0;
                Vector2 at = At(foe, Math.Clamp(lit - 1, 0, Points - 1));
                SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.6f + 0.16f * lit, Volume = 0.5f }, at);
                ShotFx.Twinkle(at, Sick, 4, 12);
                ParticleBursts.Ring(at, Violet, 12f, 2f, 10, 1);

                if (Closed)
                {
                    SoundEngine.PlaySound(SoundID.Item103 with { Pitch = -0.4f, Volume = 0.5f }, foe.Center);
                }
            }

            since++;

            // the figure beats faster as its time comes
            if (Closed && !burst)
            {
                int left = PlaguebringerFists.Fuse - since;
                int beat = left > 90 ? 30 : left > 40 ? 15 : 8;

                if (left % beat == 0 && left > 0)
                {
                    SoundEngine.PlaySound(SoundID.MenuTick with { Pitch = 0.6f - left / 180f, Volume = 0.5f }, foe.Center);
                    ShotFx.Twinkle(At(foe, since / beat % Points), Violet, 3, 8);
                }

                if (left <= 0)
                {
                    burst = true;
                    since = 0;
                    Burst(foe);
                }
            }
        }

        private void Burst(NPC foe)
        {
            SoundEngine.PlaySound(SoundID.NPCDeath13 with { Volume = 0.8f, Pitch = -0.2f }, foe.Center);
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.45f, Pitch = 0.1f }, foe.Center);
            ParticleBursts.Flash(foe.Center, Sick, 2, 5, 10);
            ParticleBursts.Ring(foe.Center, Violet, 8f, 84f, 20, 2);
            ParticleBursts.Puff(foe.Center, new Color(96, 140, 52), 9, 44);
            ShotFx.Punch(foe.Center, 4.5f, 11);

            for (int i = 0; i < Points; i++)
            {
                Vector2 at = At(foe, i);
                ShotFx.Cone(at, (at - foe.Center).SafeNormalize(-Vector2.UnitY), Sick, 6, 7f, 0.35f, 18);
                ShotFx.Shards(at, Violet, 4, 4f, 0.2f, 30, glowing: false);
            }

            FistEffects.Burst(Main.player[Projectile.owner], foe.Center, 100, Math.Max(1, (int)(Projectile.damage * PlaguebringerFists.SplashShare)), BuffID.Venom, DustID.Venom, foe);
        }

        public override bool? CanDamage() => burst && since <= 2 ? null : false;

        public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[0] ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => true;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Main.player[Projectile.owner].GetModPlayer<FistMovePlayer>().Land(Projectile, target, hit, damageDone, 1f);
        }

        public override void DrawBehind(int index, System.Collections.Generic.List<int> behindNPCsAndTiles, System.Collections.Generic.List<int> behindNPCs, System.Collections.Generic.List<int> behindProjectiles, System.Collections.Generic.List<int> overPlayers, System.Collections.Generic.List<int> overWiresUI) => overPlayers.Add(index);

        public override bool PreDraw(ref Color lightColor)
        {
            if (Foe is not NPC foe || burst)
            {
                return false;
            }

            float left = Closed ? MathHelper.Clamp(1f - since / (float)PlaguebringerFists.Fuse, 0f, 1f) : 1f;
            float beat = 0.5f + 0.5f * (float)Math.Sin(since * (Closed ? 0.12f + 0.5f * (1f - left) : 0.2f));
            ArtCells.Begin();

            // the lines of the figure, once closed: they go from dusk to white hot
            if (Closed)
            {
                Color line = Color.Lerp(Violet, Color.White, (1f - left) * beat);

                for (int i = 0; i < Points; i++)
                {
                    ArtCells.Line(At(foe, i), At(foe, (i + 1) % Points), new Color(line.R, line.G, line.B, 60), 1);
                }
            }

            for (int i = 0; i < Lit; i++)
            {
                Vector2 at = At(foe, i);
                bool now = !Closed && i == Lit - 1 && since < 8;
                ArtCells.Dot(at, new Color(58, 20, 74), 5);
                ArtCells.Dot(at, Violet, 3);
                ArtCells.Dot(at, beat > 0.5f || now ? Color.White : Sick, 1);
            }

            ArtCells.End(Color.White, Color.Transparent, Closed ? 1f : MathHelper.Clamp((Open - since) / 20f, 0f, 1f));
            return false;
        }
    }
}
