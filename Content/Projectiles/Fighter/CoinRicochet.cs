using System;
using System.IO;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Particles;
using Eternia.Content.Players;

namespace Eternia.Content.Projectiles.Fighter
{
    // A punched coin's RAY (ProspectorCoin, D-077): it runs from coin to coin, a few ticks each, every
    // one ringing higher than the last, and lands on one foe. That blow IS the punch that struck the
    // coin: it builds the Combo and carries the gauntlets' signature like any other.
    //
    // ai[0]: the foe it goes to + 1 (0: none, it is lost in the air). Where it turns is the owner's to
    // say and travels in SendExtraAI; until it arrives the ray waits.
    public class CoinRicochet : ModProjectile
    {
        public const int MostNodes = 5;
        private const int Leg = 4;                  // ticks from one coin to the next
        private const int Fade = 16;

        private static readonly Color Gold = new Color(255, 207, 58);
        private static readonly Color Pale = new Color(255, 246, 196);

        // Drawn cell by cell: the texture is never used.
        public override string Texture => "ETERNIA/Content/Projectiles/Held/RuneCircle";

        private readonly Vector2[] nodes = new Vector2[MostNodes];
        private int count;

        private int Age => (int)Projectile.localAI[0];
        private int Arrives => Math.Max(0, count - 1) * Leg;

        // The owner's client: the way it goes (the coins, then where it ends).
        public void Take(Vector2[] path, int length)
        {
            count = Math.Min(length, MostNodes);
            Array.Copy(path, nodes, count);
            Projectile.netUpdate = true;
        }

        // With no foe to go to, it flies on until something solid stops it.
        public static Vector2 Astray(Vector2 from, Vector2 way)
        {
            way = way.SafeNormalize(Vector2.UnitX);

            for (int i = 1; i <= 20; i++)
            {
                if (Collision.SolidCollision(from + way * (i * 14f) - new Vector2(2f), 4, 4))
                {
                    return from + way * (i * 14f);
                }
            }

            return from + way * 280f;
        }

        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 90;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)count);

            for (int i = 0; i < count; i++)
            {
                writer.WriteVector2(nodes[i]);
            }
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            int sent = reader.ReadByte();

            for (int i = 0; i < sent; i++)
            {
                Vector2 node = reader.ReadVector2();

                if (i < MostNodes)
                {
                    nodes[i] = node;
                }
            }

            count = Math.Min(sent, MostNodes);
        }

        public override bool ShouldUpdatePosition() => false;

        private NPC Foe
        {
            get
            {
                int i = (int)Projectile.ai[0] - 1;
                return i >= 0 && i < Main.maxNPCs && Main.npc[i].active ? Main.npc[i] : null;
            }
        }

        public override void AI()
        {
            if (count < 2)
            {
                return;
            }

            if (Foe is NPC foe && Age <= Arrives)
            {
                nodes[count - 1] = foe.Center;
            }

            if (Age % Leg == 0 && Age / Leg < count && !Main.dedServ)
            {
                Ring(Age / Leg);
            }

            if (Age > Arrives + Fade)
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = nodes[Math.Min(count - 1, (Age + Leg - 1) / Leg)];
            Projectile.localAI[0]++;
        }

        // It reaches a coin, or the end.
        private void Ring(int node)
        {
            Vector2 at = nodes[node];

            if (node < count - 1)
            {
                SoundEngine.PlaySound(SoundID.CoinPickup with { Pitch = 0.1f + 0.3f * node, Volume = 0.9f }, at);
                SoundEngine.PlaySound(SoundID.Item35 with { Pitch = 0.2f + 0.25f * node, Volume = 0.45f }, at);
                ParticleBursts.Ring(at, Gold, 3f, 22f, 12, 1);
                ParticleBursts.Sparks(at, Pale, 7, 3.5f, 16);
                ShotFx.Twinkle(at, Color.White, 5, 12);
                return;
            }

            if (Foe != null)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.5f, Volume = 0.3f }, at);
                ShotFx.Shards(at, Gold, 8 + 5 * count, 3.2f + 0.5f * count, 0.2f, 34, glowing: false);
                ShotFx.Punch(at, 1f + count, 9);
            }

            ParticleBursts.Sparks(at, Pale, 8, 4f, 16);
        }

        public override bool? CanDamage() => count >= 2 && Age > Arrives && Age <= Arrives + 3 ? null : false;

        public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[0] - 1 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => true;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = nodes[count - 2].X < target.Center.X ? 1 : -1;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];
            FighterPlayer fighter = player.GetModPlayer<FighterPlayer>();

            if (!fighter.IsActiveWarrior())
            {
                return;
            }

            fighter.AddCombo(fighter.ComboGainForHit(hit.Crit, false, target));
            fighter.OnPunchLanded(target, hit, damageDone);

            if (player.HeldItem?.ModItem is IFistWeapon fist)
            {
                fist.OnPunchHit(player, target, Projectile, hit);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (count < 2)
            {
                return false;
            }

            float fade = 1f - MathHelper.Clamp((Age - Arrives) / (float)Fade, 0f, 1f);
            ArtCells.Begin();

            for (int i = 1; i < count; i++)
            {
                float run = MathHelper.Clamp((Age - (i - 1) * Leg) / (float)Leg, 0f, 1f);

                if (run > 0f)
                {
                    Color color = fade > 0.6f ? Pale : Gold;
                    ArtCells.Line(nodes[i - 1], Vector2.Lerp(nodes[i - 1], nodes[i], run), new Color(color.R, color.G, color.B, (byte)0), fade > 0.5f ? 2 : 1);
                }
            }

            ArtCells.End(Color.White, Color.Transparent, fade);
            return false;
        }
    }
}
