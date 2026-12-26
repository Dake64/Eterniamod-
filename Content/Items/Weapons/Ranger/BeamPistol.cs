using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.Energy;
using Eternia.Content.Projectiles.Ranger.EnergyMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Start of Hardmode. A heavy, piercing beam pistol. Its signature, SPEARHEAD: every foe a
    // bolt pierces feeds the heat a point and stores the bolt's damage -- a crowd charges the
    // Discharge.
    public class BeamPistol : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(13f, 23f);

        public override Vector2 HeldMuzzle => new Vector2(54f, 15f);

        public override float HeldRecoil => 0.2f;

        public override float HeldKickback => 3.0f;

        public override float HeatPerShot => 4f;

        protected override int SignatureFor(Player player, float heatPercent) => EnergySignatureRules.Spearhead;

        protected override int Pierce => 2;
        protected override float ProjScale => 1.2f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<BeamSpearhead>();

        // THE SABRE (D-077): with a foe this close in front, the beam stays at the muzzle and cuts.
        public const float SabreClose = 88f;
        public const float SabreReach = 100f;
        public const float SabreShare = 1.6f;

        private bool up;

        private static bool Close(Player player, Vector2 aim) =>
            StaffSpell.NearestTo(player.Center, SabreClose, foe => Vector2.Dot(foe.Center - player.Center, aim) > -24f && Collision.CanHit(player, foe)) != null;

        // Its frames are the beam in it (D-078): dark, the bolt leaving, and lit all along with somebody close.
        public override int HeldFrame(Player player)
        {
            if (Close(player, new Vector2(player.direction, 0f)))
            {
                return 3;
            }

            float left = player.itemAnimation / (float)System.Math.Max(1, player.itemAnimationMax);
            return left > 0.66f ? 2 : left > 0.33f ? 1 : 0;
        }

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (!Close(cast.Player, cast.Aim))
            {
                return false;
            }

            up = !up;
            cast.Cast<BeamSabre>(cast.From, cast.Aim, SabreShare, up ? 1f : -1f);
            return true;
        }

        public override void SetDefaults()
        {
            SetEnergyDefaults(52, 12, ItemRarityID.LightRed, shootSpeed: 15f);
            Item.width = 54;
            Item.height = 34;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<CoilPistol>(1)
                .AddRecipeGroup("EterniaMythril", 8)
                .AddIngredient<PlasmaCore>(4)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
