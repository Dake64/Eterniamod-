using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Guardian;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Summoner.WhipMoves;

namespace Eternia.Content.Projectiles.Summoner
{
    // A BARB of the Thorn Lash's right-click volley (D-069, 2026-12-16): where the slower lash
    // cracks, five thorns tear off its tip in a fan. Each hits for a share of the lash
    // (ThornWhipProjectile.BarbShare), poisons and tags what it hits for the pack, like the lash.
    // They arc down as they fly; the ones that meet no foe take root on the floor under them. ai[0] is its place in the fan: the first one
    // carries the volley's sound, so it plays once, on every client.
    public class ThornLashBarb : ModProjectile
    {
        private static Asset<Texture2D> glow;

        private static readonly Color Vine = new Color(150, 200, 70);

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.SummonMeleeSpeed;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 50;
            Projectile.tileCollide = true;
        }

        public override void Unload() => glow = null;

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;

                if (Projectile.ai[0] == 0f && !Main.dedServ)
                {
                    SoundEngine.PlaySound(SoundID.Item153 with { Pitch = -0.3f, Volume = 0.8f }, Projectile.Center);
                    SoundEngine.PlaySound(SoundID.Grass with { Pitch = 0.2f, Volume = 0.7f }, Projectile.Center);
                }
            }

            Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.25f, 12f);
            Projectile.rotation = Projectile.velocity.ToRotation();

            if (!Main.dedServ && Main.rand.NextBool(3))
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center, -Projectile.velocity * 0.1f, Vine, 14));
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Poisoned, 180);
            Main.player[Projectile.owner].MinionAttackTargetNPC = target.whoAmI;
        }

        // It hit no foe: it takes root where it fell (D-077, 2026-12-25; WhipMoves.ThornCaltrop).
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.owner == Main.myPlayer && StaffSpell.Count<ThornCaltrop>(Main.player[Projectile.owner]) < ThornLash.Caltrops)
            {
                Vector2 at = Projectile.Center;

                if (ShieldGround.Floor(at.X, at.Y, 2, 14) is float floor)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), new Vector2(at.X, floor - 8f), Vector2.Zero, ModContent.ProjectileType<ThornCaltrop>(),
                        Projectile.damage, 1f, Projectile.owner, 0f, MathHelper.Clamp(oldVelocity.X * 0.2f, -1f, 1f));
                }
            }

            return true;
        }

        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
            {
                ShotFx.Shards(Projectile.Center, Vine, 3, 1.5f, 0.15f, 20, glowing: false);
            }
        }

        // The barb along its flight, lit by the world; its bead of venom at full strength.
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 origin = texture.Size() / 2f;
            Vector2 at = Projectile.Center - Main.screenPosition;
            Main.EntitySpriteDraw(texture, at, null, lightColor, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);

            glow ??= ModContent.Request<Texture2D>(Texture + "_Glow");
            Main.EntitySpriteDraw(glow.Value, at, null, Color.White, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}
