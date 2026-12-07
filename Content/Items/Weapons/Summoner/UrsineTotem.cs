using Terraria.ID;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // A keepsake of the old pack (D-053): the bear went back to the wild, and this staff summons
    // nothing. Every summon comes from taming now (TamingGlobalNPC, the Tamer's Whistle).
    public class UrsineTotem : BeastStaff
    {
        public override void SetDefaults() =>
            SetStaffDefaults(38, 34, ItemRarityID.Pink, mana: 12);
    }
}
