using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Ranger.GunMoves
{
    // THE TRAINING PISTOL'S DUEL (D-077, 2026-12-24): a foe is called out, and a pocket watch opens and plays. When it
    // snaps shut, DRAW: the shot fired in that breath is the one that counts. Fire before it and the duel is
    // off; sleep through it, too.
    //
    // ai[0] the foe, ai[1] the tick the watch shuts at (its owner drew the lot), ai[2] 0 waiting, 1 won, 2 lost.
    public class Duel : GunSpell
    {
        private static readonly Color Gold = new Color(244, 196, 92);
        private static readonly Color Pale = new Color(255, 240, 190);
        private static readonly Color Bronze = new Color(150, 96, 44);
        private static readonly Color Dark = new Color(48, 28, 26);
        private static readonly Color Red = new Color(232, 52, 44);

        private float told;

        protected override int Lasts => 200;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        private int Bell => (int)State;

        private bool Over => Projectile.ai[2] != 0f;

        private bool Rung => !Over && Age >= Bell;

        // Somebody fired. On the duellist's client: was it the draw?
        public bool Fired()
        {
            if (Over)
            {
                return false;
            }

            End(Rung ? 1f : 2f);
            return Projectile.ai[2] == 1f;
        }

        private void End(float how)
        {
            Projectile.ai[2] = how;
            Projectile.timeLeft = 24;
            Projectile.netUpdate = true;
        }

        protected override void Begins() => SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.6f, Pitch = -0.2f }, Projectile.Center);

        protected override void Lives()
        {
            Projectile.Center = Owner.Top - new Vector2(0f, 34f * Owner.gravDir);
            NPC foe = FoeOf(Projectile.ai[0]);

            if (Projectile.ai[2] != told)
            {
                told = Projectile.ai[2];
                SoundEngine.PlaySound(told == 1f ? SoundID.Item36 with { Volume = 0.6f, Pitch = 0.3f } : SoundID.Item16 with { Volume = 0.3f, Pitch = -0.4f }, Owner.Center);
            }

            if (Over)
            {
                return;
            }

            if (Mine && (foe == null || Owner.dead || Owner.HeldItem.ModItem is not TrainingPistol || Age > Bell + TrainingPistol.DrawWindow))
            {
                End(2f);
                return;
            }

            // (a light one stands and waits, too)
            if (foe != null && Light(foe) && Age < Bell)
            {
                foe.velocity.X *= 0.82f;
            }

            if (Age == Bell)
            {
                SoundEngine.PlaySound(SoundID.Item37 with { Volume = 0.8f, Pitch = 0.5f }, Owner.Center);
                ShotFx.Twinkle(Projectile.Center, Pale, 9, 16);

                if (foe != null)
                {
                    ParticleBursts.Ring(foe.Center, Red, 46f, 10f, 14, 2);
                }

                if (Mine)
                {
                    CombatText.NewText(Owner.Hitbox, Red, "DRAW!", dramatic: true);
                }
            }
            else if (Age % 15 == 0 && Age < Bell)
            {
                SoundEngine.PlaySound(SoundID.MenuTick with { Volume = 0.5f, Pitch = Age % 30 == 0 ? 0.1f : -0.1f }, Owner.Center);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float fade = Math.Min(1f, Projectile.timeLeft / 14f);
            bool open = !Over && Age < Bell;
            Vector2 at = Projectile.Center;
            float swing = 0.14f * (float)Math.Sin(Age * 0.13f);

            // the watch: its case, its face with one hand, its lid up while it plays
            SpellArt.Fill(at, 22f, 30f, (dx, dy) =>
            {
                float x = dx - dy * swing;
                float r2 = x * x + dy * dy, lid = dy + 17f;

                if (r2 < 132f)
                {
                    if (r2 > 88f || !open)
                    {
                        return r2 > 116f ? Bronze : x + dy < -7f ? Pale : !open && r2 < 26f ? Bronze : Gold;
                    }

                    // (the hand never tells when: it only turns)
                    float turn = Age * 0.105f, hx = (float)Math.Sin(turn), hy = -(float)Math.Cos(turn);
                    float along = x * hx + dy * hy, across = Math.Abs(x * hy - dy * hx);
                    return along > -1f && along < 7f && across < 1.1f ? Dark : r2 > 62f && (Math.Abs(x) < 1.1f || Math.Abs(dy) < 1.1f) ? Bronze : new Color(250, 244, 224);
                }

                if (open && x * x / 132f + lid * lid / 20f < 1f && dy < -11f)
                {
                    return x * x / 100f + lid * lid / 10f < 1f ? Bronze : Gold;
                }

                return r2 < 170f ? Dark : Math.Abs(x) < 2.4f && dy > 11f && dy < 16f ? Gold : Color.Transparent;
            }, fade);

            // the one called out: a ring that closes with the music, and the mark when it stops
            if (FoeOf(Projectile.ai[0]) is not NPC foe || Over)
            {
                return false;
            }

            float round = Math.Max(foe.width, foe.height) * 0.5f + 16f;
            float beat = Rung ? 0f : 3f * (float)Math.Sin(Age * 0.2f);
            ArtCells.Begin();

            for (int i = 0; i < 4; i++)
            {
                float from = MathHelper.PiOver4 + i * MathHelper.PiOver2 - 0.42f;
                ArtCells.Band(foe.Center, round + beat, round + beat + 3.5f, from, from + 0.84f, (s, b) => Rung ? Red : Gold);
            }

            if (Rung)
            {
                Vector2 mark = foe.Top - new Vector2(0f, 34f);

                for (int y = 0; y < 11; y++)
                {
                    for (int x = -1; x <= 1; x++)
                    {
                        if (y < 7 && (y < 4 || x == 0) || y > 8)
                        {
                            ArtCells.Dot(mark + new Vector2(x * 2f, y * 2f), Red);
                        }
                    }
                }
            }

            ArtCells.End(Color.White, Dark);
            return false;
        }
    }
}
