using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Ranger
{    // PISTOL, early hardmode (mythril and Souls of Light). A heavy mythril revolver with a keen sight:
    // the weak points look 30% bigger to its bullets. 0.93x the Uzi (GunDps; the sight is the
    // Gunslinger's, not damage).
    public class MythrilRipper : GunnerGun
    {
        public const float SightBonus = 0.30f;

        public override GunFamily Family => GunFamily.Pistol;

        public override float SpotRadiusBonus => SightBonus;

        public override void SetDefaults() =>
            SetGunDefaults(40, 12, ItemRarityID.LightPurple, shootSpeed: 14f, knockBack: 2.5f);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaMythril", 12)
                .AddIngredient(ItemID.SoulofLight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}