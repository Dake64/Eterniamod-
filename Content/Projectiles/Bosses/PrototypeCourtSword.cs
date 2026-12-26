using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.NPCs.Bosses;

namespace Eternia.Content.Projectiles.Bosses
{
    // One sword of THE COURT (D-079, 2026-12-25): the Warrior form's last phase opens by raising its
    // greatsword, and six more hang in the air in a ring round you, points in, turning slowly. One after
    // another -- never two at once, and never two neighbours running -- a sword draws back, marks the line
    // it will take, and crosses the ring. Until it goes it hurts nobody.
    //
    // ai[0] = which sword of the ring, ai[1] = the boss, ai[2] = its colour (PrototypeShotColors). Its
    // sheet (tools/prototype/warrior.js, "PrototypeCourtSword") is the greatsword as its Soul remembers it,
    // lying point to the right about its middle: one frame while it hangs, one from when it is to go.
    public class PrototypeCourtSword : ModProjectile
    {
        private const float Ring = 420f;
        private const float Guard = 36f;        // from its middle back to the guard...
        private const float Point = 72f;        // ...and on to the point
        private const int Appear = 24;
        private const int Hold = 56;           // before the first of them goes
        private const int Mark = 26;           // it draws back over its line
        private const int Flight = 34;
        private const float Speed = 27f;

        private static Asset<Texture2D> glowAsset;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Hold + PrototypeWarriorForm.CourtSwords * PrototypeWarriorForm.CourtBeat + Mark + Flight;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
        }

        // The order they go in: across the ring and back, so the next is never beside the last.
        private int Order => ((int)Projectile.ai[0] * 5 + 3) % PrototypeWarriorForm.CourtSwords;
        private int GoesAt => Hold + Order * PrototypeWarriorForm.CourtBeat;

        private int Age => (int)Projectile.localAI[0];
        private bool Flying => Age >= GoesAt + Mark;

        // The middle of the ring: where it was called.
        private Vector2 middle;

        public override void AI()
        {
            if (Age == 0)
            {
                middle = Projectile.Center;
            }

            Projectile.localAI[0]++;
            int t = Age;

            // The boss gone or dying: they go out.
            NPC boss = Main.npc[(int)Projectile.ai[1]];

            if (!boss.active || boss.ModNPC is not PrototypeBoss prototype || prototype.Dying)
            {
                Projectile.Kill();
                return;
            }

            if (t < GoesAt)
            {
                float a = MathHelper.TwoPi * Projectile.ai[0] / PrototypeWarriorForm.CourtSwords - MathHelper.PiOver2 + 0.006f * t;
                float open = MathHelper.Clamp(t / (float)Appear, 0f, 1f);
                Projectile.velocity = Vector2.Zero;
                Projectile.Center = middle + a.ToRotationVector2() * Ring * (1.25f - 0.25f * open);
                Projectile.rotation = a + MathHelper.Pi;
                return;
            }

            if (t == GoesAt)
            {
                // Its line, through whoever is nearest to the middle of the ring now. Every machine works it
                // out from the same players; the server's answer travels with it.
                Player prey = Main.player[Player.FindClosest(middle, 1, 1)];
                Projectile.rotation = (prey.Center - Projectile.Center).ToRotation();
                Projectile.localAI[1] = Projectile.rotation;
                SoundEngine.PlaySound(SoundID.Item9 with { Pitch = 0.2f, Volume = 0.6f }, Projectile.Center);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.netUpdate = true;
                }
            }

            Projectile.rotation = Projectile.localAI[1];
            Vector2 way = Projectile.rotation.ToRotationVector2();

            if (!Flying)
            {
                Projectile.velocity = -way * 1.1f;
            }
            else
            {
                if (t == GoesAt + Mark)
                {
                    SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 0f, Volume = 0.8f }, Projectile.Center);
                }

                Projectile.velocity = way * Speed;

                if (!Main.dedServ && Main.rand.NextBool())
                {
                    Dust dust = Dust.NewDustPerfect(Projectile.Center - way * Main.rand.NextFloat(40f), PrototypeShotColors.Dust(Projectile), -way * 2f, 100, default, 1.3f);
                    dust.noGravity = true;
                }

                if (t >= GoesAt + Mark + Flight)
                {
                    Projectile.Kill();
                }
            }

            Lighting.AddLight(Projectile.Center, PrototypeShotColors.Light(Projectile) * 0.5f);
        }

        public override void SendExtraAI(System.IO.BinaryWriter writer)
        {
            writer.Write(Projectile.localAI[0]);
            writer.Write(Projectile.localAI[1]);
            writer.WriteVector2(middle);
        }

        public override void ReceiveExtraAI(System.IO.BinaryReader reader)
        {
            float age = reader.ReadSingle();
            Projectile.localAI[1] = reader.ReadSingle();
            middle = reader.ReadVector2();
            Projectile.localAI[0] = System.Math.Max(Projectile.localAI[0], age);
        }

        public override bool CanHitPlayer(Player target) => Flying;

        // The blade, from its guard to its point.
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 way = Projectile.rotation.ToRotationVector2();
            float point = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
                Projectile.Center - way * Guard, Projectile.Center + way * Point, 20f, ref point);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D blade = TextureAssets.Projectile[Type].Value;
            glowAsset ??= ModContent.Request<Texture2D>(Texture + "_Glow", AssetRequestMode.ImmediateLoad);
            Rectangle src = new Rectangle(0, Age >= GoesAt ? blade.Height / 2 : 0, blade.Width, blade.Height / 2);
            Vector2 origin = src.Size() / 2f;
            Vector2 at = Projectile.Center - Main.screenPosition;
            float seen = MathHelper.Clamp(Age / (float)Appear, 0f, 1f);
            float ready = MathHelper.Clamp((Age - GoesAt) / (float)Mark, 0f, 1f);
            Vector2 way = Projectile.rotation.ToRotationVector2();
            Color light = PrototypeShotColors.Glow(Projectile, 0);

            // The line it will take, brighter as it comes.
            if (Age >= GoesAt && !Flying)
            {
                ShotFx.Arc(Projectile.Center, Projectile.Center + way * 1000f, light, 0f, 0, 0.15f + 0.55f * ready, 1);
            }

            // Its own light behind it: a wake while it flies, a halo of itself while it hangs.
            int copies = Flying ? 6 : 2;

            for (int i = copies; i >= 1; i--)
            {
                Vector2 back = Flying ? -way * (i * 15f) : way.RotatedBy(MathHelper.PiOver2) * (i == 1 ? 3f : -3f);
                Main.EntitySpriteDraw(blade, at + back, src, light * (seen * (Flying ? 0.5f * (1f - i / 7f) : 0.35f)), Projectile.rotation, origin, 1f, SpriteEffects.None);
            }

            Color body = Color.Lerp(new Color(150, 120, 190), Color.White, 0.35f + 0.65f * ready) * (0.8f * seen);
            Main.EntitySpriteDraw(blade, at, src, body, Projectile.rotation, origin, 1f, SpriteEffects.None);
            Color hot = Color.White * (seen * (0.5f + 0.5f * ready));
            hot.A = 0;
            Main.EntitySpriteDraw(glowAsset.Value, at, src, hot, Projectile.rotation, origin, 1f, SpriteEffects.None);
            return false;
        }
    }
}
