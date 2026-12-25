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
    // THE SPARK CARBINE'S THUNDER (D-077, 2026-12-24): all you gathered by running, let go. From the prongs to a foe, and
    // from foe to foe. ai[2] the foe at its end (index plus one): it strikes only that one.
    public class StaticBolt : LabRay
    {
        private static readonly Color[] Tones = { Color.White, new Color(255, 244, 150), new Color(240, 186, 40), new Color(96, 74, 176) };

        protected override int MostFoes => 1;

        protected override float Wide => 30f;

        public override bool? CanHitNPC(NPC target) => target.whoAmI + 1 == (int)Carries ? base.CanHitNPC(target) : false;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.4f, Pitch = 0.3f, MaxInstances = 3 }, End);
            ShotFx.Crackle(End, Tones[1], 4, 30f, 12);
            ParticleBursts.Flash(End, Tones[1], 1, 3, 9);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // it jumps: another way every few ticks
            SpellArt.Lightning(Projectile.Center, End, 7f * (0.4f + 0.6f * Fade), Projectile.identity * 31 + Age / 4 * 7, 44f, 0.4f, Tones, Math.Min(1f, Fade * 1.8f));
            return false;
        }
    }
}
