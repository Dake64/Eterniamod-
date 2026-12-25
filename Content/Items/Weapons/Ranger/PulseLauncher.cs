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
    // An olive launcher that throws two charges a shot. 0.91x the Phoenix Blaster, their blasts counted (LabDps).
    //
    // BY REMOTE (D-077, 2026-12-24): a charge strikes, and stays where it struck -- a foe, a wall, the floor -- beating until the
    // right button sets all of them off (LabMoves.PulseMine), each harder for every other.
    public class PulseLauncher : PrototypeGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/LabGuns.js.
        public override Vector2 HeldGrip => new Vector2(23f, 29f);

        public override Vector2 HeldMuzzle => new Vector2(70f, 21f);

        public override float HeldRecoil => 0.3f;

        public override float HeldKickback => 7.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065).
        public override int Round => ModContent.ProjectileType<PulseCharge>();

        public const int Mines = 10;
        public const int MineTicks = 480;
        public const float BlastShare = 0.5f;
        public const float TogetherShare = 0.2f;
        public const float ButtonPace = 0.5f;

        // What one of so many blasts is worth beside a blast alone.
        public static float Together(int mines) => 1f + TogetherShare * (Math.Min(mines, Mines) - 1);

        protected override int BulletsPerShot => 2;

        protected override float SpreadDegrees => 7f;

        protected override bool SecondUse(Player player) => Out(player) > 0;

        protected override float SecondUsePace => ButtonPace;

        // Its frames are the lamps of its trigger box (D-078): none, a few, many, and all ten.
        public override int HeldFrame(Player player)
        {
            int out_ = Out(player);
            return out_ == 0 ? 0 : out_ < 4 ? 1 : out_ < Mines ? 2 : 3;
        }

        private static int Out(Player player)
        {
            int count = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                count += Main.projectile[i] is { active: true } p && p.owner == player.whoAmI && p.ModProjectile is PulseMine { Waits: true } ? 1 : 0;
            }

            return count;
        }

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (!cast.Right)
            {
                return false;
            }

            // from the nearest out, one after another
            int all = Out(cast.Player);
            SoundEngine.PlaySound(SoundID.Mech with { Volume = 0.9f, Pitch = 0.3f }, cast.Player.Center);

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                if (Main.projectile[i] is { active: true } p && p.owner == cast.Player.whoAmI && p.ModProjectile is PulseMine { Waits: true } mine)
                {
                    mine.Go(2 + (int)Math.Min(24f, Vector2.Distance(p.Center, cast.Player.Center) / 24f), all);
                }
            }

            return true;
        }

        // A charge that struck stays there. On the shooter's client.
        public static void Leave(Projectile round, NPC foe)
        {
            var player = Main.player[round.owner];
            Vector2 at = foe != null ? Vector2.Clamp(round.Center, foe.position + new Vector2(4f), foe.BottomRight - new Vector2(4f)) : round.Center;

            // the oldest goes for an eleventh
            if (Out(player) >= Mines)
            {
                PulseMine oldest = null;

                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    if (Main.projectile[i] is { active: true } p && p.owner == round.owner && p.ModProjectile is PulseMine { Waits: true } mine && (oldest == null || p.timeLeft < oldest.Projectile.timeLeft))
                    {
                        oldest = mine;
                    }
                }

                oldest?.Go(0, 1);
            }

            Projectile.NewProjectile(round.GetSource_FromThis(), at, foe != null ? at - foe.Center : Vector2.Zero, ModContent.ProjectileType<PulseMine>(),
                Math.Max(1, (int)(round.damage * BlastShare + 0.5f)), round.knockBack, round.owner, foe != null ? foe.whoAmI + 1 : 0f);
        }

        public override void OnBulletHit(Projectile bullet, NPC target, Player player, NPC.HitInfo hit, int damageDone)
        {
            if (bullet.ModProjectile is PulseCharge charge && !charge.Left)
            {
                charge.Left = true;
                Leave(bullet, target);
            }
        }

        public override void SetDefaults()
        {
            SetGunDefaults(12, 25, ItemRarityID.Orange, shootSpeed: 11f, knockBack: 3.5f);
            Item.width = 70;
            Item.height = 40;
            Item.value = Item.sellPrice(silver: 70);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EnergeticFragment>(12)
                .AddIngredient<EnergyCrystal>(8)
                .AddIngredient<PlasmaCore>(3)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
