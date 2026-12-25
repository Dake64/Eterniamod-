using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // THE DRAGONBONE BOW'S DRAW (D-077, 2026-12-24): a click is an arrow and its ghost, as ever. Held until the bones
    // creak, it is two dragons coiled round one arrow (CoiledDragon), through everything to the edge of
    // the world.
    public class DragonDraw : BowDraw
    {
        private bool ready;

        protected override float Full => DragonboneBow.DrawUses;

        protected override bool Holds(Item item) => item.ModItem is DragonboneBow;

        protected override void Goes()
        {
            if (!Held)
            {
                return;
            }

            Vector2 head = Head(18f);
            Lighting.AddLight(head, 0.1f * Drawn, 0.5f * Drawn, 0.45f * Drawn);

            if (!Main.dedServ && HeldTicks % 3 == 0)
            {
                // two spirits wind in toward the arrow
                float turn = HeldTicks * 0.23f;

                for (int i = 0; i < 2; i++)
                {
                    Vector2 from = head + (turn + i * MathHelper.Pi).ToRotationVector2() * (46f - 26f * Drawn);
                    ParticleSystem.Spawn(new PixelParticle(from, (head - from) * 0.05f, i == 0 ? new Color(110, 244, 214) : new Color(120, 168, 255), 20));
                }
            }

            if (!ready && Drawn >= 1f)
            {
                ready = true;
                SoundEngine.PlaySound(SoundID.Zombie103 with { Volume = 0.35f, Pitch = 0.2f }, Shoulder);
                ParticleBursts.Ring(head, new Color(110, 244, 214), 46f, 8f, 16, 2);
            }
        }

        protected override void Looses()
        {
            if (Drawn < 1f)
            {
                Loose(1f);
                Send<SpectralDragon>(Aim * 15f, DragonboneBow.DragonShare);
                return;
            }

            Loose(1f, 1.2f);
            SoundEngine.PlaySound(SoundID.Zombie104 with { Volume = 0.4f, Pitch = 0.3f }, Shoulder);
            ShotFx.Punch(Shoulder, 4f, 12);

            for (int i = 0; i < 2; i++)
            {
                Send<CoiledDragon>(Aim * DragonboneBow.CoilSpeed, DragonboneBow.CoilShare, i);
            }
        }
    }
}
