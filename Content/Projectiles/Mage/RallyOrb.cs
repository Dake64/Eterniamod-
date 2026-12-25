using System;
using System.IO;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Players;

namespace Eternia.Content.Projectiles.Mage
{
    // THE APPRENTICE'S BALL (D-077, 2026-12-24): a ball of your element that comes back from whatever it
    // strikes. Cast as it reaches you and the staff bats it back, faster and harder; the third time it
    // bursts. Every strike of it fills your Elemental Link. Let it pass and it goes out in your hand.
    //
    // ai[1]: how many times it has been batted; half a one more on its way back.
    public class RallyOrb : StaffSpell
    {
        private const float Radius = 10f;
        private const float Blast = 70f;
        private const int BlastTicks = 16;

        protected override int Lasts => 300;

        protected override int Size => 18;

        public override bool Steered => Back;

        private int Batted => (int)State;

        private bool Back => State - (int)State > 0.25f;

        private bool Bursting => Projectile.localAI[1] > 0f;

        private bool Last => Batted >= ElementalApprenticeStaff.MostBats;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        // Within the staff's reach, on its way back.
        public static bool InReach(Projectile p, Player player) =>
            p.active && p.owner == player.whoAmI && p.type == ModContent.ProjectileType<RallyOrb>() && p.ModProjectile is RallyOrb { Back: true, Bursting: false }
            && Vector2.Distance(p.Center, player.MountedCenter) < ElementalApprenticeStaff.BatReach;

        // Its caster's client bats it.
        public void Bat(Vector2 aim, float speed)
        {
            State = Batted + 1f;
            Projectile.velocity = aim * speed * (1f + 0.2f * Batted);
            Projectile.timeLeft = Lasts;
            Projectile.tileCollide = true;
            Projectile.netUpdate = true;
            Anew();
        }

        protected override void Lives()
        {
            if (Bursting)
            {
                Projectile.localAI[1]++;
                Projectile.velocity *= 0f;
                return;
            }

            // batted, or turned: every client sees its state change
            if (Projectile.localAI[2] != State)
            {
                bool batted = State > Projectile.localAI[2] && !Back;
                Projectile.localAI[2] = State;

                if (batted && Batted > 0)
                {
                    Color color = SpellArt.Tones(Element)[1];
                    SoundEngine.PlaySound(SoundID.Item56 with { Volume = 0.7f, Pitch = -0.2f + 0.25f * Batted }, Projectile.Center);
                    ShotFx.Twinkle(Projectile.Center, color, 5 + 2 * Batted, 12, true);
                    ParticleBursts.Ring(Projectile.Center, color, 6f, 26f + 8f * Batted, 14, 2);
                }
            }

            Lighting.AddLight(Projectile.Center, ElementalistPlayer.ElementColor(Element).ToVector3() * 0.5f);

            if (!Main.dedServ && Age % (Last ? 1 : 2) == 0)
            {
                Color[] tones = SpellArt.Tones(Element);
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f), -Projectile.velocity * 0.1f, tones[Main.rand.Next(3)], 20, Last ? 2 : 1));
            }

            if (!Back)
            {
                if (Vector2.Distance(Projectile.Center, Owner.MountedCenter) > 760f)
                {
                    Turn(Projectile.velocity);
                }

                return;
            }

            // back to the hand
            Vector2 to = Owner.MountedCenter - Projectile.Center;
            float speed = to.Length() < ElementalApprenticeStaff.BatReach ? 5.5f : 14f;     // (it hangs a moment before the staff)
            Projectile.tileCollide = false;
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, to.SafeNormalize(Vector2.UnitY) * speed, 0.12f);

            if (to.Length() < 20f || !Owner.active || Owner.dead)
            {
                Projectile.Kill();
            }
        }

        // It has struck something: back it comes, in a lob.
        private void Turn(Vector2 went)
        {
            State = Batted + 0.5f;
            Projectile.velocity = new Vector2(-went.X * 0.45f, -Math.Abs(went.Y) * 0.3f - 3.5f);
            Projectile.tileCollide = false;
            Projectile.netUpdate = Mine || Projectile.netUpdate;
        }

        public override bool? CanDamage() => Back || Projectile.localAI[1] > 3f ? false : null;

        protected override int MostFoes => 5;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            Bursting ? CircleHits(targetHitbox, Projectile.Center, Blast) : null;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= 1f + ElementalApprenticeStaff.BatBonus * Batted;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            var ele = Owner.GetModPlayer<ElementalistPlayer>();

            if (!ele.Infused)
            {
                ele.GainLink(ElementalSignature.ApprenticeLink);
            }

            if (Bursting)
            {
                return;
            }

            if (Last)
            {
                Bursts();
                return;
            }

            ShotFx.Shards(Projectile.Center, SpellArt.Tones(Element)[1], 6, 3f, 0.1f, 22);
            Turn(Projectile.velocity);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Bursting)
            {
                return false;
            }

            if (Last)
            {
                Bursts();
            }
            else
            {
                Turn(oldVelocity);
            }

            return false;
        }

        private void Bursts()
        {
            Projectile.localAI[1] = 1f;
            Projectile.timeLeft = BlastTicks;
            Projectile.tileCollide = false;
            Projectile.velocity *= 0f;
            Projectile.netUpdate = Mine || Projectile.netUpdate;
            Color color = SpellArt.Tones(Element)[1];
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f, Pitch = 0.2f }, Projectile.Center);
            ParticleBursts.Ring(Projectile.Center, color, 10f, Blast + 14f, 20, 2);
            ShotFx.Shards(Projectile.Center, color, 16, 6f, 0.12f, 32);
            ShotFx.Punch(Projectile.Center, 2.5f, 8);
        }

        public override void SendExtraAI(System.IO.BinaryWriter writer) => writer.Write(Bursting);

        public override void ReceiveExtraAI(System.IO.BinaryReader reader)
        {
            if (reader.ReadBoolean() && !Bursting)
            {
                Bursts();
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (!Bursting)
            {
                ParticleBursts.Sparks(Projectile.Center, SpellArt.Tones(Element)[1], 6, 2.5f, 16);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Bursting)
            {
                SpellArt.Blast(Projectile.Center, Blast, Projectile.localAI[1] / BlastTicks, Projectile.identity, SpellArt.Tones(Element));
                return false;
            }

            float swell = 1f + 0.14f * Batted;
            Color[] tones = SpellArt.Tones(Element);

            for (int i = 0; i < Batted; i++)
            {
                // a mark for each time it was batted, circling it
                float turn = Age * 0.16f + MathHelper.TwoPi * i / Math.Max(1, Batted);
                ShotFx.Flare(Projectile.Center + turn.ToRotationVector2() * (Radius * swell + 7f), tones[0], 2);
            }

            SpellArt.Orb(Projectile.Center, Radius * swell, Element, Age, Projectile.velocity);

            // now!
            if (Mine && InReach(Projectile, Owner) && Age % 6 < 4)
            {
                ArtCells.Begin();
                ArtCells.Band(Projectile.Center, Radius * swell + 6f, Radius * swell + 8f, 0f, MathHelper.TwoPi, (a, r) => (int)(a * 16f) % 2 == 0 ? Color.White : Color.Transparent);
                ArtCells.End(Color.White, Color.Transparent, 0.9f);
            }

            return false;
        }
    }
}
