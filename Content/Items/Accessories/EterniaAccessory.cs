using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Accessories
{
    // Base for every Eternia accessory. These are not "+10% damage" trinkets: each one reaches
    // into the SIGNATURE MECHANIC of its subclass (Temperature, Concentration, Momentum,
    // Ferocity, the Power Core...) and bends it, the same way the passive trees do. They are
    // crafted by combining a vanilla accessory with Eternia materials, so they read as upgrades
    // of gear you already know.
    public abstract class EterniaAccessory : ModItem
    {
        protected void SetAccessoryDefaults(int rare, int valueSilver)
        {
            Item.width = 26;
            Item.height = 26;
            Item.accessory = true;
            Item.rare = rare;
            Item.value = Item.sellPrice(silver: valueSilver);
        }
    }

    // Class-flavoured bases. They used to exist only to point every accessory at its class
    // Soul as placeholder art; each accessory now has its own icon, so what they carry is the
    // class relationship the set bonuses and progression checks read.
    public abstract class WarriorAccessory : EterniaAccessory
    {
    }

    public abstract class MageAccessory : EterniaAccessory
    {
    }

    public abstract class RangerAccessory : EterniaAccessory
    {
    }

    public abstract class SummonerAccessory : EterniaAccessory
    {
    }
}
