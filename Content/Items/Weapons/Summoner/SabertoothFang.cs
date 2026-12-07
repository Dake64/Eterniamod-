using Terraria.ID;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // A keepsake of the old pack (D-053): the sabertooth went back to the wild, and this staff summons
    // nothing. Every summon comes from taming now (TamingGlobalNPC, the Tamer's Whistle).
    public class SabertoothFang : BeastStaff
    {
        public override void SetDefaults() =>
            SetStaffDefaults(48, 30, ItemRarityID.Lime, mana: 14);
    }
}
