using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Taming;
using Eternia.Content.Projectiles.Mythic;

namespace Eternia.Content.NPCs.Mythic
{
    // THE STAR DRAGON (D-053 step 5, D-090): a dragon with the night sky in its wings, space after the Moon Lord. It circles
    // its prey wide and fast; it stops and REARS, starlight running to its throat -- the signal --, and BREATHES a stream of
    // stars; every other time the light runs to its chest and it falls on its prey as a COMET (twice below half its life).
    // ai[2] = its angle round its prey, ai[3] = comets in this pass, and which attack is next.
    // Tamed: the strongest creature of the stage; it breathes a star now and then, and in its PRIMAL FORM a cone of seven.
    public class StarDragon : MythicCreature
    {
        private const int CircleTicks = 160;
        private const int GatherTicks = 44;
        private const int AgainTicks = 24;
        private const int BreathTicks = 50;
        private const int CometTicks = 32;
        private const int RestTicks = 40;
        private const int StarHit = 120;
        private const float CometSpeed = 24f;
        private const int Breath = 0;
        private const int Comet = 1;

        protected override BeastSheet Sheet => BeastSheets.StarDragon;
        protected override int FrameTicks => 6;
        protected override int MaterialType => ModContent.ItemType<StarDragonScale>();
        protected override int MaterialMin => 3;
        protected override int MaterialMax => 6;
        protected override Color Glow => new Color(130, 220, 255);
        protected override int GlowDust => DustID.BlueTorch;

        // Rearing, its head stands higher than where it breathes from.
        protected override Vector2 Signal => Move == Breath ? Mouth(0) - new Vector2(NPC.direction * 8f, 78f) : NPC.Center;

        public override void SetDefaults()
        {
            NPC.lifeMax = 18000;
            NPC.defense = 60;
            NPC.damage = 150;
            NPC.knockBackResist = 0f;
            NPC.value = 60000f;
            NPC.rarity = 4;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            TakeBody();
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!NPC.downedMoonlord || !spawnInfo.Player.ZoneSkyHeight || spawnInfo.PlayerSafe ||
                spawnInfo.Invasion || NPC.AnyNPCs(Type))
            {
                return 0f;
            }

            return 0.06f;
        }

        public override void AI()
        {
            Lighting.AddLight(NPC.Center, 0.4f, 0.55f, 0.9f);

            Player prey = Hunt();
            Breathe();

            if (prey == null)
            {
                Leave();
                return;
            }

            switch (Doing)
            {
                case Act.Roam:
                    // Circling wide.
                    NPC.ai[2] += 0.02f * Pace;
                    Fly(prey.Center + new Vector2((float)Math.Cos(NPC.ai[2]) * 400f, (float)Math.Sin(NPC.ai[2]) * 200f - 130f), 14f * Pace, 20f);
                    Face(NPC.Center.X + NPC.velocity.X);

                    if (Clock >= Ticks(CircleTicks))
                    {
                        Begin(Act.Gather, NPC.ai[3] == 0f ? Breath : Comet);
                    }

                    break;

                case Act.Gather:
                    if (Clock == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Roar with { Volume = 0.7f, Pitch = Move == Breath ? -0.3f : -0.6f }, NPC.Center);
                    }

                    NPC.velocity *= 0.88f;
                    Face(prey.Center.X);

                    if (Clock >= Ticks(Move == Comet && NPC.ai[3] > 1f ? AgainTicks : GatherTicks) && Server)
                    {
                        if (Move == Comet)
                        {
                            NPC.velocity = (prey.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * CometSpeed;
                        }

                        Begin(Act.Strike, Move);
                    }

                    break;

                case Act.Strike when Move == Comet:
                    Sweep(prey);
                    FallAsComet();
                    break;

                case Act.Strike:
                    NPC.velocity *= 0.9f;
                    Face(prey.Center.X);

                    if (Clock % 5 == 0)
                    {
                        Vector2 mouth = Mouth(0);
                        Vector2 aim = (prey.Center - mouth).SafeNormalize(Vector2.UnitX) * 13f;
                        Shoot<StarBreath>(mouth, aim.RotatedBy(Math.Sin(Clock * 0.4f) * 0.2f), StarHit);
                    }

                    if (Clock >= BreathTicks)
                    {
                        NPC.ai[3] = 1f;
                        Begin(Act.Rest);
                    }

                    break;

                default:
                    NPC.velocity *= 0.94f;

                    if (Clock >= Ticks(RestTicks))
                    {
                        Begin(Act.Roam);
                    }

                    break;
            }

            NPC.rotation = MathHelper.Clamp(NPC.velocity.X * 0.015f, -0.3f, 0.3f);
        }

        private void FallAsComet()
        {
            if (Clock == 1)
            {
                SoundEngine.PlaySound(SoundID.Item163 with { Volume = 0.8f, Pitch = -0.2f }, NPC.Center);
            }

            if (NPC.velocity.X != 0f)
            {
                Face(NPC.Center.X + NPC.velocity.X);
            }

            if (!Main.dedServ)
            {
                for (int i = 0; i < 3; i++)
                {
                    Dust star = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, i == 0 ? DustID.PurpleTorch : DustID.BlueTorch, 0f, 0f, 60, default, 2f);
                    star.velocity = -NPC.velocity * 0.2f;
                    star.noGravity = true;
                }
            }

            if (Clock < CometTicks || !Server)
            {
                return;
            }

            if (Hurt && !Tired && NPC.ai[3] < 2f)
            {
                NPC.ai[3] = 2f;
                Begin(Act.Gather, Comet);
            }
            else
            {
                NPC.ai[3] = 0f;
                Begin(Act.Rest);
            }
        }
    }
}
