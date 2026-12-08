using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Taming;
using Eternia.Content.Projectiles.Mythic;

namespace Eternia.Content.NPCs.Mythic
{
    // THE MANTICORE (D-053 step 5): a lion with a scorpion's tail, the desert after a mechanical
    // boss. It charges like vanilla's Unicorn (its AI, aiStyle 26) and, every few seconds, arches
    // its tail and looses three poisoned SPIKES at its prey. The spike clock is the server's own
    // (vanilla's charge uses every ai slot). Tamed, it walks, shoots a spike now and then, and in
    // its PRIMAL FORM a fan of five.
    public class Manticore : MythicCreature
    {
        private const int VolleyTicks = 150;
        private const int SpikeHit = 60;

        private int volleyTimer;

        protected override int FrameTicks => 6;
        protected override int MaterialType => ModContent.ItemType<ManticoreSpine>();
        protected override bool Flies => false;

        public override void SetDefaults()
        {
            NPC.width = 60;
            NPC.height = 40;
            NPC.lifeMax = 1800;
            NPC.defense = 32;
            NPC.damage = 75;
            NPC.knockBackResist = 0.3f;
            NPC.value = 5000f;
            NPC.rarity = 2;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath5;
            NPC.aiStyle = NPCAIStyleID.Unicorn;
            AIType = NPCID.Unicorn;
            NPC.buffImmune[BuffID.Poisoned] = true;
            CentreSheet(56);
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (!Main.hardMode || !NPC.downedMechBossAny || !player.ZoneDesert || spawnInfo.PlayerSafe ||
                spawnInfo.Invasion || spawnInfo.Water)
            {
                return 0f;
            }

            return player.ZoneOverworldHeight ? 0.06f : player.ZoneUndergroundDesert ? 0.04f : 0f;
        }

        public override void AI()
        {
            if (!Server || NPC.target < 0 || NPC.target >= Main.maxPlayers)
            {
                return;
            }

            Player prey = Main.player[NPC.target];

            if (!prey.active || prey.dead || ++volleyTimer < VolleyTicks ||
                Vector2.DistanceSquared(prey.Center, NPC.Center) > 640f * 640f ||
                !Collision.CanHitLine(NPC.Center, 1, 1, prey.Center, 1, 1))
            {
                return;
            }

            volleyTimer = 0;

            // The tail rises over its back.
            Vector2 tail = NPC.Center + new Vector2(-NPC.direction * 18f, -22f);
            Vector2 aim = (prey.Center - tail).SafeNormalize(Vector2.UnitX) * 12f;

            for (int i = -1; i <= 1; i++)
            {
                Shoot<ManticoreSpike>(tail, aim.RotatedBy(i * 0.18f), SpikeHit);
            }

            SoundEngine.PlaySound(SoundID.Item17, tail);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Poisoned, 240);
        }
    }
}
