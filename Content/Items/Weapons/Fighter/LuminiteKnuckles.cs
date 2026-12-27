using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Fighter;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // Luminite tier (post-Moon Lord).
    //
    // Signature -- GRAVITY: the knockback runs TOWARD you, so a hit drags the foe into
    // point-blank, where the punch does its full damage; once it is there it barely moves.
    // The only fist that brings the fight to you.
    //
    // PULL AND PUSH (D-077, 2026-12-24): the left hand pulls (above), the right click's punch PUSHES, as
    // far the other way. Both on the same foe within CrashWindow ticks, and they crash on it: CrashDamage
    // to everything within CrashRadius, once every CrashRest (Projectiles.Fighter.HollowCrash).
    public class LuminiteKnuckles : ModItem, IFistWeapon
    {
        // What a thrown punch carries in ai[0] (0: it pulls).
        public const float Push = 1f;

        public const uint CrashWindow = 45;
        public const uint CrashRest = 60;
        public const float CrashDamage = 1.3f;
        public const float CrashRadius = 88f;

        // The last foe each hand moved, and when (their owner's client).
        private readonly int[] moved = { -1, -1 };
        private readonly uint[] movedAt = new uint[2];
        private uint nextCrash;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs((int)(CrashDamage * 100f + 0.5f));

        public override void SetStaticDefaults() => ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;

        public override bool AltFunctionUse(Player player) => true;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse != 2)
            {
                return true;
            }

            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, Push);
            return false;
        }

        public void PaintPunch(Projectile punch)
        {
            if (punch.ai[1] != FighterPunchProjectile.KindHand)
            {
                return;
            }

            // the hand is inside a sphere: blue, it pulls; red, it pushes
            bool push = punch.ai[0] == Push;
            Color colour = push ? new Color(255, 70, 84) : new Color(70, 150, 255);
            float spin = Main.GlobalTimeWrappedHourly * (push ? 14f : -14f);
            ArtCells.Begin();

            for (int i = 0; i < 3; i++)
            {
                float from = spin + i * MathHelper.TwoPi / 3f;
                ArtCells.Band(punch.Center, 15f, 21f, from, from + 1.5f, (f, b) => b > 0.35f + 0.5f * (1f - f) ? Color.Transparent : f > 0.6f ? new Color(255, 255, 255, 120) : new Color(colour.R, colour.G, colour.B, 120));
            }

            ArtCells.End(Color.White, Color.Transparent);
        }

        public void OnPunchHit(Player owner, NPC target, Projectile punch, NPC.HitInfo hit)
        {
            if (owner.whoAmI != Main.myPlayer || punch.type != Item.shoot || target.life <= 0)
            {
                return;
            }

            int hand = punch.ai[0] == Push ? 1 : 0;
            uint now = Main.GameUpdateCount;
            moved[hand] = target.whoAmI;
            movedAt[hand] = now;

            if (moved[1 - hand] != target.whoAmI || now - movedAt[1 - hand] > CrashWindow || now < nextCrash)
            {
                return;
            }

            nextCrash = now + CrashRest;
            moved[1 - hand] = -1;
            Projectile.NewProjectile(owner.GetSource_OnHit(target), target.Center, Vector2.Zero, ModContent.ProjectileType<HollowCrash>(),
                (int)(punch.damage * CrashDamage + 0.5f), 2f, owner.whoAmI, target.whoAmI);
        }

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 36;
            Item.damage = 98;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 13;
            Item.useAnimation = 13;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = false;
            Item.knockBack = 3f;
            Item.value = Item.sellPrice(gold: 20);
            Item.rare = ItemRarityID.Red;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot =
                ModContent.ProjectileType
                    <Eternia.Content.Projectiles.FighterPunchProjectile>();
            Item.shootSpeed = 14f;
        }

        // The punch trails lunar charge.
        public int PunchDust => DustID.Electric;

        public void ModifyPunchHit(Player owner, NPC target, Projectile punch, ref NPC.HitModifiers modifiers)
        {
            // the right hand: away, and further
            if (punch.type == Item.shoot && punch.ai[0] == Push)
            {
                modifiers.Knockback *= 2.4f;
                return;
            }

            float distance = System.Math.Abs(target.Center.X - owner.Center.X);

            if (distance <= 48f)
            {
                modifiers.Knockback *= 0.25f;
                return;
            }

            modifiers.HitDirectionOverride = target.Center.X < owner.Center.X ? 1 : -1;
            modifiers.Knockback *= 1.5f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<NightfallGauntlets>(1)
                .AddIngredient(ItemID.SolarEruption, 1)
                .AddIngredient(ItemID.LunarBar, 10)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
