using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Base for every Elemental Mage staff. Each staff fires the shared ElementalArsenalBolt tagged
    // with its element (ai[0]), its SIGNATURE (ai[1], see ElementalSignature) -- its own missile
    // and what it does -- and whether it was cast AWAKENED (ai[2]). Any class can cast them (they
    // are magic weapons, not subclass-locked); the Elementalist's element modifies them in Hardmode
    // once promoted, and while the Elementalist's INFUSION runs each staff AWAKENS -- it fires its
    // own way (2026-10-01, the owner: "esta habilidad afecta de diferente maneras a todas las armas
    // elementales").
    //
    // Every staff has a signature of its own since 2026-10-01 ("las armas hazlas unicas"): seven
    // had none and all sixteen fired one round dot.
    //
    // Element: 0 Fire, 1 Water, 2 Wind, 3 Earth (ElementalAttunement; Ice became Water and
    // Lightning went on 2026-10-01). Use -1 for the staves of many elements, which fire the
    // Elementalist's ONE element -- or, when the caster is not a promoted Elementalist, each of the
    // four in turn -- and whose missile takes that element's form.
    public abstract class ElementalStaff : ModItem, IHeldWeapon
    {
        public abstract int Element { get; }

        // The staff's own signature (ElementalSignature), carried by every bolt it fires.
        public abstract int Signature { get; }

        // ITS OWN WAY TO FIGHT (D-077, 2026-12-24): true when the staff has cast this its own way -- dust
        // that waits for a snap, lances that hang round you, a cloud that throws the lightning -- in place
        // of the arsenal's bolt. On the caster's client.
        protected virtual bool Gesture(in StaffCast cast) => false;

        // AWAKENED: how many bolts a cast looses while the infusion runs, at what share each (the
        // Ember Spark's three puffs, the Gale Scepter's twin blades); the rest awaken in their own way.
        public virtual int AwakenedShots => 1;
        public virtual float AwakenedShotShare => ElementalSignature.AwakenedShotShare;

        // What the staff does awakened, in a line.
        public string AwakenedText => ElementalSignature.AwakenedTextOf(Signature);

        // The next of the four, for a caster who is not an Elementalist: on the staff itself, on the
        // caster's client (Shoot runs only there).
        private int cycle = -1;

        // Held as a staff: the game turns the sprite 45 degrees to aim, so a staff drawn on the
        // diagonal points at the cursor. A tome is not one (2026-12-12, D-060): its sprite is
        // vanilla's diamond and is held as drawn, like the Water Bolt.
        protected virtual bool HeldAsStaff => true;

        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): every weapon of the arsenal is drawn in the hand by
        // Projectiles.Held.HeldWeapon -- a staff on the diagonal, head at the cursor; a tome level, like the
        // Water Bolt -- thrusts forward as it casts and opens a rune circle at its head. Its own attack
        // is its SIGNATURE. Grip and head: HeldStaff's fractions of the item's frame (its sprite's size).
        // The circle is its element's colour; a staff of many elements takes the colour of the spell just cast.
        public virtual Vector2 HeldGrip => HeldStaff.Grip(Item, HeldAsStaff);
        public virtual Vector2 HeldMuzzle => HeldStaff.Head(Item, HeldAsStaff);
        public virtual bool HeldDiagonal => HeldAsStaff;
        public virtual float HeldKickback => -5f;
        public virtual int HeldFrame(Player player) => -1;
        public virtual bool HeldFlash => false;

        public virtual Color HeldCircle(Player player) => Element >= 0
            ? ElementalAttunement.ColorOf(Element)
            : HeldStaff.NearestBolt(player, CastType, p => ElementalAttunement.ColorOf((int)p.ai[0]), new Color(255, 230, 160));

        // The spell whose element colours the circle of a staff of many.
        protected virtual int CastType => ModContent.ProjectileType<Eternia.Content.Projectiles.ElementalArsenalBolt>();

        public virtual void HeldBigUse(Player player, Vector2 muzzle, Vector2 aim) { }

        public override void SetStaticDefaults()
        {
            Item.staff[Type] = HeldAsStaff;
        }

        protected void SetElementalDefaults(
            int damage,
            int useTime,
            int mana,
            int rare,
            float shootSpeed = 12f)
        {
            Item.width = 40;
            Item.height = 40;
            Item.damage = damage;
            Item.DamageType = DamageClass.Magic;
            Item.mana = mana;
            Item.useTime = useTime;
            Item.useAnimation = useTime;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.rare = rare;
            Item.value = Item.sellPrice(silver: damage);
            Item.UseSound = SoundID.Item43;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType
                <Eternia.Content.Projectiles.ElementalArsenalBolt>();
            Item.shootSpeed = shootSpeed;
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
            int bolt = ModContent.ProjectileType<Eternia.Content.Projectiles.ElementalArsenalBolt>();
            var ele = player.GetModPlayer<ElementalistPlayer>();
            bool awakened = ele.IsActiveElementalist() && ele.Infused;
            float wake = awakened ? 1f : 0f;

            int element = ResolveElement(player);
            LastCast = element;

            if (Gesture(new StaffCast(player, source, position, velocity, damage, knockback, element, awakened)))
            {
                return false;
            }

            // Awakened, a staff of many bolts looses them in a fan; any other, its one bolt.
            int shots = awakened ? System.Math.Max(1, AwakenedShots) : 1;
            int dealt = shots > 1 ? System.Math.Max(1, (int)(damage * AwakenedShotShare)) : damage;

            for (int i = 0; i < shots; i++)
            {
                Vector2 aim = shots > 1 ? velocity.RotatedBy(MathHelper.ToRadians(8f * (i - (shots - 1) / 2f))) : velocity;

                Projectile.NewProjectile(source, position, aim, bolt, dealt, knockback, player.whoAmI, element, Signature, wake);
            }

            return false;
        }

        // The element of its last cast, on its owner's client: what a staff of many shows in the hand.
        protected int LastCast { get; private set; }

        // Fixed-element staves return their element; the staves of many elements (Element < 0) fire
        // the promoted Elementalist's element, or the next of the four otherwise.
        protected virtual int ResolveElement(Player player)
        {
            if (Element >= 0)
            {
                return Element;
            }

            var ele = player.GetModPlayer<ElementalistPlayer>();

            if (ele.IsActiveElementalist())
            {
                return ele.Element;
            }

            cycle = (cycle + 1) % ElementalAttunement.Count;
            return cycle;
        }

        // What the staff does, where vanilla's lines end: its element's effect on every hit, its
        // signature, and what it does awakened. (The hjson tooltip keeps the flavour and where it is
        // found.)
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            AddArsenalLines(Mod, tooltips, Element, Signature, AwakenedText, ElementLine, OrdersText);
        }

        // What it says of its element, or of the four, in place of the usual; and what else a staff has to list (the Grimoire's orders).
        protected virtual string ElementLine => null;
        protected virtual string OrdersText => null;

        // The arsenal's three lines, for every staff and the Elemental Apprentice Staff.
        public static void AddArsenalLines(Mod mod, List<TooltipLine> tooltips, int element, int signature, string awakenedText, string elementLine = null, string orders = null)
        {
            if (element >= 0)
            {
                tooltips.Add(new TooltipLine(mod, "EterniaElement",
                    $"{ElementalAttunement.Names[element].ToUpperInvariant()} - {elementLine ?? ElementalSignature.BaseTextOf(element)}")
                {
                    OverrideColor = ElementalAttunement.ColorOf(element)
                });
            }
            else
            {
                tooltips.Add(new TooltipLine(mod, "EterniaElement",
                    elementLine ?? "FOUR ELEMENTS - an Elementalist's own element, in its form; anyone else's, each of the four in turn")
                {
                    OverrideColor = new Color(235, 225, 255)
                });
            }

            tooltips.Add(new TooltipLine(mod, "EterniaElementalSignature",
                $"SIGNATURE - {ElementalSignature.NameOf(signature)}: {ElementalSignature.TextOf(signature)}")
            {
                OverrideColor = new Color(255, 214, 120)
            });

            if (!string.IsNullOrEmpty(orders))
            {
                tooltips.Add(new TooltipLine(mod, "EterniaElementalOrders", orders)
                {
                    OverrideColor = new Color(255, 232, 178)
                });
            }

            if (!string.IsNullOrEmpty(awakenedText))
            {
                tooltips.Add(new TooltipLine(mod, "EterniaElementalAwakened", $"AWAKENED - while an Elementalist's infusion runs: {awakenedText}")
                {
                    OverrideColor = new Color(150, 230, 255)
                });
            }
        }
    }
}
