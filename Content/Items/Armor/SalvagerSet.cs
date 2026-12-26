using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // EARLY HARDMODE -- TECH SUMMONER (the scrap), the first rung of the ladder (2026-12-10, step 6 of
    // D-054): the first bars the Wall of Flesh opens, the damaged circuits the world's machines leave,
    // and Souls of Night. A freshly promoted Tech Summoner has to LEARN the scrap -- fight, run over the
    // pieces, ASSEMBLE -- so this set fills the bar faster and pulls the pieces in from farther.
    // The Exoframe holds the suit; the Dreadnought is the arsenal.
    //
    // Inert for any other class -- the pieces' own bonuses are plain Summoner power (slots and summon
    // damage), as every ladder's are; only the set bonus is the subclass's, and it gates on being one.
    // A welder's mask flipped down over the face, hazard-yellow and scorched, its dark lens catching
    // the arc's blue, over a leather cap; a soot-black leather rig and strapped boots: the scrapyard,
    // not the engineer's frame (Exoframe) nor the war machine (Dreadnought).
    [AutoloadEquip(EquipType.Head)]
    public class SalvagerMask : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/SalvagerMask";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 6, rare: ItemRarityID.Pink, valueSilver: 150);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.maxMinions += 1;
            player.GetDamage(DamageClass.Summon) += 0.06f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<SalvagerRig>() &&
            legs.type == ModContent.ItemType<SalvagerBoots>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "Scrap fills the bar 25% faster, and it flies to you from 50% farther";

            var tech = player.GetModPlayer<TechSummonerPlayer>();

            if (!tech.IsActiveTechSummoner())
            {
                return;
            }

            tech.AccScrapGainMult *= 1.25f;
            tech.AccMagnetMult *= 1.5f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<PackmasterHood>(1)
                .AddRecipeGroup("EterniaAdamantite", 7)
                .AddIngredient<DamagedCircuit>(8)
                .AddIngredient(ItemID.SoulofNight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class SalvagerRig : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/SalvagerRig";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 9, rare: ItemRarityID.Pink, valueSilver: 200);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.maxMinions += 1;
            player.GetDamage(DamageClass.Summon) += 0.08f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<PackmasterChest>(1)
                .AddRecipeGroup("EterniaAdamantite", 10)
                .AddIngredient<DamagedCircuit>(12)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class SalvagerBoots : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/SalvagerBoots";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 7, rare: ItemRarityID.Pink, valueSilver: 150);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetAttackSpeed(DamageClass.Summon) += 0.06f;
            player.moveSpeed += 0.08f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<PackmasterLeggings>(1)
                .AddRecipeGroup("EterniaAdamantite", 8)
                .AddIngredient<DamagedCircuit>(10)
                .AddIngredient(ItemID.SoulofNight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}
