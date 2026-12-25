using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Wind tier. Craftable. TAILWIND: an air blade that bounces twice off walls and floors, and throws you the
    // other way.
    public class GaleScepter : ElementalStaff
    {
        public override int Element => 2;

        public override int Signature => ElementalSignature.Carom;

        // Awakened (the Elementalist's infusion): twin air blades.
        public override int AwakenedShots => ElementalSignature.AwakenedGaleShots;

        // RIDING THE WIND (D-077, 2026-12-24): each blade throws you the other way. Aim down and it lifts you, aim
        // back and it carries you on; a blade cast in the air cuts deeper. The hops grow weaker until you
        // touch the ground again.
        public const float Push = 6.8f;
        public const float GroundPush = 2.6f;
        public const float HopFade = 0.82f;
        public const float AirBonus = 0.15f;

        private float hops = 1f;

        public override void HoldItem(Player player)
        {
            if (player.velocity.Y == 0f)
            {
                hops = 1f;
            }
        }

        protected override bool Gesture(in StaffCast cast)
        {
            Player player = cast.Player;
            bool air = player.velocity.Y != 0f, lifts = cast.Aim.Y > 0.45f;
            int blades = cast.Awakened ? AwakenedShots : 1;
            float share = (blades > 1 ? AwakenedShotShare : 1f) * (air ? 1f + AirBonus : 1f);

            for (int i = 0; i < blades; i++)
            {
                Vector2 way = cast.Velocity.RotatedBy(MathHelper.ToRadians(8f * (i - (blades - 1) / 2f)));
                Projectile.NewProjectile(cast.Source, cast.From, way, ModContent.ProjectileType<ElementalArsenalBolt>(), Math.Max(1, (int)(cast.Damage * share + 0.5f)),
                    cast.Knockback, player.whoAmI, Element, Signature, cast.Awakened ? 1f : 0f);
            }

            if (player.mount.Active || player.grappling[0] >= 0)
            {
                return true;
            }

            // against the aim, never faster than one push
            Vector2 back = -cast.Aim * (air || lifts ? Push * hops : GroundPush);
            Vector2 now = player.velocity;
            player.velocity.X = back.X > 0f ? Math.Max(now.X, Math.Min(now.X + back.X, Math.Max(now.X, Push))) : Math.Min(now.X, Math.Max(now.X + back.X, Math.Min(now.X, -Push)));

            if (lifts)
            {
                player.velocity.Y = Math.Min(now.Y, back.Y);
                player.fallStart = (int)(player.position.Y / 16f);
                hops *= HopFade;
            }

            // the gust that throws you, at your feet
            Color wind = ElementalAttunement.ColorOf(ElementalAttunement.Wind);
            Vector2 feet = lifts ? player.Bottom : player.Center + cast.Aim * 16f;
            ParticleBursts.Ring(feet, wind, 4f, air || lifts ? 34f : 18f, 14, 1);
            ShotFx.Cone(feet, cast.Aim, wind, air || lifts ? 9 : 4, 6f, 0.5f, 16);
            SoundEngine.PlaySound(SoundID.Item32 with { Volume = 0.6f, Pitch = 0.2f }, player.Center);
            return true;
        }

        public override void SetDefaults()
        {
            SetElementalDefaults(19, 22, 7, ItemRarityID.Green, 14f);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Cloud, 25)
                .AddIngredient(ItemID.Wood, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
