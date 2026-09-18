using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // The Guardian (Escudero) promotion reward: the signature shield that channels a
    // strong Defensive Aura. Unlike the open shield line, this one is locked to the
    // Guardian subclass (it is the promotion reward), and it benefits fully from the
    // Escudero's Defense-tree aura shaping.
    //
    // Signature -- DISCIPLINE: Guard builds a quarter faster while it is held. The shield
    // that teaches the Bastion.
    public class TrainingShield : ShieldWeapon
    {
        // --- Aura identity (hardmode-entry tier) ---
        public override int AuraPulseInterval => 15;
        public override float AuraRadius => 162f;
        public override Color AuraColor => new Color(210, 200, 150);

        public override string SignatureName => "DISCIPLINE";
        public override string SignatureText => "Guard builds 25% faster while it is held";

        public override void SetDefaults()
        {
            Item.damage = 55;
            SetShieldDefaults(size: 40, knockback: 3f, value: Item.buyPrice(gold: 2), rarity: ItemRarityID.LightRed);
        }

        public override bool CanUseItem(Player player)
        {
            return SubclassLockHelper.PlayerHasSubclass(player, "Guardian");
        }

        public override void HoldItem(Player player)
        {
            player.GetModPlayer<GuardianPlayer>().AccGuardGainMult *= 1.25f;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            base.ModifyTooltips(tooltips);

            SubclassLockHelper.AddTooltip(
                Mod,
                tooltips,
                "Guardian");
        }
    }
}
