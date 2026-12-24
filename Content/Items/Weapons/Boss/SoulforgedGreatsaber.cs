using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Bosses;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;
using Microsoft.Xna.Framework;

namespace Eternia.Content.Items.Weapons.Boss
{
    // Prototype-02's signature drop: the Hardmode evolution of the Soulforged Sabre. Bigger, faster,
    // and each swing throws a heavier energy crescent.
    public class SoulforgedGreatsaber : ModItem, IHeldSwing
    {
        // ---- the held swing (D-069): it swings by hand (HeldSwing), down, up, then the FINISHER,
        // GILDED CRESCENT, a crescent of gold left hanging, then shattering.
        // What the combo adds is counted in tests/SwordDpsSourceSmokeTest.ps1 (FinisherDamage,
        // FinisherTime, FinisherExtra).
        public float FinisherDamage => 0.9f;

        public float FinisherTime => 1.4f;

        // What the finisher's own strike adds to ONE foe, as a share of the blade's damage.
        public const float FinisherExtra = 0.5f;

        public Color SwingColor => new Color(255, 205, 90);

        public void Finisher(Player player, Projectile swing, Vector2 point, int damage)
        {
            Vector2 shoulder = player.RotatedRelativePoint(player.MountedCenter);
            HeldFinisher.Spawn<GildedCrescent>(player, swing, shoulder, (int)(damage * FinisherExtra + 0.5f), Vector2.Distance(shoulder, point) * 1.2f);
        }

        public override void SetDefaults()
        {
            Item.damage = 70;
            Item.DamageType = DamageClass.Melee;
            // the sprite's own frame: a held swing (HeldSwing) reaches as far as the blade is drawn
            Item.width = 80;
            Item.height = 80;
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
