using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // POST-GOLEM -- GUNSLINGER (the law), the last rung and the definitive set before the Moon Lord
    // (2026-10-07, the Gunslinger pass): Shroomite, the Ranger's own bar, and Nullsteel, Sunhawk's
    // and Quintessence's rung. The Duelist SEES the points, the Rig keeps the RHYTHM; the Marshal is
    // THE CALLED SHOT -- the one bullet the class aims with its key, the Dead Eye shot, hits harder
    // still, and its verb holds longer. The law does not miss.
    //
    // A tall pale hat with the star pinned to it, a gold harness under a long bone-white duster that
    // falls behind, and spurred boots: high noon.
    [AutoloadEquip(EquipType.Head)]
    public class MarshalHat : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/MarshalHat";

        // A wide-brim hat: hat hair, the way vanilla hats do it.
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            if (!Main.dedServ)
            {
                ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true;
            }
        }

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 13, rare: ItemRarityID.Cyan, valueSilver: 320);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Ranged) += 0.12f;
            player.GetCritChance(DamageClass.Ranged) += 6f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<MarshalDuster>() &&
            legs.type == ModContent.ItemType<MarshalSpurs>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "Dead Eye's called shot hits 50% harder, and the verb it does lasts 50% longer";

            var gunslinger = player.GetModPlayer<GunslingerPlayer>();

            if (!gunslinger.IsActiveGunslinger())
            {
                return;
            }

            gunslinger.AccCalledDamage += 0.50f;
            gunslinger.AccCalledMult += 0.50f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<GunslingerRigHelm>(1)
                .AddIngredient(ItemID.ShroomiteBar, 6)
                .AddIngredient<NullsteelBar>(6)
                .AddIngredient(ItemID.SoulofFright, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class MarshalDuster : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/MarshalDuster";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 17, rare: ItemRarityID.Cyan, valueSilver: 400);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Ranged) += 0.14f;
            player.ammoCost80 = true;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<GunslingerRigChest>(1)
                .AddIngredient(ItemID.ShroomiteBar, 8)
                .AddIngredient<NullsteelBar>(8)
                .AddIngredient(ItemID.SoulofFright, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class MarshalSpurs : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/MarshalSpurs";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 13, rare: ItemRarityID.Cyan, valueSilver: 320);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Ranged) += 8f;
            player.moveSpeed += 0.10f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<GunslingerRigGreaves>(1)
                .AddIngredient(ItemID.ShroomiteBar, 7)
                .AddIngredient<NullsteelBar>(7)
                .AddIngredient(ItemID.SoulofFright, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}
