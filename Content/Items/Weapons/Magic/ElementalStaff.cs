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
    // with its element (ai[0]) and its SIGNATURE (ai[1], see ElementalSignature). Any class can cast
    // them (they are magic weapons, not subclass-locked); the Elemental Affinity mechanic modifies
    // them in Hardmode once promoted.
    //
    // Element: 0 Fire, 1 Ice, 2 Lightning, 3 Wind, 4 Earth. Use -1 for the staves of the five
    // elements, which fire the player's ACTIVE element -- or, when the caster is not a promoted
    // Elementalist, each of the five in turn.
    public abstract class ElementalStaff : ModItem
    {
        public abstract int Element { get; }

        // The staff's own signature (ElementalSignature), carried by every bolt it fires.
        public virtual int Signature => ElementalSignature.None;

        // ATTUNED staves carry the signature of the active element's hardmode staff instead.
        public virtual bool Attuned => false;

        // FIVEFOLD staves loose all five elements on every fifth cast.
        public virtual bool Fivefold => false;

        // The signature line's name and text, for the staves whose signature is not one of the
        // bolt's (the attuned and fivefold ones say what they do themselves).
        public virtual string SignatureName => ElementalSignature.NameOf(Signature);
        public virtual string SignatureText => ElementalSignature.TextOf(Signature);

        // The next of the five, for a caster who is not an Elementalist; and the casts made, for
        // the fifth. Both on the staff itself, on the caster's client (Shoot runs only there).
        private int cycle = -1;
        private int casts;

        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true;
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

            // FIVEFOLD: the fifth cast looses all five elements in a fan, each at a share of the hit.
            if (Fivefold && ++casts % ElementalSignature.FivefoldEvery == 0)
            {
                int share = System.Math.Max(1, (int)(damage * ElementalSignature.FivefoldShare));

                for (int e = 0; e < 5; e++)
                {
                    Vector2 spread = velocity.RotatedBy(MathHelper.ToRadians(-12f + 6f * e));
                    Projectile.NewProjectile(source, position, spread, bolt, share, knockback, player.whoAmI, e, SignatureFor(e));
                }

                return false;
            }

            int element = ResolveElement(player);

            Projectile.NewProjectile(
                source,
                position,
                velocity,
                bolt,
                damage,
                knockback,
                player.whoAmI,
                element,
                SignatureFor(element));

            return false;
        }

        // The signature a bolt of this element carries from this staff.
        protected int SignatureFor(int element)
        {
            return Attuned ? ElementalSignature.OfElement(element) : Signature;
        }

        // Fixed-element staves return their element; the staves of the five elements (Element < 0)
        // fire the promoted Elementalist's active element, or the next of the five otherwise.
        protected virtual int ResolveElement(Player player)
        {
            if (Element >= 0)
            {
                return Element;
            }

            var ele = player.GetModPlayer<ElementalistPlayer>();

            if (ele.IsActiveElementalist())
            {
                return ele.CurrentElement;
            }

            cycle = (cycle + 1) % 5;
            return cycle;
        }

        // What the staff does, where vanilla's lines end: its element's effect on every hit, and
        // its signature. (The hjson tooltip keeps the flavour and where it is found.)
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (Element >= 0)
            {
                tooltips.Add(new TooltipLine(Mod, "EterniaElement",
                    $"{ElementalAttunement.Names[Element].ToUpperInvariant()} - {ElementalSignature.BaseTextOf(Element)}")
                {
                    OverrideColor = ElementalAttunement.ColorOf(Element)
                });
            }
            else
            {
                tooltips.Add(new TooltipLine(Mod, "EterniaElement",
                    "FIVE ELEMENTS - an Elementalist's active element; anyone else's, each of the five in turn")
                {
                    OverrideColor = new Color(235, 225, 255)
                });
            }

            if (!string.IsNullOrEmpty(SignatureName))
            {
                tooltips.Add(new TooltipLine(Mod, "EterniaElementalSignature", $"SIGNATURE - {SignatureName}: {SignatureText}")
                {
                    OverrideColor = new Color(255, 214, 120)
                });
            }
        }
    }
}
