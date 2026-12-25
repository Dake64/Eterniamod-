using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner.WhipMoves
{
    // THE DANCE (Fusion Whip; D-077, 2026-12-25; Dragon Ball). Two summons that struck the marked foe almost at once: their
    // spirits meet over it, become one for a moment, twice as big, and cut it twice. ai[0]: the foe plus one. ai[1],
    // ai[2]: the identities of the two.
    public class FusionTwins : WhipSpell
    {
        private const int MeetTicks = 12;
        private const int StrikeTick = 17;

        private static readonly Color Pale = new Color(232, 244, 255);
        private static readonly Color Blue = new Color(140, 178, 244);
        private static readonly Color Rose = new Color(255, 170, 214);

        private Vector2 one, two;

        protected override string Subclass => "Advanced Summoner";
        protected override int Lasts => 30;
        protected override int MostFoes => 1;

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[0] - 1 ? base.CanHitNPC(target) : false;

        public override bool? CanDamage() => Age >= StrikeTick && Age <= StrikeTick + 2 ? base.CanDamage() : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => true;

        private Vector2 Meeting(NPC foe) => foe.Top - new Vector2(0f, 34f);

        protected override void Begins()
        {
            one = WhipPack.Of(Projectile.owner, Projectile.ai[1])?.Center ?? Projectile.Center - new Vector2(60f, 30f);
            two = WhipPack.Of(Projectile.owner, Projectile.ai[2])?.Center ?? Projectile.Center + new Vector2(60f, -30f);
        }

        protected override void Lives()
        {
            NPC foe = FoeOf(Projectile.ai[0]);

            if (foe == null)
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = foe.Center;

            if (Main.dedServ)
            {
                return;
            }

            if (Age == MeetTicks)
            {
                SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.4f, Volume = 0.5f, MaxInstances = 2 }, foe.Center);
                ParticleBursts.Flash(Meeting(foe), Pale, 2, 4, 8);
                ParticleBursts.Ring(Meeting(foe), Blue, 4f, 40f, 12, 2);
            }
            else if (Age == StrikeTick)
            {
                SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 0.3f, Volume = 0.5f, MaxInstances = 2 }, foe.Center);
                ParticleBursts.Sparks(foe.Center, Pale, 7, 5f, 16);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            NPC foe = FoeOf(Projectile.ai[0]);

            if (foe == null)
            {
                return false;
            }

            Vector2 meet = Meeting(foe);

            if (Age <= MeetTicks)
            {
                // the two come from both sides, mirrored, and lean into each other
                float k = Age / (float)MeetTicks, eased = k * k * (3f - 2f * k);
                Ghost(Projectile.ai[1], Vector2.Lerp(one, meet - new Vector2(26f, 0f) * (1f - eased * 0.8f), eased), 1f, Blue, 0.5f + 0.4f * k, false, 0.35f * eased);
                Ghost(Projectile.ai[2], Vector2.Lerp(two, meet + new Vector2(26f, 0f) * (1f - eased * 0.8f), eased), 1f, Rose, 0.5f + 0.4f * k, true, -0.35f * eased);
                return false;
            }

            float t = (Age - MeetTicks) / (float)(Lasts - MeetTicks);
            float down = MathHelper.Clamp((Age - MeetTicks) / (float)(StrikeTick - MeetTicks), 0f, 1f);
            Vector2 at = Vector2.Lerp(meet, foe.Center, down * down);
            Ghost(Projectile.ai[1], at, 1.9f, Pale, 1f - t, false, 0f);
            Ghost(Projectile.ai[2], at, 1.9f, Color.Lerp(Blue, Rose, 0.5f), (1f - t) * 0.7f, true, 0f);

            if (Age < StrikeTick)
            {
                return false;
            }

            float s = (Age - StrikeTick) / (float)(Lasts - StrikeTick), gone = Math.Max(0f, s * 1.6f - 0.6f);
            ArtCells.Begin();

            for (int cut = -1; cut <= 1; cut += 2)
            {
                Vector2 along = Vector2.Normalize(new Vector2(cut, 0.75f));
                float length = 88f * Math.Min(1f, s * 4f + 0.25f) * (1f - gone);
                Color tone = cut < 0 ? Rose : Blue;
                ArtCells.Strip(foe.Center - along * 44f + along * 88f * gone, along, length, 5f, (u, v) =>
                {
                    float wide = 0.8f + 3.8f * (float)Math.Sin(MathHelper.Pi * u / Math.Max(1f, length)), a = Math.Abs(v);
                    return a > wide ? Color.Transparent : a < wide * 0.45f ? Pale : tone;
                });
            }

            ArtCells.End(Color.White, Color.Transparent);
            return false;
        }

        // One of them, as it is drawn now, made of light.
        private void Ghost(float identity, Vector2 at, float scale, Color tone, float strength, bool mirrored, float lean)
        {
            Projectile creature = WhipPack.Of(Projectile.owner, identity);

            if (creature == null || strength <= 0f)
            {
                return;
            }

            Main.instance.LoadProjectile(creature.type);
            Texture2D sheet = TextureAssets.Projectile[creature.type].Value;
            Rectangle frame = sheet.Frame(1, Math.Max(1, Main.projFrames[creature.type]), 0, Math.Min(creature.frame, Math.Max(1, Main.projFrames[creature.type]) - 1));

            for (int i = 0; i < 2; i++)
            {
                Main.EntitySpriteDraw(sheet, at - Main.screenPosition, frame, (tone with { A = (byte)(i == 0 ? 90 : 0) }) * strength, lean, frame.Size() / 2f, scale, mirrored ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
            }
        }
    }
}
