using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Players;

namespace Eternia.Content.Projectiles.Summoner
{
    // THE ECHO of an ascended summon's hit (D-052; AdvancedSummonerPlayer.Echo): a spectral copy that
    // leaps from the foe struck to the foe in ai[0] -- another one nearby, or the same one when it
    // stands alone -- and strikes it for what it carries (Projectile.damage: 30% of the hit).
    // ai[1] carries flags: NovaFlag makes it THE LAST LIGHT instead (from the Moon Lord): the burst
    // every summon throws at the nearest foe as the Ascension ends, bigger, a full hit of that summon;
    // RippleFlag (Rippling Echo) lets it leap once more when it kills.
    //
    // It never touches anything by itself (friendly is off): the owner's client strikes once it
    // arrives (SimpleStrikeNPC syncs), so the strike comes through defense like any hit and never
    // comes back to AdvancedSummonerPlayer as a summon's hit -- no echo of an echo. A kill is told
    // to the owner (OnEchoKill: ETERNAL HOST, Rippling Echo). Its wisp comes from tools/gen_bolts.ps1.
    public class AscensionEcho : ModProjectile
    {
        public const int NovaFlag = 1;
        public const int RippleFlag = 2;

        private const int Life = 45;

        private int Flags => (int)Projectile.ai[1];

        private bool Nova => (Flags & NovaFlag) != 0;

        private bool Ripple => (Flags & RippleFlag) != 0;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 6);
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Life;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            int index = (int)Projectile.ai[0];
            NPC target = index >= 0 && index < Main.maxNPCs ? Main.npc[index] : null;

            if (target == null || !target.active || target.life <= 0)
            {
                Projectile.Kill();
                return;
            }

            // A short kick out of the foe struck, then it bends hard onto its target.
            float speed = Nova ? 15f : 18f;
            Vector2 toward = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * speed;
            float bend = Projectile.timeLeft > Life - 6 ? 0.08f : 0.3f;

            Projectile.velocity = Vector2.Lerp(Projectile.velocity, toward, bend);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            ProjectileFx.Animate(Projectile, 4);
            Lighting.AddLight(Projectile.Center, AdvancedSummonerPlayer.AscensionColor.ToVector3() * (Nova ? 0.7f : 0.4f));

            bool arrived = Projectile.Hitbox.Intersects(target.Hitbox) && Projectile.timeLeft < Life - 4;

            if (arrived || Projectile.timeLeft <= 2)
            {
                Strike(target);
            }
        }

        private void Strike(NPC target)
        {
            if (Projectile.owner == Main.myPlayer && !target.dontTakeDamage && target.CanBeChasedBy())
            {
                int direction = target.Center.X < Projectile.Center.X ? -1 : 1;
                target.SimpleStrikeNPC(Projectile.damage, direction, false, 0f, DamageClass.Summon);

                if (target.life <= 0)
                {
                    Main.player[Projectile.owner].GetModPlayer<AdvancedSummonerPlayer>().OnEchoKill(target, Projectile.damage, Ripple);
                }
            }

            if (!Main.dedServ)
            {
                Color color = AdvancedSummonerPlayer.AscensionColor;

                if (Nova)
                {
                    ParticleBursts.Flash(target.Center, color, 1, 3, 12);
                    ParticleBursts.Ring(target.Center, color, 6f, 46f, 18, 2);
                    ParticleBursts.Sparks(target.Center, color, 10, 5f, 20);
                }
                else
                {
                    ParticleBursts.Sparks(target.Center, color, 4, 3f, 16);
                }
            }

            Projectile.Kill();
        }

        public override Color? GetAlpha(Color lightColor) => new Color(225, 190, 255, 160);

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0.5f, grow: Nova ? 1.8f : 1f);
            return false;
        }
    }
}
