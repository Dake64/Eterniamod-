using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Promotion
{
    public class TrainingPistol : SubclassLockedItem, IOwnRound
    {
        // Its own round (D-065); it keeps the ammo's effect: the ammo's bullet wears it.
        public int Round => ModContent.ProjectileType<TrainingRound>();

        public bool ConvertsAmmo => false;

        protected override string RequiredSubclass => "Gunslinger";

        // Its own revolver (tools/gen_items.ps1, drawn with the Gunslinger's guns). Until 2026-12-05
        // it borrowed the Ranger Soul, so the game never showed the TrainingPistol.png beside it.
        protected override string TexturePath =>
            "ETERNIA/Content/Items/Weapons/Promotion/TrainingPistol";

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.damage = 30;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item11;
            Item.useAmmo = AmmoID.Bullet;
            Item.shoot = ProjectileID.Bullet;
            Item.shootSpeed = 11f;
            Item.autoReuse = true;
        }
    }
}
