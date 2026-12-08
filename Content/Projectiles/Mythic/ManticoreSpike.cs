using Microsoft.Xna.Framework;

using Terraria.ID;

namespace Eternia.Content.Projectiles.Mythic
{
    // The Manticore's tail spike: straight and fast, a venom-green tip that poisons (tools/gen_mythics.ps1).
    public class ManticoreSpike : MythicShot
    {
        protected override int Frames => 1;
        protected override int Size => 10;
        protected override Color Glow => new Color(150, 255, 110);
        protected override int DustType => DustID.Poisoned;
        protected override int PlayerDebuff => BuffID.Poisoned;
        protected override int PlayerDebuffTicks => 300;
    }
}
