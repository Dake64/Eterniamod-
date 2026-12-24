using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Promotion
{
    public class TrainingPistol : SubclassLockedItem, IOwnRound, IHeldWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public Vector2 HeldGrip => new Vector2(11f, 19f);

        public Vector2 HeldMuzzle => new Vector2(44f, 9f);

        public float HeldRecoil => 0.3f;

        public float HeldKickback => 4.0f;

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
            Item.width = 44;
            Item.height = 28;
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
