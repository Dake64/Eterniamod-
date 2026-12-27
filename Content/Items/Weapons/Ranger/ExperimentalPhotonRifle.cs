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
    // A glass tube for a barrel and a prism behind it: fast, dead straight beads of light. 0.89x the Phoenix Blaster
    // (LabDps).
    //
    // BILLIARDS (D-077, 2026-12-24): its light bounces, three times, truly -- in as it goes out -- and is sharper for each. The way
    // it went stays drawn in the air (LabMoves.PhotonThread), and the right button lights every thread at once.
    public class ExperimentalPhotonRifle : PrototypeGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/LabGuns.js.
        public override Vector2 HeldGrip => new Vector2(23f, 25f);

        public override Vector2 HeldMuzzle => new Vector2(80f, 19f);

        public override float HeldRecoil => 0.15f;

        public override float HeldKickback => 4.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065).
        public override int Round => ModContent.ProjectileType<PhotonBead>();

        public const int Bounces = 3;
        public const float BounceBonus = 0.2f;
        public const int Threads = 8;
        public const int ThreadTicks = 260;
        public const float FlashShare = 0.5f;
        public const float ThreadPast = 170f;

        protected override SoundStyle FireSound => SoundID.Item41;

        private static int Out(Player player)
        {
            int count = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                count += Main.projectile[i] is { active: true } p && p.owner == player.whoAmI && p.ModProjectile is PhotonThread { Waits: true } ? 1 : 0;
            }

            return count;
        }

        protected override bool SecondUse(Player player) => Out(player) > 0;

        // Its frames are its prism (D-078): a colour more as the threads gather; whole, a rainbow.
        public override int HeldFrame(Player player)
        {
            int out_ = Out(player);
            return out_ == 0 ? 0 : out_ < 4 ? 1 : out_ < Threads ? 2 : 3;
        }

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (!cast.Right)
            {
                return false;
            }

            SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.6f, Pitch = 0.5f }, cast.Player.Center);
            SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.35f, Pitch = 0.6f }, cast.Player.Center);

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                if (Main.projectile[i] is { active: true } p && p.owner == cast.Player.whoAmI && p.ModProjectile is PhotonThread { Waits: true } thread)
                {
                    thread.LightUp();
                }
            }

            return true;
        }

        // In as it goes out, and sharper.
        public override void ModifyBulletHit(Projectile bullet, NPC target, Player player, ref NPC.HitModifiers modifiers)
        {
            if (bullet.ModProjectile is PhotonBead bead)
            {
                modifiers.SourceDamage *= 1f + BounceBonus * bead.Bounced;
            }
        }

        // The way a bead went, left in the air (a little past the foe it struck). On the shooter's client.
        public static void Leave(Projectile bead, Vector2[] way)
        {
            Player player = Main.player[bead.owner];
            PhotonThread oldest = null;
            int out_ = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                if (Main.projectile[i] is { active: true } p && p.owner == bead.owner && p.ModProjectile is PhotonThread { Waits: true } thread && p.timeLeft > 14)
                {
                    out_++;
                    oldest = oldest == null || p.timeLeft < oldest.Projectile.timeLeft ? thread : oldest;
                }
            }

            if (out_ >= Threads)
            {
                oldest.Fades();
            }

            int made = Projectile.NewProjectile(bead.GetSource_FromThis(), way[0], Vector2.Zero, ModContent.ProjectileType<PhotonThread>(),
                Math.Max(1, (int)(bead.damage * FlashShare + 0.5f)), 0f, bead.owner, 0f, 0f, Main.GameUpdateCount / 12 % 6);

            if (made >= 0 && made < Main.maxProjectiles && Main.projectile[made].ModProjectile is PhotonThread drawn)
            {
                drawn.Draw(way);
            }
        }

        public override void SetDefaults()
        {
            SetGunDefaults(28, 15, ItemRarityID.LightRed, shootSpeed: 15f, knockBack: 2.5f);
            Item.width = 80;
            Item.height = 36;
            Item.value = Item.sellPrice(silver: 90);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SpaceGun, 1)
                .AddIngredient<EnergyCrystal>(8)
                .AddIngredient<PlasmaCore>(5)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
