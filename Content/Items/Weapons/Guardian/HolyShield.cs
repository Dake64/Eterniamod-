using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // Final pre-Hardmode tier: a blessed aura. Not subclass-locked.
    //
    // Signature -- SANCTUARY: once per pulse the wielder and every ally inside the aura are
    // lightly healed and IRONSKINNED (+8 defense) -- the shield that makes a wall for the
    // whole party to stand behind.
    public class HolyShield : ShieldWeapon
    {
        public override int AuraPulseInterval => 16;
        public override float AuraRadius => 187f;
        public override Color AuraColor => new Color(250, 235, 150);

        public override string SignatureName => "SANCTUARY";
        public override string SignatureText => "you and every ally inside the aura are lightly healed and Ironskinned";

        public override void SetDefaults()
        {
            Item.damage = 24;
            SetShieldDefaults(size: 38, knockback: 3f, value: Item.buyPrice(gold: 2), rarity: ItemRarityID.Orange);
        }

        public override void OnAuraPulse(Player owner)
        {
            float reach = AuraRadius * owner.GetModPlayer<Players.GuardianPlayer>().AuraRadiusMultiplier() + 48f;
            bool heal = Main.rand.NextBool(2);

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player ally = Main.player[i];

                if (!ally.active || ally.dead)
                {
                    continue;
                }

                // Owner always benefits; other players only if on the same team.
                if (i != owner.whoAmI && (ally.team == 0 || ally.team != owner.team))
                {
                    continue;
                }

                if (Vector2.Distance(owner.Center, ally.Center) > reach)
                {
                    continue;
                }

                ally.AddBuff(BuffID.Ironskin, 120, quiet: true);

                if (heal && ally.statLife < ally.statLifeMax2)
                {
                    ally.statLife += 1;
                    ally.HealEffect(1);
                }
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaGold", 12)
                .AddIngredient(ItemID.FallenStar, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
