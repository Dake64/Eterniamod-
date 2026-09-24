using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.Particles
{
    // Eternia's particle library: keeps, moves and draws every Particle. Built in rather than
    // depending on a library mod (ParticleLibrary, Luminance), the way the damage colours were:
    // nothing for a player to install, nothing that breaks if a library is not updated.
    //
    //   - Visual only, on each client alone: nothing on a dedicated server, never a packet. An
    //     effect every player should see is spawned where the game already runs on every client
    //     (a ceremony, a projectile's AI, a hit).
    //   - Capped at MaxParticles: past it a new particle is simply not made, so a crowded screen
    //     never costs frames.
    //   - Moved with the dust (PostUpdateDusts: it stops while the game is paused) and drawn right
    //     after it (Main.DrawDust closes its own batch first -- checked in tModLoader's IL), in the
    //     world and with the game's zoom: the paint first, then the light, both with point
    //     sampling so every art pixel stays a crisp 2x2 block.
    //   - Cleared when the world closes.
    public class ParticleSystem : ModSystem
    {
        public const int MaxParticles = 2500;

        // How far past the screen's edge a particle is still drawn (a ring's centre, a long spark).
        private const float DrawMargin = 320f;

        private static readonly Particle[] particles = new Particle[MaxParticles];
        private static int count;

        public static int Count => count;

        public static Asset<Texture2D> GlowTexture { get; private set; }
        public static Asset<Texture2D> SmokeTexture { get; private set; }

        // Adds a particle; false when it was not made (a server, a full screen, no life to live).
        public static bool Spawn(Particle particle)
        {
            if (Main.dedServ || particle == null || particle.TimeLeft <= 0 || count >= MaxParticles)
            {
                return false;
            }

            particle.Begin();
            particles[count++] = particle;
            return true;
        }

        public static void Clear()
        {
            for (int i = 0; i < count; i++)
            {
                particles[i] = null;
            }

            count = 0;
        }

        public override void Load()
        {
            if (Main.dedServ)
            {
                return;
            }

            GlowTexture = ModContent.Request<Texture2D>("ETERNIA/Content/Particles/Glow");
            SmokeTexture = ModContent.Request<Texture2D>("ETERNIA/Content/Particles/Smoke");
            On_Main.DrawDust += DrawAfterDust;
        }

        public override void Unload()
        {
            Clear();
            GlowTexture = null;
            SmokeTexture = null;
        }

        public override void OnWorldUnload()
        {
            Clear();
        }

        // Every live particle moves once a tick; the finished ones leave and the rest keep their
        // order (a particle may spawn others while it moves: they join the end of the line).
        public override void PostUpdateDusts()
        {
            int kept = 0;

            for (int i = 0; i < count; i++)
            {
                Particle particle = particles[i];
                particle.Update();
                particle.TimeLeft--;

                if (particle.TimeLeft > 0)
                {
                    particles[kept++] = particle;
                }
            }

            for (int i = kept; i < count; i++)
            {
                particles[i] = null;
            }

            count = kept;
        }

        private static void DrawAfterDust(On_Main.orig_DrawDust orig, Main self)
        {
            orig(self);

            if (count == 0)
            {
                return;
            }

            DrawPass(additive: false);
            DrawPass(additive: true);
        }

        private static void DrawPass(bool additive)
        {
            bool any = false;

            for (int i = 0; i < count && !any; i++)
            {
                any = particles[i].Additive == additive;
            }

            if (!any)
            {
                return;
            }

            SpriteBatch spriteBatch = Main.spriteBatch;
            spriteBatch.Begin(
                SpriteSortMode.Deferred,
                additive ? BlendState.Additive : BlendState.AlphaBlend,
                SamplerState.PointClamp,
                DepthStencilState.None,
                RasterizerState.CullNone,
                null,
                Main.GameViewMatrix.TransformationMatrix);

            Vector2 screen = Main.screenPosition;
            float left = screen.X - DrawMargin;
            float top = screen.Y - DrawMargin;
            float right = screen.X + Main.screenWidth + DrawMargin;
            float bottom = screen.Y + Main.screenHeight + DrawMargin;

            for (int i = 0; i < count; i++)
            {
                Particle particle = particles[i];

                if (particle.Additive != additive ||
                    particle.Position.X < left || particle.Position.X > right ||
                    particle.Position.Y < top || particle.Position.Y > bottom)
                {
                    continue;
                }

                particle.Draw(spriteBatch, screen);
            }

            spriteBatch.End();
        }
    }
}
