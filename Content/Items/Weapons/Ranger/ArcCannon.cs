using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Energy;
using Eternia.Content.Projectiles.Ranger.EnergyMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-mechs. A heavy chain-lightning cannon. Its signature, ELECTRIFIED: its arcs take 8
    // defense off every foe they strike, for 4 s.
    public class ArcCannon : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(19f, 33f);

        public override Vector2 HeldMuzzle => new Vector2(74f, 23f);

        public override float HeldRecoil => 0.25f;

        public override float HeldKickback => 6.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 4.7f;

        protected override int SignatureFor(Player player, float heatPercent) => EnergySignatureRules.Electrify;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<ArcSpark>();

        // THE STREAM (D-077): with a foe in front, held, it takes hold of them in place of shooting (ProtonStream).
        public const float StreamReach = 470f;
        public const float BiteUses = 8f;
        public const float BiteBonus = 0.5f;
        public const float LeapUses = 3f;
        public const int StreamLeaps = 3;
        public const float LeapReach = 210f;
        public const float LeapShare = 0.6f;

        private static ProtonStream Stream(Player player) => StaffSpell.Find<ProtonStream>(player)?.ModProjectile as ProtonStream;

        public override bool HeldQuiet(Player player) => Stream(player) != null || base.HeldQuiet(player);

        // Its frames are its coil (D-078): cold, and three that run while the stream is out.
        public override int HeldFrame(Player player) => Stream(player) != null ? 1 + (int)(Main.GameUpdateCount / 4 % 3) : 0;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (Stream(cast.Player) != null)
            {
                return true;
            }

            if (ProtonStream.InFront(cast.Player, cast.Aim) is not NPC foe)
            {
                return false;
            }

            cast.Cast<ProtonStream>(cast.From, Vector2.Zero, 1f, foe.whoAmI + 1f);
            return true;
        }

        public override void SetDefaults()
        {
            SetEnergyDefaults(69, 14, ItemRarityID.Lime, shootSpeed: 13f, knockBack: 3f);
            Item.width = 74;
            Item.height = 42;
            Item.channel = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<TeslaCannon>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 10)
                .AddIngredient<PlasmaCore>(8)
                .AddIngredient(ItemID.SoulofFright, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
