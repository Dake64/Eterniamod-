using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Taming;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mythic;
using Eternia.Content.Taming;

namespace Eternia.Content.NPCs.Mythic
{
    // THE PHOENIX (D-053 step 5, D-090): a bird of coal and fire, the Underworld after a mechanical boss. It hangs in the air
    // off its prey; it draws its breath, embers running to its beak -- the signal --, and throws a fan of FLAMES; every third
    // time it crosses over its prey instead, RAINING them. The first time it dies it is REBORN in a burst with half its life
    // (CheckDead, the server; ai[3] = 1 once it has been). ai[2] = the side it hovers on (its sign) and its attacks so far.
    // Tamed, its bite burns with hellfire, it is reborn once each time it is called, and in its PRIMAL FORM it throws a ring
    // of flames.
    public class Phoenix : MythicCreature
    {
        private const int HoverTicks = 80;
        private const int GatherTicks = 36;
        private const int BreathTicks = 26;
        private const int CrossTicks = 44;
        private const int RestTicks = 30;
        private const int FlameHit = 56;
        private const int Fan = 0;
        private const int Rain = 1;

        private bool wasReborn;

        protected override BeastSheet Sheet => BeastSheets.Phoenix;
        protected override int FrameTicks => 5;
        protected override int MaterialType => ModContent.ItemType<PhoenixEmber>();
        protected override Color Glow => new Color(255, 160, 50);
        protected override int GlowDust => DustID.Torch;

        // Its head is thrown back while it breathes in.
        protected override Vector2 Signal => Mouth(0) - new Vector2(NPC.direction * 6f, 46f);

        public override void SetDefaults()
        {
            NPC.lifeMax = 1800;
            NPC.defense = 26;
            NPC.damage = 70;
            NPC.knockBackResist = 0.05f;
            NPC.lavaImmune = true;
            NPC.value = 8000f;
            NPC.rarity = 2;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath4;
            NPC.buffImmune[BuffID.OnFire] = true;
            NPC.buffImmune[BuffID.OnFire3] = true;
            TakeBody();
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!Main.hardMode || !NPC.downedMechBossAny || !spawnInfo.Player.ZoneUnderworldHeight ||
                spawnInfo.PlayerSafe || spawnInfo.Invasion || NPC.AnyNPCs(Type))
            {
                return 0f;
            }

            return 0.06f;
        }

        public override void AI()
        {
            Lighting.AddLight(NPC.Center, 1.2f, 0.65f, 0.2f);

            // Every client sees the rebirth it was told of.
            if (NPC.ai[3] == 1f && !wasReborn)
            {
                wasReborn = true;
                Rebirth();
            }

            Player prey = Hunt();
            Breathe();

            if (prey == null)
            {
                Leave();
                return;
            }

            if (NPC.ai[2] == 0f)
            {
                NPC.ai[2] = prey.Center.X > NPC.Center.X ? -1f : 1f;
            }

            int side = Math.Sign(NPC.ai[2]);

            switch (Doing)
            {
                case Act.Roam:
                    float bob = (float)Math.Sin(Main.GameUpdateCount * 0.05f + NPC.whoAmI) * 30f;
                    Fly(prey.Center + new Vector2(side * 270f, -170f + bob), 8.5f * Pace, 20f);
                    Face(prey.Center.X);

                    if (Clock >= Ticks(HoverTicks))
                    {
                        Begin(Act.Gather, Math.Abs(NPC.ai[2]) >= 3f ? Rain : Fan);
                    }

                    break;

                case Act.Gather:
                    if (Clock == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Roar with { Volume = 0.55f, Pitch = Move == Rain ? 0.2f : 0.45f }, NPC.Center);
                    }

                    NPC.velocity *= 0.88f;
                    Face(prey.Center.X);

                    if (Clock >= Ticks(GatherTicks) && Server)
                    {
                        if (Move == Rain)
                        {
                            // over its head, and out on the other side
                            Vector2 over = prey.Center + new Vector2(-side * 60f, -150f);
                            NPC.velocity = (over - NPC.Center).SafeNormalize(Vector2.UnitX) * 15f;
                        }

                        Begin(Act.Strike, Move);
                    }

                    break;

                case Act.Strike when Move == Rain:
                    if (NPC.velocity.X != 0f)
                    {
                        Face(NPC.Center.X + NPC.velocity.X);
                    }

                    NPC.velocity.Y *= 0.94f;

                    if (Clock % 6 == 0)
                    {
                        Shoot<PhoenixFlame>(Mouth(0), new Vector2(NPC.velocity.X * 0.15f, 6f), FlameHit);
                        SoundEngine.PlaySound(SoundID.Item20 with { Volume = 0.6f }, NPC.Center);
                    }

                    if (Clock >= CrossTicks && Server)
                    {
                        NPC.ai[2] = -side;
                        Begin(Act.Rest);
                    }

                    break;

                case Act.Strike:
                    NPC.velocity *= 0.9f;

                    if (Clock == 1)
                    {
                        Breath(prey);
                    }

                    if (Clock >= BreathTicks && Server)
                    {
                        NPC.ai[2] += side;
                        Begin(Act.Rest);
                    }

                    break;

                default:
                    NPC.velocity *= 0.95f;
                    Face(prey.Center.X);

                    if (Clock >= Ticks(RestTicks))
                    {
                        Begin(Act.Roam);
                    }

                    break;
            }

            NPC.rotation = MathHelper.Clamp(NPC.velocity.X * 0.02f, -0.3f, 0.3f);
        }

        // A fan of three; five once it has been reborn.
        private void Breath(Player prey)
        {
            Vector2 mouth = Mouth(0);
            Vector2 aim = (prey.Center - mouth).SafeNormalize(Vector2.UnitX) * 9.5f;
            int wide = NPC.ai[3] == 1f ? 2 : 1;

            for (int i = -wide; i <= wide; i++)
            {
                Shoot<PhoenixFlame>(mouth, aim.RotatedBy(i * 0.2f), FlameHit);
            }

            SoundEngine.PlaySound(SoundID.Item45 with { Volume = 0.8f }, mouth);
        }

        // The server: the first death is not the last.
        public override bool CheckDead()
        {
            if (NPC.ai[3] == 1f)
            {
                return true;
            }

            NPC.ai[3] = 1f;
            NPC.life = (int)(NPC.lifeMax * TamingRules.RebornLife);
            NPC.netUpdate = true;
            return false;
        }

        private void Rebirth()
        {
            if (Main.dedServ)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.Item74, NPC.Center);
            ParticleBursts.Flash(NPC.Center, new Color(255, 170, 60), 2, 8, 18);
            ParticleBursts.Ring(NPC.Center, new Color(255, 120, 30), 8f, 170f, 28, 3);
            ParticleBursts.Sparks(NPC.Center, new Color(255, 200, 90), 30, 9f, 30);
            CombatText.NewText(NPC.Hitbox, new Color(255, 160, 60), "REBORN!", true);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.OnFire3, 180);
        }
    }
}
