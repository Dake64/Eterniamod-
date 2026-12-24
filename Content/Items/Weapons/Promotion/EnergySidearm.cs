using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Promotion
{
    // The Energy Gunner's promotion weapon (D-051, step 5): a REAL energy gun now -- it fired plain
    // bullets and never heated. No ammo, an energy bolt, its heat by the 5-second rule (6.7 a
    // shot), and its signature: it pings the moment the heat reaches the Discharge, so the first
    // gun teaches the key.
    // IEnergyWeapon's other knobs keep their defaults.
    public class EnergySidearm : SubclassLockedItem, IEnergyWeapon, IHeldWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public Vector2 HeldGrip => new Vector2(11f, 17f);

        public Vector2 HeldMuzzle => new Vector2(40f, 9f);

        public float HeldRecoil => 0.2f;

        public float HeldKickback => 3.0f;

        protected override string RequiredSubclass => "Energy Gunner";

        protected override string TexturePath =>
            "ETERNIA/Content/Items/Weapons/Promotion/EnergySidearm";

        public float HeatPerShot => 6.7f;

        public int BoltsPerShot => 1;

        public bool PingsWhenReady => true;

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 26;
            Item.damage = 32;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item91; // energy zap
            Item.useAmmo = AmmoID.None;     // reactor-powered, no ammo
            Item.shoot = ModContent.ProjectileType<SidearmBolt>(); // its own shot (D-065)
            Item.shootSpeed = 12f;
            Item.autoReuse = true;
        }
    }
}
