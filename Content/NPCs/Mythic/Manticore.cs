using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Taming;
using Eternia.Content.Projectiles.Mythic;

namespace Eternia.Content.NPCs.Mythic
{
    // THE MANTICORE (D-053 step 5, D-090): a lion gone wrong with a scorpion's tail, the desert after a mechanical boss. It
    // stalks, and by turns: it raises its STING high -- the signal, green at its tip -- and lashes three poisoned spikes at
    // its prey (five below half its life); or it crouches, its MOUTH glowing, and POUNCES on the spot where its prey stands.
    // Tamed, it walks, shoots a spike now and then, and in its PRIMAL FORM a fan of five.
    public class Manticore : MythicCreature
    {
        private const int StalkTicks = 100;
        private const int GatherTicks = 40;
        private const int LashTicks = 24;
        private const int RestTicks = 34;
        private const int SpikeHit = 60;
        private const int Spikes = 0;
        private const int Pounce = 1;

        protected override BeastSheet Sheet => BeastSheets.Manticore;
        protected override int FrameTicks => 7;
        protected override int MaterialType => ModContent.ItemType<ManticoreSpine>();
        protected override bool Flies => false;
        protected override Color Glow => new Color(160, 255, 60);
        protected override int GlowDust => DustID.GreenTorch;

        // The sting (held high while it gathers, higher than where it lashes), or the mouth.
        protected override Vector2 Signal => Move == Pounce ? Mouth(1) : Mouth(0) - new Vector2(NPC.direction * 14f, 34f);

        public override void SetDefaults()
        {
            NPC.lifeMax = 2800;
            NPC.defense = 32;
            NPC.damage = 75;
            NPC.knockBackResist = 0.05f;
            NPC.value = 8000f;
            NPC.rarity = 2;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath5;
            NPC.buffImmune[BuffID.Poisoned] = true;
            TakeBody();
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (!Main.hardMode || !NPC.downedMechBossAny || !player.ZoneDesert || spawnInfo.PlayerSafe ||
                spawnInfo.Invasion || spawnInfo.Water || NPC.AnyNPCs(Type))
            {
                return 0f;
            }

            return player.ZoneOverworldHeight ? 0.06f : player.ZoneUndergroundDesert ? 0.04f : 0f;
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

            switch (Doing)
            {
                case Act.Roam:
                    bool leap = Stalk(prey, 4.6f, 150f);

                    if (leap)
                    {
                        Begin(Act.Gather, Pounce);
                    }
                    else if (Clock >= Ticks(StalkTicks) && Landed && Vector2.DistanceSquared(prey.Center, NPC.Center) < 640f * 640f)
                    {
                        // By turns; with no clear line for the spikes, it pounces.
                        bool clear = Collision.CanHitLine(Mouth(0), 1, 1, prey.Center, 1, 1);
                        NPC.ai[2]++;
                        Begin(Act.Gather, clear && NPC.ai[2] % 2f == 1f ? Spikes : Pounce);
                    }

                    break;

                case Act.Gather:
                    if (Clock == 1)
                    {
                        SoundEngine.PlaySound((Move == Pounce ? SoundID.Roar : SoundID.Zombie3) with
                        {
                            Volume = 0.6f, Pitch = Move == Pounce ? -0.15f : -0.4f
                        }, NPC.Center);
                    }

                    Face(prey.Center.X);
                    Walk(0f, 0.6f, false);

                    if (Clock >= Ticks(GatherTicks) && Server)
                    {
                        if (Move == Pounce)
                        {
                            Leap(prey.Bottom);
                        }

                        Begin(Act.Strike, Move);
                    }

                    break;

                case Act.Strike when Move == Pounce:
                    if (Leaping(prey) || Clock > 240)
                    {
                        Begin(Act.Rest);
                    }

                    break;

                case Act.Strike:
                    Walk(0f, 0.6f, false);

                    if (Clock == 1)
                    {
                        Lash(prey);
                    }

                    if (Clock >= LashTicks)
                    {
                        Begin(Act.Rest);
                    }

                    break;

                default:
                    Walk(0f, 0.4f, false);

                    if (Clock >= Ticks(RestTicks))
                    {
                        Begin(Act.Roam);
                    }

                    break;
            }
        }

        private void Lash(Player prey)
        {
            Vector2 sting = Mouth(0);
            Vector2 aim = (prey.Center - sting).SafeNormalize(Vector2.UnitX) * 12f;
            int side = Hurt ? 2 : 1;

            for (int i = -side; i <= side; i++)
            {
                Shoot<ManticoreSpike>(sting, aim.RotatedBy(i * 0.18f), SpikeHit);
            }

            SoundEngine.PlaySound(SoundID.Item17, sting);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Poisoned, 240);
        }
    }
}
