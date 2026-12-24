using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Items.Weapons.Promotion
{
    public class BloodletterBlade : SubclassLockedItem, IBleedWeapon, IHeldSwing
    {
        // ---- the held swing (D-069): it swings by hand (HeldSwing), down, up, then the FINISHER,
        // IAIDO, a dash through and the cut appearing along the path.
        // What the combo adds is counted in tests/SwordDpsSourceSmokeTest.ps1 (FinisherDamage,
        // FinisherTime, FinisherExtra).
        public float FinisherDamage => 0.9f;

        public float FinisherTime => 1.4f;

        // What the finisher's own strike adds to ONE foe, as a share of the blade's damage.
        public const float FinisherExtra = 0.5f;

        public Color SwingColor => new Color(240, 45, 65);

        public void Finisher(Player player, Projectile swing, Vector2 point, int damage) =>
            HeldFinisher.Spawn<IaidoDash>(player, swing, player.MountedCenter, (int)(damage * FinisherExtra + 0.5f));

        protected override string RequiredSubclass => "Swordsman";

        // Hidden bleed chance; higher than a plain Warrior blade since this is the
        // Swordsman's signature weapon (a Swordsman applies bleed on every hit).
        public int BleedChance => 22;

        public Color SlashColor => new Color(185, 30, 45);

        public float SlashScale => 1.1f;

        public SlashStyle Style => SlashStyle.Echo;

        protected override string TexturePath =>
            "ETERNIA/Content/Items/Weapons/Promotion/BloodletterBlade";

        public override void SetDefaults()
        {
            // the sprite's own frame: a held swing (HeldSwing) reaches as far as the blade is drawn
            Item.width = 68;
            Item.height = 68;
            Item.damage = 30;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4f;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void ModifyTooltips(
            List<TooltipLine> tooltips)
        {
            base.ModifyTooltips(tooltips);

            tooltips.Add(
                new TooltipLine(
                    Mod,
                    "EterniaBloodletterBleed",
                    "Its edge always draws blood: Swordsman strikes inflict Bleed.")
                {
                    OverrideColor = Color.IndianRed
                });
        }
    }
}
