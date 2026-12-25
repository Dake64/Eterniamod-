using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Ranger.GunMoves
{
    // THE MYTHRIL RIPPER'S CYLINDER (D-077, 2026-12-24), seen by the one who shoots: six chambers over the head, a round
    // in each until it is fired. While it fills, a hand of light goes round it, and there is a bright stretch
    // on the way: press the right button there, and it is shut with a golden round in it.
    public class GunCylinder : GunSpell
    {
        private static readonly Color Steel = new Color(168, 208, 206);
        private static readonly Color Mythril = new Color(78, 164, 158);
        private static readonly Color Deep = new Color(32, 74, 88);
        private static readonly Color Dark = new Color(16, 28, 44);
        private static readonly Color Brass = new Color(240, 188, 90);
        private static readonly Color Gold = new Color(255, 240, 150);

        private float turned;

        protected override int Lasts => 30;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        protected override void Lives()
        {
            Projectile.Center = Owner.Top - new Vector2(0f, 30f * Owner.gravDir);

            if (!Mine || Owner.dead || Owner.HeldItem.ModItem is not MythrilRipper gun)
            {
                return;
            }

            Projectile.timeLeft = 10;
            float to = gun.Filling > 0f ? turned + 0.5f : (MythrilRipper.Rounds - gun.Left) * MathHelper.TwoPi / MythrilRipper.Rounds;
            turned = gun.Filling > 0f ? to : turned + MathHelper.WrapAngle(to - turned) * 0.35f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Mine || Owner.HeldItem.ModItem is not MythrilRipper gun)
            {
                return false;
            }

            Vector2 at = Projectile.Center;
            float filling = gun.Filling;
            float fade = Math.Min(1f, Projectile.timeLeft / 8f) * 0.95f;
            SpellArt.Fill(at, 17f, 17f, (dx, dy) =>
            {
                float r = (float)Math.Sqrt(dx * dx + dy * dy);

                if (r > 15f)
                {
                    return r < 16.6f ? Dark : Color.Transparent;
                }

                float angle = (float)Math.Atan2(dy, dx) - turned;
                float slot = MathHelper.TwoPi / MythrilRipper.Rounds;
                int which = (int)Math.Floor((angle + MathHelper.PiOver2) / slot + 0.5f);
                float centre = which * slot - MathHelper.PiOver2 + turned;
                float cx = dx - (float)Math.Cos(centre) * 9f, cy = dy - (float)Math.Sin(centre) * 9f;
                float hole = cx * cx + cy * cy;
                which = ((which % MythrilRipper.Rounds) + MythrilRipper.Rounds) % MythrilRipper.Rounds;

                if (hole < 13f)
                {
                    bool loaded = filling <= 0f && which >= MythrilRipper.Rounds - gun.Left;
                    bool golden = gun.Golden && which == MythrilRipper.Rounds - gun.Left;
                    return !loaded ? Dark : hole < 3f ? (golden ? Color.White : Deep) : golden ? Gold : Brass;
                }

                return r < 2.6f ? Dark : dx + dy < -6f ? Steel : r > 13f ? Deep : Mythril;
            }, fade);

            if (filling <= 0f)
            {
                return false;
            }

            // the way round: from the top; the bright stretch, and the hand
            const float Top = -MathHelper.PiOver2;
            ArtCells.Begin();
            ArtCells.Band(at, 19f, 23.5f, Top, Top + MathHelper.TwoPi, (s, b) =>
                s >= MythrilRipper.GlintFrom && s <= MythrilRipper.GlintTo ? (gun.Fumbled ? Brass * 0.6f : Gold) : s < filling ? Mythril : Deep);
            Vector2 hand = (Top + MathHelper.TwoPi * filling).ToRotationVector2();
            ArtCells.Line(at + hand * 17f, at + hand * 26f, Color.White, 2);
            ArtCells.End(Color.White, Dark, fade);
            return false;
        }
    }
}
