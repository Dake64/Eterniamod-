using Terraria.ID;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // A keepsake of the old pack (D-053): the boar went back to the wild, and this staff summons
    // nothing. Every summon comes from taming now (TamingGlobalNPC, the Tamer's Whistle).
    public class BoarhideTotem : BeastStaff
    {
        public override void SetDefaults() =>
            SetStaffDefaults(12, 34, ItemRarityID.Blue);
    }
}
