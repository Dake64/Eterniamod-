using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Projectiles.Summoner.SummonMoves;

namespace Eternia.Content.Players
{
    // Tracks the legion: how many legion minions are alive (so the swarm can empower itself) and
    // whether any is alive at all (so one shared buff can keep a mixed legion summoned).
    public class LegionMinionPlayer : ModPlayer
    {
        // Legion minions alive as of last frame -- what the swarm bonus reads.
        public int LegionCount;

        // Is any out? LAST tick's answer: the engine updates a player's buffs (UpdateBuffs) right after ResetEffects and
        // BEFORE the creatures move and report, so a flag wiped in ResetEffects always read "none" there, and the buff
        // took itself off, and every summon with it, one tick after being called (2026-12-25).
        public bool LegionMinionActive => LegionCount > 0;

        private int counter;

        // ITS RANKS (D-077, 2026-12-25). The legion fights in formation, so each legionnaire needs its place among its
        // own kind.
        private readonly SummonRanks ranks = new();
        private bool callingWisps;

        // Wisp Lantern: the ball your wisps gather in (SummonMoves.WispBall says so itself every tick).
        private Projectile ball;
        private uint ballSeen;

        // Spirit Banner: where the phalanx stands and which way it looks. Its first soldier moves it for all.
        public Vector2 PhalanxAt;
        public int PhalanxFace = 1;
        public int PhalanxFoe = -1;

        // Phantom Reliquary: the foe you have just marked is charged at once (PhantomLancerMinion).
        private int markedFoe = -1;
        private uint chargeAt;
        private uint chargeRest;

        public override void ResetEffects()
        {
            // Snapshot last frame's tally, then start counting this frame afresh.
            LegionCount = counter;
            counter = 0;

            ranks.Turn();
        }

        public int CountOf(int type) => ranks.CountOf(type);

        // The legionnaire of this kind at that place in the ranks, or null.
        public Projectile Member(int type, int rank) => ranks.Member(type, rank);

        public Projectile Ball
        {
            get => ball != null && ball.active && Main.GameUpdateCount - ballSeen <= 2 ? ball : null;
            set
            {
                ball = value;
                ballSeen = Main.GameUpdateCount;
            }
        }

        // The tick a charge was called, and a moment after: every lancer hears it.
        public bool Charging => chargeAt > 0 && Main.GameUpdateCount - chargeAt <= 3;

        public override void PostUpdate()
        {
            // whom you mark reaches every client (vanilla's MinionAttackTargetNPC): each sees the charge for itself
            int marked = Player.HasMinionAttackTargetNPC ? Player.MinionAttackTargetNPC : -1;

            if (marked == markedFoe)
            {
                return;
            }

            markedFoe = marked;

            if (marked >= 0 && Main.GameUpdateCount >= chargeRest)
            {
                chargeAt = Main.GameUpdateCount;
                chargeRest = Main.GameUpdateCount + PhantomReliquary.CallRest;
            }
        }

        // Wisp Lantern, right click: the wisps gather. (Vanilla's own right click of a summon staff marks the foe under
        // the cursor and shoots nothing, so the item cannot send it itself.)
        public override void PostItemCheck()
        {
            if (Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            bool called = Player.altFunctionUse == 2 && Player.itemAnimation > 0;
            bool now = called && !callingWisps;
            callingWisps = called;

            if (now && Player.HeldItem?.ModItem is WispLantern lantern && Ball == null && CountOf(ModContent.ProjectileType<WispMinion>()) > 0)
            {
                Projectile.NewProjectile(Player.GetSource_ItemUse(lantern.Item), Player.MountedCenter, Vector2.Zero, ModContent.ProjectileType<WispBall>(),
                    Player.GetWeaponDamage(lantern.Item), lantern.Item.knockBack * 2f, Player.whoAmI);
            }
        }

        // Called by every living legion minion each frame; the answer is its rank among its own kind.
        public int ReportLegionMinion(Projectile minion)
        {
            counter++;
            return ranks.Report(minion);
        }
    }
}
