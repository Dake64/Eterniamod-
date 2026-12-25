using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Base for every Cursed Mage weapon. Curse weapons run on Cursed Energy (not mana): casting
    // costs EnergyCost, and that is all a cast does to you -- since 2026-09-30 they build no
    // Corruption (the owner: "las armas consumiran energia maldita y los accesorios te daran
    // corrupcion"); what you wear carries it. Damage can scale with the Corruption you carry.
    // They are NOT subclass-locked: a Mage uses them pre-Hardmode to learn the energy rhythm --
    // from Dark Ritual on, the node that turns the mana into Cursed Energy; without it they do not
    // cast, and the tooltip says why.
    //
    // Every one curses its own way (2026-09-30, the owner: "hiciste que cada arma sea unica?"): a
    // SIGNATURE (CurseSignatures), named on the tooltip, with a bolt of its own look.
    public abstract class CurseWeapon : ModItem, ICurseWeapon, IHeldWeapon
    {
        public abstract int EnergyCost { get; }
        protected virtual int RefundOnHit => 0;
        public virtual float BurstMultiplier => 1f;

        // The bolt's signature (CurseBolt's ai[0]) and its own number (ai[2]).
        public abstract int Signature { get; }
        protected virtual float SignatureParam => 0f;

        // Held as a staff: the game turns the sprite 45 degrees to aim, so a staff drawn on the
        // diagonal points at the cursor. A tome is not one (2026-12-12, D-060): its sprite is
        // vanilla's diamond and is held as drawn, like the Water Bolt.
        protected virtual bool HeldAsStaff => true;

        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): every weapon of the arsenal is drawn in the hand by
        // Projectiles.Held.HeldWeapon -- a staff on the diagonal, head at the cursor; a tome level, like the
        // Water Bolt -- thrusts forward as it casts and opens a rune circle at its head. Its own attack
        // is its SIGNATURE. Grip and head: HeldStaff's fractions of the item's frame (its sprite's size).
        // The circle burns in the weapon's own light (HeldCircleColor; the curse's violet unless it says).
        public virtual Vector2 HeldGrip => HeldStaff.Grip(Item, HeldAsStaff);
        public virtual Vector2 HeldMuzzle => HeldStaff.Head(Item, HeldAsStaff);
        public virtual bool HeldDiagonal => HeldAsStaff;
        public virtual float HeldKickback => -5f;
        public virtual bool HeldFlash => false;
        protected virtual Color HeldCircleColor => CurseCostColor;
        public Color HeldCircle(Player player) => HeldCircleColor;

        // The frame it shows in the hand, when its frames are a state (D-078); -1: they just run.
        public virtual int HeldFrame(Player player) => -1;

        // ITS OWN WAY TO FIGHT (D-077, 2026-12-24): true when the weapon has cast this its own way -- a nail, a
        // maw in the ground, a beast let off its chain -- in place of the arsenal's bolt (the spells are in
        // Projectiles/Curses). On the caster's client; the Energy is already paid.
        protected virtual bool Gesture(in StaffCast cast) => false;

        // THE RIGHT BUTTON spends what the casts before it left in the world, so it costs no Energy (what does,
        // says so and pays for itself). Can it be pressed now, and how much of a use does it take?
        protected virtual bool SecondUse(Player player) => false;
        protected virtual float SecondUsePace => 1f;

        public sealed override bool AltFunctionUse(Player player) => SecondUse(player);

        public override float UseSpeedMultiplier(Player player) => player.altFunctionUse == 2 ? 1f / SecondUsePace : 1f;

        // One of its curses, with the Energy a hit hands back (Projectiles.Curses.CurseSpell: ai[0]).
        protected Projectile Curse<T>(in StaffCast cast, Vector2 at, Vector2 velocity, float share = 1f, float state = 0f, float third = 0f) where T : ModProjectile =>
            cast.Cast<T>(at, velocity, share, RefundOnHit, state, third);

        public override void SetStaticDefaults()
        {
            Item.staff[Type] = HeldAsStaff;
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }

        // THE PRICE, where vanilla prints a spell's mana. Curse spells spend Cursed Energy
        // (Item.mana is 0), so the tooltip showed no cost at all until 2026-09-24 -- a player
        // learned the price by running dry. What this cast costs, and what a hit hands back.
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            var cursed = Main.LocalPlayer.GetModPlayer<CursedMagePlayer>();

            string text = $"Costs {cursed.EnergyCostOf(EnergyCost)} Cursed Energy";

            if (RefundOnHit > 0)
            {
                text += $", {RefundOnHit} back on a hit";
            }

            var lines = new List<TooltipLine>
            {
                new TooltipLine(Mod, "CurseCost", text) { OverrideColor = CurseCostColor },
                new TooltipLine(Mod, "CurseSignature", $"SIGNATURE - {CurseSignatures.NameOf(Signature)}: {CurseSignatures.TextOf(Signature)}") { OverrideColor = CurseCostColor },
            };

            string second = CurseSignatures.SecondOf(Signature);

            if (second.Length > 0)
            {
                lines.Add(new TooltipLine(Mod, "CurseSecond", $"RIGHT CLICK - {second}") { OverrideColor = CurseCostColor });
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

        // The cost, from the Cursed Energy -- which is 0 for a Soul that does not hold it.
        public override bool CanUseItem(Player player)
        {
            var cursed = player.GetModPlayer<CursedMagePlayer>();

            if (player.altFunctionUse == 2)
            {
                return cursed.EnergyUnlocked;
            }

            return cursed.EnergyUnlocked && cursed.CursedEnergy >= cursed.EnergyCostOf(EnergyCost);
        }

        public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
        {
            var cursed = player.GetModPlayer<CursedMagePlayer>();

            damage *= CorruptionDamageMultiplier(cursed.TotalCorruption);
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

            if (player.altFunctionUse != 2 && !cursed.ConsumeEnergy(cursed.EnergyCostOf(EnergyCost)))
            {
                return false;
            }

            if (Gesture(new StaffCast(player, source, position, velocity, damage, knockback)))
            {
                return false;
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
            FireBolt(player, source, position, velocity, damage, knockback, SignatureParam);
        }

        // The bolt, tagged: its signature, the Energy a hit hands back, the signature's number. How
        // many foes it passes through is the signature's (CurseSignatures.PierceOf).
        protected void FireBolt(
            Player player,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int damage,
            float knockback,
            float param)
        {
            Projectile.NewProjectile(
                source,
                position,
                velocity,
                ModContent.ProjectileType<Eternia.Content.Projectiles.CurseBolt>(),
                damage,
                knockback,
                player.whoAmI,
                Signature,
                RefundOnHit,
                param);
        }
    }
}
