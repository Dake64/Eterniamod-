using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Taming;
using Eternia.Content.Projectiles.Mythic;

namespace Eternia.Content.NPCs.Mythic
{
    // THE HYDRA (D-053 step 5): a three-headed serpent of the jungle after Plantera, a MINI-BOSS
    // (not a boss: it can be tamed) and the hardest tame of all -- a deep well of life, six
    // delicacies, and only one in the world at a time. It lumbers after its prey (vanilla's
    // walking AI, aiStyle 3) and every few seconds its three heads SPIT venom that arcs and falls.
    // The spit clock is the server's own. Tamed: two slots, it walks, spits, and in its PRIMAL
    // FORM all three heads spit at once.
    public class Hydra : MythicCreature
    {
        private const int SpitTicks = 90;
        private const int VenomHit = 80;

        // Where its three heads are, facing left (mirrored when it faces right).
        private static readonly Vector2[] Heads =
        {
            new Vector2(-40f, -14f), new Vector2(-30f, -34f), new Vector2(-12f, -40f)
        };

        private int spitTimer;

        protected override int FrameTicks => 8;
        protected override int MaterialType => ModContent.ItemType<HydraScale>();
        protected override int MaterialMin => 3;
        protected override int MaterialMax => 6;
        protected override bool Flies => false;

        public override void SetDefaults()
        {
            NPC.width = 84;
            NPC.height = 64;
            NPC.lifeMax = 7000;
            NPC.defense = 40;
            NPC.damage = 95;
            NPC.knockBackResist = 0f;
            NPC.value = 20000f;
            NPC.rarity = 4;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath10;
            NPC.aiStyle = NPCAIStyleID.Fighter;
            AIType = NPCID.GoblinWarrior;
            NPC.buffImmune[BuffID.Poisoned] = true;
            NPC.buffImmune[BuffID.Venom] = true;
            CentreSheet(84);
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (!NPC.downedPlantBoss || !player.ZoneJungle || spawnInfo.PlayerSafe || spawnInfo.Invasion ||
                spawnInfo.Water || NPC.AnyNPCs(Type))
            {
                return 0f;
            }

            return player.ZoneOverworldHeight ? 0.012f : 0.02f;
        }

        public override void AI()
        {
            if (!Server || NPC.target < 0 || NPC.target >= Main.maxPlayers)
            {
                return;
            }

            Player prey = Main.player[NPC.target];

            if (!prey.active || prey.dead || ++spitTimer < SpitTicks ||
                Vector2.DistanceSquared(prey.Center, NPC.Center) > 720f * 720f)
            {
                return;
            }

            spitTimer = 0;

            foreach (Vector2 head in Heads)
            {
                Vector2 mouth = NPC.Center + new Vector2(head.X * -NPC.direction, head.Y);
                Vector2 aim = (prey.Center - mouth).SafeNormalize(Vector2.UnitX) * 10f;
                aim.Y -= 2.5f;
                Shoot<HydraVenom>(mouth, aim, VenomHit);
            }

            SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Venom, 180);
        }
    }
}
