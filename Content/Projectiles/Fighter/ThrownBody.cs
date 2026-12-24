using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.NPCs;
using Eternia.Content.Particles;
using Eternia.Content.Players;

namespace Eternia.Content.Projectiles.Fighter
{
    // A FOE THROWN BY THE BLOODFEAST GAUNTLETS (D-077): the body flies, and whoever it meets takes the
    // blow; so does the body itself, once, when it meets somebody, a wall, or the end of the throw.
    //
    // ai[0]: the foe. The server moves it (GrippedNPC); every client moves it the same way meanwhile.
    public class ThrownBody : ModProjectile
    {
        private const int Flight = 34;

        private static readonly Color Blood = new Color(196, 32, 48);

        private int broken;         // ticks since it met something

        // Nothing of its own is drawn: the foe is what flies.
        public override string Texture => "ETERNIA/Content/Projectiles/Held/RuneCircle";

        private NPC Body
        {
            get
            {
                int i = (int)Projectile.ai[0];
                return i >= 0 && i < Main.maxNPCs && Main.npc[i].active ? Main.npc[i] : null;
            }
        }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Flight + 8;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            if (Body is not NPC body)
            {
                Projectile.Kill();
                return;
            }

            int age = (int)Projectile.localAI[0]++;

            if (broken == 0)
            {
                Projectile.velocity.Y += age > 8 ? 0.35f : 0f;
                GrippedNPC.Hold(body, Projectile.velocity);

                if (Main.netMode != NetmodeID.MultiplayerClient && age % 5 == 0)
                {
                    body.velocity = Projectile.velocity;
                    body.netUpdate = true;
                }

                bool wall = age > 1 && (body.collideX || (body.collideY && Projectile.velocity.Y > 0f && age > 4));

                if (wall || age >= Flight)
                {
                    Break(body);
                }

                if (!Main.dedServ && age % 2 == 0)
                {
                    ShotFx.Shards(body.Center + Main.rand.NextVector2Circular(8f, 8f), Blood, 1, 1.4f, 0.2f, 24, glowing: false);
                }
            }
            else if (++broken > 5)
            {
                Projectile.Kill();
            }

            Projectile.Center = body.Center;
        }

        private void Break(NPC body)
        {
            broken = 1;
            Vector2 from = Projectile.velocity;
            Projectile.velocity = new Vector2(-from.X * 0.25f, -3f);

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                body.velocity = Projectile.velocity;
                body.netUpdate = true;
            }

            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Volume = 0.7f }, body.Center);
            ParticleBursts.Ring(body.Center, Blood, 6f, 40f, 14, 2);
            ShotFx.Shards(body.Center, Blood, 12, 4.4f, 0.24f, 32, glowing: false);
            ShotFx.Punch(body.Center, 3f, 8);
        }

        public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[0] && broken == 0 ? false : null;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (Body is not NPC body)
            {
                return false;
            }

            Rectangle around = body.Hitbox;
            around.Inflate(10, 10);
            return around.Intersects(targetHitbox);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.HitDirectionOverride = Projectile.velocity.X >= 0f == (broken == 0) ? 1 : -1;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Main.player[Projectile.owner].GetModPlayer<FistMovePlayer>().Land(Projectile, target, hit, damageDone, 1f);

            if (broken == 0 && Body is NPC body)
            {
                Break(body);
            }
        }

        public override bool PreDraw(ref Color lightColor) => false;
    }
}
