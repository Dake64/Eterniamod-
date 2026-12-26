using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Energy;
using Eternia.Content.Projectiles.Ranger.EnergyMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Start of Hardmode (adamantite). A slow, piercing slug. Its signature, DEAD WEIGHT: it runs
    // hot (13 heat a shot, 30% over the 5-second rule), and fired at 60% heat or more its slug
    // knocks back twice as hard and pierces twice as many.
    public class RailgunMkII : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(23f, 31f);

        public override Vector2 HeldMuzzle => new Vector2(82f, 19f);

        public override float HeldRecoil => 0.3f;

        public override float HeldKickback => 8.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 13f;

        protected override void ModifyBolt(Projectile bolt, float heatPercent)
        {
            if (heatPercent >= EnergySignatureRules.RailgunHeavyFrom)
            {
                bolt.penetrate *= EnergySignatureRules.RailgunHeavyMult;
                bolt.knockBack *= EnergySignatureRules.RailgunHeavyMult;
            }
        }

        protected override int Pierce => 4;
        protected override float ProjScale => 1.4f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<RailSlug>();

        // THE RODS (D-077): each stays stuck where it ended, and the right button's magnet brings them all home.
        public const int Rods = 6;
        public const int RodTicks = 900;
        public const float RodRange = 1400f;
        public const float RecallShare = 0.5f;

        private int into;

        protected override bool SecondUse(Player player) => Out(player) > 0;

        // How many are out there, waiting.
        private static int Out(Player player)
        {
            int type = ModContent.ProjectileType<StuckRod>(), count = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                count += p.active && p.owner == player.whoAmI && p.type == type && p.ai[1] == 0f ? 1 : 0;
            }

            return count;
        }

        // Its frames are its rack (D-078): six rods in it, four, two, none.
        public override int HeldFrame(Player player) => System.Math.Min(3, (Out(player) + 1) / 2);

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (!cast.Right)
            {
                return false;
            }

            int rod = ModContent.ProjectileType<StuckRod>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                if (Main.projectile[i].active && Main.projectile[i].owner == cast.Player.whoAmI && Main.projectile[i].type == rod && Main.projectile[i].ModProjectile is StuckRod { Called: false } stuck)
                {
                    stuck.Call();
                }
            }

            Vector2 muzzle = MuzzleAt(cast.Player, cast.Aim);
            SoundEngine.PlaySound(SoundID.Item93 with { Volume = 0.7f, Pitch = -0.4f }, muzzle);
            ParticleBursts.Ring(muzzle, new Color(255, 96, 72), 46f, 6f, 16, 2);
            return true;
        }

        public override void OnBoltHit(Projectile bolt, NPC target, Player player, int damageDone) => into = bolt.penetrate == 1 && target.active ? target.whoAmI + 1 : 0;

        public override void OnBoltEnd(Projectile bolt, Player player)
        {
            int foe = into;
            into = 0;

            if (Vector2.Distance(bolt.Center, player.Center) > RodRange)
            {
                return;
            }

            // (six at most: the oldest is lost)
            int rod = ModContent.ProjectileType<StuckRod>();
            Projectile oldest = null;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.type == rod && p.ai[1] == 0f && (oldest == null || p.timeLeft < oldest.timeLeft))
                {
                    oldest = p;
                }
            }

            if (Out(player) >= Rods)
            {
                oldest?.Kill();
            }

            float turn = bolt.rotation - MathHelper.PiOver2;
            Vector2 at = bolt.Center - turn.ToRotationVector2() * 8f;
            Projectile.NewProjectile(bolt.GetSource_FromThis(), at, foe > 0 ? at - Main.npc[foe - 1].Center : Vector2.Zero, rod,
                System.Math.Max(1, (int)(bolt.damage * RecallShare)), bolt.knockBack * 0.5f, bolt.owner, turn, 0f, foe);
        }

        public override void SetDefaults()
        {
            SetEnergyDefaults(130, 30, ItemRarityID.LightPurple, shootSpeed: 19f, knockBack: 6f);
            Item.width = 82;
            Item.height = 40;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<RailgunPrototype>(1)
                .AddRecipeGroup("EterniaAdamantite", 10)
                .AddIngredient<PlasmaCore>(2)
                .AddIngredient<AncientBattery>(3)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
