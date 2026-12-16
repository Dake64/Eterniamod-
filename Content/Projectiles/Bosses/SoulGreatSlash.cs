using Microsoft.Xna.Framework;

namespace Eternia.Content.Projectiles.Bosses
{
    // The Soulforged Greatsaber's own crescent (D-065, 2026-12-13): Prototype-02's gold (D-057),
    // a great arc with a smaller one riding inside it, sparks peeling wider off its tips. It threw
    // the Sabre's arc until then; it inherits its flight and its strike (the same size, pierce and
    // cadence) and only looks its own. Drawn by tools/gen_slashes.ps1.
    public class SoulGreatSlash : SoulSlash
    {
        public override string Texture =>
            "ETERNIA/Content/Projectiles/Warrior/Slashes/SoulGreatSlash";

        protected override Color Glow => new(255, 205, 90);

        protected override float Reach => 26f;
    }
}