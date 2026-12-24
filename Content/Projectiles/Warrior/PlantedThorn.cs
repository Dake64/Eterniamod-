using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Warrior;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Warrior
{
    // THE THORNS A FOE CARRIES (D-077): one projectile a foe, however many thorns Thornrender has left in
    // it (ai[1], up to MostThorns), riding it wherever it goes. When they bloom (ai[2] = 1) it strikes
    // that foe once, for every thorn, in a burst of petals.
    //
    // ai[0]: the foe it rides, + 1. Its owner's client plants and blooms it.
    public class PlantedThorn : ModProjectile
    {
        private const int BloomTicks = 26;

        private static readonly Color Thorn = new Color(196, 150, 84);
        private static readonly Color Tip = new Color(236, 226, 170);
        private static readonly Color Leaf = new Color(110, 176, 62);
        private static readonly Color Petal = new Color(255, 130, 170);
        private static readonly Color Heart = new Color(255, 232, 130);

        public override string Texture => "ETERNIA/Content/Projectiles/Held/RuneCircle";

        private NPC Foe => Main.npc[Math.Clamp((int)Projectile.ai[0] - 1, 0, Main.maxNPCs - 1)];
        private int Thorns => (int)Projectile.ai[1];
        private bool Blooming => Projectile.ai[2] > 0f;

        // One more thorn in this foe (the swordsman's client).
        public static void Plant(Player player, Projectile move, NPC target)
        {
            int type = ModContent.ProjectileType<PlantedThorn>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.type == type && p.ai[2] == 0f && (int)p.ai[0] == target.whoAmI + 1)
                {
                    p.ai[1] = Math.Min(Thornrender.MostThorns, p.ai[1] + 1f);
                    p.timeLeft = Thornrender.ThornTicks;
                    p.damage = One(move);
                    p.netUpdate = true;
                    return;
                }
            }

            Projectile.NewProjectile(move.GetSource_FromThis(), target.Center, Vector2.Zero, type, One(move), 0f, player.whoAmI, target.whoAmI + 1, 1f);
        }

        // What one thorn is worth, from a cut's damage.
        private static int One(Projectile move) => Math.Max(1, (int)(move.damage / Thornrender.CutDamage * Thornrender.ThornShare + 0.5f));

        public static void BloomAll(Player player)
        {
            int type = ModContent.ProjectileType<PlantedThorn>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.type == type && p.ai[2] == 0f)
                {
                    p.ai[2] = 1f;
                    p.netUpdate = true;
                }
            }
        }

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = Thornrender.ThornTicks;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            if (Foe.active)
            {
                Projectile.Center = Foe.Center;
            }
            else if (!Blooming)
            {
                Projectile.Kill();
                return;
            }

            if (!Blooming)
            {
                return;
            }

            if (Projectile.localAI[0]++ == 0f && !Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.Item17 with { Pitch = 0.2f + 0.05f * Thorns, Volume = 0.7f }, Projectile.Center);
                ParticleBursts.Ring(Projectile.Center, Petal, 6f, 16f + 7f * Thorns, 16, 2);
                ShotFx.Shards(Projectile.Center, Petal, 4 + 3 * Thorns, 3f + 0.4f * Thorns, 0.08f, 40);
                ShotFx.Shards(Projectile.Center, Leaf, 2 + Thorns, 3f, 0.15f, 34, glowing: false);
            }

            Projectile.timeLeft = Math.Min(Projectile.timeLeft, BloomTicks);
        }

        public override bool? CanDamage() => Blooming && Projectile.localAI[0] >= 1f && Projectile.localAI[0] <= 4f ? null : false;

        public override bool? CanHitNPC(NPC target) => target.whoAmI == Foe.whoAmI ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => true;     // it is inside it

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= Thorns;

        // Where the thorn number i sticks out of the foe, and which way.
        private Vector2 Root(int i, out Vector2 way)
        {
            float turn = i * 2.4f + (int)Projectile.ai[0];
            way = turn.ToRotationVector2();
            return Projectile.Center + way * new Vector2(Foe.width, Foe.height) * 0.36f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float bloom = MathHelper.Clamp(Projectile.localAI[0] / 8f, 0f, 1f);
            float fade = Blooming ? MathHelper.Clamp(Projectile.timeLeft / 10f, 0f, 1f) : 1f;
            ArtCells.Begin();

            for (int i = 0; i < Thorns; i++)
            {
                Vector2 root = Root(i, out Vector2 way);
                ArtCells.Line(root - way * 2f, root + way * 7f, Thorn, 2);
                ArtCells.Dot(root + way * 10f, Tip);
                ArtCells.Dot(root + way.RotatedBy(1.2f) * 5f, Leaf, 2);

                if (bloom > 0f)
                {
                    Vector2 middle = root + way * 10f;

                    for (int p = 0; p < 5; p++)
                    {
                        Vector2 leaf = (p * MathHelper.TwoPi / 5f + i + bloom * 0.5f).ToRotationVector2();
                        ArtCells.Line(middle + leaf * 2f, middle + leaf * (2f + 7f * bloom), Petal, 2);
                    }

                    ArtCells.Dot(middle, Heart, 2);
                }
            }

            ArtCells.End(lightColor, new Color(56, 30, 30), fade);
            return false;
        }
    }
}
