using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Energy;
using Eternia.Content.Projectiles.Ranger.EnergyMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-mechs. Seeking bolts that pierce two. Its signature, QUANTUM LEAP: one shot in five
    // fires twice -- a twin bolt beside the first.
    public class QuantumRifle : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(21f, 27f);

        public override Vector2 HeldMuzzle => new Vector2(78f, 19f);

        public override float HeldRecoil => 0.15f;

        public override float HeldKickback => 4.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 4f;

        private int shots;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (Quiet(player))
            {
                return base.Shoot(player, source, position, velocity, type, damage, knockback);
            }

            base.Shoot(player, source, position, velocity, type, damage, knockback);

            if (EnergySignatureRules.EveryNth(++shots, EnergySignatureRules.QuantumEvery))
            {
                base.Shoot(player, source, position, velocity.RotatedBy(0.06f), type, damage, knockback);
            }

            return false;
        }

        protected override int Pierce => 2;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<QuantumPhase>();

        // THE DOORS (D-077): a shot leaves one where it ends, the last three stay, and the right button is through the one
        // nearest the cursor.
        public const int Marks = 3;
        public const int MarkTicks = 480;
        public const float MarkRange = 1000f;
        public const int FlashRest = 60;
        public const float FlashReach = 84f;
        public const float FlashShare = 2f;
        public const float FlashPace = 0.5f;
        public const int DodgeTicks = 14;

        private uint wentAt;
        private int into;

        private static Projectile Door(Player player, Vector2 near, bool oldest)
        {
            int type = ModContent.ProjectileType<QuantumMark>();
            Projectile best = null;
            float least = float.MaxValue;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.type == type)
                {
                    float by = oldest ? p.timeLeft : Vector2.DistanceSquared(p.Center, near);

                    if (by < least && (oldest || Vector2.Distance(p.Center, player.Center) < MarkRange * 1.4f))
                    {
                        least = by;
                        best = p;
                    }
                }
            }

            return best;
        }

        protected override bool SecondUse(Player player) => (wentAt == 0 || Main.GameUpdateCount - wentAt >= FlashRest) && Door(player, player.Center, false) != null;

        protected override float SecondUsePace => FlashPace;

        // Its frames are its doors (D-078).
        public override int HeldFrame(Player player) => System.Math.Min(3, StaffSpell.Count<QuantumMark>(player));

        public override void OnBoltHit(Projectile bolt, NPC target, Player player, int damageDone) => into = target.active ? target.whoAmI + 1 : 0;

        public override void OnBoltEnd(Projectile bolt, Player player)
        {
            int foe = bolt.penetrate <= 0 ? into : 0;
            into = 0;

            if (Vector2.Distance(bolt.Center, player.Center) > MarkRange)
            {
                return;
            }

            if (StaffSpell.Count<QuantumMark>(player) >= Marks)
            {
                Door(player, player.Center, true)?.Kill();
            }

            Vector2 at = bolt.Center - bolt.velocity.SafeNormalize(Vector2.Zero) * 10f;
            Projectile.NewProjectile(bolt.GetSource_FromThis(), at, foe > 0 ? at - Main.npc[foe - 1].Center : Vector2.Zero, ModContent.ProjectileType<QuantumMark>(), 0, 0f, bolt.owner, foe);
        }

        // Room for a body by that point, or null.
        private static Vector2? Room(Player player, Vector2 by)
        {
            Vector2 corner = by - new Vector2(player.width, player.height) / 2f;

            for (int ring = 0; ring <= 5; ring++)
            {
                for (int i = 0; i < 8; i++)
                {
                    Vector2 at = corner + (MathHelper.TwoPi * i / 8f - MathHelper.PiOver2).ToRotationVector2() * ring * 9f;

                    if (!Collision.SolidCollision(at, player.width, player.height))
                    {
                        return at;
                    }
                }
            }

            return null;
        }

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (!cast.Right)
            {
                return false;
            }

            Player player = cast.Player;
            Projectile door = Door(player, Main.MouseWorld, false);

            if (door == null || Room(player, door.Center) is not Vector2 there)
            {
                return true;
            }

            Vector2 was = player.Center;
            int looked = player.direction;
            player.Teleport(there, FlashStyle);
            player.velocity = new Vector2(player.velocity.X * 0.4f, -2f);
            player.fallStart = (int)(player.position.Y / 16f);

            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                NetMessage.SendData(MessageID.TeleportEntity, -1, -1, null, 0, player.whoAmI, there.X, there.Y, FlashStyle);
            }

            wentAt = Main.GameUpdateCount;
            door.Kill();
            player.GetModPlayer<GunMovePlayer>().Dodge(DodgeTicks);
            cast.Cast<QuantumFlash>(player.Center, Vector2.Zero, FlashShare, was.X, was.Y, looked);
            return true;
        }

        // (vanilla's teleport with no dust of its own)
        public const int FlashStyle = TeleportationStyleID.DebugTeleport;

        public override void SetDefaults()
        {
            SetEnergyDefaults(49, 12, ItemRarityID.Yellow, shootSpeed: 13f);
            Item.width = 78;
            Item.height = 36;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<IonRifle>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 12)
                .AddIngredient<PlasmaCore>(8)
                .AddIngredient<AncientBattery>(4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
