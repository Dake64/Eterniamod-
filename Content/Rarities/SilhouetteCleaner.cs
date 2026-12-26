using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.Rarities
{
    // Gives back the outlines' textures when the mod is unloaded, on the thread that owns them.
    public class SilhouetteCleaner : ModSystem
    {
        public override void Unload()
        {
            if (!Main.dedServ)
            {
                Main.QueueMainThreadAction(Silhouette.Forget);
            }
        }
    }
}
