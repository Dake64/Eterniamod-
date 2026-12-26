using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Energy;
using Eternia.Content.Projectiles.Ranger.EnergyMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-Moon Lord. An antimatter cannon: a plasma blast round every hit. Its signature,
    // ANNIHILATION: the blast grows with the heat, to twice as wide at full.
    public class AntimatterCannon : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(19f, 35f);

        public override Vector2 HeldMuzzle => new Vector2(80f, 21f);

        public override float HeldRecoil => 0.3f;

        public override float HeldKickback => 8.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 4.3f;

        protected override int SignatureFor(Player player, float heatPercent) => EnergySignatureRules.Annihilation;

        protected override float ProjScale => 1.4f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<AntimatterOrb>();

        // THE OTHER HALF (D-077): the right button sends matter, twice as quick; where the two meet, HollowSphere.
        public const float MatterPace = 2f;
        public const float HollowShare = 3f;
        public const float HollowSpeed = 9f;
        public const int HollowTicks = 64;

        private bool matter;

        protected override bool SecondUse(Player player) => true;

        public override int SecondShots => 1;

        // Its frames are its two tanks (D-078): both full; the violet one spent; the blue one spent; both.
        public override int HeldFrame(Player player)
        {
            bool one = player.ownedProjectileCounts[EnergyProjectile] > 0, other = player.ownedProjectileCounts[ModContent.ProjectileType<MatterOrb>()] > 0;
            return one && other ? 3 : one ? 1 : other || matter && player.itemAnimation > 0 ? 2 : 0;
        }

        protected override bool Gesture(in StaffCast cast, int type)
        {
            matter = cast.Right;

            if (cast.Right)
            {
                // (MatterOrb takes two steps a tick)
                cast.Cast<MatterOrb>(cast.Head(40f), cast.Velocity * MatterPace / 2f);
            }

            return cast.Right;
        }

        public override void SetDefaults()
        {
            SetEnergyDefaults(254, 13, ItemRarityID.Red, shootSpeed: 16f, knockBack: 4f);
            Item.width = 80;
            Item.height = 44;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<NovaCannon>(1)
                .AddIngredient(ItemID.LunarBar, 10)
                .AddIngredient(ItemID.FragmentVortex, 12)
                .AddIngredient<AncientBattery>(8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
