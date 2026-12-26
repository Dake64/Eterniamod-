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
    // RIFLE, before Plantera (chlorophyte). A semi-automatic chlorophyte rifle: when its bullet does a
    // weak point's verb, the point bursts into spores that poison every foe within six tiles. 0.93x the
    // Megashark (GunDps; the spores are a status, not counted).
    //
    // IT TAKES ROOT (D-077, 2026-12-24): the right button plants the bulb of its magazine, and it grows into a flower
    // that shoots when you shoot (GunMoves.AutogunFlower). 1.2x.
    public class ChlorophyteAutogun : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(23f, 27f);

        public override Vector2 HeldMuzzle => new Vector2(72f, 19f);

        public override float HeldRecoil => 0.12f;

        public override float HeldKickback => 3.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065); it keeps the ammo's effect: the ammo's bullet wears it.
        public override int Round => ModContent.ProjectileType<SporeRound>();

        public const float SporeRadius = 96f;
        public const int SporeTicks = 240;

        public const int FlowerTicks = 600;
        public const float FlowerPlant = 400f;
        public const float FlowerReach = 480f;
        public const float SeedShare = 0.3f;
        public const int AloneEvery = 40;

        protected override bool SecondUse(Player player) => true;

        // Its frames are its bulb (D-078): it breathes; and there is none while the flower is out.
        public override int HeldFrame(Player player) => StaffSpell.Find<AutogunFlower>(player) != null ? 3 : (int)(Main.GameUpdateCount / 12 % 3);

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (cast.Right)
            {
                cast.Cast<AutogunFlower>(AutogunFlower.Foot(cast.Cursor(FlowerPlant)), Vector2.Zero, 1f, cast.Aim.ToRotation());
                return true;
            }

            (StaffSpell.Find<AutogunFlower>(cast.Player)?.ModProjectile as AutogunFlower)?.Join(Main.MouseWorld, cast.Damage);
            return false;
        }

        public override GunFamily Family => GunFamily.Rifle;

        public override void SetDefaults()
        {
            SetGunDefaults(86, 20, ItemRarityID.Lime, shootSpeed: 16f, knockBack: 4f);
            Item.width = 72;
            Item.height = 40;
        }

        public override void OnWeakPoint(Player player, NPC target, WeakVerb verb)
        {
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.friendly && npc.lifeMax > 5 && Vector2.Distance(npc.Center, target.Center) <= SporeRadius)
                {
                    npc.AddBuff(BuffID.Poisoned, SporeTicks);
                }
            }

            Particles.ParticleBursts.Puff(target.Center, new Color(110, 220, 110), 10, 40);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HellfireRepeater>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 12)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
