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
using Eternia.Content.Progression;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.Guns;
using Eternia.Content.Projectiles.Ranger.LabMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // A scratched shotgun with a canister of plasma bolted on top: five blobs a blast. 0.95x the Phoenix Blaster, point
    // blank (LabDps).
    //
    // THE PUMP (D-077, 2026-12-24): the right button pumps it, three times at most. Each pump is five blobs more, a wider blast,
    // and a harder kick: with three it is a wall of plasma, and it throws you off your feet.
    public class ExperimentalPlasmaShotgun : PrototypeGun, IHeldWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/LabGuns.js.
        public override Vector2 HeldGrip => new Vector2(21f, 29f);

        public override Vector2 HeldMuzzle => new Vector2(74f, 23f);

        public override float HeldRecoil => 0.35f;

        public override float HeldKickback => 7.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065).
        public override int Round => ModContent.ProjectileType<PlasmaSpatter>();

        public const int Pumps = 3;
        public const int PumpPellets = 5;
        public const float PumpPace = 0.55f;
        public const float PumpSpread = 7f;
        public const float PumpKick = 2.6f;

        private static readonly Color Plasma = new Color(255, 104, 208);

        private int pumped;
        private int blast;

        protected override int BulletsPerShot => 5;

        protected override float SpreadDegrees => 14f + PumpSpread * blast;

        protected override SoundStyle FireSound => SoundID.Item36;

        public override GunFamily Family => GunFamily.Shotgun;

        protected override int PelletsFor(int shot) => BulletsPerShot + PumpPellets * blast;

        protected override bool SecondUse(Player player) => pumped < Pumps;

        protected override float SecondUsePace => PumpPace;

        // Its frames are its canister (D-078): fuller with each pump.
        public override int HeldFrame(Player player) => pumped;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            Player player = cast.Player;

            if (cast.Right)
            {
                pumped++;
                Vector2 at = cast.Head(24f);
                SoundEngine.PlaySound(SoundID.Item149 with { Volume = 0.9f, Pitch = -0.3f + 0.25f * pumped }, at);
                SoundEngine.PlaySound(SoundID.Item15 with { Volume = 0.3f, Pitch = 0.2f * pumped }, at);
                ParticleBursts.Ring(at, Plasma, 26f + 6f * pumped, 6f, 12, 2);
                ShotFx.Shards(at, new Color(196, 132, 84), 2, 2.6f, 0.24f, 30, glowing: false);
                return true;
            }

            blast = pumped;
            pumped = 0;

            if (blast > 0)
            {
                HeldWeapon.MarkBig(player, Item);
                player.velocity -= cast.Aim * PumpKick * blast;
                player.fallStart = (int)(player.position.Y / 16f);
            }

            return false;
        }

        // A pumped blast, on every client.
        public void HeldBigUse(Player player, Vector2 muzzle, Vector2 aim)
        {
            ShotFx.Cone(muzzle, aim, Plasma, 18, 9f, 0.9f, 18);
            ParticleBursts.Ring(muzzle + aim * 14f, Plasma, 8f, 52f, 14, 3);
            ParticleBursts.Flash(muzzle, Plasma, 1, 2, 5);
            ShotFx.Punch(muzzle, 3.5f, 10);
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.45f, Pitch = 0.2f }, muzzle);
        }

        public override void SetDefaults()
        {
            SetGunDefaults(9, 34, ItemRarityID.Orange, shootSpeed: 12f, knockBack: 5f);
            Item.width = 74;
            Item.height = 40;
            Item.value = Item.sellPrice(silver: 80);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EnergeticFragment>(15)
                .AddIngredient<PlasmaCore>(6)
                .AddIngredient<EnergyCrystal>(10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
