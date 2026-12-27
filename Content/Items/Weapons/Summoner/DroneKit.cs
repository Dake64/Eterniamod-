using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Buffs;
using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // Base for every drone kit. You do not find these -- you ASSEMBLE them from parts you forged
    // (Chassis + Servo Core + Command Chip). Deploying the kit launches its drone.
    public abstract class DroneKit : ModItem, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): the drone held out level, nose to the cursor (it is drawn
        // that way, tools/weapons/DroneKits.js), pushed forward as it is launched, flashing nothing.
        public virtual Vector2 HeldGrip => new Vector2(Item.width * 0.35f, Item.height * 0.75f);

        public virtual Vector2 HeldMuzzle => new Vector2(Item.width, Item.height * 0.5f);

        public virtual bool HeldFlash => false;

        public virtual float HeldKickback => -3f;

        protected abstract int DroneType { get; }

        public override void ModifyTooltips(List<TooltipLine> tooltips) =>
            GunSignatures.AddLines(Mod, tooltips, SummonGestures.LeftOf(Name), SummonGestures.RightOf(Name), SummonSize.LineOf(DroneType));

        protected void SetKitDefaults(int damage, int useTime, int rare, int mana = 10)
        {
            Item.width = 38;
            Item.height = 38;
            Item.damage = damage;
            Item.DamageType = DamageClass.Summon;
            Item.mana = mana;
            Item.useTime = useTime;
            Item.useAnimation = useTime;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.sellPrice(silver: damage);
            Item.rare = rare;
            Item.UseSound = SoundID.Item92;
            Item.autoReuse = true;
            Item.shoot = DroneType;
            Item.shootSpeed = 10f;
        }

        public override bool Shoot(
            Player player,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int type,
            int damage,
            float knockback)
        {
            player.AddBuff(ModContent.BuffType<DroneMinionBuff>(), 2);

            Projectile drone = Projectile.NewProjectileDirect(
                source, position, velocity, type, damage, knockback, player.whoAmI);

            // The kit's own damage: the drone adds your summon bonuses every tick (a minion's damage is
            // rebuilt from originalDamage). Setting it to `damage`, which already carries them, counted
            // every bonus twice (+50% summon damage made a drone hit 2.25x) until 2026-12-10.
            drone.originalDamage = Item.damage;

            return false;
        }
    }
}
