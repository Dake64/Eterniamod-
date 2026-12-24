using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;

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

        // FOURFOLD staves loose all four elements on every fourth cast (every second, awakened).
        public bool Fourfold => Signature == ElementalSignature.Fourfold || Signature == ElementalSignature.Worldheart;

        // AWAKENED: how many bolts a cast looses while the infusion runs, at what share each (the
        // Ember Spark's three embers, the Gale Scepter's twin blades); the rest awaken their
        // signature (ElementalSignature.AwakenedTextOf).
        public virtual int AwakenedShots => 1;
        public virtual float AwakenedShotShare => ElementalSignature.AwakenedShotShare;

        // What the staff does awakened, in a line.
        public string AwakenedText =>
            AwakenedShots > 1 ? $"{AwakenedShots} bolts a cast, {(int)(AwakenedShotShare * 100)}% each"
            : Signature == ElementalSignature.Lore ? $"two elements a cast, yours and the next, {(int)(ElementalSignature.AwakenedDualShare * 100)}% each"
            : ElementalSignature.AwakenedTextOf(Signature);

        // The next of the four, for a caster who is not an Elementalist; and the casts made, for
        // the fourth. Both on the staff itself, on the caster's client (Shoot runs only there).
        private int cycle = -1;
        private int casts;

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
        public virtual bool HeldFlash => false;

        public virtual Color HeldCircle(Player player) => Element >= 0
            ? ElementalAttunement.ColorOf(Element)
            : HeldStaff.NearestBolt(player, ModContent.ProjectileType<Eternia.Content.Projectiles.ElementalArsenalBolt>(), p => ElementalAttunement.ColorOf((int)p.ai[0]), new Color(255, 230, 160));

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

            // FOURFOLD: the fourth cast (the second, awakened) looses all four elements in a fan,
            // each at a share of the hit.
            int every = awakened ? ElementalSignature.AwakenedFourfoldEvery : ElementalSignature.FourfoldEvery;

            if (Fourfold && ++casts % every == 0)
            {
                int share = System.Math.Max(1, (int)(damage * ElementalSignature.FourfoldShare));

                for (int e = 0; e < ElementalAttunement.Count; e++)
                {
                    Vector2 spread = velocity.RotatedBy(MathHelper.ToRadians(-9f + 6f * e));
                    Projectile.NewProjectile(source, position, spread, bolt, share, knockback, player.whoAmI, e, Signature, wake);
                }

                return false;
            }

            int element = ResolveElement(player);

            // The Sage, awakened: your element and the next, together -- each with its own first
            // signature.
            if (awakened && Signature == ElementalSignature.Lore)
            {
                int share = System.Math.Max(1, (int)(damage * ElementalSignature.AwakenedDualShare));
                int next = (element + 1) % ElementalAttunement.Count;

                Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.ToRadians(-4f)), bolt, share, knockback, player.whoAmI, element, Signature, wake);
                Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.ToRadians(4f)), bolt, share, knockback, player.whoAmI, next, Signature, wake);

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
            AddArsenalLines(Mod, tooltips, Element, Signature, AwakenedText);
        }

        // The arsenal's three lines, for every staff and the Elemental Apprentice Staff.
        public static void AddArsenalLines(Mod mod, List<TooltipLine> tooltips, int element, int signature, string awakenedText)
        {
            if (element >= 0)
            {
                tooltips.Add(new TooltipLine(mod, "EterniaElement",
                    $"{ElementalAttunement.Names[element].ToUpperInvariant()} - {ElementalSignature.BaseTextOf(element)}")
                {
                    OverrideColor = ElementalAttunement.ColorOf(element)
                });
            }
            else
            {
                tooltips.Add(new TooltipLine(mod, "EterniaElement",
                    "FOUR ELEMENTS - an Elementalist's own element, in its form; anyone else's, each of the four in turn")
                {
                    OverrideColor = new Color(235, 225, 255)
                });
            }

            tooltips.Add(new TooltipLine(mod, "EterniaElementalSignature",
                $"SIGNATURE - {ElementalSignature.NameOf(signature)}: {ElementalSignature.TextOf(signature)}")
            {
                OverrideColor = new Color(255, 214, 120)
            });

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
