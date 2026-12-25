using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.Guns;
using Eternia.Content.Projectiles.Ranger.LabMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // A brass repeater with three little coils on its rail, and beads of charge. 0.86x the Phoenix Blaster (LabDps).
    //
    // THE NODES (D-077, 2026-12-24): the right button leaves a coil in the air where you look, three at most
    // (LabMoves.TeslaNode). A bead that comes by one is thrown as lightning at the foe it sees, round any corner, and
    // harder for every other node on the way.
    public class TeslaRepeater : PrototypeGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/LabGuns.js.
        public override Vector2 HeldGrip => new Vector2(19f, 29f);

        public override Vector2 HeldMuzzle => new Vector2(68f, 23f);

        public override float HeldRecoil => 0.15f;

        public override float HeldKickback => 3.0f;

        // Its own round (D-065).
        public override int Round => ModContent.ProjectileType<TeslaBead>();

        public const int Nodes = 3;
        public const int NodeTicks = 1200;
        public const float NodeCast = 420f;
        public const float ArcReach = 380f;
        public const float NodeBonus = 0.25f;

        // What a bead strikes for after so many nodes.
        public static float ArcShare(int nodes) => 1f + NodeBonus * nodes;

        protected override bool SecondUse(Player player) => true;

        // Its frames are its coils (D-078): one less on the rail for every one out.
        public override int HeldFrame(Player player) => Math.Min(Nodes, StaffSpell.Count<TeslaNode>(player));

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (!cast.Right)
            {
                return false;
            }

            // the oldest comes off for a new one
            Projectile oldest = null;
            int out_ = 0, node = ModContent.ProjectileType<TeslaNode>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == cast.Player.whoAmI && p.type == node && p.timeLeft > 16)
                {
                    out_++;
                    oldest = oldest == null || p.timeLeft < oldest.timeLeft ? p : oldest;
                }
            }

            if (out_ >= Nodes)
            {
                oldest.timeLeft = 16;
                oldest.netUpdate = true;
            }

            // where you look, or as far on the way there as there is room
            Vector2 from = cast.From, to = cast.Cursor(NodeCast), home = from;

            for (float t = 0f; t <= 1f; t += 0.02f)
            {
                Vector2 at = Vector2.Lerp(from, to, t);

                if (Collision.SolidCollision(at - new Vector2(9f), 18, 18))
                {
                    break;
                }

                home = at;
            }

            cast.Cast<TeslaNode>(from, Vector2.Zero, 1f, home.X, home.Y);
            return true;
        }

        public override void SetDefaults()
        {
            SetGunDefaults(15, 10, ItemRarityID.Green, shootSpeed: 12f, knockBack: 2f);
            Item.width = 68;
            Item.height = 40;
            Item.value = Item.sellPrice(silver: 55);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EnergeticFragment>(12)
                .AddIngredient<DamagedCircuit>(8)
                .AddIngredient<EnergyCrystal>(4)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
