using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Projectiles.Summoner.WhipMoves;

namespace Eternia.Content.Players
{
    // WHAT A WHIP'S GESTURES REMEMBER BETWEEN ONE LASH AND THE NEXT (D-077, 2026-12-25). It lives on its player's own
    // client, like the lash: what others must see travels with the projectile it becomes. Only the cover
    // (Beastcaller Whip) is kept on every client, by the guard itself.
    public class WhipMovePlayer : ModPlayer
    {
        // Leather Lash: the foe on the rope, and until when.
        private int roped = -1;
        private uint ropedUntil;

        // How many lashes of this whip in a row have found a foe.
        private int countedWhip;
        private int count;

        // Fusion Lash: the souls at the tip. Tech Whip: the scrap in the claw, and how much of it was picked up from
        // the ground (that falls there again).
        public int Souls;
        public int Scrap;
        public int Gathered;

        // Beastcaller Whip: your creatures stand round you.
        private uint coveredUntil;

        // Fusion Whip: the foe it marked, and the last creature that struck it.
        private int danceFoe = -1;
        private uint danceUntil;
        private int danceDamage;
        private int lastStriker = -1;
        private uint lastStrike;
        private uint danceAgain;

        public void Rope(NPC foe, int ticks)
        {
            roped = foe.whoAmI;
            ropedUntil = Main.GameUpdateCount + (uint)ticks;
        }

        public bool Roped(NPC foe) => foe.whoAmI == roped && ropedUntil > Main.GameUpdateCount;

        public void LetLoose() => roped = -1;

        // One more lash of this whip: which one is it, counting to so many and round again? (From 1.)
        public int Next(int whip, int most)
        {
            if (countedWhip != whip || count >= most)
            {
                countedWhip = whip;
                count = 0;
            }

            return ++count;
        }

        public void Cover(int ticks) => coveredUntil = Main.GameUpdateCount + (uint)ticks;

        public bool Covered => coveredUntil > Main.GameUpdateCount;

        public override void PostUpdateEquips()
        {
            if (Covered)
            {
                Player.endurance += Items.Weapons.Summoner.BeastcallerWhip.CoverShare;
            }

            if (Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            // what a whip gathered stays with that whip
            if (Souls > 0 && Player.HeldItem?.ModItem is not Items.Weapons.Summoner.FusionLash)
            {
                Souls = 0;
            }

            if (Scrap > 0 && Player.HeldItem?.ModItem is not TechWhip)
            {
                Scrap = Gathered = 0;
            }
        }

        // ---- the dance (Fusion Whip) ---------------------------------------------------------------

        public void Dance(NPC foe, int damage)
        {
            danceFoe = foe.whoAmI;
            danceDamage = damage;
            danceUntil = Main.GameUpdateCount + FusionWhip.MarkTicks;
        }

        // Two creatures of yours strike the marked foe almost at once: for a moment they are one.
        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Player.whoAmI != Main.myPlayer || target.whoAmI != danceFoe || danceUntil <= Main.GameUpdateCount ||
                Player.HeldItem?.ModItem is not FusionWhip || Striker(proj, target) is not int striker)
            {
                return;
            }

            bool together = lastStriker >= 0 && lastStriker != striker && Main.GameUpdateCount - lastStrike <= FusionWhip.TogetherTicks;
            int other = lastStriker;
            lastStriker = striker;
            lastStrike = Main.GameUpdateCount;

            if (!together || danceAgain > Main.GameUpdateCount)
            {
                return;
            }

            danceAgain = Main.GameUpdateCount + FusionWhip.DanceEvery;
            lastStriker = -1;
            Projectile.NewProjectile(Player.GetSource_OnHit(target), target.Center, Vector2.Zero, ModContent.ProjectileType<FusionTwins>(),
                System.Math.Max(1, (int)(danceDamage * FusionWhip.DanceShare + 0.5f)), 4f, Player.whoAmI, target.whoAmI + 1, other, striker);
        }

        // Which of your summons that was. A shot does not say who fired it: the nearest one that did not strike last.
        private int? Striker(Projectile proj, NPC target)
        {
            if (WhipPack.Able(proj, Player.whoAmI))
            {
                return proj.identity;
            }

            if (!ProjectileID.Sets.MinionShot[proj.type])
            {
                return null;
            }

            WhipPack.Near(Player.whoAmI, target.Center, 1600f, 2, Pair);
            return Pair.Count == 0 ? null : Pair.Count > 1 && Pair[0].identity == lastStriker ? Pair[1].identity : Pair[0].identity;
        }

        private static readonly List<Projectile> Pair = new List<Projectile>();
    }
}
