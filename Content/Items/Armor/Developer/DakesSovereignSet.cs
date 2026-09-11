using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Armor.Developer
{
    // DAKE'S SOVEREIGN SET -- the developer's vanity set. Vanity only: no defense, no stats.
    //
    // It follows vanilla's developer-set rules: it drops from any Expert treasure bag at 1 in 20
    // (see DeveloperSetDropGlobalItem), it is not craftable, and it exists to make one person
    // recognisable. The brief was "que genere miedo... el señor de todo": a crowned full helm
    // with nothing behind the visor but two ember slits, blackened iron, old blood, bone claws,
    // and a torn cape. Wearing all three: a shadow trail, dark flame, and a dim red light.
    //
    // The art is drawn at Terraria's real pixel scale (2x2 texture pixels per art pixel, see
    // tools/gen_devset.ps1) on the game's own pose masks, so it sits on the body in every frame.
    [AutoloadEquip(EquipType.Head)]
    public class DakesSovereignCrown : ModItem
    {
        private static Asset<Texture2D> glow;

        public override void SetStaticDefaults()
        {
            if (Main.dedServ)
            {
                return;
            }

            // A full helm: the wearer's face and hair never show through the visor.
            ArmorIDs.Head.Sets.DrawHead[Item.headSlot] = false;
            glow = ModContent.Request<Texture2D>("ETERNIA/Content/Items/Armor/Developer/DakesSovereignCrown_Head_Glow");
        }

        public override void Unload() => glow = null;

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 30;
            Item.rare = ItemRarityID.Expert;
            Item.expert = true;
            Item.vanity = true;
            Item.value = Item.sellPrice(gold: 5);
        }

        // The eyes and the brow gem burn regardless of light: the glow sheet is the head sheet's
        // ember pixels alone, added as a second, fullbright DrawData right after the helm.
        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            if (glow == null || drawInfo.shadow != 0f)
            {
                return true;
            }

            DrawData ember = drawData;
            ember.texture = glow.Value;
            ember.color = Color.White;
            drawInfo.DrawDataCache.Add(drawData);
            drawInfo.DrawDataCache.Add(ember);
            return false;
        }
    }

    [AutoloadEquip(EquipType.Body)]
    public class DakesSovereignMantle : ModItem
    {
        public override void Load()
        {
            if (Main.dedServ)
            {
                return;
            }

            // The cape is a Back equip drawn behind the body, registered by hand: AutoloadEquip
            // only covers the piece's own slot type.
            EquipLoader.AddEquipTexture(Mod, "ETERNIA/Content/Items/Armor/Developer/DakesSovereignMantle_Back", EquipType.Back, this);
        }

        public override void SetStaticDefaults()
        {
            if (Main.dedServ)
            {
                return;
            }

            int body = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
            int back = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Back);

            // The sheet draws the arms itself (vambraces and clawed gauntlets), so the skin arms
            // must not show through, and the cape comes with the mantle.
            ArmorIDs.Body.Sets.HidesArms[body] = true;
            ArmorIDs.Body.Sets.HidesTopSkin[body] = true;
            ArmorIDs.Body.Sets.IncludedCapeBack[body] = back;
            ArmorIDs.Body.Sets.IncludedCapeBackFemale[body] = back;
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 30;
            Item.rare = ItemRarityID.Expert;
            Item.expert = true;
            Item.vanity = true;
            Item.value = Item.sellPrice(gold: 5);
        }

        public override bool IsVanitySet(int head, int body, int legs) =>
            head == EquipLoader.GetEquipSlot(Mod, nameof(DakesSovereignCrown), EquipType.Head) &&
            legs == EquipLoader.GetEquipSlot(Mod, nameof(DakesSovereignGreaves), EquipType.Legs);

        // Afterimages, the way the Shadow set does it: the figure smears when it moves.
        public override void ArmorSetShadows(Player player) =>
            player.armorEffectDrawShadow = true;

        // Dark flame crawling up from the cape, and a red glow that never gets bright.
        public override void UpdateVanitySet(Player player)
        {
            Lighting.AddLight(player.Center, 0.42f, 0.10f, 0.06f);

            if (Main.rand.NextBool(5))
            {
                Vector2 at = player.Center + new Vector2(-player.direction * Main.rand.NextFloat(2f, 12f), Main.rand.NextFloat(-6f, 18f));
                Dust d = Dust.NewDustPerfect(at, DustID.Shadowflame, new Vector2(0f, -Main.rand.NextFloat(0.6f, 1.6f)), 120, default, Main.rand.NextFloat(0.9f, 1.4f));
                d.noGravity = true;
            }

            if (Main.rand.NextBool(14))
            {
                Dust ember = Dust.NewDustPerfect(player.Center + new Vector2(player.direction * 6f, -10f), DustID.Torch, new Vector2(player.direction * 0.4f, -0.8f), 80, default, 0.9f);
                ember.noGravity = true;
            }
        }
    }

    [AutoloadEquip(EquipType.Legs)]
    public class DakesSovereignGreaves : ModItem
    {
        public override void SetStaticDefaults()
        {
            if (Main.dedServ)
            {
                return;
            }

            ArmorIDs.Legs.Sets.HidesBottomSkin[Item.legSlot] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 30;
            Item.rare = ItemRarityID.Expert;
            Item.expert = true;
            Item.vanity = true;
            Item.value = Item.sellPrice(gold: 5);
        }
    }
}
