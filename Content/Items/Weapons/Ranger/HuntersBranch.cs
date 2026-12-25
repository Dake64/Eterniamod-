using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Globals;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Starter bow, from wood and gel. IT FIGHTS WITH ITS FEET (D-077, 2026-12-24): on the run or in the air it
    // shoots faster; standing still its arrows fly dead straight and hit harder. The right click springs
    // you back from the cursor, loosing two arrows on the way.
    public class HuntersBranch : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(24f, 32f);
        public override Vector2 HeldMuzzle => new Vector2(32f, 32f);

        // Its own arrow (D-065); it keeps the arrow's effect: the ammo's arrow wears it.
        public override int Round => ModContent.ProjectileType<BranchArrow>();

        public const float MovingPace = 1.15f;
        public const float StillBonus = 0.10f;
        public const int StraightTicks = 45;
        public const int SpringArrows = 2;
        public const float SpringShare = 0.7f;
        public const float SpringBack = 8.5f;
        public const float SpringUp = 6.2f;

        protected override float SecondUsePace => 1.5f;

        public override bool SecondShoots => true;

        // (off the ground only: nobody flies on it)
        protected override bool SecondUse(Player player) => player.velocity.Y == 0f && !player.mount.Active;

        private static bool Moving(Player player) => Math.Abs(player.velocity.X) > 2f || player.velocity.Y != 0f;

        public override float UseSpeedMultiplier(Player player) => base.UseSpeedMultiplier(player) * (player.altFunctionUse != 2 && Moving(player) ? MovingPace : 1f);

        public override void SetDefaults()
        {
            SetBowDefaults(5, 23, ItemRarityID.White, shootSpeed: 12.5f, knockBack: 1.5f);
            Item.width = 46;
            Item.height = 64;
        }

        protected override bool Gesture(in StaffCast cast, int arrow)
        {
            Player player = cast.Player;

            if (!cast.Right)
            {
                return false;
            }

            float away = cast.Aim.X >= 0f ? -1f : 1f;
            player.velocity = new Vector2(away * SpringBack, -SpringUp);
            player.fallStart = (int)(player.position.Y / 16f);
            SoundEngine.PlaySound(SoundID.Grass with { Volume = 0.8f }, player.Bottom);
            ShotFx.Shards(player.Bottom, new Color(120, 190, 70), 8, 3f, 0.14f, 30, glowing: false);
            ParticleBursts.Puff(player.Bottom, new Color(150, 128, 96), 4, 24);

            for (int i = 0; i < SpringArrows; i++)
            {
                Loose(cast, arrow, cast.From, cast.Velocity.RotatedBy((i - (SpringArrows - 1) / 2f) * 0.12f), SpringShare);
            }

            return true;
        }

        public override void OnArrowSpawn(Projectile arrow, Player player, bool perfect)
        {
            // standing still: a steady hand (the arrow says so to every client)
            if (player.altFunctionUse == 2 || Moving(player) || !arrow.TryGetGlobalProjectile(out ArcherBowGlobalProjectile shot))
            {
                return;
            }

            shot.signatureShot = true;
            arrow.damage = (int)(arrow.damage * (1f + StillBonus) + 0.5f);
            arrow.netUpdate = true;
        }

        // A still shot does not fall for its first stretch (vanilla's arrow counts in ai[0] to its fall).
        public override void UpdateArrow(Projectile arrow, Player player)
        {
            if (arrow.TryGetGlobalProjectile(out ArcherBowGlobalProjectile shot) && shot.signatureShot && ++shot.age < StraightTicks)
            {
                arrow.ai[0] = 0f;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Wood, 12)
                .AddIngredient(ItemID.Gel, 4)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
