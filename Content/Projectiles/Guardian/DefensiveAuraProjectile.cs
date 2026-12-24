using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.DamageClasses;
using Eternia.Content.Items;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles.Guardian
{
    // The Defensive Aura every shield projects while its owner holds the shield up
    // (left-click channel). It is a controller/visual: it sticks to the owner, waits
    // ~0.5s to spin up, then pulses damage to every enemy inside a small radius and
    // applies the shield's personality effect. It vanishes the instant the shield is
    // lowered.
    //
    // DamageClass.Generic so ANY class can wield a shield. A Warrior's aura is shaped by the
    // Defense branch and the shield accessories; the Guardian (Escudero) gets the most out of
    // it: GuardianPlayer scales the aura's damage with defense, every pulse that lands builds
    // GUARD, and the BASTION doubles the aura's reach and pace.
    //
    // THE RING (2026-09-17): the aura used to be a few motes of dust on its edge -- the
    // Guardian's weapon was invisible. Now it is DRAWN: a ring of the shield's colour at the
    // aura's edge, dim while it arms and lit once armed, that FLASHES and throws a second
    // ring outward on every pulse; planted (the Bastion) it is gold, thicker, and carries an
    // inner ring. It is drawn from MagicPixel segments, so it is crisp at every radius and
    // needs no texture -- the reused placeholder texture is never painted.
    public class DefensiveAuraProjectile : ModProjectile
    {
        // Never actually drawn (the ring is segments and dust); reuse an existing texture so
        // the content loader is happy.
        public override string Texture =>
            "ETERNIA/Content/Projectiles/Warrior/Slashes/Clean";

        private const int WarmupTicks = 30; // ~0.5s before the aura deals damage

        // How long the flash of a pulse lasts, in ticks.
        private const int FlashTicks = 8;

        // ai[0] = lifetime tick counter (spin-up). localAI[0] = pulse timer.
        // localAI[1] = ticks since the last pulse LANDED (the flash), FlashTicks when it did.
        //
        // ON EVERY SCREEN (0.4, MP sync): the ring's radius comes from the owner's tree and
        // accessories, which no other client knows (their copy drew it small), and the flash
        // from a landed pulse, which only the owner resolves (their copy never flashed). So the
        // owner writes its share of the radius into ai[1] and counts landed pulses in ai[2], both synced
        // (netUpdate), and every other client draws from those: localAI[2] remembers the last
        // count seen, and a new one is a flash and the tick, exactly as on the owner's screen.
        private const float RadiusSyncSlack = 8f;
        public override void SetDefaults()
        {
            Projectile.width = 88;
            Projectile.height = 88;
            Projectile.friendly = false;   // damage is dealt manually per pulse
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 6;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.netImportant = true;
            Projectile.aiStyle = -1;
        }

        // The aura never collides on its own; all damage is manual per pulse.
        public override bool? CanDamage() => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];

            // If the owner stopped channelling a shield, the aura disappears at once.
            if (owner == null || !owner.active || owner.dead ||
                !owner.channel || owner.noItems || owner.CCed ||
                owner.HeldItem?.ModItem is not IShieldWeapon shield)
            {
                Projectile.Kill();
                return;
            }

            // Keep the shield "in use" so the channel does not drop between use cycles,
            // and stick the aura to the wielder.
            // (A shield that draws itself in the hand -- IHeldWeapon, D-069 -- keeps that slot for its
            // held look; the aura is drawn with the other projectiles then.)
            if (owner.HeldItem?.ModItem is not IHeldWeapon)
            {
                owner.heldProj = Projectile.whoAmI;
            }
            owner.itemTime = 2;
            owner.itemAnimation = 2;

            var guardian = owner.GetModPlayer<GuardianPlayer>();

            // The owner's share of the reach (tree, accessories, the Bastion) is synced; the
            // shield's own signature (the tide, the night) reads the world clock, the same on
            // every client, so each multiplies it in on its own.
            float radius = SyncedRadius(shield.AuraRadius * guardian.AuraRadiusMultiplier()) * shield.AuraRadiusMult(owner);

            Projectile.width = Projectile.height = (int)(radius * 2f);
            Projectile.Center = owner.Center;
            Projectile.timeLeft = 6;
            Projectile.ai[0]++;

            if (Projectile.localAI[1] > 0f)
            {
                Projectile.localAI[1]--;
            }

            bool warmedUp = Projectile.ai[0] >= WarmupTicks;

            // Armed: a chime, once.
            if (Projectile.ai[0] == WarmupTicks)
            {
                SoundEngine.PlaySound(SoundID.DD2_DefenseTowerSpawn with { Volume = 0.45f, Pitch = 0.1f }, owner.position);
            }

            DrawRing(shield.AuraColor, radius, warmedUp);

            // Someone else's aura: the flash and the tick when the owner's count moves.
            if (Projectile.owner != Main.myPlayer && Projectile.ai[2] != Projectile.localAI[2])
            {
                Projectile.localAI[2] = Projectile.ai[2];
                Projectile.localAI[1] = FlashTicks;
                Projectiles.Held.HeldWeapon.Brace(owner);

                SoundEngine.PlaySound(
                    SoundID.DD2_WitherBeastAuraPulse with { Volume = 0.3f, Pitch = guardian.IsActiveGuardian() ? 0.2f : 0f },
                    owner.position);
            }

            if (!warmedUp)
            {
                return;
            }

            // Pulse on the shield's interval (the Guardian's Defense tree can speed it).
            int interval = Math.Max(
                6,
                (int)(shield.AuraPulseInterval * guardian.AuraPulseMultiplier()));

            Projectile.localAI[0]++;
            if (Projectile.localAI[0] < interval)
            {
                return;
            }
            Projectile.localAI[0] = 0f;

            Pulse(owner, shield, guardian, radius);
        }

        private void Pulse(
            Player owner,
            IShieldWeapon shield,
            GuardianPlayer guardian,
            float radius)
        {
            // Only the owner runs damage and effects (avoids double-hits/heals in MP).
            if (Projectile.owner != Main.myPlayer)
            {
                return;
            }

            // Per-pulse effects: the shield's own (Holy ally regen) + Guardian passives
            // (Last Bastion sustain).
            shield.OnAuraPulse(owner);
            guardian.ApplyGuardianAuraPulse(owner);

            // The weapon's own number RIGHT NOW (the ShieldDamage stat applied: tree, accessories,
            // sets, the Guardian's quarter and its Defense scaling, Temper's defense included),
            // then the shield's own multiplier for this pulse (Resonance, the night, the tide's
            // crest). Read live rather than from Projectile.damage, which was fixed when the
            // shield came up.
            int damage = Math.Max(1, (int)(owner.GetWeaponDamage(owner.HeldItem) * shield.PulseDamageMult(owner)));
            int landed = 0;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly ||
                    npc.dontTakeDamage || npc.immortal)
                {
                    continue;
                }

                // Circle test against the enemy's edge.
                if (Vector2.Distance(owner.Center, npc.Center)
                    > radius + npc.width * 0.5f)
                {
                    continue;
                }

                int hitDir = Math.Sign(npc.Center.X - owner.Center.X);
                if (hitDir == 0)
                {
                    hitDir = owner.direction;
                }

                npc.SimpleStrikeNPC(
                    damage,
                    hitDir,
                    false,
                    Projectile.knockBack,
                    ModContent.GetInstance<ShieldDamage>(),
                    true,
                    0f,
                    false);

                shield.OnAuraHit(owner, npc);
                landed++;
            }

            if (landed > 0)
            {
                owner.GetModPlayer<ShieldPlayer>().PulsesLanded++;
            }

            // The signatures that count pulses (Splinters, Temper, Eruption, Resonance, Radiance)
            // hear every pulse, landed or not, with the count.
            shield.OnAuraPulseResolved(owner, landed);

            if (landed <= 0)
            {
                return;
            }

            // A pulse that landed: the ring flashes, a tick is heard, and Guard builds -- and
            // the count moves, so every other screen flashes too.
            Projectile.localAI[1] = FlashTicks;
            Projectile.ai[2]++;
            Projectile.netUpdate = true;
            Projectiles.Held.HeldWeapon.Brace(owner);

            SoundEngine.PlaySound(
                SoundID.DD2_WitherBeastAuraPulse with { Volume = 0.3f, Pitch = guardian.IsActiveGuardian() ? 0.2f : 0f },
                owner.position);

            guardian.OnAuraPulseLanded(landed);
        }

        // Motes of tinted dust on the aura's edge, a few per frame; more once it is armed.
        private void DrawRing(Color color, float radius, bool warmedUp)
        {
            int points = warmedUp ? 10 : 6;

            for (int i = 0; i < points; i++)
            {
                if (!Main.rand.NextBool(warmedUp ? 2 : 3))
                {
                    continue;
                }

                float angle = MathHelper.TwoPi * i / points
                    + Projectile.ai[0] * 0.05f;

                Vector2 pos = Projectile.Center
                    + angle.ToRotationVector2() * radius;

                Dust dust = Dust.NewDustPerfect(
                    pos,
                    DustID.GemDiamond,
                    Vector2.Zero,
                    120,
                    color,
                    warmedUp ? 1.1f : 0.8f);

                dust.noGravity = true;
                dust.noLight = false;
            }

            Lighting.AddLight(Projectile.Center, color.ToVector3() * 0.2f);
        }

        // THE RING, drawn: the aura's edge as a circle of segments, and the pulse as a flash
        // and a second ring thrown outward. Planted, it is gold and thicker, with an inner
        // ring. The placeholder texture is never painted.
        public override bool PreDraw(ref Color lightColor)
        {
            Player owner = Main.player[Projectile.owner];

            if (owner == null || !owner.active || owner.HeldItem?.ModItem is not IShieldWeapon shield)
            {
                return false;
            }

            var guardian = owner.GetModPlayer<GuardianPlayer>();
            float radius = Projectile.width * 0.5f;
            bool warmedUp = Projectile.ai[0] >= WarmupTicks;
            bool planted = guardian.IsActiveGuardian() && owner.GetModPlayer<GuardianSkillPlayer>().Planted;

            float arming = MathHelper.Clamp(Projectile.ai[0] / WarmupTicks, 0f, 1f);
            float flash = Projectile.localAI[1] / FlashTicks;   // 1 right after a pulse landed, 0 otherwise
            float breath = 0.5f + 0.5f * (float)Math.Sin(Projectile.ai[0] * 0.12f);

            Color color = planted
                ? Color.Lerp(GuardianBastion.BastionColor, Color.White, 0.25f * flash)
                : Color.Lerp(shield.AuraColor, Color.White, 0.5f * flash);

            float alpha = warmedUp ? 0.55f + 0.25f * breath + 0.2f * flash : 0.2f + 0.2f * arming;
            float thickness = (planted ? 3f : 2f) + 1.5f * flash;

            Vector2 center = Projectile.Center - Main.screenPosition;

            DrawCircle(center, radius, thickness, color * alpha);

            // The pulse thrown outward: a second ring that runs from the edge out and fades.
            if (flash > 0f)
            {
                float thrown = radius * (1f + 0.25f * (1f - flash));
                DrawCircle(center, thrown, 2f, color * (0.5f * flash));
            }

            if (planted)
            {
                DrawCircle(center, radius * 0.5f, 2f, color * (0.35f + 0.2f * breath));
            }

            return false;
        }

        // The owner's share of the radius, published in ai[1] when it moves more than the slack
        // (the Bastion doubles it, a plate changes it; a sync per pixel would flood the wire);
        // every other client reads ai[1] and only falls back to its own guess before the first
        // sync lands.
        private float SyncedRadius(float computed)
        {
            if (Projectile.owner == Main.myPlayer)
            {
                if (Math.Abs(computed - Projectile.ai[1]) > RadiusSyncSlack)
                {
                    Projectile.ai[1] = computed;
                    Projectile.netUpdate = true;
                }

                return computed;
            }

            return Projectile.ai[1] > 0f ? Projectile.ai[1] : computed;
        }

        // A circle of MagicPixel segments: crisp at any radius, no texture needed.
        private static void DrawCircle(Vector2 center, float radius, float thickness, Color color)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            int segments = Math.Max(24, (int)(radius / 4f));
            float step = MathHelper.TwoPi / segments;
            float length = radius * step * 1.05f;

            for (int i = 0; i < segments; i++)
            {
                float angle = step * i;
                Vector2 start = center + angle.ToRotationVector2() * radius;

                Main.spriteBatch.Draw(
                    pixel,
                    start,
                    new Rectangle(0, 0, 1, 1),
                    color,
                    angle + MathHelper.PiOver2,
                    new Vector2(0f, 0.5f),
                    new Vector2(length, thickness),
                    SpriteEffects.None,
                    0f);
            }
        }
    }
}
