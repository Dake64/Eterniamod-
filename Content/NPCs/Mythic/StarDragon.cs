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
    // THE STAR DRAGON (D-053 step 5): a dragon of the night sky, in space after the Moon Lord, one
    // at a time. It circles its prey wide and fast, then stops, rears and BREATHES a stream of
    // stars at it. ai[0] = state (0 circle, 1 breathe), ai[1] = the state's clock, ai[2] = its
    // angle round its prey. Tamed: two slots, the strongest creature of the stage; it breathes a
    // star now and then, and in its PRIMAL FORM a cone of seven.
    public class StarDragon : MythicCreature
    {
        private const int CircleTicks = 180;
        private const int BreathTicks = 45;
        private const int StarHit = 120;

        protected override int FrameTicks => 6;
        protected override int MaterialType => ModContent.ItemType<StarDragonScale>();
        protected override int MaterialMin => 3;
        protected override int MaterialMax => 6;

        public override void SetDefaults()
        {
            NPC.width = 80;
            NPC.height = 46;
            NPC.lifeMax = 14000;
            NPC.defense = 60;
            NPC.damage = 150;
            NPC.knockBackResist = 0.1f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.value = 50000f;
            NPC.rarity = 4;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.aiStyle = -1;
            CentreSheet(60);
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

            if (prey == null)
            {
                Leave();
                return;
            }

            NPC.ai[1]++;

            if (NPC.ai[0] == 0f)
            {
                // Circling wide.
                NPC.ai[2] += 0.02f;
                Vector2 spot = prey.Center + new Vector2((float)Math.Cos(NPC.ai[2]) * 320f, (float)Math.Sin(NPC.ai[2]) * 200f - 60f);
                Fly(spot, 14f, 20f);
                Face(NPC.Center.X + NPC.velocity.X);

                if (NPC.ai[1] >= CircleTicks && Server)
                {
                    NPC.ai[0] = 1f;
                    NPC.ai[1] = 0f;
                    NPC.netUpdate = true;
                }
            }
            else
            {
                // It rears and breathes.
                NPC.velocity *= 0.9f;
                Face(prey.Center.X);

                if (NPC.ai[1] == 1f)
                {
                    SoundEngine.PlaySound(SoundID.Roar with { Volume = 0.6f, Pitch = -0.3f }, NPC.Center);
                }

                if (NPC.ai[1] % 5f == 0f)
                {
                    Vector2 mouth = NPC.Center + new Vector2(NPC.direction * 36f, -8f);
                    Vector2 aim = (prey.Center - mouth).SafeNormalize(Vector2.UnitX) * 13f;
                    Shoot<StarBreath>(mouth, aim.RotatedBy(Math.Sin(NPC.ai[1] * 0.4f) * 0.2f), StarHit);
                }

                if (NPC.ai[1] >= BreathTicks && Server)
                {
                    NPC.ai[0] = 0f;
                    NPC.ai[1] = 0f;
                    NPC.netUpdate = true;
                }
            }

            NPC.rotation = MathHelper.Clamp(NPC.velocity.X * 0.02f, -0.3f, 0.3f);
        }
    }
}
