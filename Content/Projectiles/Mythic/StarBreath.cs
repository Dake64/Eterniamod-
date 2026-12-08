using Microsoft.Xna.Framework;

using Terraria.ID;

namespace Eternia.Content.Projectiles.Mythic
{
    // The Star Dragon's breath: a spinning star that passes through walls (tools/gen_mythics.ps1).
    public class StarBreath : MythicShot
    {
        protected override int Size => 16;
        protected override Color Glow => new Color(150, 210, 255);
        protected override int DustType => DustID.YellowStarDust;
        protected override bool Spins => true;
        protected override bool ThroughWalls => true;
        protected override int Life => 100;
    }
}
