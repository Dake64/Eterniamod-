using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles;

namespace Eternia.Content.Items.Weapons.Magic
{
    // THE INFINITY ARSENAL (2026-09-23, the Infinity Mage pass): eight weapons of PURE MANA, one
    // per stage from the first night to the Moon Lord. The Elementalist has fourteen staves and
    // the Cursed Mage eleven; the Infinity Mage -- the plain Mage perfected (owner: "una version
    // mejorada del mago que ya existe") -- had none: it was the one Mage subclass whose ladder
    // was "any vanilla staff". It still is: the well and the echo work on anything. These are
    // what a Mage who lives in the well reaches for.
    //
    // Every one is a plain magic weapon for anyone (no subclass lock), with a SIGNATURE named on
    // its tooltip -- the shields' pattern -- and every signature reads better in the well: the
    // tithe feeds it, the siphon drinks into it, the overfill counts it as full, the recursion
    // splits wider in it, the singularity comes faster under the Overload, and the Codex's echo
    // carries the whole spell. All fire ManaBolt (tagged by signature) or its singularity.
    //
    // Item.damage is set by each weapon before SetInfinityDefaults, in plain sight: the arsenal
    // and balance tests read it from the file.
    public abstract class InfinityWeapon : ModItem, IHeldWeapon
    {
        // The signature, for the tooltip: its name and what it does.
        public abstract string SignatureName { get; }
        public abstract string SignatureText { get; }

        // The bolt's signature (ManaBolt's ai[0]).
        protected abstract int Signature { get; }

        // What the Arcane Overload's echo carries for this weapon's spells, given the
        // mechanic's share (InfinityMagePlayer.FireDrops asks, for the Overload's drops). Only the Codex changes it.
        public virtual float EchoFractionFor(Player player, float fraction) => fraction;

        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): every weapon of the arsenal is drawn in the hand by
        // Projectiles.Held.HeldWeapon -- a staff on the diagonal, head at the cursor; a tome level, like the
        // Water Bolt -- thrusts forward as it casts and opens a rune circle at its head. Its own attack
        // is its SIGNATURE. Grip and head: HeldStaff's fractions of the item's frame (its sprite's size).
        // A staff is one SetInfinityDefaults was told is (Item.staff); the circle is mana's blue unless it says.
        public virtual Vector2 HeldGrip => HeldStaff.Grip(Item, Item.staff[Type]);
        public virtual Vector2 HeldMuzzle => HeldStaff.Head(Item, Item.staff[Type]);
        public virtual bool HeldDiagonal => Item.staff[Type];
        public virtual float HeldKickback => -5f;
        public virtual bool HeldFlash => false;
        protected virtual Color HeldCircleColor => new Color(90, 168, 255);
        public Color HeldCircle(Player player) => HeldCircleColor;

        protected void SetInfinityDefaults(int useTime, int mana, int rare, float shootSpeed, bool staff)
        {
            Item.width = 36;
            Item.height = 36;
            Item.DamageType = DamageClass.Magic;
            Item.mana = mana;
            Item.useTime = useTime;
            Item.useAnimation = useTime;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2.5f;
            Item.rare = rare;
            Item.value = Item.sellPrice(silver: Item.damage * 2);
            Item.UseSound = SoundID.Item9;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<ManaBolt>();
            Item.shootSpeed = shootSpeed;

            if (staff)
            {
                Item.staff[Type] = true;
            }
        }

        // Every weapon tags its bolts with its signature; the ones with more to say override Shoot.
        public override bool Shoot(
            Player player,
            Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int type,
            int damage,
            float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, Signature);
            return false;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            // The arsenal's line: only these weapons fill the well (InfinityOverflow.IsArsenal).
            tooltips.Add(new TooltipLine(Mod, "EterniaInfinityArsenal", InfinityOverflow.ArsenalText)
            {
                OverrideColor = InfinityOverflow.OverflowColor
            });
            tooltips.Add(new TooltipLine(Mod, "EterniaInfinitySignature", $"SIGNATURE - {SignatureName}: {SignatureText}")
            {
                OverrideColor = InfinityOverflow.OverflowColor
            });
        }

        // The holder is an Infinity Mage with the well brimming (the signatures that read it).
        protected static bool Brimming(Player player)
        {
            var mage = player.GetModPlayer<InfinityMagePlayer>();
            return mage.IsActiveInfinityMage() && mage.Brimming;
        }

        // The holder is an Infinity Mage in the Arcane Overload.
        protected static bool Overloaded(Player player)
        {
            var mage = player.GetModPlayer<InfinityMagePlayer>();
            return mage.IsActiveInfinityMage() && mage.Overloaded;
        }
    }
}
