using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Curses
{
    // THE CURSED WORDS (D-077, 2026-12-24): the Cursed Apprentice Tome speaks, and what it says happens. The word itself
    // flies, letter by letter: STOP stays round the first foe it meets and holds it; FALL throws down all it passes;
    // BREAK shatters on one, harder on a foe that was told to stop.
    //
    // ai[1]: 0 flying; a foe's index plus one, STOP round it. ai[2] the word.
    public class SpokenWord : CurseSpell
    {
        public const int Stop = 0;
        public const int Fall = 1;
        public const int Break = 2;
        public const int Words = 3;

        private const int Cell = 4;                 // a letter's dot: two art pixels
        private const int Step = Cell * 6;

        private static readonly string[] Text = { "STOP", "FALL", "BREAK" };

        protected override int Lasts => 90;

        protected override int Size => 28;

        protected override int Every => -1;

        private int Word => Math.Clamp((int)Third, 0, Words - 1);

        private bool Round => State > 0f;

        private float Half => Text[Word].Length * Step / 2f;

        private static Color[] Tones(int word) => word == Stop ? CurseArt.Violet : word == Fall ? CurseArt.Ghost : CurseArt.Blood;

        public static Color TintOf(int word) => Tones(word)[1];

        public override bool ShouldUpdatePosition() => !Round;

        public override bool? CanDamage() => Round || Projectile.localAI[1] > 0f ? false : null;

        protected override int MostFoes => Word == Fall ? 4 : 1;

        // Is there a STOP round this foe?
        public static bool Stopped(Player player, NPC npc)
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.ModProjectile is SpokenWord && (int)p.ai[1] == npc.whoAmI + 1)
                {
                    return true;
                }
            }

            return false;
        }

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.NPCHit54 with { Volume = 0.5f, Pitch = Word == Break ? -0.2f : 0.35f }, Projectile.Center);
        }

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, Tones(Word)[1].ToVector3() * 0.45f);

            if (Round)
            {
                NPC held = FoeOf(State);

                if (held == null)
                {
                    Projectile.timeLeft = Math.Min(Projectile.timeLeft, 6);
                    return;
                }

                Projectile.Center = held.Center;

                if (Light(held))
                {
                    held.velocity *= held.noGravity ? 0.72f : 1f;
                    held.velocity.X *= 0.72f;
                    held.netUpdate |= Age % 12 == 0;
                }

                return;
            }

            // broken: its letters are on their way down
            if (Projectile.localAI[1] > 0f)
            {
                Projectile.localAI[1]++;
                return;
            }

            if (!Main.dedServ && Age % 4 == 0)
            {
                Vector2 at = Projectile.Center + new Vector2(Main.rand.NextFloat(-Half, Half), Main.rand.NextFloat(-12f, 12f));
                ParticleSystem.Spawn(new PixelParticle(at, -Projectile.velocity * 0.06f, Tones(Word)[1], 16));
            }
        }

        // As wide as it is written.
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float half = Math.Min(Half * 0.8f, 8f + Age * 4f);
            return targetHitbox.Intersects(new Rectangle((int)(Projectile.Center.X - half), (int)Projectile.Center.Y - 14, (int)(half * 2f), 28));
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            bool stopped = Word == Break && Stopped(Owner, target);
            modifiers.SourceDamage *= Word == Stop ? CursedApprenticeTome.StopShare : Word == Fall ? CursedApprenticeTome.FallShare :
                stopped ? CursedApprenticeTome.ShatterShare : CursedApprenticeTome.BreakShare;
            modifiers.Knockback *= Word == Break ? 1.5f : 0f;
        }

        protected override void Curses(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 120);

            if (Word == Stop)
            {
                if (target.life > 0)
                {
                    State = target.whoAmI + 1;
                    Projectile.timeLeft = CursedApprenticeTome.StopTicks;
                    Projectile.velocity = Vector2.Zero;
                    Projectile.netUpdate = true;
                }

                SoundEngine.PlaySound(SoundID.Item37 with { Volume = 0.5f, Pitch = -0.4f }, target.Center);
                return;
            }

            if (Word == Fall)
            {
                ParticleBursts.Ring(target.Bottom, CurseArt.Ghost[1], 6f, 34f, 12, 2);
                return;
            }

            Projectile.localAI[1] = 1f;
            Projectile.timeLeft = 26;
            Projectile.velocity *= 0.1f;
            Projectile.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Shatter with { Volume = 0.6f, Pitch = -0.3f }, target.Center);
            ParticleBursts.Flash(target.Center, CurseArt.Blood[1], 1, 4, 10);
            ParticleBursts.Sparks(target.Center, CurseArt.Blood[0], 12, 6f, 22);
            ShotFx.Punch(target.Center, 2f, 8);
        }

        // FALL pulls down whoever it passes: on the server, which moves them.
        public override void PostAI()
        {
            if (Word != Fall || Round)
            {
                return;
            }

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (Light(npc) && npc.velocity.Y < 9f && Colliding(Projectile.Hitbox, npc.Hitbox) == true)
                {
                    npc.velocity = new Vector2(npc.velocity.X * 0.3f, 12f);
                    npc.netUpdate = true;
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color[] tones = Tones(Word);
            string text = Text[Word];
            float spoken = Round ? text.Length : Math.Min(text.Length, 1f + Age / 2f);
            float fade = MathHelper.Clamp(Projectile.timeLeft / 10f, 0f, 1f);
            ArtCells.Begin();

            for (int i = 0; i < text.Length && i < spoken; i++)
            {
                Vector2 at;
                float fallen = Projectile.localAI[1];

                if (Round)
                {
                    // four letters stand round the foe and turn
                    NPC foe = FoeOf(State);
                    float turn = Age * 0.05f + MathHelper.TwoPi * i / text.Length;
                    at = Projectile.Center + new Vector2((float)Math.Cos(turn) * ((foe?.width ?? 30) / 2f + 26f), (float)Math.Sin(turn) * ((foe?.height ?? 30) / 4f + 14f));
                }
                else
                {
                    at = Projectile.Center + new Vector2((i - (text.Length - 1) / 2f) * Step, 2f * (float)Math.Sin(Age * 0.35f + i));
                }

                Color main = fallen > 0f && Hash(i + (int)fallen / 3) < 0.3f ? tones[0] : tones[1];
                Letter(text[i], at, tones[0], main, fallen, i);
            }

            ArtCells.End(Color.White, tones[3], fade);
            return false;
        }

        // A letter of five by seven dots; broken, each dot goes its own way.
        private void Letter(char letter, Vector2 centre, Color top, Color main, float broken, int seed)
        {
            string[] rows = Glyph(letter);

            for (int y = 0; y < 7; y++)
            {
                for (int x = 0; x < 5; x++)
                {
                    if (rows[y][x] != '#')
                    {
                        continue;
                    }

                    Vector2 at = centre + new Vector2((x - 2f) * Cell, (y - 3f) * Cell);

                    if (broken > 0f)
                    {
                        float way = Hash(seed * 40 + y * 5 + x) - 0.5f;
                        at += new Vector2(way * 5f + (x - 2f) * 0.3f, (Hash(seed * 40 + y * 5 + x + 9) - 0.9f) * 3f) * broken + new Vector2(0f, 0.12f * broken * broken);
                    }

                    ArtCells.Dot(at, y < 2 ? top : main, Cell / Particle.ArtPixel);
                }
            }
        }

        private static string[] Glyph(char letter) => letter switch
        {
            'S' => new[] { ".####", "#....", "#....", ".###.", "....#", "....#", "####." },
            'T' => new[] { "#####", "..#..", "..#..", "..#..", "..#..", "..#..", "..#.." },
            'O' => new[] { ".###.", "#...#", "#...#", "#...#", "#...#", "#...#", ".###." },
            'P' => new[] { "####.", "#...#", "#...#", "####.", "#....", "#....", "#...." },
            'F' => new[] { "#####", "#....", "#....", "####.", "#....", "#....", "#...." },
            'A' => new[] { ".###.", "#...#", "#...#", "#####", "#...#", "#...#", "#...#" },
            'L' => new[] { "#....", "#....", "#....", "#....", "#....", "#....", "#####" },
            'B' => new[] { "####.", "#...#", "#...#", "####.", "#...#", "#...#", "####." },
            'R' => new[] { "####.", "#...#", "#...#", "####.", "#.#..", "#..#.", "#...#" },
            'E' => new[] { "#####", "#....", "#....", "####.", "#....", "#....", "#####" },
            _ => new[] { "#...#", "#..#.", "#.#..", "##...", "#.#..", "#..#.", "#...#" },     // K
        };
    }
}
