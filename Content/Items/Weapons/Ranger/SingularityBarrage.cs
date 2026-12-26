using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // SUPPRESSION, after the Moon Lord (luminite and vortex fragments). The endgame minigun.
    //
    // THE WALL OF GUNS (D-077, 2026-12-24): each second it fires, a hole opens behind you and a barrel comes out of it to
    // fire along, five at most (GunMoves.PhantomCannon): 0.98x the S.D.M.G. with all of them. The right button
    // calls them to the cursor, and they collapse into one there (GunMoves.GrandCollapse). 1.15x.
    public class SingularityBarrage : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(23f, 39f);

        public override Vector2 HeldMuzzle => new Vector2(86f, 25f);

        public override float HeldRecoil => 0.3f;

        public override float HeldKickback => 8.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065); it converts its ammo: its signature is its round.
        public override int Round => ModContent.ProjectileType<CollapseRound>();

        public override bool ConvertsAmmo => true;

        public const int Cannons = 5;
        public const int CannonOpens = 60;
        public const int CannonEvery = 20;
        public const float CannonShare = 0.3f;
        public const int CannonWaits = 90;

        // Called in: the ticks they take, and what each one is worth in the collapse.
        public const int CallTicks = 16;
        public const float CollapseShare = 8f;
        public const float CollapseRadius = 130f;
        public const float CallReach = 640f;

        private int firing;

        // Its bullet's damage, its ammo's counted: its cannons' too.
        public int Blow { get; private set; }

        protected override bool SecondUse(Player player) => StaffSpell.Count<PhantomCannon>(player) > 0;

        protected override float SecondUsePace => 5f;

        // Its frames are its disc (D-078): it turns, a step a shot.
        public override int HeldFrame(Player player) => shotCount % 4;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            Player player = cast.Player;
            Blow = cast.Damage;

            if (cast.Right)
            {
                CallIn(cast);
                return true;
            }

            firing += player.itemAnimationMax;
            int open = StaffSpell.Count<PhantomCannon>(player);

            if (open < Cannons && firing >= CannonOpens)
            {
                firing = 0;
                cast.Cast<PhantomCannon>(player.Center, Vector2.Zero, 1f, FreePlace(player), cast.Aim.ToRotation());
            }

            return false;
        }

        // The first place in the wall nobody stands in.
        private static int FreePlace(Player player)
        {
            int taken = 0, type = ModContent.ProjectileType<PhantomCannon>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                taken |= p.active && p.owner == player.whoAmI && p.type == type ? 1 << (int)p.ai[0] : 0;
            }

            int place = 0;

            while (place < Cannons - 1 && (taken & 1 << place) != 0)
            {
                place++;
            }

            return place;
        }

        private void CallIn(in StaffCast cast)
        {
            Vector2 to = cast.Cursor(CallReach);
            int called = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == cast.Player.whoAmI && p.ModProjectile is PhantomCannon cannon && p.ai[2] == 0f)
                {
                    cannon.Call(to);
                    called++;
                }
            }

            firing = 0;

            if (called > 0)
            {
                cast.Cast<GrandCollapse>(to, Vector2.Zero, CollapseShare * called, 0f, called);
            }
        }

        protected override float SpreadDegrees => 4f;

        public override GunFamily Family => GunFamily.Suppression;

        public override void SetDefaults()
        {
            SetGunDefaults(43, 4, ItemRarityID.Red, shootSpeed: 13f, knockBack: 1.5f);
            Item.width = 86;
            Item.height = 50;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<TwinVortexSMG>(1)
                .AddIngredient(ItemID.LunarBar, 14)
                .AddIngredient(ItemID.FragmentVortex, 12)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
