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

namespace Eternia.Content.Projectiles.Ranger.EnergyMoves
{
    // ONE BOLT OF THE GREAT BALL (D-077, 2026-12-25): from it to one foe, and only to that one. ai[2] is the foe (index plus one).
    public class ThunderArc : LabMoves.LabRay
    {
        private static readonly Color[] Tones = { new Color(255, 255, 255), new Color(196, 230, 255), new Color(110, 164, 255), new Color(52, 66, 178) };

        protected override int Lasts => 12;

        protected override int MostFoes => 1;

        public override bool? CanHitNPC(NPC target) => target.whoAmI + 1 == (int)Projectile.ai[2] ? base.CanHitNPC(target) : false;

        // (it ends in the foe, wherever the foe has gone meanwhile)
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => true;

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone) => ParticleBursts.Sparks(target.Center, Tones[1], 5, 4f, 14);

        public override bool PreDraw(ref Color lightColor)
        {
            SpellArt.Lightning(Projectile.Center, End, 2.6f * Fade + 0.6f, Projectile.identity * 7 + Age / 3 * 13, 26f, 0.35f, Tones, Math.Min(1f, Fade * 1.6f));
            return false;
        }
    }
}
