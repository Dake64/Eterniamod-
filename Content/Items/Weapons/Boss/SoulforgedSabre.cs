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
    // Prototype-01's signature drop: a blade forged from its own Soul-tech. Each swing throws an
    // energy crescent, echoing the sword module the machine fought you with.
    public class SoulforgedSabre : ModItem, IHeldSwing
    {
        // ---- the held swing (D-069): it swings by hand (HeldSwing), down, up, then the FINISHER,
        // SOUL CHAIN, 01's broken chain lashing out and back.
        // What the combo adds is counted in tests/SwordDpsSourceSmokeTest.ps1 (FinisherDamage,
        // FinisherTime, FinisherExtra).
        public float FinisherDamage => 1f;

        public float FinisherTime => 1.4f;

        // What the finisher's own strike adds to ONE foe, as a share of the blade's damage.
        public const float FinisherExtra = 0.4f;

        public Color SwingColor => new Color(180, 115, 255);

        public void Finisher(Player player, Projectile swing, Vector2 point, int damage) =>
            HeldFinisher.Spawn<SoulChain>(player, swing, player.MountedCenter, (int)(damage * FinisherExtra + 0.5f));

        public override void SetDefaults()
        {
            Item.damage = 30;
            Item.DamageType = DamageClass.Melee;
            // the sprite's own frame: a held swing (HeldSwing) reaches as far as the blade is drawn
            Item.width = 68;
            Item.height = 68;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 5.5f;
            Item.value = Item.sellPrice(gold: 3);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.crit = 6;

            Item.shoot = ModContent.ProjectileType<SoulSlash>();
            Item.shootSpeed = 11f;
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
            // Also craftable from the cores it drops, so extra cores are never wasted.
            CreateRecipe()
                .AddIngredient<PrototypeCore>(10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
