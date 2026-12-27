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
    // Base for every legion staff. Legion minions are many, so these fill a roster fast --
    // and the Advanced Summoner's Command fills fastest with every slot filled (D-052).
    //
    // OBTENTION: the Advanced Summoner neither tames (Beast Tamer) nor assembles parts (Tech
    // Summoner) -- it FUSES its own summons. Only the Wisp Lantern is crafted from raw materials;
    // every stronger legionnaire is fused FROM the staves you already own, which are consumed.
    public abstract class LegionStaff : ModItem, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): a standard is a staff -- held on the diagonal (it is drawn
        // that way, tools/weapons/LegionStandards.js), grip and head at HeldStaff's fractions of its frame,
        // thrust as it calls, flashing nothing, a rune circle at its head in its legionnaire's colour.
        public virtual Vector2 HeldGrip => HeldStaff.Grip(Item, true);

        public virtual Vector2 HeldMuzzle => HeldStaff.Head(Item, true);

        public bool HeldDiagonal => true;

        public virtual bool HeldFlash => false;

        public virtual float HeldKickback => -4f;

        protected virtual Color HeldCircleColor => new Color(150, 220, 255);

        public Color HeldCircle(Player player) => HeldCircleColor;

        protected abstract int MinionType { get; }

        public override void ModifyTooltips(List<TooltipLine> tooltips) =>
            GunSignatures.AddLines(Mod, tooltips, SummonGestures.LeftOf(Name), SummonGestures.RightOf(Name), SummonSize.LineOf(MinionType));

        protected void SetStaffDefaults(int damage, int useTime, int rare, int mana = 10)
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
            Item.knockBack = 2.5f;
            Item.value = Item.sellPrice(silver: damage);
            Item.rare = rare;
            Item.UseSound = SoundID.Item44;
            Item.autoReuse = true;
            Item.shoot = MinionType;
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
            player.AddBuff(ModContent.BuffType<LegionMinionBuff>(), 2);

            Projectile proj = Projectile.NewProjectileDirect(
                source, position, velocity, type, damage, knockback, player.whoAmI);

            // The staff's own damage: the legionnaire adds your summon bonuses every tick (a minion's
            // damage is rebuilt from originalDamage). Setting it to `damage`, which already carries them,
            // counted every bonus twice until 2026-12-10.
            proj.originalDamage = Item.damage;

            return false;
        }
    }
}
