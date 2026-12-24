using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Items;
using Eternia.Content.Particles;
using Eternia.Content.Players;

namespace Eternia.Content.Projectiles
{
    public class FighterPunchProjectile : ModProjectile
    {
        // =================================================
        // SPAWN POSITION
        // =================================================

        private Vector2 startPosition;

        // What threw this punch, kept in ai[1] (synced with the spawn): the hand, or an echo a
        // fist throws by itself -- a jab back at the target (Padded Fists), a shadow punch on
        // to the next enemy (Nightfall). A fist reads it so an echo never throws another echo.
        public const float KindHand = 0f;
        public const float KindJab = 1f;
        public const float KindShadow = 2f;

        public float Kind => Projectile.ai[1];

        // The distance bands, in pixels (16 px = one tile). Point-blank used to be 60 px -- under
        // four tiles, which in play meant the full damage only landed with the enemy on top of
        // you. Owner, 2026-09-16: "el a bocajarro a 10 bloques aproximado y ya cambias los demas
        // en base a eso": ten tiles, then twenty, then thirty-five, then the end of reach.
        public const float PointBlankRange = 160f;
        public const float CloseRange = 320f;
        public const float MidRange = 560f;

        // The fist that threw this punch, read once at spawn: its own sprite (or none) and the
        // dust it trails. Held in the projectile so a weapon swap mid-flight cannot repaint it.
        private Asset<Texture2D> fistTexture;
        private int fistDust = DustID.Smoke;
        private bool lookedAtFist;

        // ...and the fist itself, for its look: the colour of its swoosh and how it lands
        // (PunchLook, D-065). Null for a punch thrown without a fist in hand.
        private IFistWeapon lookFist;

        // The gate this punch was thrown from (0 = none), read once with the fist: it grows the
        // punch, speeds it, colours its trail and, from the third gate, rocks the camera on a
        // hit. Owner, 2026-09-17: "no siento que sea un verdadero powerup" -- the fist itself
        // has to show it.
        private int gate;

        // =================================================
        // SET DEFAULTS
        // =================================================

        // The punch leaves afterimages (2026-09-17, owner: "mejorar los sprites y las
        // animaciones"): it used to spin like a thrown plate; now it flies knuckles first,
        // thrusts (a quarter bigger for its first six ticks) and trails four fading copies of
        // itself, like the Gancho -- a punch, not a coin.
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;

            Projectile.friendly = true;

            Projectile.DamageType =
                DamageClass.Melee;

            Projectile.penetrate = 1;

            Projectile.timeLeft = 60;

            Projectile.tileCollide = false;

            Projectile.ignoreWater = true;

            // Each punch hits an enemy once, on its own clock: a jab or a shadow punch thrown
            // right after a hit would otherwise bounce off vanilla's 10-frame owner immunity.
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        // =================================================
        // ON SPAWN
        // =================================================

        public override void OnSpawn(
            Terraria.DataStructures.IEntitySource source)
        {
            startPosition =
                Projectile.Center;

            LookAtFist();
        }

        // OnSpawn only runs where the punch was thrown; a remote client builds the projectile
        // from a sync and never gets it, so AI looks once too (the owner's held item is synced).
        private void LookAtFist()
        {
            if (lookedAtFist)
            {
                return;
            }

            lookedAtFist = true;

            Player owner = Main.player[Projectile.owner];

            if (owner.HeldItem?.ModItem is IFistWeapon fist)
            {
                fistDust = fist.PunchDust;
                lookFist = fist;

                string path = fist.PunchTexture;

                if (!string.IsNullOrEmpty(path) && ModContent.HasAsset(path))
                {
                    fistTexture = ModContent.Request<Texture2D>(path);
                }

                // The fist's signature may shape the punch itself (the Iron Knuckles pierce).
                fist.ConfigurePunch(Projectile);
            }

            // Thrown inside the gates: bigger and faster, one step per gate (FighterGates).
            var gates = owner.GetModPlayer<FighterSkillPlayer>();

            if (gates.GateOpen)
            {
                gate = gates.GateTier;

                float grow = 1f + Progression.FighterGates.PunchScalePerGate * gate;

                Vector2 center = Projectile.Center;
                Projectile.scale *= grow;
                Projectile.width = (int)(Projectile.width * grow);
                Projectile.height = (int)(Projectile.height * grow);
                Projectile.Center = center;

                Projectile.velocity *= 1f + Progression.FighterGates.PunchSpeedPerGate * gate;
            }
        }

