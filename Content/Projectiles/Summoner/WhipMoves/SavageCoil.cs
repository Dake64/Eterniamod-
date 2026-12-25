using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.NPCs;
using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner.WhipMoves
{
    // THE LASH STAYS WOUND ROUND THE FOE (Savage Lash; D-077, 2026-12-25; Kurama's rose whip). While the button is down it
    // tightens, harder each time, and the wound does not close; a light foe can hardly move. Let go, or get too far
    // from it, and it is torn off in one last blow. ai[0]: the foe plus one.
    public class SavageCoil : HeldWhip
    {
        private const int RipTicks = 14;

        // The same bone as the lash.
        private static readonly Color Plate = new Color(188, 160, 119);
        private static readonly Color Lit = new Color(230, 214, 172);
        private static readonly Color Dark = new Color(134, 105, 79);
        private static readonly Color Seam = new Color(78, 58, 56);
        private static readonly Color Thorn = new Color(255, 248, 220);

        private static readonly List<Vector2> Points = new List<Vector2>();
        private int squeezes;
        private int since = 99;
        private bool ripped;

        protected override string Subclass => "Beast Tamer";
        protected override int Lasts => 60;
        protected override int Every => Math.Max(6, Beat / SavageLash.SqueezesPerUse);

        public override bool ShouldUpdatePosition() => false;

        protected override bool Holds(Item item) => item.ModItem is SavageLash;

        private NPC Foe => FoeOf(Projectile.ai[0]);

        public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[0] - 1 ? base.CanHitNPC(target) : false;

        public override bool? CanDamage() => Held ? HeldTicks >= Every ? base.CanDamage() : false : Projectile.timeLeft > RipTicks - 4 ? base.CanDamage() : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => true;

        protected override void Goes()
        {
            NPC foe = Foe;
            since++;

            if (foe == null)
            {
                if (Held)
                {
                    Release();
                }

                return;
            }

            Projectile.Center = foe.Center;
            Reach(foe.Center);

            if (Held && Mine && Vector2.Distance(foe.Center, Owner.Center) > SavageLash.CoilReach)
            {
                Release();
            }

            if (Held && Light(foe))
            {
                foe.velocity *= 0.82f;
            }
        }

        protected override void LetGo()
        {
            ripped = true;
            Projectile.timeLeft = RipTicks;
            Anew();

            NPC foe = Foe;

            if (Main.dedServ || foe == null)
            {
                return;
            }

            Vector2 way = (Owner.MountedCenter - foe.Center).SafeNormalize(-Vector2.UnitY);
            SoundEngine.PlaySound(SoundID.Item153 with { Pitch = -0.3f, Volume = 0.9f }, foe.Center);
            SoundEngine.PlaySound(SoundID.NPCHit18 with { Volume = 0.7f }, foe.Center);
            ShotFx.Cone(foe.Center, way, new Color(206, 24, 40), 10, 6.5f, 0.7f, 24);
            ShotFx.Shards(foe.Center, Thorn, 6, 3.4f, 0.2f, 26, glowing: false);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= ripped ? SavageLash.RipShare : Math.Min(SavageLash.LastSqueeze, SavageLash.FirstSqueeze + SavageLash.SqueezeMore * squeezes);
            modifiers.HitDirectionOverride = target.Center.X < Owner.Center.X ? 1 : -1;
            modifiers.Knockback *= ripped ? 0.8f : 0f;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.Struck(target, hit, damageDone);
            BleedGlobalNPC.OpenBeastWound(Mod, target, Projectile.owner, 420);

            if (ripped)
            {
                return;
            }

            squeezes++;
            since = 0;
            SoundEngine.PlaySound(SoundID.NPCHit18 with { Pitch = 0.4f, Volume = 0.35f, MaxInstances = 3 }, target.Center);
            ShotFx.Shards(target.Center, new Color(206, 24, 40), 4, 2.2f, 0.22f, 22, glowing: false);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            NPC foe = Foe;

            if (foe == null)
            {
                return false;
            }

            Vector2 hand = Shoulder + new Vector2(Owner.direction * 10f, 2f);
            float leaving = Held ? 0f : 1f - Projectile.timeLeft / (float)RipTicks;
            float tight = Held ? MathHelper.Clamp(since / 5f, 0f, 1f) : 1f;
            float wide = MathHelper.Clamp(foe.width * 0.56f, 12f, 90f) + 5f * tight + leaving * 26f, tall = MathHelper.Clamp(foe.height * 0.34f, 8f, 70f);
            int turns = foe.height > 60 ? 4 : 3;
            Vector2 first = foe.Center + new Vector2(-Math.Sign(foe.Center.X - hand.X) * wide, -tall);

            Hang(first, hand, 4f + 8f * leaving);
            BaseEterniaWhipProjectile.DrawWhip<SavageWhipProjectile>(Projectile, Points, 1f - leaving * 0.8f, Owner.direction);
            ArtCells.Begin();

            // its near halves only: the far ones are behind the body
            for (int turn = 0; turn < turns; turn++)
            {
                float level = MathHelper.Lerp(-tall, tall, turn / (float)(turns - 1));
                Vector2 last = Vector2.Zero;

                int links = Math.Clamp((int)(wide * 0.7f), 14, 60);

                for (int i = 0; i <= links; i++)
                {
                    float a = MathHelper.Pi * i / links;
                    Vector2 on = foe.Center + new Vector2((float)Math.Cos(a) * wide * (turn % 2 == 0 ? -1f : 1f), level + (float)Math.Sin(a) * 7f + (i / (float)links - 0.5f) * 10f);

                    // lit along its back, dark along its belly, a seam between one plate and the next
                    if (i > 0)
                    {
                        bool seam = i % 4 == 0;
                        ArtCells.Line(last + new Vector2(0f, 4f), on + new Vector2(0f, 4f), seam ? Seam : Dark, 1);
                        ArtCells.Line(last + new Vector2(0f, 2f), on + new Vector2(0f, 2f), seam ? Seam : Plate, 1);
                        ArtCells.Line(last, on, seam ? Dark : Lit, 1);
                        ArtCells.Line(last - new Vector2(0f, 2f), on - new Vector2(0f, 2f), seam ? Dark : i % 4 == 2 ? Thorn : Lit, 1);
                    }

                    if (i % 8 == 2)
                    {
                        ArtCells.Line(on - new Vector2(0f, 4f), on - new Vector2(0f, 8f), Thorn);
                    }

                    last = on;
                }
            }

            ArtCells.End(LitAt(foe.Center, 0.3f), new Color(40, 16, 6), 1f - leaving);
            return false;
        }

        private static void Hang(Vector2 to, Vector2 from, float sag)
        {
            Points.Clear();
            int n = Math.Clamp((int)(Vector2.Distance(from, to) / 13f), 4, 60);

            for (int i = 0; i <= n; i++)
            {
                float k = i / (float)n;
                Points.Add(Vector2.Lerp(from, to, k) + new Vector2(0f, sag * 4f * k * (1f - k)));
            }
        }
    }
}
