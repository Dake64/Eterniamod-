using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{    // PISTOL, early hardmode (mythril and Souls of Light). A heavy mythril revolver with a keen sight:
    // the weak points look 30% bigger to its bullets. 0.93x the Uzi (GunDps; the sight is the
    // Gunslinger's, not damage).
    public class MythrilRipper : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(21f, 21f);

        public override Vector2 HeldMuzzle => new Vector2(54f, 13f);

        public override float HeldRecoil => 0.18f;

        public override float HeldKickback => 5.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065); it keeps the ammo's effect: the ammo's bullet wears it.
        public override int Round => ModContent.ProjectileType<MythrilNeedle>();

        public const float SightBonus = 0.30f;

        public override GunFamily Family => GunFamily.Pistol;

        public override float SpotRadiusBonus => SightBonus;

        public override void SetDefaults()
        {
            SetGunDefaults(40, 12, ItemRarityID.LightPurple, shootSpeed: 14f, knockBack: 2.5f);
            Item.width = 54;
            Item.height = 30;
        }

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