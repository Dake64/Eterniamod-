using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Fighter.Moves;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // First Hardmode fist weapon (Hardmode ore).
    //
    // Signature -- ICICLES: Frostburn (4 s), and a punch on a frostburned foe calls an
    // icicle down on it, one hit in two (60 % damage). The only fist that rains.
    //
    // THE GROUND PUNCH (D-077, 2026-12-24): the right click drives the fist into the floor and a row of
    // ice runs along it to the cursor, RowReach at most; everyone on the way takes RowDamage, in the time
    // of two punches (Projectiles.Fighter.Moves.GroundPunch, Projectiles.Fighter.IceRow).
    public class MythrilBrawlers : ModItem, IFistWeapon
    {
        public const float RowReach = 460f;
        public const float RowDamage = 2.1f;
        public const int RowTicks = 28;

        public override bool AltFunctionUse(Player player) => true;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse != 2)
            {
                return true;
            }

            Vector2 to = Main.MouseWorld - player.MountedCenter;
            FistMove.Spawn<GroundPunch>(player, Item, new Vector2(to.X, to.Y * 0.2f), (int)(damage * RowDamage + 0.5f), knockback * 1.6f, ticks: RowTicks, carry: to);
            player.itemAnimation = player.itemTime = RowTicks;
            return false;
        }

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 36;
            Item.damage = 42;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 13;
            Item.useAnimation = 13;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = false;
            Item.knockBack = 2.5f;
            Item.value = Item.sellPrice(gold: 4);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot =
                ModContent.ProjectileType
                    <Eternia.Content.Projectiles.FighterPunchProjectile>();
            Item.shootSpeed = 14f;
        }

        // The punch trails its effect (frost).
        public int PunchDust => DustID.IceTorch;

        public void OnPunchHit(Player owner, NPC target, Projectile punch, NPC.HitInfo hit)
        {
            bool wasFrostburned = target.HasBuff(BuffID.Frostburn);

            FistEffects.Inflict(target, BuffID.Frostburn, 240); // 4s

            if (!wasFrostburned || owner.whoAmI != Main.myPlayer || !Main.rand.NextBool(2))
            {
                return;
            }

            Vector2 from = target.Center + new Vector2(Main.rand.Next(-24, 25), -200f);

            Projectile.NewProjectile(
                owner.GetSource_OnHit(target),
                from,
                new Vector2(0f, 14f),
                ProjectileID.FrostBoltSword,
                punch.damage * 3 / 5,
                2f,
                owner.whoAmI);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<MoltenKnuckles>(1)
                .AddRecipeGroup("EterniaMythril", 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
