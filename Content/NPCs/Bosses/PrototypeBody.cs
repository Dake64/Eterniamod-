using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Eternia.Content.NPCs.Bosses
{
    // A BODY IN PIECES, hung from joints that are posed every tick (D-079, D-097): what the fight needs of it,
    // whoever's it is. PrototypeRig is Prototype-01's (two arms, seen from the side); PrototypeWholeRig is
    // Prototype-02's (eight, seen from the front). PrototypeBoss.AI lets it go (Relax), its form poses it, and
    // then it works out its joints (Tick) on every machine; PreDraw draws it.
    public abstract class PrototypeBody
    {
        // The star in its chest: what the attacks, the core's light and the Gunslinger's spot are placed from.
        public abstract Vector2 Soul { get; }

        // How far under the core its lowest foot is now.
        public abstract float FootDrop { get; }

        // Its feet are on something (PrototypeBoss.Stand).
        public abstract bool Grounded { get; set; }

        // How hard it trembles as it is drawn, in pixels, and the whole of it turned over, radians on the screen.
        public abstract float Shake { get; set; }
        public abstract float Roll { get; set; }

        // Ready for the next tick's orders: what the form does not ask for again is let go.
        public abstract void Relax();

        public abstract void Tick();

        // Somewhere on it, for the embers it sheds.
        public abstract Vector2 RandomSpot();

        // What this frame is drawn with, then the body, or a fading copy of it 'offset' away in one colour of
        // light (turned: facing the other way).
        public abstract void Begin(SpriteBatch spriteBatch, Vector2 screenPos, Color bodyTint, float bodyOpacity, float glowPower);
        public abstract void DrawBody();
        public abstract void DrawEcho(Vector2 offset, Color colour, bool turned = false);
    }
}
