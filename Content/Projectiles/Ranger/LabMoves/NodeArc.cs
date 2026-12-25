using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Projectiles.Ranger.LabMoves
{
    // FROM NODE TO NODE, AND TO THE FOE (D-077, 2026-12-24): a bead of the Tesla Repeater, thrown by its nodes. ai[2] the foe
    // at its end (index plus one; 0: another node is there, and it strikes nobody).
    public class NodeArc : LabRay
    {
        private static readonly Color[] Tones = { Color.White, new Color(188, 232, 255), new Color(92, 160, 255), new Color(38, 48, 150) };

        protected override int Lasts => 12;

        protected override int MostFoes => 1;

        protected override float Wide => 30f;

        public override bool? CanHitNPC(NPC target) => target.whoAmI + 1 == (int)Carries ? base.CanHitNPC(target) : false;

        protected override void Begins()
        {
            if (Carries > 0f)
            {
                SoundEngine.PlaySound(SoundID.Item93 with { Volume = 0.28f, Pitch = 0.5f, MaxInstances = 4 }, End);
                ShotFx.Crackle(End, Tones[1], 2, 18f);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            SpellArt.Lightning(Projectile.Center, End, 5f * (0.4f + 0.6f * Fade), Projectile.identity * 17 + Age / 3 * 5, 30f, 0.25f, Tones, Math.Min(1f, Fade * 1.8f));
            return false;
        }
    }
}
