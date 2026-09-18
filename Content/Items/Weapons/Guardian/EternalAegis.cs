using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // The Escudero's exclusive endgame shield (Eternia capstone). Largest, fastest,
    // strongest aura, with the deepest secondary package: Shadowflame + Ichor + a
    // meaningful ally regen. Not subclass-locked.
    //
    // Signature -- AEGIS: the Retaliation returns everything absorbed one time MORE (doubled
    // becomes tripled; with the keystone, four times) and reaches twice as far. The shield
    // the Bastion was made for.
    public class EternalAegis : ShieldWeapon
    {
        public override int AuraPulseInterval => 14;
        public override float AuraRadius => 210f;   // 13 tiles: with Rampart, the Adamant Covenant, every radius node of the branch (+125%) and the Moon Lord tier, 40 tiles (owner: "al final... 40 bloques de radio")
        public override Color AuraColor => new Color(235, 180, 120);

        public override string SignatureName => "AEGIS";
        public override string SignatureText => "Shadowflame and Ichor; the Retaliation returns everything absorbed one time more and reaches twice as far";

        public const float ReturnMultBonus = 1f;
        public const float RetaliationRadiusMult = 2f;

        public override void SetDefaults()
        {
            Item.damage = 156;
            SetShieldDefaults(size: 46, knockback: 4f, value: Item.sellPrice(gold: 30), rarity: ItemRarityID.Purple);
        }

        public override void HoldItem(Player player)
        {
            var guardian = player.GetModPlayer<GuardianPlayer>();
            guardian.AccReturnMultBonus += ReturnMultBonus;
            guardian.AccRetaliationRadiusMult *= RetaliationRadiusMult;
        }

        public override void OnAuraHit(Player owner, NPC target)
        {
            target.AddBuff(BuffID.ShadowFlame, 240);
            target.AddBuff(BuffID.Ichor, 300);
        }

        public override void OnAuraPulse(Player owner)
        {
            if (!Main.rand.NextBool(2))
            {
                return;
            }

            const float healRange = 260f;

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player ally = Main.player[i];

                if (!ally.active || ally.dead || ally.statLife >= ally.statLifeMax2)
                {
                    continue;
                }

                if (i != owner.whoAmI && (ally.team == 0 || ally.team != owner.team))
                {
                    continue;
                }

                if (Vector2.Distance(owner.Center, ally.Center) > healRange)
                {
                    continue;
                }

                ally.statLife += 4;
                ally.HealEffect(4);
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<LuminiteBarrier>(1)
                .AddIngredient(ItemID.FragmentSolar, 6)
                .AddIngredient(ItemID.FragmentVortex, 6)
                .AddIngredient(ItemID.FragmentNebula, 6)
                .AddIngredient(ItemID.FragmentStardust, 6)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
