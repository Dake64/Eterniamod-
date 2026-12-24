using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items;

namespace Eternia.Content.Players
{
    // WHAT A FIST'S MOVES DO TO THE ONE WHO THROWS THEM (D-077, the fists; Projectiles.Held.FistMove):
    //   * the pose: how far the body leans and how the legs stand, asked for a tick at a time by the
    //     move, on every client; the tick nobody asks, the body is straight again;
    //   * the landing: a blow of the body builds the Combo and carries the fist's signature exactly as
    //     a thrown punch does (FighterPunchProjectile), by what it is worth;
    //   * the slip (Training Gauntlet): a moment in which nothing touches the boxer, and the
    //     counterpunch it earns;
    //   * the foe being climbed or held (Thornfist, Bloodfeast): its body does not hurt who is on it.
    public class FistMovePlayer : ModPlayer
    {
        private uint leanedAt;
        private bool leaning;

        // The part of a punch's Combo that light blows have left over.
        private float owed;

        private uint slipUntil;
        private uint counterUntil;
        private bool dodged;

        private int touching = -1;
        private uint touchingUntil;

        // ---- the pose ---------------------------------------------------------------------------

        public void Pose(float lean, int legs, bool flips = false)
        {
            if (Player.mount.Active)
            {
                return;
            }

            leanedAt = Main.GameUpdateCount;
            leaning = true;
            Player.fullRotation = lean;
            Player.fullRotationOrigin = new Vector2(Player.width / 2f, flips ? Player.height / 2f : Player.height);

            if (legs >= 0)
            {
                Player.legFrame.Y = Player.legFrame.Height * legs;
            }
        }

        public override void PostUpdate()
        {
            if (leaning && Main.GameUpdateCount > leanedAt + 1)
            {
                leaning = false;
                Player.fullRotation = 0f;
            }
        }

        // ---- the landing ------------------------------------------------------------------------

        // Its owner's client only, the one that sees a blow land.
        public void Land(Projectile blow, NPC target, NPC.HitInfo hit, int damageDone, float worth)
        {
            FighterPlayer fighter = Player.GetModPlayer<FighterPlayer>();

            if (!fighter.IsActiveWarrior())
            {
                return;
            }

            owed = Math.Min(owed + worth, 8f);

            for (; owed >= 0.999f; owed -= 1f)
            {
                fighter.AddCombo(fighter.ComboGainForHit(hit.Crit, true, target));
            }

            fighter.OnPunchLanded(target, hit, damageDone);

            if (Player.HeldItem?.ModItem is IFistWeapon fist)
            {
                fist.OnPunchHit(Player, target, blow, hit);
            }
        }

        // ---- the slip ---------------------------------------------------------------------------

        public bool Slipping => Main.GameUpdateCount < slipUntil;

        // Is a counterpunch ready? 0 no, 1 the slip alone, 2 something was dodged.
        public int Counter => Main.GameUpdateCount >= counterUntil ? 0 : dodged ? 2 : 1;

        public void Slip(int ticks, int counterTicks)
        {
            slipUntil = Main.GameUpdateCount + (uint)ticks;
            counterUntil = Main.GameUpdateCount + (uint)(ticks + counterTicks);
            dodged = false;
        }

        // The counterpunch is thrown: how good it is, once.
        public int TakeCounter()
        {
            int counter = Counter;
            counterUntil = 0;
            return counter;
        }

        public override bool FreeDodge(Player.HurtInfo info)
        {
            if (!Slipping)
            {
                return false;
            }

            // one blow slipped: a breath to answer it
            Player.SetImmuneTimeForAllTypes(20);
            counterUntil = Main.GameUpdateCount + 70;
            dodged = true;
            return true;
        }

        // ---- the foe one is on --------------------------------------------------------------------

        // Asked every tick by the move that climbs or holds it.
        public void Touch(int npc)
        {
            touching = npc;
            touchingUntil = Main.GameUpdateCount + 8;
        }

        public override bool CanBeHitByNPC(NPC npc, ref int cooldownSlot) => npc.whoAmI != touching || Main.GameUpdateCount > touchingUntil;
    }
}
