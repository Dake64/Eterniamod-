using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Bosses;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Moves;
using Microsoft.Xna.Framework;

namespace Eternia.Content.Items.Weapons.Boss
{
    // Prototype-01's signature drop -- IT PLAYS THE SHOT BACK (D-077, 2026-12-24;
    // Projectiles.Warrior.Moves.ParryCut): a foe's shot that meets the blade is turned at the cursor
    // (ReturnedShot) and leaves a charge; the next cut spends it with 01's broken chain. The right
    // click holds it in guard. Each cut still throws an energy crescent, echoing the sword module the
    // machine fought you with.
    // tests/SwordDpsSourceSmokeTest.ps1 counts the cuts; charges need a foe that shoots.
    public class SoulforgedSabre : ModItem, IHeldMoves
    {
        // What the chain adds to a cut that spends a charge, and a shot sent back, of the damage.
        public const float ChainShare = 0.5f;
        public const float ReturnShare = 1.2f;

        public const int MostCharges = 3;

        // The largest shot it can turn (pixels a side), and how long a guard lasts.
        public const int TurnSize = 40;
        public const int GuardTicks = 90;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(MostCharges);

        public Color SwingColor => new Color(180, 115, 255);

        // The soul in the blade (its owner's client).
        public int Charges { get; private set; }

        private bool up;

        public void Charge() => Charges = System.Math.Min(MostCharges, Charges + 1);

        public override bool AltFunctionUse(Player player) => true;

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right)
        {
            if (right)
            {
                HeldMove.Spawn<ParryCut>(player, item, aim, damage, knockback, ParryCut.Guard);
                return;
            }

            float own = up ? 1f : 0f;
            up = !up;

            if (Charges > 0)
            {
                Charges--;
                own += 10f;
            }

            HeldMove.Spawn<ParryCut>(player, item, aim, damage, knockback, own);
        }

        public override void SetDefaults()
        {
            Item.damage = 30;
            Item.DamageType = DamageClass.Melee;
            // the sprite's own frame: the hand (HeldMove) is placed on it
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

        // The guard throws nothing.
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) =>
            player.altFunctionUse != 2;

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
