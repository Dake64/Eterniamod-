using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Base for every Cursed Mage weapon. Curse weapons run on Cursed Energy (not mana):
    // casting costs EnergyCost and, once the wielder is a promoted Cursed Mage, adds
    // CorruptionPerCast. Damage can scale with Corruption. They are NOT subclass-locked:
    // a Mage uses them pre-Hardmode to learn the energy rhythm -- from Dark Ritual on, the node
    // that turns the mana into Cursed Energy (2026-09-30); without it they do not cast, and the
    // tooltip says why.
    public abstract class CurseWeapon : ModItem, ICurseWeapon
    {
        public abstract int EnergyCost { get; }
        protected virtual int CorruptionPerCast => 0;
        protected virtual int RefundOnHit => 0;
        protected virtual int Pierce => 1;
        protected virtual bool AoEOnHit => false;
        public virtual float BurstMultiplier => 1f;

        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true;
        }

        // THE PRICE, where vanilla prints a spell's mana. Curse spells spend Cursed Energy
        // (Item.mana is 0), so the tooltip showed no cost at all until 2026-09-24 -- a player
        // learned the price by running dry. What this cast costs YOU (the Weak Curse's discount
        // counted), what it builds once you are a Cursed Mage, what a hit hands back.
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            var cursed = Main.LocalPlayer.GetModPlayer<CursedMagePlayer>();

            string text = $"Costs {cursed.EnergyCostOf(EnergyCost)} Cursed Energy";

            if (RefundOnHit > 0)
            {
                text += $", {RefundOnHit} back on a hit";
            }

            var lines = new List<TooltipLine> { new TooltipLine(Mod, "CurseCost", text) { OverrideColor = CurseCostColor } };

            if (CorruptionPerCast > 0)
            {
                lines.Add(new TooltipLine(Mod, "CurseCorruption", $"Cursed Mage: builds {CorruptionPerCast} Corruption a cast") { OverrideColor = CurseCostColor });
            }

            AddLockLine(Mod, lines, cursed);

            int at = tooltips.FindLastIndex(t => t.Mod == "Terraria" && (t.Name == "Knockback" || t.Name == "Speed" || t.Name == "CritChance" || t.Name == "Damage"));

            tooltips.InsertRange(at >= 0 ? at + 1 : tooltips.Count, lines);
        }

        public static readonly Color CurseCostColor = new Color(205, 140, 255);
        public static readonly Color CurseLockedColor = new Color(190, 110, 130);

        // Why it will not cast yet (no Cursed Energy: Dark Ritual not taken, or another path).
        public static void AddLockLine(Mod mod, List<TooltipLine> lines, CursedMagePlayer cursed)
        {
            string locked = cursed.EnergyLockText();

            if (locked.Length > 0)
            {
                lines.Add(new TooltipLine(mod, "CurseLocked", locked) { OverrideColor = CurseLockedColor });
            }
        }

        protected void SetCurseDefaults(int damage, int useTime, int rare, float shootSpeed = 10f)
        {
            Item.width = 34;
            Item.height = 34;
            Item.damage = damage;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 0; // uses Cursed Energy, not mana
            Item.useTime = useTime;
            Item.useAnimation = useTime;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.rare = rare;
            Item.value = Item.sellPrice(silver: damage);
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType
                <Eternia.Content.Projectiles.CurseBolt>();
            Item.shootSpeed = shootSpeed;
        }

        // The cost the equipment leaves (the Weak Curse takes a point off, never under one), from
        // the Cursed Energy -- which is 0 for a Soul that does not hold it.
        public override bool CanUseItem(Player player)
        {
            var cursed = player.GetModPlayer<CursedMagePlayer>();

            return cursed.EnergyUnlocked && cursed.CursedEnergy >= cursed.EnergyCostOf(EnergyCost);
        }

        public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
        {
            var cursed = player.GetModPlayer<CursedMagePlayer>();

            damage *= CorruptionDamageMultiplier(cursed.TotalCorruption);

            // The Blood Curse's share: curse spells hit harder, for any Mage.
            damage += cursed.AccCurseDamage;
        }

        // Overridden by the scaling weapons (Cursed Staff, Book of Collapse, etc.).
        protected virtual float CorruptionDamageMultiplier(int corruption) => 1f;

        public override bool Shoot(
            Player player,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int type,
            int damage,
            float knockback)
        {
            var cursed = player.GetModPlayer<CursedMagePlayer>();

            if (!cursed.ConsumeEnergy(cursed.EnergyCostOf(EnergyCost)))
            {
                return false;
            }

            if (cursed.IsActiveCursedMage() && CorruptionPerCast > 0)
            {
                cursed.AddTemporaryCorruption(CorruptionPerCast);
            }

            SpawnCurse(player, source, position, velocity, damage, knockback);

            return false;
        }

        protected virtual void SpawnCurse(
            Player player,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int damage,
            float knockback)
        {
            int p = Projectile.NewProjectile(
                source,
                position,
                velocity,
                ModContent.ProjectileType<Eternia.Content.Projectiles.CurseBolt>(),
                damage,
                knockback,
                player.whoAmI,
                RefundOnHit,
                AoEOnHit ? 1f : 0f);

            Main.projectile[p].penetrate = Pierce;
        }
    }
}
