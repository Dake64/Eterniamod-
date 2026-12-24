using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Systems;

namespace Eternia.Content.Projectiles.Guardian
{
    // THE DOME (the Holy Shield, planted, D-077): the shield stands in the ground and its light stands over
    // it. Inside, its bearer and their team are hardened and mend; small shots break against it; foes burn a
    // little, over and over. The bearer has no shield while it stands -- and both hands.
    //
    // ai[0] its radius, ai[1] 1 when it was called back, ai[2] the shield's item type (its picture).
    // Each client looks after the player it plays, so nobody's life is written from outside.
    public class HolyDome : ShieldEcho
    {
        private const int Closes = 16;

        private static readonly Color Gold = new Color(255, 218, 110);
        private static readonly Color Pale = new Color(255, 246, 214);

        private int glint = 99;

        protected override int Lasts => HolyShield.DomeTicks;

        protected override int Every => HolyShield.DomeEvery;

        // (its bearer may hold anything: it burns on its own, and builds no Guard)
        protected override bool Bites => false;

        private float Open => MathHelper.Clamp(Age / 14f, 0f, 1f) * MathHelper.Clamp(Projectile.timeLeft / (float)Closes, 0f, 1f);

        private float Radius => Projectile.ai[0] * (1f - (1f - Open) * (1f - Open));

        public static Projectile Of(Player player) => Find(player, ModContent.ProjectileType<HolyDome>());

