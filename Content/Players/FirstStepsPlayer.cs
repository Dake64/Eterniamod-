using Eternia.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.Players
{
    // Says the first steps in chat when you enter the world (see FirstSteps): the Eternal if
    // you have no class Soul yet, and any of the mod's keys that has no binding -- with the
    // real bindings, resolved right then.
    //
    // Not in OnEnterWorld itself: the Soul is an accessory and ActiveSoul is rebuilt from the
    // equipped items every frame, so at that instant EVERY character looks soulless and a
    // veteran would be told to go find the Eternal on every login. A second later the equips
    // have applied -- and the player is actually looking at the screen.
    public class FirstStepsPlayer : ModPlayer
    {
        private const int SayAfterTicks = 60;

        private int sayIn;

        public override void OnEnterWorld()
        {
            // Chat is the local screen's; only the player who just arrived hears their own.
            if (Player.whoAmI == Main.myPlayer)
            {
                sayIn = SayAfterTicks;
            }
        }

        public override void PostUpdate()
        {
            if (sayIn <= 0 || Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            if (--sayIn > 0)
            {
                return;
            }

            foreach ((string text, Color color) in FirstSteps.EntryLines(Player))
            {
                Main.NewText(text, color);
            }
        }
    }
}
