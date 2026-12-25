using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Projectiles.Ranger.LabMoves
{
    // THE WAY A PHOTON WENT (D-077, 2026-12-24): a bead of the Experimental Photon Rifle leaves its path drawn, corners and
    // all, thin as a hair. The right button lights every one of them at once: for a moment each is a beam,
    // and cuts whoever stands on it.
    //
    // Its corners travel with it (SendExtraAI); ai[1] 1 once it is lit; ai[2] its colour.
    public class PhotonThread : GunSpell
    {
        private static readonly Color[] Rainbow = { new Color(255, 104, 104), new Color(255, 190, 84), new Color(250, 244, 120), new Color(112, 240, 140), new Color(104, 196, 255), new Color(190, 128, 255) };

        private Vector2[] corners = Array.Empty<Vector2>();
        private int since;

        protected override int Lasts => ExperimentalPhotonRifle.ThreadTicks;

        protected override int MostFoes => 5;

        private bool Lit => State == 1f;

        private Color Tone => Rainbow[(int)Projectile.ai[2] % Rainbow.Length];

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Lit && since <= 3 ? null : false;

        // On the shooter's client, as it is made.
        public void Draw(Vector2[] way)
        {
            corners = way;
            Projectile.netUpdate = true;
        }

        public void LightUp()
        {
            State = 1f;
            Projectile.timeLeft = 22;
            Projectile.netUpdate = true;
        }

        public bool Waits => !Lit && corners.Length > 1;

        // It gives its place to a newer one.
        public void Fades() => Projectile.timeLeft = Math.Min(Projectile.timeLeft, 14);

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float at = 0f;

            for (int i = 1; i < corners.Length; i++)
            {
                if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), corners[i - 1], corners[i], 14f, ref at))
                {
                    return true;
                }
            }

            return false;
        }

        protected override void Lives()
        {
            if (!Lit)
            {
                return;
            }

            if (++since == 1)
            {
                for (int i = 1; i < corners.Length; i++)
                {
                    ShotFx.Twinkle(corners[i], Color.White, 5, 14);
                }
            }

            for (int i = 1; i < corners.Length; i++)
            {
                Lighting.AddLight((corners[i - 1] + corners[i]) / 2f, Tone.ToVector3() * 0.6f);
                Lighting.AddLight(corners[i], Tone.ToVector3() * 0.6f);
            }
        }

        public override void SendExtraAI(System.IO.BinaryWriter writer)
        {
            writer.Write((byte)corners.Length);

            foreach (Vector2 corner in corners)
            {
                writer.WriteVector2(corner);
            }
        }

        public override void ReceiveExtraAI(System.IO.BinaryReader reader)
        {
            corners = new Vector2[reader.ReadByte()];

            for (int i = 0; i < corners.Length; i++)
            {
                corners[i] = reader.ReadVector2();
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (corners.Length < 2)
            {
                return false;
            }

            ArtCells.Begin();

            if (!Lit)
            {
                // a hair of light, a grain of it running along
                float run = Age * 9f % 260f, gone = 0f;

                for (int i = 1; i < corners.Length; i++)
                {
                    Vector2 way = corners[i] - corners[i - 1];
                    float length = way.Length();
                    way = way.SafeNormalize(Vector2.UnitX);

                    for (float s = 0f; s < length; s += 2f)
                    {
                        float past = (gone + s - run + 2600f) % 260f;
                        ArtCells.Dot(corners[i - 1] + way * s, past < 22f ? Color.White : Glow(Tone, 0.55f));
                    }

                    gone += length;
                    ArtCells.Dot(corners[i], Color.White, i < corners.Length - 1 ? 2 : 1);
                }

                ArtCells.End(Color.White, Color.Transparent, 0.75f * Math.Min(1f, Projectile.timeLeft / 20f));
                return false;
            }

            float left = Projectile.timeLeft / 22f, wide = 2f + 5f * left;

            for (int i = 1; i < corners.Length; i++)
            {
                Vector2 way = corners[i] - corners[i - 1];
                ArtCells.Strip(corners[i - 1], way.SafeNormalize(Vector2.UnitX), way.Length(), wide, (s, b) => Math.Abs(b) < wide * 0.4f ? Color.White : Tone);
                float r = 4f + 6f * left;
                Vector2 at = corners[i];
                SpellArt.Cells(at, r, r, (dx, dy) => Math.Abs(dx) + Math.Abs(dy) < r ? Color.White : Color.Transparent);
            }

            ArtCells.End(Color.White, Color.Lerp(Tone, Color.Black, 0.55f), Math.Min(1f, left * 1.7f));
            return false;
        }
    }
}
