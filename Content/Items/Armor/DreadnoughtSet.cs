using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // AFTER GOLEM -- TECH SUMMONER (the arsenal), the last rung of the ladder (2026-12-10, step 6 of
    // D-054): Beetle Husks (Golem, the temple's machine), Nullsteel (the top of Eternia's ore ladder)
    // and Souls of Fright (Skeletron Prime, the mechanical one). The Salvager fills the bar and the
    // Exoframe holds the suit; the Dreadnought is the war machine itself -- two more drones out, and
    // the suit's weapon and its turrets hit 15% harder.
    //
    // Inert for any other class -- the pieces' own bonuses are plain Summoner power (slots and summon
    // damage), as every ladder's are; only the set bonus is the subclass's, and it gates on being one.
    // A machine's head, a box wider than the skull with one red eye burning in a dark slot, a steel
    // grille for a jaw, a sensor fin and an exhaust stub; heavy gunmetal pauldrons and tassets: the
    // war machine, not the scrapyard (Salvager) nor the engineer's frame (Exoframe).
    [AutoloadEquip(EquipType.Head)]
    public class DreadnoughtHelm : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/DreadnoughtHelm";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 11, rare: ItemRarityID.Cyan, valueSilver: 320);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.maxMinions += 1;
            player.GetDamage(DamageClass.Summon) += 0.12f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<DreadnoughtChassis>() &&
            legs.type == ModContent.ItemType<DreadnoughtGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "+2 minion slots, and the suit's weapon and its turrets hit 10% harder";

            var tech = player.GetModPlayer<TechSummonerPlayer>();

            if (!tech.IsActiveTechSummoner())
            {
                return;
            }

            player.maxMinions += 2;
            tech.AccSuitDamage += 0.10f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<ExoframeHelm>(1)
                .AddIngredient(ItemID.BeetleHusk, 4)
                .AddIngredient<NullsteelBar>(6)
                .AddIngredient(ItemID.SoulofFright, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class DreadnoughtChassis : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/DreadnoughtChassis";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 15, rare: ItemRarityID.Cyan, valueSilver: 400);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.maxMinions += 1;
            player.GetDamage(DamageClass.Summon) += 0.14f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<ExoframeChest>(1)
                .AddIngredient(ItemID.BeetleHusk, 6)
                .AddIngredient<NullsteelBar>(8)
                .AddIngredient(ItemID.SoulofFright, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class DreadnoughtGreaves : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/DreadnoughtGreaves";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 11, rare: ItemRarityID.Cyan, valueSilver: 320);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Summon) += 0.08f;
            player.moveSpeed += 0.10f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<ExoframeGreaves>(1)
                .AddIngredient(ItemID.BeetleHusk, 4)
                .AddIngredient<NullsteelBar>(6)
                .AddIngredient(ItemID.SoulofFright, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}
