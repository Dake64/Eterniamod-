using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;

namespace Eternia.Content.Players
{
    // WHAT A GUN'S MOVES DO TO THE ONE WHO HOLDS IT (D-077, 2026-12-24, the guns):
    //   * the gun taken: a move draws it itself -- twirled, crossed in a dance -- so the hand does not;
    //   * the other hand's aim: the second gun of a pair looks behind when it fires there;
    //   * the kata's dodge (Twin Vortex SMG): for a moment nothing touches the one who dances;
    //   * the shadow (Suppressor): still for a while with it in hand, its owner fades, and foes look for
    //     somebody else. Every client and the server see it by themselves: they know the hand and the use.
    public class GunMovePlayer : ModPlayer
    {
        private uint takenAt;
        private uint otherUntil;
        private float otherAim;
        private uint dodgeUntil;
        private int still;
        private bool kept;
        private float faded;

        // ---- the gun in a move's hands ------------------------------------------------------------

        // Asked every tick by the move, on every client.
        public void TakeGun() => takenAt = Main.GameUpdateCount + 2;

        public bool GunTaken => takenAt > Main.GameUpdateCount;

        // The other gun of a pair points this way, for its shot (the shooter's screen).
        public void PointOther(float aim, int ticks)
        {
            otherAim = aim;
            otherUntil = Main.GameUpdateCount + (uint)ticks;
        }

        public float? OtherAim => otherUntil > Main.GameUpdateCount ? otherAim : null;

        // ---- the dodge ----------------------------------------------------------------------------

        public void Dodge(int ticks) => dodgeUntil = Main.GameUpdateCount + (uint)ticks;

        // One blow went by: read once, by the kata that wants to know.
        public bool Dodged { get; set; }

        public override bool FreeDodge(Player.HurtInfo info)
        {
            if (dodgeUntil <= Main.GameUpdateCount)
            {
                return false;
            }

            Player.SetImmuneTimeForAllTypes(16);
            Dodged = true;
            return true;
        }

        // ---- the shadow ---------------------------------------------------------------------------

        public bool Hidden => still >= Suppressor.VanishTicks;

        // The shot out of it: the shadow is gone with it.
        public void Reveal() => kept = false;

        // It killed: nobody saw where it came from.
        public void StayHidden()
        {
            kept = true;
            still = Suppressor.VanishTicks;
        }

        public override void PostUpdateEquips()
        {
            if (Hidden)
            {
                Player.aggro -= Suppressor.ShadowAggro;
            }
        }

        public override void PostUpdate()
        {
            bool waits = !Player.dead && Player.HeldItem?.ModItem is Suppressor;

            if (!waits || Player.itemAnimation > 0 && !kept)
            {
                still = 0;
                kept = false;
            }
            else if (++still == Suppressor.VanishTicks)
            {
                ParticleBursts.Puff(Player.Center, new Color(52, 42, 74), 7, 34);
            }

            faded = MathHelper.Lerp(faded, Hidden ? 1f : 0f, Hidden ? 0.12f : 0.4f);
        }

        public override void DrawEffects(PlayerDrawSet drawInfo, ref float r, ref float g, ref float b, ref float a, ref bool fullBright)
        {
            if (faded < 0.02f || drawInfo.shadow != 0f)
            {
                return;
            }

            // a shape of dusk: nearly gone, and what is left leans to violet
            float left = 1f - 0.72f * faded;
            r *= left * (1f - 0.35f * faded);
            g *= left * (1f - 0.45f * faded);
            b *= left;
            a *= left;
        }
    }
}
