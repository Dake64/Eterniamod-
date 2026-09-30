using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // PRE-HARDMODE -- the CURSED path's own set (2026-09-30), the rung before Hexbinder. The
    // owner asked whether the class had pre-hardmode armour -- it had only Emberweave, the plain
    // Mage's -- and approved this one: "+2 Cursed Energy a second" and Shadowflame on the curse
    // spells, "sin precio" (the curses are the accessories'). Forged from the evil biome, like the
    // curse weapons of the same stretch, so a Mage who took Dark Ritual dresses for the path.
    //
    // The pieces are plain Mage power for anyone, Emberweave's budget: defense 4/6/4, crit, damage,
    // speed, +40 maximum mana each (with Dark Ritual, +120 Cursed Energy). The set bonus needs the
    // Cursed Energy -- before the Wall no one is a Cursed Mage yet, so it gates on the Energy, not
    // on the promotion: +2 Energy a second (5 instead of 3 before the Wall), and every curse spell
    // leaves Shadowflame, the vanilla ones too (CurseSpellGlobalProjectile).
    //
    // A pointed hood whose veil hangs past the chin -- only the eyes show -- charcoal over bone.
    [AutoloadEquip(EquipType.Head)]
    public class RitualistHood : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/RitualistHood";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 4, rare: ItemRarityID.Blue, valueSilver: 60);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Magic) += 6f;
            player.statManaMax2 += 40;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<RitualistRobe>() &&
            legs.type == ModContent.ItemType<RitualistLeggings>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "With Cursed Energy: you regain 2 more a second, and your curse spells leave Shadowflame";

            var cursed = player.GetModPlayer<CursedMagePlayer>();

            if (!cursed.EnergyUnlocked)
            {
                return;
            }

            cursed.AccEnergyRegen += 2;
            cursed.RitualShadowflame = true;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddRecipeGroup("EterniaEvilBar", 10)
                .AddRecipeGroup("EterniaEvilScale", 6)
                .AddTile(TileID.Anvils)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class RitualistRobe : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/RitualistRobe";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 6, rare: ItemRarityID.Blue, valueSilver: 80);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.08f;
            player.statManaMax2 += 40;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddRecipeGroup("EterniaEvilBar", 14)
                .AddRecipeGroup("EterniaEvilScale", 10)
                .AddTile(TileID.Anvils)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class RitualistLeggings : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/RitualistLeggings";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 4, rare: ItemRarityID.Blue, valueSilver: 60);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.statManaMax2 += 40;
            player.moveSpeed += 0.08f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddRecipeGroup("EterniaEvilBar", 12)
                .AddRecipeGroup("EterniaEvilScale", 8)
                .AddTile(TileID.Anvils)
                .Register();
    }
}
