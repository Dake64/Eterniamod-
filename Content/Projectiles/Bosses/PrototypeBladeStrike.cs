using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

using Eternia.Content.NPCs.Bosses;

namespace Eternia.Content.Projectiles.Bosses
{
    // The edge of Prototype-01's greatsword while it cuts (D-070, 2026-12-18). The sword itself is
    // drawn by the boss (PrototypeWarriorForm); this is what HURTS: for as long as a cut lasts it
    // follows the blade every tick -- from the crossguard to the point -- and hits along that line,
    // and it paints the smear of the swing behind the blade, so what you see swing is what hits.
    //   * It only hurts while the form says the cut is live (never on the wind-up or the rest).
    //   * It goes with the boss: gone if the boss is, or once it begins to die.
    // ai[0] = the boss (NPC index), ai[1] = how long the cut lasts (and in its tenths which of its blades it
    // is, for a boss that cuts with more than one: PrototypeForm.Blade), ai[2] = its colour
    // (PrototypeShotColors). The server spawns it; every client follows the same synced pose.
    // Its sprite (tools/gen_bolts.ps1) is the smear's band, bright at its edge and fading, drawn
    // pale and tinted, stretched along the blade.
    public class PrototypeBladeStrike : ModProjectile
    {
        private const int Trail = 7;

        private readonly Vector2[] hilts = new Vector2[Trail];
        private readonly Vector2[] tips = new Vector2[Trail];
        private readonly bool[] lit = new bool[Trail];

        private float width;

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
        }

        private bool Live { get; set; }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.timeLeft = System.Math.Max(2, (int)Projectile.ai[1]);
            }

            Projectile.localAI[0]++;

            NPC boss = Main.npc[(int)Projectile.ai[0]];

            if (!boss.active || boss.ModNPC is not PrototypeBoss prototype || prototype.Dying || prototype.CurrentForm == null)
            {
                Projectile.Kill();
                return;
            }

            for (int i = Trail - 1; i > 0; i--)
            {
                hilts[i] = hilts[i - 1];
                tips[i] = tips[i - 1];
                lit[i] = lit[i - 1];
            }

            int which = (int)((Projectile.ai[1] - (int)Projectile.ai[1]) * 10f + 0.5f);
            Live = prototype.CurrentForm.Blade(which, out Vector2 from, out Vector2 to, out width);
            hilts[0] = from;
            tips[0] = to;
            lit[0] = Live;

            Projectile.Center = Vector2.Lerp(from, to, 0.5f);

            if (Live)
            {
                Lighting.AddLight(to, PrototypeShotColors.Light(Projectile) * 0.8f);

                if (Main.rand.NextBool())
                {
                    Dust dust = Dust.NewDustPerfect(
                        Vector2.Lerp(from, to, Main.rand.NextFloat(0.4f, 1f)),
                        PrototypeShotColors.Dust(Projectile),
                        Main.rand.NextVector2Circular(1.5f, 1.5f), 100, default, 1.3f);
                    dust.noGravity = true;
                }
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (!Live)
            {
                return false;
            }

            float point = 0f;
            return Collision.CheckAABBvLineCollision(
                targetHitbox.TopLeft(), targetHitbox.Size(), hilts[0], tips[0], width, ref point);
        }

        // The smear: the blade's last positions filled in between, brightest at the edge and fading
        // behind it -- the arc a great sword leaves in the air.
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D band = TextureAssets.Projectile[Type].Value;
            Vector2 bandOrigin = new Vector2(0f, band.Height / 2f);

            for (int i = Trail - 2; i >= 0; i--)
            {
                if (!lit[i] || !lit[i + 1])
                {
                    continue;
                }

                // Filled in as closely as the point travels and TURNED from one tick's blade to the next, so
                // a fast cut is one round crescent and not a polygon of stripes (2026-12-25).
                Vector2 bladeA = tips[i] - hilts[i];
                Vector2 bladeB = tips[i + 1] - hilts[i + 1];
                float angleA = bladeA.ToRotation();
                float turn = MathHelper.WrapAngle(bladeB.ToRotation() - angleA);
                int fill = (int)MathHelper.Clamp(Vector2.Distance(tips[i], tips[i + 1]) / 6f, 3f, 48f);

                for (int s = 0; s < fill; s++)
                {
                    float k = s / (float)fill;
                    float age = (i + k) / (Trail - 1);
                    Vector2 a = Vector2.Lerp(hilts[i], hilts[i + 1], k);
                    float length = MathHelper.Lerp(bladeA.Length(), bladeB.Length(), k);
                    Vector2 along = (angleA + turn * k).ToRotationVector2() * length;
                    Vector2 b = a + along;

                    if (length < 2f)
                    {
                        continue;
                    }

                    // The outer half of the blade smears the most: that is where a sword moves fastest.
                    // It narrows to the point as it fades: a crescent.
                    float from = 0.3f + 0.6f * age;
                    Vector2 start = Vector2.Lerp(a, b, from);
                    Color outer = PrototypeShotColors.Glow(Projectile, 0) * (0.34f * (1f - age));
                    Main.EntitySpriteDraw(
                        band, start - Main.screenPosition, null, outer,
                        along.ToRotation(), bandOrigin, new Vector2(length * (1f - from) / band.Width, 1f), SpriteEffects.None);

                    // White-hot just behind the edge.
                    if (age < 0.22f)
                    {
                        Color hot0 = Color.White * (0.3f * (1f - age / 0.22f));
                        hot0.A = 0;
                        Main.EntitySpriteDraw(
                            band, start - Main.screenPosition, null, hot0,
                            along.ToRotation(), bandOrigin, new Vector2(length * (1f - from) / band.Width, 0.7f), SpriteEffects.None);
                    }
                }
            }

            // The cutting edge itself, white-hot while it is live: the band's bright top row.
            if (Live)
            {
                Vector2 edge = tips[0] - hilts[0];
                Color hot = Color.White * 0.55f;
                hot.A = 0;
                Main.EntitySpriteDraw(
                    band, hilts[0] - Main.screenPosition, new Rectangle(0, 0, band.Width, 2), hot,
                    edge.ToRotation(), new Vector2(0f, 1f), new Vector2(edge.Length() / band.Width, 1f), SpriteEffects.None);
            }

            return false;
        }
    }
}
