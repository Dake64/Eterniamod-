using Microsoft.Xna.Framework;

using Terraria.ID;

namespace Eternia.Content.Projectiles.Mythic
{
    // The Phoenix's flame: a flickering fireball that leaves hellfire (tools/gen_mythics.ps1).
    public class PhoenixFlame : MythicShot
    {
        protected override int Size => 16;
        protected override Color Glow => new Color(255, 150, 50);
        protected override int DustType => DustID.Torch;
        protected override bool ThroughWalls => true;
        protected override int Life => 90;
        protected override int PlayerDebuff => BuffID.OnFire3;
    }
}
