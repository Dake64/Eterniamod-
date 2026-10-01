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
    // with its element (ai[0]), its SIGNATURE (ai[1], see ElementalSignature) and whether it was
    // cast AWAKENED (ai[2]). Any class can cast them (they are magic weapons, not subclass-locked);
    // the Elementalist's element modifies them in Hardmode once promoted, and while the
    // Elementalist's INFUSION runs each staff AWAKENS -- it fires its own way (2026-10-01, the
    // owner: "esta habilidad afecta de diferente maneras a todas las armas elementales").
    //
    // Element: 0 Fire, 1 Water, 2 Wind, 3 Earth (ElementalAttunement; Ice became Water and
    // Lightning went on 2026-10-01). Use -1 for the staves of many elements, which fire the
    // Elementalist's ONE element -- or, when the caster is not a promoted Elementalist, each of the
    // four in turn.
    public abstract class ElementalStaff : ModItem
    {
        public abstract int Element { get; }

        // The staff's own signature (ElementalSignature), carried by every bolt it fires.
        public virtual int Signature => ElementalSignature.None;

        // ATTUNED staves carry the signature of the element's hardmode staff instead.
        public virtual bool Attuned => false;

        // FOURFOLD staves loose all four elements on every fourth cast (every second, awakened).
        public virtual bool Fourfold => false;

        // AWAKENED: the signature its bolts carry while the infusion runs (a staff with none of its
        // own awakens one: the Spark Rod's Leap, the Boreal Staff's Icicles, the Granite Core's
        // Aftershock), and how many bolts a cast looses then, at what share each (the Ember Spark's
        // three embers, the Gale Scepter's twin blades).
        public virtual int AwakenedSignature => Signature;
        public virtual int AwakenedShots => 1;
        public virtual float AwakenedShotShare => ElementalSignature.AwakenedShotShare;

        // The signature line's name and text, for the staves whose signature is not one of the
        // bolt's (the attuned and fourfold ones say what they do themselves).
        public virtual string SignatureName => ElementalSignature.NameOf(Signature);
        public virtual string SignatureText => ElementalSignature.TextOf(Signature);

        // What the staff does awakened, in a line.
        public virtual string AwakenedText =>
            Attuned && Fourfold ? "attuned to your awakened signature, and every second cast looses all four elements"
            : Fourfold ? "every second cast looses all four elements"
            : Attuned ? "every bolt carries your element's awakened signature"
            : Element < 0 ? "two elements a cast, yours and the next, three quarters each"
            : AwakenedShots > 1 ? $"{AwakenedShots} bolts a cast, {(int)(AwakenedShotShare * 100)}% each"
            : ElementalSignature.AwakenedTextOf(AwakenedSignature);

        // The next of the four, for a caster who is not an Elementalist; and the casts made, for
        // the fourth. Both on the staff itself, on the caster's client (Shoot runs only there).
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
                    Projectile.NewProjectile(source, position, spread, bolt, share, knockback, player.whoAmI, e, SignatureFor(e, awakened), wake);
                }

                return false;
            }

            int element = ResolveElement(player);

            // The Sage, awakened: your element and the next, together.
            if (awakened && Element < 0 && !Attuned && !Fourfold)
            {
                int share = System.Math.Max(1, (int)(damage * ElementalSignature.AwakenedDualShare));
                int next = (element + 1) % ElementalAttunement.Count;

                Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.ToRadians(-4f)), bolt, share, knockback, player.whoAmI, element, SignatureFor(element, true), wake);
                Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.ToRadians(4f)), bolt, share, knockback, player.whoAmI, next, SignatureFor(next, true), wake);

                return false;
            }

            // Awakened, a staff of many bolts looses them in a fan; any other, its one bolt.
            int shots = awakened ? System.Math.Max(1, AwakenedShots) : 1;
            int dealt = shots > 1 ? System.Math.Max(1, (int)(damage * AwakenedShotShare)) : damage;

            for (int i = 0; i < shots; i++)
            {
                Vector2 aim = shots > 1 ? velocity.RotatedBy(MathHelper.ToRadians(8f * (i - (shots - 1) / 2f))) : velocity;

                Projectile.NewProjectile(source, position, aim, bolt, dealt, knockback, player.whoAmI, element, SignatureFor(element, awakened), wake);
            }

            return false;
        }

        // The signature a bolt of this element carries from this staff, awakened or not.
        protected int SignatureFor(int element, bool awakened)
        {
            return Attuned ? ElementalSignature.OfElement(element) : awakened ? AwakenedSignature : Signature;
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
                    "FOUR ELEMENTS - an Elementalist's own element; anyone else's, each of the four in turn")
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

            if (!string.IsNullOrEmpty(AwakenedText))
            {
                tooltips.Add(new TooltipLine(Mod, "EterniaElementalAwakened", $"AWAKENED - while an Elementalist's infusion runs: {AwakenedText}")
                {
                    OverrideColor = new Color(150, 230, 255)
                });
            }
        }
    }
}
