using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // HARDMODE -- ARCHER (the rhythm), the middle rung of the ladder. Stalker feeds the PREY,
    // Sunhawk is the EYE; this one is how OFTEN the Hawk's Eye opens: Concentration fills faster,
    // and the key rests less after the eye closes. Until 2026-10-02 (the Archer pass) it was
    // "Concentration charges 55% faster, and Perfect Shots hit 20% harder" -- the bar and the
    // eye's power at once, for anyone who wore it, and the only Archer set. It gates now, like
    // every rung of every ladder; the monocle'd hood wears a short hunter's cloak since, so it
    // no longer shares its cut with the Hunter's Garb.
    [AutoloadEquip(EquipType.Head)]
    public class HawkeyeGarbHood : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/HawkeyeGarbHood";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 12, rare: ItemRarityID.Lime, valueSilver: 240);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player) =>
            player.GetCritChance(DamageClass.Ranged) += 12f;

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<HawkeyeGarbChest>() &&
            legs.type == ModContent.ItemType<HawkeyeGarbLeggings>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus =
                "Concentration fills 40% faster, and after your Hawk's Eye closes the key rests 2 seconds less";

            var archer = player.GetModPlayer<ArcherPlayer>();

            if (!archer.IsActiveArcher())
            {
                return;
            }

            archer.AccFocusRegenMult *= 1.40f;
            archer.AccEyeRestCut += 120;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<StalkerCap>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 8)
                .AddIngredient(ItemID.SoulofSight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class HawkeyeGarbChest : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/HawkeyeGarbChest";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 15, rare: ItemRarityID.Lime, valueSilver: 300);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player) =>
            player.GetDamage(DamageClass.Ranged) += 0.14f;

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<StalkerJerkin>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 13)
                .AddIngredient(ItemID.SoulofSight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class HawkeyeGarbLeggings : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/HawkeyeGarbLeggings";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 12, rare: ItemRarityID.Lime, valueSilver: 240);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Ranged) += 6f;
            player.moveSpeed += 0.08f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<StalkerLeggings>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 10)
                .AddIngredient(ItemID.SoulofSight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}
