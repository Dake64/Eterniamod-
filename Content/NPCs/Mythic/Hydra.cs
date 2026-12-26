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
    // THE HYDRA (D-053 step 5, D-090): three cobras on one drowned hill, the jungle after Plantera: a MINI-BOSS (not a
    // boss: it can be tamed) and the hardest tame of all -- a deep well of life, six delicacies. It lumbers after its prey;
    // it draws its three heads BACK -- the signal --, and they SPIT one after another, venom that arcs and falls (twice
    // round below half its life); every third time, with its prey near, the whole hill LUNGES instead. What its legs cannot
    // reach it jumps on. Tamed: it walks, spits, and in its PRIMAL FORM all three heads spit at once.
    public class Hydra : MythicCreature
    {
        private const int StalkTicks = 90;
        private const int GatherTicks = 44;
        private const int SpitEvery = 9;
        private const int LungeTicks = 26;
        private const int RestTicks = 44;
        private const int VenomHit = 80;
        private const int Spit = 0;
        private const int Lunge = 1;
        private const int Jump = 2;

        protected override BeastSheet Sheet => BeastSheets.Hydra;
        protected override int FrameTicks => 8;
        protected override int MaterialType => ModContent.ItemType<HydraScale>();
        protected override int MaterialMin => 3;
        protected override int MaterialMax => 6;
        protected override bool Flies => false;
        protected override Color Glow => new Color(170, 255, 60);
        protected override int GlowDust => DustID.GreenTorch;

        // Its three mouths fill one after another; for a lunge, its chest.
        protected override Vector2 Signal => Move == Spit ? Mouth(Clock / 5) : NPC.Center + new Vector2(NPC.direction * 60f, 20f);

        public override void SetDefaults()
        {
            NPC.lifeMax = 9000;
            NPC.defense = 40;
            NPC.damage = 95;
            NPC.knockBackResist = 0f;
            NPC.value = 25000f;
            NPC.rarity = 4;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath10;
            NPC.buffImmune[BuffID.Poisoned] = true;
            NPC.buffImmune[BuffID.Venom] = true;
            TakeBody();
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
                    if (Stalk(prey, 2.6f, 190f))
                    {
                        Begin(Act.Gather, Jump);
                    }
                    else if (Clock >= Ticks(StalkTicks) && Landed && Vector2.DistanceSquared(prey.Center, NPC.Center) < 760f * 760f)
                    {
                        bool near = Math.Abs(prey.Center.X - NPC.Center.X) < 420f && Math.Abs(prey.Center.Y - NPC.Center.Y) < 140f;
                        NPC.ai[2]++;
                        Begin(Act.Gather, near && NPC.ai[2] % 3f == 0f ? Lunge : Spit);
                    }

                    break;

                case Act.Gather:
                    if (Clock == 1)
                    {
                        SoundEngine.PlaySound((Move == Spit ? SoundID.Zombie103 : SoundID.Roar) with
                        {
                            Volume = 0.7f, Pitch = Move == Spit ? -0.5f : -0.45f
                        }, NPC.Center);
                    }

                    Face(prey.Center.X);
                    Walk(0f, 0.5f, false);

                    if (Clock >= Ticks(GatherTicks) && Server)
                    {
                        if (Move == Jump)
                        {
                            Leap(prey.Bottom);
                        }

                        Begin(Act.Strike, Move);
                    }

                    break;

                case Act.Strike:
                    Strike(prey);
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

        private void Strike(Player prey)
        {
            if (Move == Jump)
            {
                if (Leaping(prey) || Clock > 240)
                {
                    Begin(Act.Rest);
                }

                return;
            }

            if (Move == Lunge)
            {
                // The way it faces, and it does not turn.
                Walk(NPC.direction * 11f, Clock < LungeTicks ? 1.6f : 0.6f, false);

                if (!Main.dedServ && Landed)
                {
                    Dust.NewDustDirect(NPC.BottomLeft - new Vector2(0f, 6f), NPC.width, 6, DustID.JungleGrass, -NPC.velocity.X * 0.3f, -1.5f, 60, default, 1.4f);
                }

                if (Clock >= LungeTicks)
                {
                    Begin(Act.Rest);
                }

                return;
            }

            Walk(0f, 0.5f, false);
            int heads = Hurt ? 6 : 3;

            if (Clock % SpitEvery == 1 && Clock / SpitEvery < heads)
            {
                Vector2 mouth = Mouth(Clock / SpitEvery);
                Vector2 aim = (prey.Center - mouth).SafeNormalize(Vector2.UnitX) * 10.5f;
                aim.Y -= 2.5f;
                Shoot<HydraVenom>(mouth, aim, VenomHit);
                SoundEngine.PlaySound(SoundID.Item20 with { Pitch = -0.2f + 0.15f * (Clock / SpitEvery % 3) }, mouth);
            }

            if (Clock >= SpitEvery * heads + 8)
            {
                Begin(Act.Rest);
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Venom, 180);
        }
    }
}
