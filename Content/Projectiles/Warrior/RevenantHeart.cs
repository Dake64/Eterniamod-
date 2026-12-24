using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Warrior;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Warrior
{
    // THE REVENANT'S HEART (D-077): small, over the head of whoever holds the Revenite Cleaver, and only
    // they see it. It beats; a ring closes on it, and touches it on the beat. A click right then
    // quickens it (three paces); a click off the beat, or none for a while, calms it.
    //
    // It strikes nothing and decides nothing for anyone else: its owner's client keeps the time
    // (ReveniteCleaver.StartMove asks it), and the cut it allows is what travels.
    public class RevenantHeart : ModProjectile
    {
        // A click this many ticks from the beat is on it; and it is remembered this long, for a cut
        // that could not start yet.
        private const int Window = 5;
        private const int Remembered = 8;
        private const int Patience = 4;             // beats without a good click before it calms

        private static readonly Color Flesh = new Color(214, 56, 84);
        private static readonly Color Light = new Color(255, 136, 150);
        private static readonly Color Deep = new Color(126, 22, 50);
        private static readonly Color Ring = new Color(110, 235, 165);

        public int Tier { get; private set; }

        private int clock;
        private int idle;
        private bool down;
        private int since = 99;                     // ticks since the last fresh click
        private bool good;                          // was it on the beat?
        private int glad;                           // ticks it still shows a good beat

        public override string Texture => "ETERNIA/Content/Projectiles/Held/RuneCircle";

        // The swordsman's heart, made if it is not there (their client, every tick the cleaver is held).
        public static RevenantHeart Of(Player player)
        {
            int type = ModContent.ProjectileType<RevenantHeart>();

            if (player.ownedProjectileCounts[type] > 0)
            {
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile p = Main.projectile[i];

                    if (p.active && p.owner == player.whoAmI && p.type == type)
                    {
                        return p.ModProjectile as RevenantHeart;
                    }
                }
            }

            return null;
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 10;
        }

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        // Every tick, before the use is decided: was the button pressed just now, and on the beat?
        public void Listen(bool pressed)
        {
            since++;

            if (pressed && !down)
            {
                int beat = ReveniteCleaver.Beat(Tier);
                since = 0;
                good = clock <= Window || beat - clock <= Window;

                if (!good)
                {
                    Tier = 0;
                    idle = 0;
                }
            }

            down = pressed;
        }

        // Would a cut that starts now be on the beat?
        public bool OnBeat => good && since <= Remembered;

        // The cut starts: it takes the click with it. Returns the pace it was struck at.
        public int Take()
        {
            int was = Tier;
            good = false;
            idle = 0;
            glad = 14;
            Tier = Math.Min(ReveniteCleaver.TopTier, Tier + 1);
            return was;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];

            if (!owner.active || owner.dead || owner.HeldItem.ModItem is not ReveniteCleaver)
            {
                Projectile.Kill();
                return;
            }

            Projectile.timeLeft = 10;
            Projectile.Center = owner.Top - new Vector2(0f, 20f);
            glad--;

            if (++clock < ReveniteCleaver.Beat(Tier))
            {
                return;
            }

            clock = 0;

            if (++idle > Patience)
            {
                Tier = 0;
            }

            if (Projectile.owner == Main.myPlayer)
            {
                SoundEngine.PlaySound(SoundID.NPCHit18 with { Pitch = -0.8f, Volume = 0.14f + 0.05f * Tier });
            }
        }

        private static readonly string[] Shape =
        {
            ".oo.oo.",
            "ollooho",
            "olooooh",
            "oooooho",
            ".oooho.",
            "..oho..",
            "...o...",
        };

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.owner != Main.myPlayer)
            {
                return false;
            }

            float left = 1f - clock / (float)ReveniteCleaver.Beat(Tier);
            int swell = clock < 4 ? 1 : 0;
            Vector2 corner = Projectile.Center - new Vector2(7f, 7f);
            ArtCells.Begin();

            for (int y = 0; y < 7; y++)
            {
                for (int x = 0; x < 7; x++)
                {
                    char c = Shape[y][x];

                    if (c != '.')
                    {
                        ArtCells.Dot(corner + new Vector2(x * 2f + 1f, y * 2f + 1f - swell * 2f), c == 'l' || glad > 0 ? Light : c == 'h' ? Deep : Flesh);
                    }
                }
            }

            ArtCells.End(Color.White, new Color(48, 6, 22));

            // the ring that closes on it
            float r = 9f + 16f * left;
            Color ring = glad > 0 ? Light : Ring;
            ArtCells.Begin();
            ArtCells.Band(Projectile.Center - new Vector2(0f, 1f), r - 1f, r + 1f, 0f, MathHelper.TwoPi, (f, b) => new Color(ring.R, ring.G, ring.B, 0));
            ArtCells.End(Color.White, Color.Transparent, 0.25f + 0.65f * (1f - left));
            return false;
        }
    }
}
