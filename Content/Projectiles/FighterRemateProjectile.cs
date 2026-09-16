using Eternia.Content.Items.Weapons.Fighter;
using Eternia.Content.Players;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Projectiles
{
    // THE GANCHO: the Peleador's Remate, thrown (FighterSkillPlayer). A huge fist that flies
    // toward the cursor as far as the reach and hits the FIRST enemy it meets for the Combo's
    // worth, launching it into the air; what stands next to the impact takes half.
    //
    // It used to be a shockwave around the player -- the same verb as the Swordsman's Crimson
    // Execution (owner, 2026-09-16: "eso no seria similar al espadachin"). The Swordsman clears a
    // zone of what bleeds; the Peleador picks one and lifts it off the ground. Direction is the
    // player's choice, so a Remate can be aimed past a crowd at the one that matters.
    //
    //   ai[0] = the Combo spent (the refund if the fist finds nothing, and the text)
    //   ai[1] = 1 when Knockout dazes what it launches
    //   ai[2] = the reach in pixels: the fist flies exactly that far, then it is gone
    //   damage / knockBack = set by the thrower (30 + 10 x Combo, x the set; a launcher's 12)
    //
    // A projectile rather than a strike from the player so it syncs like any other punch.
    public class FighterRemateProjectile : ModProjectile
    {
        public const float Speed = 24f;

        // Half the fist's width, for "is anything in the path" (FighterSkillPlayer).
        public const float HalfWidth = 24f;

        // The splash around the impact: four tiles, half the damage, the launched foe excepted.
        public const int SplashRadius = 64;

        private bool landed;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 48;
            Projectile.height = 48;

            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;

            // The first enemy it meets, once.
            Projectile.penetrate = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;

            // Trimmed to the reach on the first tick (ai[2]), on every client alike.
            Projectile.timeLeft = 60;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;

                float reach = System.Math.Max(Speed, Projectile.ai[2]);
                Projectile.timeLeft = (int)System.Math.Ceiling(reach / Speed);
            }

            // The fist leads with its knuckles along the flight (the sprite points up).
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            Lighting.AddLight(Projectile.Center, 1f, 0.7f, 0.2f);

            if (Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GoldFlame);
                d.noGravity = true;
                d.velocity = -Projectile.velocity * 0.15f;
            }
        }

        // Afterimages behind the fist, then the fist: a heavy thing moving fast.
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 origin = texture.Size() * 0.5f;

            for (int i = Projectile.oldPos.Length - 1; i > 0; i--)
            {
                if (Projectile.oldPos[i] == Vector2.Zero)
                {
                    continue;
                }

                float fade = (Projectile.oldPos.Length - i) / (float)Projectile.oldPos.Length;

                Main.EntitySpriteDraw(
                    texture,
                    Projectile.oldPos[i] + Projectile.Size * 0.5f - Main.screenPosition,
                    null,
                    new Color(255, 170, 60) * (0.35f * fade),
                    Projectile.rotation,
                    origin,
                    Projectile.scale * (0.8f + 0.2f * fade),
                    SpriteEffects.None,
                    0);
            }

            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                null,
                Color.White,
                Projectile.rotation,
                origin,
                Projectile.scale,
                SpriteEffects.None,
                0);

            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            landed = true;

            Player owner = Main.player[Projectile.owner];

            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            CombatText.NewText(target.Hitbox, Color.Orange, "FINISHER!");

            for (int i = 0; i < 24; i++)
            {
                Dust d = Dust.NewDustDirect(target.position, target.width, target.height, DustID.GoldFlame);
                d.noGravity = true;
                d.velocity = new Vector2(Main.rand.NextFloat(-3f, 3f), Main.rand.NextFloat(-6f, -1f));
            }

            // Knockout (deep Combo node): what is not a boss reels for two seconds.
            if (Projectile.ai[1] > 0f && !target.boss && !NPCID.Sets.ShouldBeCountedAsBoss[target.type])
            {
                FistEffects.Inflict(target, BuffID.Confused, 120);
            }

            // The splash: half the blow to whatever stands beside the impact, not the launched
            // foe again (FistBurst skips the index carried in localAI[1]).
            if (owner.whoAmI == Main.myPlayer)
            {
                int index = Projectile.NewProjectile(
                    Projectile.GetSource_FromThis(),
                    target.Center,
                    Vector2.Zero,
                    ModContent.ProjectileType<FistBurst>(),
                    System.Math.Max(1, Projectile.damage / 2),
                    4f,
                    owner.whoAmI,
                    SplashRadius,
                    0f,
                    DustID.GoldFlame);

                if (index >= 0 && index < Main.maxProjectiles)
                {
                    Main.projectile[index].localAI[1] = target.whoAmI + 1;
                }
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return true;
        }

        // A gancho that finds nothing gives half the Combo back: the chain was spent on air, and
        // a mistimed press should sting, not erase you.
        public override void OnKill(int timeLeft)
        {
            if (landed || Main.myPlayer != Projectile.owner)
            {
                return;
            }

            int spent = (int)Projectile.ai[0];

            if (spent > 0)
            {
                Main.player[Projectile.owner].GetModPlayer<FighterPlayer>().AddCombo(spent / 2);
            }

            for (int i = 0; i < 8; i++)
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke);
            }
        }
    }
}
