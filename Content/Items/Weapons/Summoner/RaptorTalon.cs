using Terraria.ID;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // A keepsake of the old pack (D-053): the raptor went back to the wild, and this staff summons
    // nothing. Every summon comes from taming now (TamingGlobalNPC, the Tamer's Whistle).
    public class RaptorTalon : BeastStaff
    {
        public override void SetDefaults() =>
            SetStaffDefaults(18, 30, ItemRarityID.Orange);
    }
}
