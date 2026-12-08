using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Taming;

namespace Eternia.Content.NPCs.Mythic
{
    // THE GRIFFIN (D-053 step 5): eagle and lion, the Hallow's sky from the start of hardmode. It
    // circles high over its prey, then folds its wings and DIVES, and climbs again on the other
    // side. ai[0] = state (0 circle, 1 dive, 2 climb), ai[1] = the state's clock, ai[2] = the side
    // it circles on. Tamed, it is a flyer whose PRIMAL swoop ends in a SKYFALL.
    public class Griffin : MythicCreature
    {
        private const int CircleTicks = 150;
        private const int DiveTicks = 38;
        private const int ClimbTicks = 30;

        protected override int FrameTicks => 5;
        protected override int MaterialType => ModContent.ItemType<GriffinFeather>();

        public override void SetDefaults()
        {
            NPC.width = 48;
            NPC.height = 40;
            NPC.lifeMax = 700;
            NPC.defense = 20;
            NPC.damage = 55;
            NPC.knockBackResist = 0.5f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.value = 2500f;
            NPC.rarity = 2;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath4;
            NPC.aiStyle = -1;
            CentreSheet(60);
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (!Main.hardMode || !player.ZoneHallow || spawnInfo.PlayerSafe || spawnInfo.Invasion || spawnInfo.Water)
            {
                return 0f;
            }

            return player.ZoneSkyHeight ? 0.12f : player.ZoneOverworldHeight ? 0.04f : 0f;
        }

        public override void AI()
        {
            Player prey = Hunt();

            if (prey == null)
            {
                Leave();
                return;
            }

            if (NPC.ai[2] == 0f)
            {
                NPC.ai[2] = prey.Center.X > NPC.Center.X ? -1f : 1f;
            }

            NPC.ai[1]++;

            switch ((int)NPC.ai[0])
            {
                case 0:
                    // Circling high above, on one side.
                    Vector2 spot = prey.Center + new Vector2(NPC.ai[2] * 220f, -200f);
                    Fly(spot, 9f, 18f);
                    Face(prey.Center.X);

                    if (NPC.ai[1] >= CircleTicks && Server)
                    {
                        NPC.ai[0] = 1f;
                        NPC.ai[1] = 0f;
                        NPC.velocity = (prey.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * 15f;
                        NPC.netUpdate = true;
                    }

                    break;

                case 1:
                    // The dive: straight at where its prey was.
                    if (NPC.ai[1] == 1f)
                    {
                        SoundEngine.PlaySound(SoundID.Roar with { Volume = 0.5f, Pitch = 0.6f }, NPC.Center);
                    }

                    Face(NPC.Center.X + NPC.velocity.X);

                    if (NPC.ai[1] >= DiveTicks && Server)
                    {
                        NPC.ai[0] = 2f;
                        NPC.ai[1] = 0f;
                        NPC.ai[2] = -NPC.ai[2];
                        NPC.netUpdate = true;
                    }

                    break;

                default:
                    // Climbing back up.
                    NPC.velocity *= 0.95f;
                    NPC.velocity.Y -= 0.35f;

                    if (NPC.ai[1] >= ClimbTicks && Server)
                    {
                        NPC.ai[0] = 0f;
                        NPC.ai[1] = 0f;
                        NPC.netUpdate = true;
                    }

                    break;
            }

            NPC.rotation = MathHelper.Clamp(NPC.velocity.X * 0.03f, -0.4f, 0.4f);
        }
    }
}
