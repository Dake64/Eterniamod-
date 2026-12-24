using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Fighter;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Fighter
{
    // THE PROSPECTOR'S COIN (D-077): tossed with the right click so that the top of its flight is the
    // cursor, where it hangs for a moment, spinning. It hurts nobody. PUNCH IT -- a hand punch of the
    // same player that reaches it -- and the blow goes on as a ray of gold from coin to coin and into
    // the nearest foe (CoinRicochet), stronger for each coin it went through.
    //
    // Its flight is the same on every client (nothing random in it); only its owner's client sees the
    // punch reach it, the one that throws the punch. Art: tools/weapons/ProspectorCoin.js.
    public class ProspectorCoin : ModProjectile
    {
        private const float Pull = 0.45f;           // what brings it down
        private const int HangTicks = 50;           // still at the top
        private const float PunchReach = 32f;       // how near a punch must pass
        private const float NextCoin = 480f;        // from one coin to the next, and to the foe
        private const float FoeReach = 560f;

        private bool Rising => Projectile.localAI[0] == 0f;

        // Tossed up from the hand so that it stops at a point.
        public static Vector2 Toss(Vector2 from, Vector2 to)
        {
            float height = Math.Max(26f, from.Y - to.Y);
            float up = (float)Math.Sqrt(2f * Pull * height);
            return new Vector2((to.X - from.X) / (up / Pull), -up);
        }

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 6;
        }

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            ProjectileFx.Animate(Projectile, Rising ? 2 : 4);

            if (Rising)
            {
                Projectile.velocity.Y += Pull;

                if (Projectile.velocity.Y >= 0f)
                {
                    Hang();
                }
            }
            else if (++Projectile.localAI[0] <= HangTicks)
            {
                Projectile.velocity = new Vector2(0f, 0.12f * (float)Math.Sin(Projectile.localAI[0] * 0.2f));
            }
            else
            {
                Projectile.velocity.Y += Pull;
            }

            if (!Main.dedServ)
            {
                Lighting.AddLight(Projectile.Center, 0.3f, 0.22f, 0.05f);

                if (Main.rand.NextBool(14))
                {
                    ShotFx.Twinkle(Projectile.Center + Main.rand.NextVector2Circular(6f, 6f), new Color(255, 232, 140), 2, 12);
                }
            }

            if (Projectile.owner == Main.myPlayer)
            {
                LookForPunch();
            }
        }

        private void Hang()
        {
            Projectile.localAI[0] = 1f;
            Projectile.velocity = Vector2.Zero;
            ShotFx.Twinkle(Projectile.Center, Color.White, 4, 14);
        }

        // A ceiling stops it (it hangs there); the ground loses it.
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Rising)
            {
                Hang();
                return false;
            }

            SoundEngine.PlaySound(SoundID.CoinPickup with { Pitch = -0.4f, Volume = 0.4f }, Projectile.Center);
            return true;
        }

        private void LookForPunch()
        {
            int punchType = ModContent.ProjectileType<FighterPunchProjectile>();

            if (Main.player[Projectile.owner].ownedProjectileCounts[punchType] < 1)
            {
                return;
            }

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile punch = Main.projectile[i];

                if (!punch.active || punch.type != punchType || punch.owner != Projectile.owner || punch.ai[1] != FighterPunchProjectile.KindHand)
                {
                    continue;
                }

                float reach = PunchReach + punch.velocity.Length() * 0.5f;

                if (Vector2.DistanceSquared(punch.Center, Projectile.Center) <= reach * reach)
                {
                    Ricochet(punch);
                    return;
                }
            }
        }

        // The punch goes into the gold: from this coin to the others in the air, nearest first, and from
        // the last one to the foe nearest to it.
        private void Ricochet(Projectile punch)
        {
            Vector2[] nodes = new Vector2[CoinRicochet.MostNodes];
            int count = 0;
            nodes[count++] = Projectile.Center;
            Projectile.Kill();

            while (count < ProspectorsGauntlets.MostCoins)
            {
                Projectile next = null;
                float best = NextCoin * NextCoin;

                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile coin = Main.projectile[i];

                    if (!coin.active || coin.type != Type || coin.owner != Projectile.owner)
                    {
                        continue;
                    }

                    float distance = Vector2.DistanceSquared(coin.Center, nodes[count - 1]);

                    if (distance < best && Collision.CanHitLine(coin.Center, 1, 1, nodes[count - 1], 1, 1))
                    {
                        best = distance;
                        next = coin;
                    }
                }

                if (next == null)
                {
                    break;
                }

                nodes[count++] = next.Center;
                next.Kill();
            }

            NPC foe = null;
            float near = FoeReach * FoeReach;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.CanBeChasedBy())
                {
                    continue;
                }

                float distance = Vector2.DistanceSquared(npc.Center, nodes[count - 1]);

                if (distance < near && Collision.CanHitLine(nodes[count - 1], 1, 1, npc.position, npc.width, npc.height))
                {
                    near = distance;
                    foe = npc;
                }
            }

            int damage = (int)(punch.damage * (1f + ProspectorsGauntlets.CoinShare * count) + 0.5f);
            Vector2 way = punch.velocity.SafeNormalize(Vector2.UnitX);
            int ray = Projectile.NewProjectile(Projectile.GetSource_FromThis(), nodes[0], way, ModContent.ProjectileType<CoinRicochet>(),
                damage, punch.knockBack * 1.5f, Projectile.owner, foe == null ? 0f : foe.whoAmI + 1f);

            if (ray < Main.maxProjectiles && Main.projectile[ray].ModProjectile is CoinRicochet ricochet)
            {
                nodes[count] = foe?.Center ?? CoinRicochet.Astray(nodes[count - 1], count > 1 ? nodes[count - 1] - nodes[count - 2] : way);
                ricochet.Take(nodes, count + 1);
            }

            punch.Kill();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle frame = ProjectileFx.Frame(Projectile, texture);
            Color light = new Color(Math.Max(lightColor.R, (byte)150), Math.Max(lightColor.G, (byte)150), Math.Max(lightColor.B, (byte)130));

            ShotFx.Halo(Projectile.Center, new Color(255, 200, 60), 1, Rising ? 0.2f : 0.4f);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, light, 0f, frame.Size() / 2f, 1f, SpriteEffects.None, 0);
            return false;
        }
    }
}
