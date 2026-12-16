using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Bosses;

namespace Eternia.Content.Items.Weapons.Boss
{
    // Prototype-02's signature drop: the Hardmode evolution of the Soulforged Sabre. Bigger, faster,
    // and each swing throws a heavier energy crescent.
    public class SoulforgedGreatsaber : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 70;
            Item.DamageType = DamageClass.Melee;
            Item.width = 56;
            Item.height = 56;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6.5f;
            Item.value = Item.sellPrice(gold: 8);
            Item.rare = ItemRarityID.Lime;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.crit = 8;

            Item.shoot = ModContent.ProjectileType<SoulGreatSlash>(); // its own gold crescent (D-065)
            Item.shootSpeed = 13f;
        }

        // The crescent flies at most once every half second, like every sword's slash
        // (SlashCadencePlayer): it used to fly on every swing at full damage, which made this
        // blade hit about three times as hard as a vanilla sword of its tier.
        public override bool CanShoot(Player player)
        {
            return player.GetModPlayer<SlashCadencePlayer>().TryFire();
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<SoulforgedSabre>()
                .AddIngredient<RefinedPrototypeCore>(8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
