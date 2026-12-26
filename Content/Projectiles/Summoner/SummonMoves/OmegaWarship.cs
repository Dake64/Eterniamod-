using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Buffs;
using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.EnergyMoves;
using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner.SummonMoves
{
    // THE WARSHIP (Omega Drone Kit, right click with three of them out; D-077, 2026-12-25; every combining machine). Your
    // Omega drones fly together and lock into the hull of one great ship over you: they fire no more on their own, and all
    // they had goes into its one gun, which you aim with the cursor. ai[0]: how many made it up. ai[1]: where its gun
    // points; its engineer's client says so.
    // Its sheet (tools/gen_legion.js) is the hull, two frames of its engines, bow to the right; the drones are its towers.
    public class OmegaWarship : StaffSpell
    {
        public const float Height = 150f;
        private const int Assembles = 26;
        private const int Winds = 14;
        public const int Hulls = 2;

        private float spent;

        public override string Texture => "ETERNIA/Content/Projectiles/Summoner/SummonMoves/OmegaWarship";

        protected override bool HasElement => false;
        protected override int Lasts => OmegaDroneKit.ShipTicks + Assembles;

        private int Drones => (int)Projectile.ai[0];
        private float Aim => Projectile.ai[1];

        // How far along to the next beam, 0 to 1.
        private float Winding => MathHelper.Clamp(((Age - Assembles) % OmegaDroneKit.BeamEvery - (OmegaDroneKit.BeamEvery - Winds)) / (float)Winds, 0f, 1f);

        private Vector2 Gun => Projectile.Center + new Vector2(Projectile.spriteDirection * 30f, 16f);

        // The Omega drones that can lock in: out, not on your body, not broken.
        public static int Ready(Player player)
        {
            DroneMinionPlayer fleet = player.GetModPlayer<DroneMinionPlayer>();
            int type = ModContent.ProjectileType<OmegaDrone>(), ready = 0;

            for (int i = 0; i < fleet.CountOf(type); i++)
            {
                ready += fleet.Member(type, i)?.ModProjectile is DroneMinion drone && drone.DockTicks <= 0 && drone.RebootTicks <= 0 ? 1 : 0;
            }

            return ready;
        }

        // Where the drone at that rank locks in: along its back and under its belly, from the bow to the stern.
        public Vector2 Berth(int rank)
        {
            int side = rank % 2 == 0 ? -1 : 1, place = rank / 2;
            Vector2 at = new Vector2(24f - 34f * (place % 4) - (side > 0 ? 14f : 0f), side * (22f + 14f * (place / 4)));
            return Projectile.Center + new Vector2(at.X * Projectile.spriteDirection, at.Y).RotatedBy(Projectile.rotation);
        }

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = Hulls;
            ProjectileID.Sets.MinionShot[Type] = true;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Summon;
        }

        // It fires; it rams nothing.
        public override bool? CanDamage() => false;

        protected override void Lives()
        {
            Player player = Owner;

            if (!player.active || player.dead || Age > 4 && Ready(player) < OmegaDroneKit.ShipLeast)
            {
                Projectile.Kill();
                return;
            }

            player.GetModPlayer<DroneMinionPlayer>().Ship = Projectile;

            if (Mine)
            {
                float to = (Main.MouseWorld - Projectile.Center).ToRotation();

                if (Math.Abs(MathHelper.WrapAngle(to - Aim)) > 0.05f && Age % 5 == 0 || Age <= 1)
                {
                    Projectile.ai[1] = to;
                    Projectile.netUpdate = true;
                }
            }

            int face = Math.Cos(Aim) < 0 ? -1 : 1;
            Projectile.spriteDirection = face;
            Vector2 station = player.Center + new Vector2(-face * 34f, -Height + 6f * (float)Math.Sin(Age * 0.05f));
            Projectile.velocity = Vector2.DistanceSquared(station, Projectile.Center) > 1400f * 1400f ? station - Projectile.Center : (station - Projectile.Center) * 0.1f;
            Projectile.rotation = MathHelper.Clamp(Projectile.velocity.X * 0.008f, -0.12f, 0.12f);
            Projectile.frame = Age / 4 % Hulls;
            spent *= 0.9f;
            Lighting.AddLight(Projectile.Center, AssembleRules.SuitColor(SuitKind.Omega).ToVector3() * 0.8f);

            if (Age < Assembles)
            {
                return;
            }

            if (Age == Assembles && !Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.Item149 with { Pitch = -0.4f, Volume = 0.9f }, Projectile.Center);
                ParticleBursts.Ring(Projectile.Center, AssembleRules.SuitColor(SuitKind.Omega), 20f, 110f, 22, 3);
                ParticleBursts.Flash(Projectile.Center, Color.White, 2, 6, 12);
                ShotFx.Punch(Projectile.Center, 5f, 12);
            }

            if (Age > Assembles && (Age - Assembles) % OmegaDroneKit.BeamEvery == 0)
            {
                Fires();
            }
        }

        private void Fires()
        {
            spent = 1f;
            Projectile.velocity -= Aim.ToRotationVector2() * 7f;

            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.Item122 with { Pitch = -0.1f, Volume = 0.6f }, Projectile.Center);
            }

            if (!Mine)
            {
                return;
            }

            // what they would all have fired since the last one, ShipShare times over
            float share = Ready(Owner) * OmegaDroneKit.BeamEvery / (float)ModContent.GetInstance<OmegaDrone>().ShotCooldown * OmegaDroneKit.ShipShare;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Gun + Aim.ToRotationVector2() * 20f, Aim.ToRotationVector2(), ModContent.ProjectileType<WarshipBeam>(),
                Math.Max(1, (int)(Projectile.damage * share + 0.5f)), Projectile.knockBack, Projectile.owner, EnergyMove.Clear(Gun, Aim.ToRotationVector2(), WarshipBeam.Reach));
        }

        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.Item149 with { Pitch = 0.2f, Volume = 0.6f }, Projectile.Center);
                ParticleBursts.Sparks(Projectile.Center, AssembleRules.SuitColor(SuitKind.Omega), 14, 5f, 26);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color tone = AssembleRules.SuitColor(SuitKind.Omega);
            float up = MathHelper.Clamp(Age / (float)Assembles, 0f, 1f), going = MathHelper.Clamp(Projectile.timeLeft / 14f, 0f, 1f);
            Texture2D hull = TextureAssets.Projectile[Type].Value;
            Rectangle source = hull.Frame(1, Hulls, 0, Projectile.frame);

            // it comes out of the light, bow to stern
            int shows = (int)(source.Width * Math.Min(up, going) / 2f) * 2;
            Rectangle part = new Rectangle(source.X, source.Y, shows, source.Height);
            SpriteEffects flip = Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Vector2 origin = new Vector2(flip == SpriteEffects.None ? source.Width / 2f : shows - source.Width / 2f, source.Height / 2f);
            Main.EntitySpriteDraw(hull, Projectile.Center - Main.screenPosition, part, Color.Lerp(lightColor, Color.White, 0.4f), Projectile.rotation, origin, 1f, flip, 0);

            if (up < 1f)
            {
                float edge = Projectile.Center.X + Projectile.spriteDirection * (shows - source.Width / 2f);
                ArtCells.Begin();
                ArtCells.Line(new Vector2(edge, Projectile.Center.Y - source.Height / 2f), new Vector2(edge, Projectile.Center.Y + source.Height / 2f), Color.White with { A = 0 }, 2);
                ArtCells.End(Color.White, Color.Transparent);
                return false;
            }

            // its gun, turned to the cursor
            Vector2 along = Aim.ToRotationVector2(), across = new Vector2(-along.Y, along.X);
            Vector2 breech = Gun - along * (10f * spent);
            ArtCells.Begin();

            for (float s = -8f; s <= 30f; s += 2f)
            {
                float wide = s < 2f ? 7f : s > 24f ? 5.5f : 4f;
                ArtCells.Line(breech + along * s - across * wide, breech + along * s + across * wide, new Color(96, 88, 132));
                ArtCells.Dot(breech + along * s - across * (wide - 1f) * Math.Sign(across.Y == 0f ? 1f : across.Y), new Color(180, 172, 214));
            }

            ArtCells.Line(breech + along * 4f, breech + along * 22f, Color.Lerp(new Color(120, 70, 190), Color.White, Math.Max(spent, Winding)));
            ArtCells.End(Color.Lerp(lightColor, Color.White, 0.4f), new Color(30, 24, 54));

            if (Winding > 0f)
            {
                Vector2 mouth = breech + along * 34f;
                ShotFx.Halo(mouth, tone, 1 + (int)(3f * Winding), Winding);
                ShotFx.Flare(mouth, Color.White, (int)(12f * Winding), Winding);
            }

            return false;
        }
    }
}
