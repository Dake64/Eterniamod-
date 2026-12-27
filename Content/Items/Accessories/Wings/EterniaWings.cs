using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Systems;

namespace Eternia.Content.Items.Accessories.Wings
{
    // THE WINGS (D-096, 2026-12-27). Two pairs a class -- early Hardmode, after Plantera -- and one that is all of them. How they
    // fly is a vanilla pair's of the same stage, read from tModLoader.dll (flight time in ticks, speed, acceleration):
    //   the first step     Angel and Demon Wings  100, 6.25, 1
    //   the second         Beetle, Spectre        170, 7.5,  1
    //   the Fourfold       Solar, Stardust        180, 9,    2.5
    // What they do besides is their class's (ClassWingPlayer). The art is tools/gen_trinkets.js: the icon, <Name>_Wings.png (four
    // poses, the game's layout: shut, gliding, up, down) and its light alone, <Name>_Wings_Glow.png.
    public abstract class EterniaWings : EterniaAccessory
    {
        protected abstract WingStats Flight { get; }

        // 1, 2 or 3 (ClassWingPlayer).
        protected abstract int Step { get; }

        public override void SetStaticDefaults() => ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = Flight;

        // How they rise and catch a fall: the game's own for the first step, half way for the second, the Solar Wings' for the last.
        public override void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising, ref float maxCanAscendMultiplier,
            ref float maxAscentMultiplier, ref float constantAscend)
        {
            if (Step == 2)
            {
                (ascentWhenFalling, ascentWhenRising, maxCanAscendMultiplier, maxAscentMultiplier, constantAscend) = (0.65f, 0.12f, 0.75f, 2f, 0.115f);
            }
            else if (Step == 3)
            {
                (ascentWhenFalling, ascentWhenRising, maxCanAscendMultiplier, maxAscentMultiplier, constantAscend) = (0.85f, 0.15f, 1f, 3f, 0.135f);
            }
        }

        // Their light, over them and never dimmed (as EterniaArmor does).
        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            Texture2D glow = ArmorGlow.For(equipTexture);

            if (glow == null || drawInfo.shadow != 0f)
            {
                return true;
            }

            DrawData lit = drawData;
            lit.texture = glow;
            lit.color = Color.White * (drawData.color.A / 255f);
            drawInfo.DrawDataCache.Add(drawData);
            drawInfo.DrawDataCache.Add(lit);
            return false;
        }
    }
}
