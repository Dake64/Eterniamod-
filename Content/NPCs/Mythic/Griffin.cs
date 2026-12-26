using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Taming;

namespace Eternia.Content.NPCs.Mythic
{
    // THE GRIFFIN (D-053 step 5, D-090): eagle and lion, the Hallow's sky from the start of hardmode. It circles high over
    // its prey; it throws its wings back and SCREAMS -- the signal --, then folds them and DIVES through where its prey
    // stood. Below half its life it dives twice. ai[2] = the side it circles on, ai[3] = dives in this pass.
    // Tamed, it is a flyer whose PRIMAL swoop ends in a SKYFALL.
    public class Griffin : MythicCreature
    {
        private const int CircleTicks = 130;
        private const int GatherTicks = 34;
        private const int AgainTicks = 20;
        private const int DiveTicks = 36;
        private const int RestTicks = 40;
        private const float DiveSpeed = 17f;

        protected override BeastSheet Sheet => BeastSheets.Griffin;
        protected override int FrameTicks => 5;
        protected override int MaterialType => ModContent.ItemType<GriffinFeather>();
        protected override Color Glow => new Color(255, 215, 100);
        protected override int GlowDust => DustID.GoldFlame;

        public override void SetDefaults()
        {
            NPC.lifeMax = 1200;
            NPC.defense = 20;
            NPC.damage = 55;
            NPC.knockBackResist = 0.1f;
            NPC.value = 4000f;
            NPC.rarity = 2;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath4;
            TakeBody();
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (!Main.hardMode || !player.ZoneHallow || spawnInfo.PlayerSafe || spawnInfo.Invasion || spawnInfo.Water ||
                NPC.AnyNPCs(Type))
            {
                return 0f;
            }

            return player.ZoneSkyHeight ? 0.12f : player.ZoneOverworldHeight ? 0.04f : 0f;
        }

        public override void AI()
        {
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

            switch (Doing)
            {
                case Act.Roam:
                    // Circling high above, on one side.
                    Fly(prey.Center + new Vector2(NPC.ai[2] * 260f, -230f), 9f * Pace, 18f);
                    Face(prey.Center.X);

                    if (Clock >= Ticks(CircleTicks))
                    {
                        NPC.ai[3] = 0f;
                        Begin(Act.Gather);
                    }

                    break;

                case Act.Gather:
                    // It hangs, wings thrown back.
                    if (Clock == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Roar with { Volume = 0.6f, Pitch = 0.65f }, NPC.Center);
                    }

                    NPC.velocity *= 0.88f;
                    NPC.velocity.Y -= 0.12f;
                    Face(prey.Center.X);

                    if (Clock >= Ticks(NPC.ai[3] > 0f ? AgainTicks : GatherTicks) && Server)
                    {
                        NPC.velocity = (prey.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * DiveSpeed;
                        Begin(Act.Strike);
                    }

                    break;

                case Act.Strike:
                    // The dive: straight at where its prey was, and up again past it.
                    if (Clock == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Item32 with { Volume = 1f, Pitch = -0.4f }, NPC.Center);
                    }

                    Sweep(prey);

                    if (NPC.velocity.X != 0f)
                    {
                        Face(NPC.Center.X + NPC.velocity.X);
                    }

                    if (!Main.dedServ)
                    {
                        Dust wind = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Cloud, 0f, 0f, 120, default, 1.4f);
                        wind.velocity = -NPC.velocity * 0.25f;
                        wind.noGravity = true;
                    }

                    if (Clock >= DiveTicks && Server)
                    {
                        NPC.ai[2] = -NPC.ai[2];

                        if (Hurt && !Tired && NPC.ai[3] < 1f)
                        {
                            NPC.ai[3]++;
                            Begin(Act.Gather);
                        }
                        else
                        {
                            Begin(Act.Rest);
                        }
                    }

                    break;

                default:
                    // Slow, low and open: the moment to hit it. Then up again.
                    NPC.velocity *= 0.95f;
                    NPC.velocity.Y -= Clock > RestTicks / 2 ? 0.35f : 0f;

                    if (Clock >= Ticks(RestTicks))
                    {
                        Begin(Act.Roam);
                    }

                    break;
            }

            NPC.rotation = MathHelper.Clamp(NPC.velocity.X * 0.02f, -0.3f, 0.3f);
        }
    }
}
