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
    // A light, fast carbine that ends in a fork of two prongs. 0.89x the Minishark (LabDps).
    //
    // STATIC (D-077, 2026-12-24): it charges as you move with it in your hand. Each shot after that spends a little of it, hits
    // harder and leaps to one more foe; or the right button lets all of it go at once, from foe to foe
    // (LabMoves.StaticBolt).
    public class SparkCarbine : PrototypeGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/LabGuns.js.
        public override Vector2 HeldGrip => new Vector2(21f, 21f);

        public override Vector2 HeldMuzzle => new Vector2(68f, 13f);

        public override float HeldRecoil => 0.15f;

        public override float HeldKickback => 3.0f;

        // Its own round (D-065).
        public override int Round => ModContent.ProjectileType<CarbineSpark>();

        // The way you go to fill it (pixels), what a shot takes of it and gives for it; the thunder.
        public const float FullRun = 1000f;
        public const int SparkShots = 12;
        public const float SparkBonus = 0.5f;
        public const float LeapShare = 0.5f;
        public const float LeapReach = 180f;
        public const float ThunderLeast = 0.25f;
        public const float ThunderShare = 6f;
        public const float ThunderReach = 420f;
        public const float ThunderHop = 240f;
        public const int ThunderFoes = 4;
        public const float ThunderKeep = 0.75f;

        private static readonly Color Static = new Color(255, 236, 120);

        private float charge;
        private bool sparked;

        // How full it is (its owner's client).
        public float Charge => charge;

        public override void HoldItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
            {
                return;
            }

            float before = charge;
            charge = Math.Min(1f, charge + Math.Min(12f, player.velocity.Length()) / FullRun);

            if (before < 1f && charge >= 1f)
            {
                SoundEngine.PlaySound(SoundID.Item93 with { Volume = 0.45f, Pitch = 0.4f }, player.Center);
                ShotFx.Crackle(player.Center, Static, 5, 34f, 12);
            }

            // it stands out on you: a hair of lightning now and then, the more the fuller
            if (charge > 0.1f && Main.rand.NextFloat() < 0.02f + 0.14f * charge)
            {
                ShotFx.Crackle(player.position + new Vector2(Main.rand.NextFloat(player.width), Main.rand.NextFloat(player.height)), Static, 1, 10f + 12f * charge, 7);
            }
        }

        protected override bool SecondUse(Player player) => charge >= ThunderLeast;

        // Its frames are its battery (D-078): empty, waking, half, and lightning from prong to prong.
        public override int HeldFrame(Player player) => charge >= 1f ? 3 : (int)(charge * 3f);

        protected override float DamageFor(int shot) => sparked ? 1f + SparkBonus : 1f;

        protected override bool SpecialFor(int shot) => sparked;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (!cast.Right)
            {
                sparked = charge >= 1f / SparkShots;
                charge -= sparked ? 1f / SparkShots : 0f;
                return false;
            }

            Thunder(cast);
            charge = 0f;
            return true;
        }

        // Out of the prongs into the foe nearest the cursor, and on from there.
        private void Thunder(in StaffCast cast)
        {
            Vector2 from = cast.Head(46f), aim = cast.Cursor(ThunderReach);
            Span<int> struck = stackalloc int[ThunderFoes];
            float share = ThunderShare * charge;
            HeldWeapon.MarkBig(cast.Player, Item);

            for (int i = 0; i < ThunderFoes; i++)
            {
                NPC foe = NextFoe(i == 0 ? aim : from, from, i == 0 ? 150f : ThunderHop, struck[..i]);

                if (foe == null)
                {
                    // nobody there: it still goes off, into the air
                    if (i == 0)
                    {
                        cast.Cast<StaticBolt>(from, Vector2.Zero, 1f, aim.X, aim.Y);
                    }

                    return;
                }

                cast.Cast<StaticBolt>(from, Vector2.Zero, share, foe.Center.X, foe.Center.Y, foe.whoAmI + 1);
                struck[i] = foe.whoAmI + 1;
                from = foe.Center;
                share *= ThunderKeep;
            }
        }

        private static NPC NextFoe(Vector2 near, Vector2 from, float reach, ReadOnlySpan<int> but)
        {
            NPC best = null;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                float distance = Vector2.Distance(Vector2.Clamp(near, npc.TopLeft, npc.BottomRight), near);

                if (npc.CanBeChasedBy() && distance < reach && !but.Contains(i + 1) && Collision.CanHit(from, 0, 0, npc.position, npc.width, npc.height))
                {
                    reach = distance;
                    best = npc;
                }
            }

            return best;
        }

        // A charged shot leaps to one more foe.
        public override void OnBulletHit(Projectile bullet, NPC target, Player player, NPC.HitInfo hit, int damageDone)
        {
            if (!IsSpecial(bullet) || StaffSpell.NearestTo(target.Center, LeapReach, n => n.whoAmI != target.whoAmI) is not NPC other)
            {
                return;
            }

            Projectile.NewProjectile(bullet.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<StaticBolt>(),
                Math.Max(1, (int)(bullet.damage * LeapShare / (1f + SparkBonus))), 0f, player.whoAmI, other.Center.X, other.Center.Y, other.whoAmI + 1);
        }

        public override void SetDefaults()
        {
            SetGunDefaults(11, 12, ItemRarityID.Blue, shootSpeed: 11f, knockBack: 1.5f);
            Item.width = 68;
            Item.height = 34;
            Item.value = Item.sellPrice(silver: 25);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EnergeticFragment>(8)
                .AddIngredient<DamagedCircuit>(6)
                .AddRecipeGroup("IronBar", 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
