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
using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Particles;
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
    //
    // THE BARRIER (2026-12-20, the owner: "mejora la animación del aura que genera para hacer
    // daño", with a screenshot). What was wrong (D-030): the ring was a 2-px hairline off the art
    // grid that vanished against the sky with a dark shield colour (the Wooden Shield's brown); the
    // white GemDiamond dust on it read as static, not as the shield; and the pulse that DEALS the
    // damage was an 8-tick brightening, so nothing said "this hit". Now, on the 2x2 grid:
    //   - a BARRIER of hexagons, brightest by the edge like a bubble and faint inside, so the zone
    //     reads as a shield wall; a crisp edge (a midpoint circle of art pixels) over it;
    //   - arming, the edge and the barrier close from the top down both sides;
    //   - EVERY PULSE is a wave thrown out from the shield to the edge, lighting the hexagons it
    //     passes; a pulse that lands is full bright, rings the edge when it gets there, and throws
    //     sparks off every foe it struck (at 3-4 pulses a second, so the edge only rings softly,
    //     and less on faster shields: no more than 3 strong flashes a second);
    //   - planted (the Bastion), gold, the edge doubled, battlements round it and an inner ring;
    //   - motes of the shield's colour rise off the edge instead of the dust.
    public class DefensiveAuraProjectile : ModProjectile
    {
        // Never actually drawn (the barrier is drawn cell by cell); reuse an existing texture so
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

        // THE BARRIER, in art pixels (2x2 screen pixels each).
        private const int ArtPixel = Particle.ArtPixel;
        private const float HexSize = 7f;                     // a hexagon's corner radius
        private const float HexApothem = 6.0621777f;          // HexSize * sqrt(3) / 2
        private const int BarrierDepth = 12;                  // how far in from the edge the hexagons show
        private const int WaveTicks = 7;                      // a wave's run from the shield to the edge
        private const int WaveDepth = 9;                      // the lit hexagons trailing a wave's front
        private const int RingingTicks = 6;                   // the edge rings this long after a wave lands
        private const int ToothCells = 5;                     // the Bastion's battlements: a tooth, a gap
        private const float UnlandedWave = 0.5f;              // a pulse that struck nothing: a dimmer wave

        // The waves: the newest left at the last pulse (its age is the pulse timer, localAI[0]),
        // the one before it an interval older; how bright each is (1 = it landed).
        private int pulseInterval = 20;
        private float newestWave = UnlandedWave;
        private float previousWave = UnlandedWave;

        private static readonly Rectangle PixelSource = new Rectangle(0, 0, 1, 1);
        private static Texture2D cellTexture;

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

        // Back on the arm after a gesture that took it away (thrown, underfoot), it arms from here.
        private const int RearmFrom = WarmupTicks - 12;

        // Is this player's shield up? Its aura is out, and the shield is on the arm (ShieldMove.Away).
        public static bool Stands(Player player) =>
            player.ownedProjectileCounts[ModContent.ProjectileType<DefensiveAuraProjectile>()] > 0 && !Held.ShieldMove.Away(player);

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

            // The shield is off the arm for a moment (a gesture, D-077): nothing stands, and it waits.
            if (Held.ShieldMove.Away(owner))
            {
                Projectile.Center = owner.Center;
                Projectile.timeLeft = 6;
                Projectile.ai[0] = Math.Min(Projectile.ai[0], RearmFrom);
                Projectile.localAI[0] = 0f;
                return;
            }

            if (Projectile.owner == Main.myPlayer && owner.HeldItem.ModItem is ShieldWeapon held)
            {
                var moves = owner.GetModPlayer<ShieldMovePlayer>();

                if (Projectile.ai[0] == 0f)
                {
                    held.OnRaised(owner, moves);
                }

                held.WhileRaised(owner, moves);
            }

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

            Color tint = AuraTint(owner, shield, guardian);
            EdgeMotes(tint, radius, warmedUp);

            // Someone else's aura: the flash and the tick when the owner's count moves -- and that
            // pulse's wave full bright, with sparks off the foes inside (the owner's own screen
            // throws them off the foes it struck).
            if (Projectile.owner != Main.myPlayer && Projectile.ai[2] != Projectile.localAI[2])
            {
                Projectile.localAI[2] = Projectile.ai[2];
                Projectile.localAI[1] = FlashTicks;
                Projectiles.Held.HeldWeapon.Brace(owner);
                newestWave = 1f;
                StrikeFxInside(owner.Center, radius, tint);

                SoundEngine.PlaySound(
                    SoundID.DD2_WitherBeastAuraPulse with { Volume = 0.3f, Pitch = guardian.IsActiveGuardian() ? 0.2f : 0f },
                    owner.position);
            }

            // Pulse on the shield's interval (the Guardian's Defense tree can speed it). The
            // drawing needs it too: the wave before the newest is one interval older.
            int interval = Math.Max(
                6,
                (int)(shield.AuraPulseInterval * guardian.AuraPulseMultiplier()));
            pulseInterval = interval;

            if (!warmedUp)
            {
                return;
            }

            // The timer runs on every screen, so every screen throws a wave on each pulse (the
            // first one the moment the aura arms); only the owner's pulse strikes.
            Projectile.localAI[0]++;
            if (Projectile.localAI[0] < interval)
            {
                return;
            }
            Projectile.localAI[0] = 0f;
            previousWave = newestWave;
            newestWave = UnlandedWave;

            Pulse(owner, shield, guardian, radius, tint);
        }

        // Lowered: its bearer's client tells the shield how long it was up (the tide's wave, D-077).
        public override void OnKill(int timeLeft)
        {
            Player owner = Main.player[Projectile.owner];

            if (Projectile.owner == Main.myPlayer && owner.active && !owner.dead && owner.HeldItem.ModItem is ShieldWeapon held)
            {
                held.OnLowered(owner, owner.GetModPlayer<ShieldMovePlayer>(), (int)Projectile.ai[0]);
            }
        }

        private void Pulse(
            Player owner,
            IShieldWeapon shield,
            GuardianPlayer guardian,
            float radius,
            Color tint)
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
                StrikeFx(npc.Center, tint);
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
            newestWave = 1f;

            SoundEngine.PlaySound(
                SoundID.DD2_WitherBeastAuraPulse with { Volume = 0.3f, Pitch = guardian.IsActiveGuardian() ? 0.2f : 0f },
                owner.position);

            guardian.OnAuraPulseLanded(landed);
        }

        // The barrier's colour: the shield's own, gold while the Bastion is planted.
        private static Color AuraTint(Player owner, IShieldWeapon shield, GuardianPlayer guardian)
        {
            bool planted = guardian.IsActiveGuardian() && owner.GetModPlayer<GuardianSkillPlayer>().Planted;
            return planted ? GuardianBastion.BastionColor : shield.AuraColor;
        }

        // Once armed, a mote of the barrier's colour rises off a random point of the edge every
        // few ticks (it used to be white diamond dust, which read as static); and a little light.
        private void EdgeMotes(Color color, float radius, bool warmedUp)
        {
            if (warmedUp && Projectile.ai[0] % 5f == 0f)
            {
                Vector2 at = Projectile.Center + Main.rand.NextFloat(MathHelper.TwoPi).ToRotationVector2() * radius;
                ParticleBursts.Motes(at, color, 1, 2f, 34);
            }

            Lighting.AddLight(Projectile.Center, color.ToVector3() * 0.2f);
        }

        // A foe struck by a pulse: a few sparks and a small glow, in the barrier's colour.
        private static void StrikeFx(Vector2 at, Color color)
        {
            ParticleBursts.Sparks(at, Color.Lerp(color, Color.White, 0.4f), 3, 2.6f, 14);
            ParticleBursts.Flash(at, color * 0.6f, 1, 2, 8);
        }

        // Another player's pulse landed: this screen does not know which foes it struck, so it
        // throws the sparks off every foe inside, by the same test the strike uses.
        private static void StrikeFxInside(Vector2 center, float radius, Color color)
        {
            if (Main.dedServ)
            {
                return;
            }

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly || npc.dontTakeDamage || npc.immortal)
                {
                    continue;
                }

                if (Vector2.Distance(center, npc.Center) <= radius + npc.width * 0.5f)
                {
                    StrikeFx(npc.Center, color);
                }
            }
        }

        // THE BARRIER, drawn cell by cell on the art grid, in additive light (ShotFx.Light): the
        // hexagons by the edge, the edge over them, the waves on their way out; planted,
        // battlements and an inner ring. The placeholder texture is never painted.
        public override bool PreDraw(ref Color lightColor)
        {
            Player owner = Main.player[Projectile.owner];

            if (owner == null || !owner.active || owner.HeldItem?.ModItem is not IShieldWeapon shield || Held.ShieldMove.Away(owner))
            {
                return false;
            }

            var guardian = owner.GetModPlayer<GuardianPlayer>();
            bool warmedUp = Projectile.ai[0] >= WarmupTicks;
            bool planted = guardian.IsActiveGuardian() && owner.GetModPlayer<GuardianSkillPlayer>().Planted;
            Color color = AuraTint(owner, shield, guardian);

            float arming = MathHelper.Clamp(Projectile.ai[0] / WarmupTicks, 0f, 1f);
            float flash = Projectile.localAI[1] / FlashTicks;   // 1 right after a pulse landed, 0 otherwise
            float breath = 0.5f + 0.5f * (float)Math.Sin(Projectile.ai[0] * 0.12f);

            // Arming, it all closes from the top down both sides (fast, then settling).
            float reach = warmedUp ? 1f : 1f - (1f - arming) * (1f - arming);
            float alpha = warmedUp ? 0.75f + 0.15f * breath : 0.4f + 0.35f * arming;

            // The edge rings when a landed wave reaches it: softly, and less on a shield that
            // pulses faster than four times a second (no more than 3 strong flashes a second).
            int age = (int)Projectile.localAI[0];
            float ringing = 0f;
            if (warmedUp)
            {
                float calm = Math.Min(1f, pulseInterval / 15f);
                ringing = Math.Max(Ringing(age, newestWave), Ringing(age + pulseInterval, previousWave)) * calm;
            }

            cellTexture = TextureAssets.MagicPixel.Value;
            Vector2 origin = Particle.Snap(Projectile.Center - Main.screenPosition);
            int r = Math.Max(BarrierDepth + 4, (int)Math.Round(Projectile.width * 0.5f / ArtPixel));

            // The hexagons, brightest by the edge (a bubble), faint inside.
            DrawHexBand(origin, r - BarrierDepth, r - 1, color, alpha * 0.06f, alpha * 0.34f * (1f + ringing), reach);

            // The edge: a faint glow out, a bright core, soft inside (planted, the core doubled).
            Color core = Color.Lerp(color, Color.White, 0.4f + 0.45f * ringing + 0.15f * flash);
            Ring(origin, r + 1, ShotFx.Light(color, 0.25f * alpha), reach);
            Ring(origin, r, ShotFx.Light(core, alpha), reach);
            Ring(origin, r - 1, planted ? ShotFx.Light(core, 0.8f * alpha) : ShotFx.Light(color, 0.4f * alpha), reach);

            if (planted)
            {
                DrawBattlements(origin, r, ShotFx.Light(core, alpha), ShotFx.Light(color, 0.3f * alpha), reach);
                Ring(origin, r / 2, ShotFx.Light(core, (0.4f + 0.2f * breath) * alpha), reach);
                Ring(origin, r / 2 - 1, ShotFx.Light(color, 0.25f * alpha), reach);
            }

            if (shield is ShieldWeapon own)
            {
                DrawMarks(origin, r, own.AuraMark, core, color, alpha * (0.85f + 0.4f * ringing), reach);
            }

            if (warmedUp)
            {
                DrawWave(origin, r, age, newestWave, color);
                DrawWave(origin, r, age + pulseInterval, previousWave, color);
            }

            return false;
        }

        // The shield's own ornament (ShieldWeapon.AuraMark, D-077), set round the edge like the figures on
        // a clock and turning slowly with it: whose aura this is can be told at a glance. Always upright.
        private const int MarkEvery = 34;       // art pixels of edge from one to the next, about

        private static void DrawMarks(Vector2 origin, int r, string[] mark, Color bright, Color soft, float alpha, float reach)
        {
            int marks = Math.Clamp((int)(MathHelper.TwoPi * r / MarkEvery), 6, 24);
            float turned = Main.GlobalTimeWrappedHourly * 0.12f;
            Color lit = ShotFx.Light(Color.Lerp(bright, Color.White, 0.25f), alpha);
            Color dim = ShotFx.Light(soft, 0.6f * alpha);

            for (int i = 0; i < marks; i++)
            {
                float angle = turned + MathHelper.TwoPi * i / marks;
                int cx = (int)Math.Round(Math.Cos(angle) * r);
                int cy = (int)Math.Round(Math.Sin(angle) * r);

                if (!InReach(cx, cy, reach))
                {
                    continue;
                }

                for (int y = 0; y < mark.Length; y++)
                {
                    for (int x = 0; x < mark[y].Length; x++)
                    {
                        char cell = mark[y][x];

                        if (cell == '#' || cell == '+')
                        {
                            Cell(origin, cx + x - mark[y].Length / 2, cy + y - mark.Length / 2, cell == '#' ? lit : dim);
                        }
                    }
                }
            }
        }

        // How hard the edge rings for a wave this old: from the moment it arrives, fading. A wave
        // that struck nothing barely rings it.
        private static float Ringing(int age, float strength)
        {
            int since = age - WaveTicks;

            if (since < 0 || since >= RingingTicks)
            {
                return 0f;
            }

            return (strength >= 1f ? 1f : 0.2f) * (1f - since / (float)RingingTicks);
        }

        // A wave on its way out: from beside the shield to the edge in WaveTicks, fast then easing;
        // a bright front, two softer rings behind it, and the hexagons it passes lit in its wake.
        private static void DrawWave(Vector2 origin, int r, int age, float strength, Color color)
        {
            if (age < 0 || age >= WaveTicks)
            {
                return;
            }

            float t = (age + 1f) / WaveTicks;
            float eased = 1f - (1f - t) * (1f - t);
            int front = (int)MathHelper.Lerp(6f, r - 1, eased);
            float s = strength * (1f - 0.3f * t);

            DrawHexBand(origin, Math.Max(0, front - WaveDepth), front, color, 0f, 0.65f * s, 1f);
            Ring(origin, front, ShotFx.Light(Color.Lerp(color, Color.White, 0.6f), s), 1f);
            Ring(origin, front - 1, ShotFx.Light(color, 0.5f * s), 1f);
            Ring(origin, front - 2, ShotFx.Light(color, 0.25f * s), 1f);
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

        // Every hexagon-edge cell in the band of radii [inner, outer], each as bright as
        // floor + gain * k^2, k rising from 0 at the inner radius to 1 at the outer one. Row by
        // row, skipping the hole: only the band's cells are tested.
        private static void DrawHexBand(Vector2 origin, int inner, int outer, Color color, float floor, float gain, float reach)
        {
            if (outer <= inner)
            {
                return;
            }

            float span = outer - inner;

            for (int y = -outer; y <= outer; y++)
            {
                int xo = (int)Math.Sqrt(outer * outer - y * y);
                int hole = inner * inner - y * y;
                int xi = hole > 0 ? (int)Math.Ceiling(Math.Sqrt(hole)) : 0;

                for (int x = -xo; x <= xo; x++)
                {
                    if (x > -xi && x < xi)
                    {
                        x = xi - 1;   // across the hole: the loop's x++ lands on xi
                        continue;
                    }

                    if (!OnHexEdge(x, y) || !InReach(x, y, reach))
                    {
                        continue;
                    }

                    float k = MathHelper.Clamp(((float)Math.Sqrt(x * x + y * y) - inner) / span, 0f, 1f);
                    Cell(origin, x, y, ShotFx.Light(color, floor + gain * k * k));
                }
            }
        }

        // The Bastion's battlements: round the outside of the edge, teeth of ToothCells cells
        // every other one, two cells tall and a faint third.
        private static void DrawBattlements(Vector2 origin, int r, Color tooth, Color tip, float reach)
        {
            int outer = r + 3;
            int inner = r + 1;

            for (int y = -outer; y <= outer; y++)
            {
                int xo = (int)Math.Sqrt(outer * outer - y * y);
                int hole = inner * inner - y * y;
                int xi = hole > 0 ? (int)Math.Ceiling(Math.Sqrt(hole)) : 0;

                for (int x = -xo; x <= xo; x++)
                {
                    if (x > -xi && x < xi)
                    {
                        x = xi - 1;
                        continue;
                    }

                    double around = (Math.Atan2(y, x) + Math.PI) * r / ToothCells;
                    if ((int)around % 2 != 0 || !InReach(x, y, reach))
                    {
                        continue;
                    }

                    Cell(origin, x, y, Math.Sqrt(x * x + y * y) > r + 2.5 ? tip : tooth);
                }
            }
        }

        // Is the cell (x, y), counted from the centre, on the outline of a hexagon? Flat-topped
        // hexagons in two offset grids: the nearest centre of either is this cell's hexagon.
        private static bool OnHexEdge(int x, int y)
        {
            const float colStep = 3f * HexSize;
            const float rowStep = 2f * HexApothem;
            float bestX = 0f, bestY = 0f, best = float.MaxValue;

            for (int g = 0; g < 2; g++)
            {
                float ox = g * 1.5f * HexSize;
                float oy = g * HexApothem;
                float dx = x - (ox + (float)Math.Round((x - ox) / colStep) * colStep);
                float dy = y - (oy + (float)Math.Round((y - oy) / rowStep) * rowStep);
                float d = dx * dx + dy * dy;

                if (d < best)
                {
                    best = d;
                    bestX = dx;
                    bestY = dy;
                }
            }

            float hex = Math.Max(Math.Abs(bestY), Math.Abs(bestX) * 0.8660254f + Math.Abs(bestY) * 0.5f);
            return hex >= HexApothem - 1f;
        }

        // Arming, only the cells within reach of the top (reach 1 = all of it).
        private static bool InReach(int x, int y, float reach)
        {
            return reach >= 1f || Math.Abs(Math.Atan2(x, -y)) <= reach * MathHelper.Pi;
        }

        // A circle of radius r art pixels, one cell wide: the midpoint circle, which never draws a
        // cell twice (the additive light would show a doubled cell as a bright knot).
        private static void Ring(Vector2 origin, int r, Color light, float reach)
        {
            if (r <= 0)
            {
                return;
            }

            int x = r;
            int y = 0;
            int err = 1 - r;

            while (x >= y)
            {
                if (y == 0)
                {
                    Plot(origin, x, 0, light, reach);
                    Plot(origin, -x, 0, light, reach);
                    Plot(origin, 0, x, light, reach);
                    Plot(origin, 0, -x, light, reach);
                }
                else if (x == y)
                {
                    Plot(origin, x, y, light, reach);
                    Plot(origin, -x, y, light, reach);
                    Plot(origin, x, -y, light, reach);
                    Plot(origin, -x, -y, light, reach);
                }
                else
                {
                    Plot(origin, x, y, light, reach);
                    Plot(origin, -x, y, light, reach);
                    Plot(origin, x, -y, light, reach);
                    Plot(origin, -x, -y, light, reach);
                    Plot(origin, y, x, light, reach);
                    Plot(origin, -y, x, light, reach);
                    Plot(origin, y, -x, light, reach);
                    Plot(origin, -y, -x, light, reach);
                }

                y++;

                if (err < 0)
                {
                    err += 2 * y + 1;
                }
                else
                {
                    x--;
                    err += 2 * (y - x) + 1;
                }
            }
        }

        private static void Plot(Vector2 origin, int x, int y, Color light, float reach)
        {
            if (InReach(x, y, reach))
            {
                Cell(origin, x, y, light);
            }
        }

        // One art pixel (2x2 screen pixels) of MagicPixel: crisp at any radius, no texture needed.
        private static void Cell(Vector2 origin, int x, int y, Color light)
        {
            Main.spriteBatch.Draw(cellTexture, origin + new Vector2(x * ArtPixel, y * ArtPixel), PixelSource, light,
                0f, Vector2.Zero, ArtPixel, SpriteEffects.None, 0f);
        }
    }
}
