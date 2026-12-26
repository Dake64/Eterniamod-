using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Fighter;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // The Peleador's exclusive endgame fist weapon (Eternia capstone). Fastest punch in
    // the line -- and it gets faster. NONE of it touches the Combo, which the subclass
    // alone powers.
    //
    // Signature -- FURY: Shadowflame (4 s), and every punch that lands stacks Fury (up to
    // 10): +3 % attack speed a stack. It fades 1.5 s after the last hit.
    //
    // THE TITAN'S ARMS (D-077, 2026-12-24): at 3, 6 and 10 of Fury a pair of arms of light grows from the
    // shoulders, six at most, and all of them punch when the fighter does: ArmsShare of a punch for each
    // pair, one blow, to whoever is within ArmsReach (Projectiles.Fighter.TitanArms).
    public class EternalFury : ModItem, IFistWeapon
    {
        public const int FuryTicks = 90;
        public const float ArmsShare = 0.06f;
        public const float ArmsReach = 138f;

        // How many pairs of arms a Fury has.
        public static int PairsAt(int fury) => fury >= 10 ? 3 : fury >= 6 ? 2 : fury >= 3 ? 1 : 0;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs((int)(ArmsShare * TitanArms.Pairs * 100f + 0.5f));

        // The frame of the worn fist (tools/weapons/Fists.js): how many pairs are out.
        public int WornFrame(Player player) => PairsAt(fury);

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int pairs = PairsAt(fury);
            TitanArms.Volley(player, Item, velocity, pairs, (int)(damage * ArmsShare * pairs + 0.5f), knockback);
            return true;
        }

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 36;
            Item.damage = 116;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 12;
            Item.useAnimation = 12;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = false;
            Item.knockBack = 3f;
            Item.value = Item.sellPrice(gold: 30);
            Item.rare = ItemRarityID.Purple;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot =
                ModContent.ProjectileType
                    <Eternia.Content.Projectiles.FighterPunchProjectile>();
            Item.shootSpeed = 14f;
        }

        // The punch trails its effect (shadowflame).
        public int PunchDust => DustID.Shadowflame;

        private int fury;       // 0..10 stacks
        private int furyTimer;  // ticks left before it fades

        // +3 % attack speed a stack: at ten, the fastest hands in Eternia.
        public override float UseSpeedMultiplier(Player player) => 1f + 0.03f * fury;

        public override void UpdateInventory(Player player)
        {
            if (fury > 0 && --furyTimer <= 0)
            {
                fury = 0;
            }
        }

        public void OnPunchHit(Player owner, NPC target, Projectile punch, NPC.HitInfo hit)
        {
            FistEffects.Inflict(target, BuffID.ShadowFlame, 240); // 4s

            fury = System.Math.Min(fury + 1, 10);
            furyTimer = 90;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<PlaguebringerFists>(1)
                .AddIngredient<LuminiteKnuckles>(1)
                .AddIngredient(ItemID.FragmentSolar, 4)
                .AddIngredient(ItemID.FragmentVortex, 4)
                .AddIngredient(ItemID.FragmentNebula, 4)
                .AddIngredient(ItemID.FragmentStardust, 4)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
