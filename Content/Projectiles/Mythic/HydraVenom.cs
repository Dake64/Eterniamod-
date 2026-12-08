using Microsoft.Xna.Framework;

using Terraria.ID;

namespace Eternia.Content.Projectiles.Mythic
{
    // The Hydra's venom: a green glob spat in an arc that falls (tools/gen_mythics.ps1).
    public class HydraVenom : MythicShot
    {
        protected override int Size => 14;
        protected override Color Glow => new Color(120, 255, 120);
        protected override int DustType => DustID.Venom;
        protected override float Gravity => 0.12f;
        protected override int PlayerDebuff => BuffID.Venom;
        protected override int PlayerDebuffTicks => 240;
    }
}
