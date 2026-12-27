using System.Collections.Generic;
using System.IO;
using System.Linq;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories.Wings
{
    // THE TERRASPARK BOOTS AND A PAIR OF WINGS IN ONE SLOT (D-099, 2026-12-27; the owner: "despues de las
    // terraspark las puedas juntar con alas y crear un accesorio junto").
    //
    // ANY pair of wings: the game's, Eternia's or another mod's. The one it was made with goes with it (carried), and what it does
    // is done by the game itself, by wearing the two of them from here: the boots' and the wings' own effects, flight, looks and
    // sounds, whatever they are, and not a copy of their numbers that could go out of date (D-032). Neither goes on beside it: the
    // game refuses two pairs of wings, and this refuses the boots.
    //
    // Joined again with another pair it gives back the one it had, so no pair is ever lost in it.
    public class WingedTerrasparkBoots : EterniaAccessory
    {
        public const string AnyWings = "EterniaAnyWings";

        public override string Texture => "ETERNIA/Content/Items/Accessories/Wings/WingedTerrasparkBoots";

        // The pair joined to it, as it was, reforge and all. Null in one that nobody made: the crafting list's, Journey Mode's.
        [CloneByReference]
        private Item carried;

        private static Item Boots => ContentSamples.ItemsByType[ItemID.TerrasparkBoots];

        // What it flies with: a clean one of the pair it carries. (With none, or one whose mod is gone, the plainest.)
        public Item Wings => ContentSamples.ItemsByType[carried is { IsAir: false, wingSlot: > 0 } ? carried.type : ItemID.AngelWings];

        public override void SetDefaults()
        {
            SetAccessoryDefaults(ItemRarityID.Yellow, 2000);
            Item.shoeSlot = ArmorIDs.Shoe.TerrasparkBoots;
            Item.wingSlot = ArmorIDs.Wing.AngelWings;
        }

        // The slot is the game's own mark of what it is: two pairs never go together, and a vanity slot shows them.
        private void Carry(Item wings)
        {
            carried = wings is { IsAir: false } ? wings : null;
            Item.wingSlot = Wings.wingSlot;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.ApplyEquipFunctional(Boots, hideVisual);
            player.ApplyEquipFunctional(Wings, hideVisual);

            // Two of these are the same item to the game, whatever they carry: the others are told when the pair changes.
            ClassWingPlayer own = player.GetModPlayer<ClassWingPlayer>();

            if (player.whoAmI == Main.myPlayer && own.Joined != Wings.type)
            {
                own.Joined = Wings.type;
                Item.NetStateChanged();
            }
        }

        // (one of the game's pairs shows more than its wings)
        public override void UpdateVisibleAccessory(Player player, bool hideVisual)
        {
            int slot = System.Array.IndexOf(player.armor, Item);

            if (slot >= 0 && !hideVisual)
            {
                player.UpdateVisibleAccessory(slot, Wings);
            }
        }

        public override void UpdateVanity(Player player)
        {
            player.ApplyEquipVanity(Boots);
            player.ApplyEquipVanity(Wings);
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            equippedItem.type != ItemID.TerrasparkBoots && incomingItem.type != ItemID.TerrasparkBoots;

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int at = tooltips.FindLastIndex(line => line.Mod == "Terraria" && line.Name.StartsWith("Tooltip")) + 1;

            if (at == 0)
            {
                return;
            }

            if (carried == null)
            {
                tooltips.Insert(at, new TooltipLine(Mod, "Joined", this.GetLocalizedValue("NoWings")));
                return;
            }

            tooltips.Insert(at++, new TooltipLine(Mod, "Joined", this.GetLocalization("Joined").Format(carried.wingSlot > 0 ? carried.Name : Wings.Name)));
            var does = Lang.GetTooltip(Wings.type);

            for (int i = 0; i < does.Lines; i++)
            {
                tooltips.Insert(at++, new TooltipLine(Mod, "Joined" + i, does.GetLine(i)));
            }
        }

        public override void SaveData(TagCompound tag)
        {
            if (carried != null)
            {
                tag["wings"] = ItemIO.Save(carried);
            }
        }

        public override void LoadData(TagCompound tag) => Carry(tag.ContainsKey("wings") ? ItemIO.Load(tag.GetCompound("wings")) : null);

        public override void NetSend(BinaryWriter writer) => ItemIO.Send(carried ?? new Item(), writer, writeStack: true);

        public override void NetReceive(BinaryReader reader) => Carry(ItemIO.Receive(reader, readStack: true));

        public override void AddRecipes()
        {
            // (the three Souls are the Avenger Emblem's: a slot is worth as much)
            CreateRecipe()
                .AddIngredient(ItemID.TerrasparkBoots)
                .AddRecipeGroup(AnyWings)
                .AddIngredient(ItemID.SoulofMight, 5)
                .AddIngredient(ItemID.SoulofSight, 5)
                .AddIngredient(ItemID.SoulofFright, 5)
                .AddTile(TileID.TinkerersWorkbench)
                .AddOnCraftCallback(Join)
                .DisableDecraft()
                .Register();

            CreateRecipe()
                .AddIngredient(Type)
                .AddRecipeGroup(AnyWings)
                .AddTile(TileID.TinkerersWorkbench)
                .AddOnCraftCallback(Join)
                .DisableDecraft()
                .Register();
        }

        // Runs on the maker's own client, with copies of what was spent.
        private static void Join(Recipe recipe, Item made, List<Item> spent, Item stack)
        {
            Item wings = spent.FirstOrDefault(item => item.wingSlot > 0 && item.ModItem is not WingedTerrasparkBoots);
            WingedTerrasparkBoots before = spent.Select(item => item.ModItem).OfType<WingedTerrasparkBoots>().FirstOrDefault();

            if (before != null)
            {
                // another pair on the same boots: they keep their reforge, and what they had comes off
                made.ResetPrefix();
                made.Prefix(before.Item.prefix);

                if (before.carried != null)
                {
                    Main.LocalPlayer.QuickSpawnItem(new EntitySource_Misc("WingedTerrasparkBoots"), before.carried);
                }
            }

            ((WingedTerrasparkBoots)made.ModItem).Carry(wings?.Clone());
        }
    }
}