        // Draw the fist that threw the punch, spinning like the shared one did; a fist without
        // its own sprite (a future weapon, a modded one) keeps the default draw.
        public override bool PreDraw(ref Color lightColor)
        {
            // The swoosh behind the fist, its knuckles' colour (PunchLook, D-065); a shadow
            // punch's is dusk. (Ribbon draws nothing on a server.)
            Color swoosh = Kind == KindShadow ? new Color(90, 70, 140) : PunchLook.Swoosh(lookFist);
            ShotFx.Ribbon(Projectile, swoosh, swoosh * 0.15f, 2, 0.55f, 70f);

            if (fistTexture == null || Main.dedServ)
            {
                return true;
            }

            lookFist?.PaintPunch(Projectile);

            Texture2D texture = fistTexture.Value;
            Vector2 origin = texture.Size() * 0.5f;

            // A shadow punch is the fist's shadow: dark, violet, half there. A jab is the hand.
            Color color = lightColor;

            if (Kind == KindShadow)
            {
                color = new Color(lightColor.R / 3, lightColor.G / 4, lightColor.B / 2, 160);
            }

            // The thrust: a quarter bigger as it leaves the hand, settling over six ticks.
            int age = 60 - Projectile.timeLeft;
            float thrust = 1f + 0.25f * MathHelper.Clamp(1f - age / 6f, 0f, 1f);

            // The afterimages: four fading copies along the path, the newest nearly the fist.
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
                    color * (0.3f * fade),
                    Projectile.rotation,
                    origin,
                    Projectile.scale * (0.85f + 0.15f * fade),
                    SpriteEffects.None,
                    0);
            }

            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                null,
                color,
                Projectile.rotation,
                origin,
                Projectile.scale * thrust,
                SpriteEffects.None,
                0);

            return false;
        }

        // =================================================
        // AI
        // =================================================

        public override void AI()
        {
            LookAtFist();

            // =============================================
            // ROTATION: knuckles first, along the flight (it used to spin)
            // =============================================

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            // =============================================
            // DUST
            // =============================================

            if (Main.rand.NextBool(3))
            {
                Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    fistDust
                );
            }

            // Inside the gates the punch trails the gate's colour, thicker per gate.
            if (gate > 0)
            {
                Color color = Progression.FighterGates.ColorOf(gate);

                for (int i = 0; i < (gate + 1) / 2; i++)
                {
                    Dust d = Dust.NewDustPerfect(
                        Projectile.Center + Main.rand.NextVector2Circular(Projectile.width * 0.4f, Projectile.height * 0.4f),
                        DustID.GoldFlame,
                        -Projectile.velocity * 0.15f,
                        0,
                        color,
                        1f + 0.15f * gate);

                    d.noGravity = true;
                }
            }
        }

        // =================================================
        // MODIFY HIT NPC
        // =================================================

        public override void ModifyHitNPC(
            NPC target,
            ref NPC.HitModifiers modifiers)
        {
            Player player =
                Main.player[Projectile.owner];

            var fighterPlayer =
                player.GetModPlayer<FighterPlayer>();

            // The distance mechanic is a Warrior-wide fist-weapon trait (works
            // pre-hardmode too). The Combo damage multiplier inside is 1 until you are
            // a promoted Peleador, so this stays a pure counter before then.
            if (!fighterPlayer.IsActiveWarrior())
            {
                return;
            }

            // =============================================
            // DISTANCE
            // =============================================

            float distance =
                Vector2.Distance(
                    startPosition,
                    Projectile.Center
                );

            // =============================================
            // DAMAGE MULTIPLIER
            // =============================================

            // The Peleador does full damage close in, and much less at the end of the punch's
            // reach -- rewarding staying near. (Close-range bonuses above 100% come from passives.)
            float multiplier;

            if (distance <= PointBlankRange)   // point-blank: ten tiles
            {
                multiplier = 1f;
            }
            else if (distance <= CloseRange)   // close: twenty
            {
                multiplier = 0.8f;
            }
            else if (distance <= MidRange)     // mid: thirty-five
            {
                multiplier = 0.65f;
            }
            else                         // end of reach
            {
                multiplier = 0.5f;
            }

            // (The Combo's own damage -- Combo Instinct, Limit Breaker -- is a melee STAT now
            // (FighterPlayer.PostUpdateEquips), so it is already in this punch's damage and shows
            // on the weapon. It is not multiplied in again here.)

            modifiers.SourceDamage *=
                multiplier;

            // =============================================
            // WEAPON SIGNATURE (heat, pull, crit...)
            // =============================================

            if (player.HeldItem?.ModItem is IFistWeapon fist)
            {
                fist.ModifyPunchHit(player, target, Projectile, ref modifiers);
            }
        }

        // =================================================
        // ON HIT NPC
        // =================================================

        public override void OnHitNPC(
            NPC target,
            NPC.HitInfo hit,
            int damageDone)
        {
            Player player =
                Main.player[Projectile.owner];

            var fighterPlayer =
                player.GetModPlayer<FighterPlayer>();

            // Any Warrior with a fist weapon builds the Combo counter.
            if (!fighterPlayer.IsActiveWarrior())
            {
                return;
            }

            // =============================================
            // ADD COMBO (crit / point-blank build extra via passives)
            // =============================================

            bool pointBlank =
                Vector2.Distance(startPosition, Projectile.Center) <= PointBlankRange;

            fighterPlayer.AddCombo(
                fighterPlayer.ComboGainForHit(hit.Crit, pointBlank, target));

            // Inside a gate the punch does more: it pulses (Gate of Pulse) and heals (Gate of Blood).
            fighterPlayer.OnPunchLanded(target, hit, damageDone);

            // =============================================
            // WEAPON SIGNATURE (debuffs, jabs, bursts, icicles, the feast...)
            // =============================================

            // The signature belongs to the weapon, not the punch. It never touches the
            // Combo -- weapons evolve in damage/speed/signature, the subclass powers the
            // Combo. Works pre-hardmode too (it is a weapon trait, not a subclass one).
            // The punch goes along so a fist can tell a hand punch from an echo.
            if (player.HeldItem?.ModItem is IFistWeapon fist)
            {
                fist.OnPunchHit(player, target, Projectile, hit);
            }

            // =============================================
            // HIT EFFECTS
            // =============================================

            // Each fist lands its own way (PunchLook, D-065): until 2026-12-13 every one of them
            // threw the same spray of torch dust. Inside the gates the gate's colour bursts on
            // top, more per gate.
            PunchLook.Impact(lookFist, Projectile.Center, Projectile.velocity);

            if (gate > 0)
            {
                ParticleBursts.Sparks(Projectile.Center, Progression.FighterGates.ColorOf(gate), 4 * gate, 3f, 16);
            }

            // From the third gate every hit lands heavy: a thud and the camera rocks -- on the
            // owner's screen, where the hit is decided.
            if (gate >= Progression.FighterGates.PunchShakeFromGate && Projectile.owner == Main.myPlayer && !Main.dedServ)
            {
                Terraria.Audio.SoundEngine.PlaySound(
                    SoundID.DD2_MonkStaffGroundImpact with { Volume = 0.3f + 0.1f * gate, Pitch = -0.2f },
                    target.Center);

                Main.instance.CameraModifiers.Add(
                    new Terraria.Graphics.CameraModifiers.PunchCameraModifier(
                        target.Center,
                        Projectile.velocity.SafeNormalize(Vector2.UnitX),
                        1f + 0.5f * gate,
                        8f,
                        6,
                        800f,
                        "EterniaPunch"));
            }
        }
    }
}
