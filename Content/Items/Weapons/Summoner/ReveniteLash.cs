using System.Collections.Generic;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // The Revenite rung of the Summoner ladder. Open to any Summoner (no subclass gate) -- it has
    // to work before the Wall of Flesh decides who you become, so its whip is ungated. It swung the
    // Training Whip's lash until 2026-12-13; it has its own now, with the same numbers (D-065).
    // 
    // THE SOUL CORD (D-077, 2026-12-25; Kurapika, Hunter x Hunter): the foe it strikes is joined to the nearest of your
    // creatures by a chain of soul light, and the creature flies along it into the foe (WhipMoves.CreatureLeap).
    public class ReveniteLash : ModItem
    {
        public const float CordReach = 520f;
        public const float CordShare = 0.35f;

        public override void ModifyTooltips(List<TooltipLine> tooltips) =>
            GunSignatures.AddLines(Mod, tooltips, WhipGestures.LeftOf(Name), WhipGestures.RightOf(Name));

        public override void SetDefaults()
        {
            Item.width = 52;
            Item.height = 52;
            Item.damage = 16;
            Item.DamageType = DamageClass.SummonMeleeSpeed;
            Item.useTime = 22;
            Item.useAnimation = 22;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 3.5f;
            Item.value = Item.sellPrice(silver: 90);
            Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item152;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<ReveniteLashProjectile>();
            Item.shootSpeed = 5.5f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ReveniteBar>(13)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
