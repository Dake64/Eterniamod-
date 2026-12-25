using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Infinity;

namespace Eternia.Content.Items.Weapons.Magic
{
    // THE INFINITY ARSENAL, 1/8 -- the first night. A rod of whittled wood and three fallen
    // stars. KINDLE (D-077, 2026-12-24): each cast throws a spark and leaves a light lit over your head, four at
    // most; the right button throws the lights, for nothing -- the first lesson of the well, that mana
    // spent well comes back. (Until then, every fifth cast was simply free.)
    public class ManaSpark : InfinityWeapon
    {
        public override string Texture => "ETERNIA/Content/Items/Weapons/Magic/ManaSpark";

        public override string SignatureName => "Kindle";
        public override string SignatureText => $"each cast leaves a light over your head, {MostLights} at most; right click throws them for no mana, and all {MostLights} together fly as one great star";

        protected override int Signature => ManaBolt.Spark;

        // Shares of the hit: a light thrown alone, and the four as one star.
        public const int MostLights = 4;
        public const float LightShare = 0.45f;
        public const float StarShare = 2.6f;
        public const float StarRadius = 62f;
        public const float LightSpeed = 13f;
        public const float StarSpeed = 15f;
        public const float Arch = 46f;

        // (a sconce of its candelabrum burns for each light lit)
        public override int HeldFrame(Player player) => System.Math.Min(MostLights, KindledLight.Of(player).Count);

        protected override bool SecondUse(Player player) => KindledLight.Of(player).Count > 0;

        protected override bool Gesture(in StaffCast cast)
        {
            List<Projectile> lit = KindledLight.Of(cast.Player);

            if (cast.Right)
            {
                if (lit.Count >= MostLights)
                {
                    Vector2 from = cast.Head(), to = Main.MouseWorld - from;

                    foreach (Projectile light in lit)
                    {
                        ParticleBursts.Sparks(light.Center, PureMana.Blue[1], 5, 3f, 14);
                        light.Kill();
                    }

                    cast.Cast<KindledStar>(from, to.SafeNormalize(cast.Aim) * StarSpeed, 1f, to.Length() / StarSpeed);
                    return true;
                }

                for (int i = 0; i < lit.Count; i++)
                {
                    ((KindledLight)lit[i].ModProjectile).Throw(1 + i * 4);
                }

                return true;
            }

            // one more, in the first place that is free
            if (lit.Count < MostLights)
            {
                int place = 0;

                while (lit.Exists(p => (int)p.ai[0] == place))
                {
                    place++;
                }

                cast.Cast<KindledLight>(cast.Head(), Vector2.Zero, 1f, place);
            }

            return false;     // and the spark itself goes
        }

        public override void SetDefaults()
        {
            Item.damage = 10;
            SetInfinityDefaults(useTime: 20, mana: 4, rare: ItemRarityID.White, shootSpeed: 9f, staff: true);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 48;
            Item.height = 48;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup(RecipeGroupID.Wood, 10)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
