using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Boss;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Warrior
{
    // A SHOT SENT BACK (D-077): the foe's own shot, turned by the Soulforged Sabre and flying at the
    // cursor in soul light. The swordsman's client decides it was turned; this projectile carries the
    // news, and the side the old shot belongs to (the server, or the single player's game) takes the
    // old one away on its first tick.
    //
    // ai[0]: the turned shot's type (its picture). ai[1]: its identity. ai[2]: its owner.
    public class ReturnedShot : ModProjectile
    {
        private static readonly Color Soul = new Color(180, 115, 255);
        private static readonly Color Edge = new Color(240, 222, 255);

        public override string Texture => "ETERNIA/Content/Projectiles/Held/RuneCircle";

        // What the blade can turn: a small shot in flight. Not a beam, a blast or a hazard that stands
        // still: those are not hit with a sword.
        public static bool CanTurn(Projectile shot) =>
            shot.active && shot.hostile && !shot.friendly && shot.damage > 0 &&
            shot.width <= SoulforgedSabre.TurnSize && shot.height <= SoulforgedSabre.TurnSize && shot.velocity.LengthSquared() > 4f;

        public static void Send(Player player, Projectile move, Projectile shot)
        {
            float speed = MathHelper.Clamp(shot.velocity.Length() * (1 + shot.extraUpdates) * 1.4f, 12f, 22f);
            Vector2 way = (Main.MouseWorld - shot.Center).SafeNormalize(new Vector2(player.direction, 0f));

            Projectile.NewProjectile(move.GetSource_FromThis(), shot.Center, way * speed, ModContent.ProjectileType<ReturnedShot>(),
                Math.Max(1, (int)(move.damage * SoulforgedSabre.ReturnShare + 0.5f)), 4f, player.whoAmI, shot.type, shot.identity, shot.owner);

            // gone here at once, so it is not turned twice nor hits its turner while the news travels
            shot.active = false;
        }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 150;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ == 0f)
            {
                TakeAway((int)Projectile.ai[0], (int)Projectile.ai[1], (int)Projectile.ai[2]);

                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(SoundID.Item150 with { Pitch = 0.2f, Volume = 0.8f }, Projectile.Center);
                    ShotFx.Twinkle(Projectile.Center, Edge, 6, 14);
                    ShotFx.Cone(Projectile.Center, Projectile.velocity, Soul, 8, 5f, 0.6f, 16);
                    ShotFx.Punch(Projectile.Center, 1.5f, 6);
                }
            }

            Projectile.rotation = Projectile.velocity.ToRotation();
            Lighting.AddLight(Projectile.Center, Soul.ToVector3() * 0.5f);
        }

        // The old shot leaves the game of whoever keeps it.
        public static void TakeAway(int type, int identity, int owner)
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile old = Main.projectile[i];

                if (old.active && old.hostile && old.identity == identity && old.owner == owner && old.type == type)
                {
                    if (old.owner == Main.myPlayer)
                    {
                        old.Kill();         // the server's own: it tells everyone
                    }
                    else
                    {
                        old.active = false;
                    }

                    return;
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => ShotFx.Crackle(target.Center, Soul, 4, 26f);

        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
            {
                ParticleBursts.Sparks(Projectile.Center, Soul, 8, 3f, 18);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            int type = Math.Clamp((int)Projectile.ai[0], 0, TextureAssets.Projectile.Length - 1);
            ShotFx.Ribbon(Projectile, Edge, Soul, 4, 0.9f);
            Main.instance.LoadProjectile(type);
            Texture2D texture = TextureAssets.Projectile[type].Value;
            Rectangle frame = texture.Frame(1, Math.Max(1, Main.projFrames[type]), 0, 0);
            Vector2 at = Projectile.Center - Main.screenPosition;
            Main.EntitySpriteDraw(texture, at, frame, new Color(210, 170, 255), Projectile.rotation + MathHelper.PiOver2, frame.Size() / 2f, 1f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture, at, frame, new Color(Soul.R, Soul.G, Soul.B, 0), Projectile.rotation + MathHelper.PiOver2, frame.Size() / 2f, 1.15f, SpriteEffects.None, 0);
            return false;
        }
    }
}
