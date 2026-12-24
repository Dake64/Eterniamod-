using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Guardian.Moves
{
    // ROOTS (the Plaguebringer Wall, D-077): driven into the ground, it goes on growing under it and comes up
    // where the cursor is (RootWall). Projectile.velocity is that place, chosen by its owner's client.
    public class RootCall : ShieldMove
    {
        private const float Drives = 0.4f, Lands = 0.55f;

        private static readonly Color Leaf = new Color(150, 226, 80);
        private static readonly Color Earth = new Color(122, 86, 60);

        private Vector2 Place => Projectile.velocity;

        // Where the roots would come up: the floor under the cursor, no further than they reach; null: none.
        public static Vector2? Ground(Player player)
        {
            Vector2 to = Main.MouseWorld - player.Center;
            float x = player.Center.X + MathHelper.Clamp(to.X, -PlaguebringerWall.WallRange, PlaguebringerWall.WallRange);

            // from the cursor down, and if it hangs in the air, from the height of the feet
            float? floor = ShieldGround.Floor(x, Main.MouseWorld.Y, 2, 12) ?? ShieldGround.Floor(x, player.Bottom.Y, 6, 12);
            return floor is float y && Math.Abs(y - player.Bottom.Y) < PlaguebringerWall.WallRange ? new Vector2(x, y) : null;
        }

        protected override void Start() => SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.6f, Pitch = -0.5f }, Owner.Center);

        protected override void Move()
        {
            float up = EaseOut(Span(0f, Drives)), down = Span(Drives, Lands);
            down *= down;
            float back = EaseOut(Span(0.8f, 1f));
            Angle = Facing > 0 ? 0f : MathHelper.Pi;
            Hand = Shoulder + new Vector2(Facing * (12f + 4f * down - 4f * back), MathHelper.Lerp(-12f * up, 13f, down) - 11f * back);
            Reach = 0f;
            Lean = 0.26f * down * (1f - back);

            if (!Reaches(Lands))
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Volume = 0.6f, Pitch = -0.4f }, Owner.Center);

            if (!Main.dedServ)
            {
                ParticleBursts.Puff(Owner.Bottom + new Vector2(Facing * 16f, -4f), Earth, 6, 30);
            }

            if (Projectile.owner == Main.myPlayer)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Place, Vector2.Zero, ModContent.ProjectileType<RootWall>(), Projectile.damage, 0f, Projectile.owner);
            }
        }

        protected override bool Cuts => false;

        // The ground heaves from the shield to where they come up.
        protected override void Effects()
        {
            if (T < Lands)
            {
                return;
            }

            Vector2 from = Owner.Bottom + new Vector2(Facing * 16f, 0f);
            float x = MathHelper.Lerp(from.X, Place.X, EaseOut(Span(Lands, 0.95f)));

            if (ShieldGround.Floor(x, MathHelper.Lerp(from.Y, Place.Y, Span(Lands, 0.95f))) is float y)
            {
                ShotFx.Shards(new Vector2(x, y - 4f), Earth, 2, 3f, 0.25f, 20, false);
                ParticleBursts.Motes(new Vector2(x, y - 6f), Leaf, 1, 3f, 24);
            }
        }

        protected override void DrawMove(Color light)
        {
            float down = Span(Drives, Lands) * (1f - Span(0.8f, 1f));
            DrawShield(Hand, Facing * 0.2f * down, light);
        }
    }
}
