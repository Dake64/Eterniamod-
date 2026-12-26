using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // HARDMODE, AFTER THE MECHANICAL BOSSES -- GUNSLINGER (the rhythm), the middle rung of the
    // ladder (2026-10-07, the Gunslinger pass). The Duelist SEES the points; the Rig keeps the
    // RHYTHM: a point you hit scars 35% shorter -- the same points come back to you sooner. (It cut
    // Dead Eye's rest too until the balance pass made the called shot the class's payoff: every
    // second off the key is damage now, and the cuts are the Regulator's and the Holster's.) The
    // Hawkeye Garb's place in the Archer's ladder, and its bar: Chlorophyte.
    //
    // It was the Gunner's only set until 2026-10-07, from Shroomite, and its bonus was Momentum's
    // (50% faster, 50% slower to bleed): Dead Eye became a default state. Momentum is gone, and the
    // Marshal is the rung after Golem now.
    [AutoloadEquip(EquipType.Head)]
    public class GunslingerRigHelm : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/GunslingerRigHelm";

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
            SetArmorDefaults(defense: 12, rare: ItemRarityID.Lime, valueSilver: 240);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player) =>
            player.GetAttackSpeed(DamageClass.Ranged) += 0.10f;

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<GunslingerRigChest>() &&
            legs.type == ModContent.ItemType<GunslingerRigGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "A weak point you hit scars 35% shorter";

            var gunslinger = player.GetModPlayer<GunslingerPlayer>();

            if (!gunslinger.IsActiveGunslinger())
            {
                return;
            }

            gunslinger.AccScarMult *= 0.65f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<DuelistTricorne>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 8)
                .AddIngredient(ItemID.SoulofMight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class GunslingerRigChest : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/GunslingerRigChest";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 15, rare: ItemRarityID.Lime, valueSilver: 300);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player) =>
            player.GetDamage(DamageClass.Ranged) += 0.14f;

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<DuelistCoat>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 13)
                .AddIngredient(ItemID.SoulofMight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class GunslingerRigGreaves : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/GunslingerRigGreaves";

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
                .AddIngredient<DuelistBoots>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 10)
                .AddIngredient(ItemID.SoulofMight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}
