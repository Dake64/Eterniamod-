using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // The Peleador's exclusive endgame fist weapon (Eternia capstone). Fastest punch in
    // the line -- and it gets faster. NONE of it touches the Combo, which the subclass
    // alone powers.
    //
    // Signature -- FURY: Shadowflame (4 s), and every punch that lands stacks Fury (up to
    // 10): +3 % attack speed a stack. It fades 1.5 s after the last hit.
    public class EternalFury : ModItem, IFistWeapon
    {
        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 44;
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
                .AddIngredient<LuminiteKnuckles>(1)
                .AddIngredient(ItemID.FragmentSolar, 6)
                .AddIngredient(ItemID.FragmentVortex, 6)
                .AddIngredient(ItemID.FragmentNebula, 6)
                .AddIngredient(ItemID.FragmentStardust, 6)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