        // Called back (its owner's client). Always true: the button was for it.
        public static bool Close(Projectile dome)
        {
            if (dome.ai[1] == 0f)
            {
                dome.ai[1] = 1f;
                dome.netUpdate = true;
            }

            return true;
        }

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Volume = 0.7f, Pitch = 0.2f }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.8f, Pitch = 0.1f }, Projectile.Center);
            ShotFx.Punch(Projectile.Center, 3f, 9);

            if (!Main.dedServ)
            {
                ParticleBursts.Ring(Projectile.Center, Gold, 10f, Projectile.ai[0], 20, 3);
                ParticleBursts.Puff(Projectile.Center, Pale, 6, 30);
            }
        }

        protected override void Lives()
        {
            Player owner = Owner;

            if (!owner.active || owner.dead || Projectile.ai[1] > 0f || Vector2.Distance(owner.Center, Projectile.Center) > 1500f)
            {
                Projectile.timeLeft = Math.Min(Projectile.timeLeft, Closes);
            }

            if (owner.HeldItem.type == (int)Projectile.ai[2])
            {
                ShieldMove.LeaveArm(owner);
            }

            glint++;
            Lighting.AddLight(Projectile.Center - new Vector2(0f, 30f), Gold.ToVector3() * 0.9f * Open);
            Shelter(owner);
            Ward();

            if (!Main.dedServ && Age % 5 == 0)
            {
                float a = -Main.rand.NextFloat(MathHelper.Pi);
                ParticleBursts.Motes(Projectile.Center + a.ToRotationVector2() * Radius * Main.rand.NextFloat(0.3f, 1f), Gold, 1, 2f, 40);
            }
        }

        // Whoever is played here, if they are its bearer or on their team, and inside.
        private void Shelter(Player owner)
        {
            if (Main.dedServ || Open < 1f)
            {
                return;
            }

            Player me = Main.LocalPlayer;

            if (me.active && !me.dead && (me.whoAmI == owner.whoAmI || (me.team != 0 && me.team == owner.team)) &&
                Vector2.Distance(me.Center, Projectile.Center) < Radius)
            {
                me.AddBuff(BuffID.Ironskin, 30);
                me.AddBuff(BuffID.Regeneration, 30);
            }
        }

        // The small shots that come in through it break on it.
        private void Ward()
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile shot = Main.projectile[i];

                if (!ShotWard.Stops(shot) || Vector2.Distance(shot.Center, Projectile.Center) > Radius ||
                    Vector2.Distance(shot.Center - shot.velocity * (1 + shot.extraUpdates) * 1.5f, Projectile.Center) < Radius)
                {
                    continue;
                }

                glint = 0;
                SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.35f, Pitch = 0.8f }, shot.Center);
                ShotWard.Break(shot, Gold);
            }
        }

        public override bool? CanDamage() => Open >= 1f;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Radius);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.HitDirectionOverride = target.Center.X < Projectile.Center.X ? -1 : 1;

        protected override void Struck(NPC target, NPC.HitInfo hit) => ParticleBursts.Sparks(target.Center, Gold, 4, 2.6f, 16);

        public override void OnKill(int timeLeft) => SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.4f, Pitch = -0.4f }, Projectile.Center);

        public override bool PreDraw(ref Color lightColor)
        {
            Dome();
            Shield();
            return false;
        }

        // A vault of light: its rim, the ribs that hold it (they turn), two rings of it, and a sheen that
        // passes over when a shot breaks.
        private void Dome()
        {
            float r = Radius;
            Vector2 at = Projectile.Center;
            float turn = Main.GlobalTimeWrappedHourly * 0.35f, open = Open;
            float shine = MathHelper.Clamp(1f - glint / 14f, 0f, 1f);
            float breath = 0.85f + 0.15f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.4f);
            ArtCells.Begin();

            // faint within, stronger by the edge
            ArtCells.Band(at, r * 0.7f, r, -MathHelper.Pi, 0f, (t, a) => a * a < 0.1f ? Color.Transparent : Veil(Gold, a * a * (0.3f + 0.35f * shine) * open));

            for (int i = 0; i < 9; i++)
            {
                float across = (float)Math.Sin((i / 9f) * MathHelper.TwoPi + turn);
                float front = (float)Math.Cos((i / 9f) * MathHelper.TwoPi + turn) * 0.5f + 0.5f;

                for (float y = 0f; y < r - 2f; y += 2f)
                {
                    float x = across * (float)Math.Sqrt(r * r - y * y);
                    ArtCells.Dot(at + new Vector2(x, -y), Veil(Gold, (0.14f + 0.36f * front + 0.3f * shine) * open));
                }
            }

            foreach (float high in new[] { 0.42f, 0.76f })
            {
                float half = r * (float)Math.Sqrt(1f - high * high), y = r * high;

                for (float x = -half; x <= half; x += 2f)
                {
                    float dip = 5f * (float)Math.Sqrt(Math.Max(0f, 1f - x * x / (half * half)));
                    ArtCells.Dot(at + new Vector2(x, dip - y), Veil(Gold, 0.45f * open));
                }
            }

            ArtCells.Band(at, r - 4f, r, -MathHelper.Pi, 0f, (t, a) => Veil(a > 0.45f ? Pale : Gold, (0.8f + 0.2f * shine) * breath * open));
            ArtCells.End(Color.White, Color.Transparent);
        }

        // The shield itself, its foot in the ground.
        private void Shield()
        {
            int type = (int)Projectile.ai[2];

            if (type <= 0 || type >= TextureAssets.Item.Length || ContentSamples.ItemsByType[type] is not Item item)
            {
                return;
            }

            Texture2D texture = WeaponGlow.Sprite(item, out Rectangle source), glow = WeaponGlow.For(item);
            source.Y = 3 * item.height;
            source.Height = item.height;
            const float sunk = 5f;
            Vector2 at = Projectile.Center - new Vector2(0f, item.height / 2f - sunk) - Main.screenPosition;
            float fade = MathHelper.Clamp(Projectile.timeLeft / (float)Closes, 0f, 1f);
            Main.EntitySpriteDraw(texture, at, source, Lighting.GetColor(Projectile.Center.ToTileCoordinates() - new Point(0, 1)) * fade, 0f, source.Size() / 2f, 1f, SpriteEffects.None, 0);

            if (glow != null)
            {
                Main.EntitySpriteDraw(glow, at, source, Color.White * fade, 0f, source.Size() / 2f, 1f, SpriteEffects.None, 0);
            }
        }
    }
}
