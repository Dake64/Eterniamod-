using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Warrior;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Projectiles.Warrior.Moves
{
    // THE REVENITE CLEAVER HAS A HEART (D-077; RevenantHeart, over the swordsman): a click on its beat
    // is a heavy cut that quickens it, up to a gallop, and at the gallop every other cut sends its pulse out
    // (Finishers.Heartbeat). A click off the beat calms it; just holding the button is neither.
    //
    // ai[0]: 0 down, 1 up; +10 when it is on the beat; +20 when it is at the gallop.
    public class BeatCut : HeldMove
    {
        private static readonly Color Pulse = new Color(110, 235, 165);
        private static readonly Color Blood = new Color(236, 84, 110);

        private bool Up => (int)Projectile.ai[0] % 10 == 1;
        private bool OnBeat => Projectile.ai[0] >= 10f;
        private bool Gallop => Projectile.ai[0] >= 20f;

        protected override bool Wields(Item item) => item.ModItem is ReveniteCleaver;

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = OnBeat ? -0.35f : 0.05f, Volume = OnBeat ? 1f : 0.65f, PitchVariance = 0.05f }, Owner.Center);

            if (OnBeat)
            {
                SoundEngine.PlaySound(SoundID.NPCHit18 with { Pitch = -0.6f, Volume = 0.5f }, Owner.Center);

                if (!Main.dedServ)
                {
                    ParticleBursts.Ring(Owner.Center, Blood, 6f, Gallop ? 40f : 30f, 12, 1);
                }
            }
        }

        protected override void Move()
        {
            float wide = OnBeat ? 1.25f : 1f;
            Cut((Up ? 1.4f : -1.8f) * wide, (Up ? -1.7f : 1.35f) * wide, OnBeat ? 0.08f : 0.18f, OnBeat ? 0.8f : 1f);
        }

        protected override bool Cuts => T >= (OnBeat ? 0.08f : 0.18f) && T <= 0.85f;

        protected override float Width => OnBeat ? 28f : 20f;

        protected override int StopTicks(NPC.HitInfo hit) => OnBeat ? 4 : 1;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
            modifiers.Knockback *= OnBeat ? 1.4f : 0.6f;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            if (OnBeat)
            {
                ShotFx.Shards(target.Center, Blood, 8, 4f, 0.2f, 26);
                ShotFx.Punch(target.Center, 2f, 7);
            }

            if (Gallop && Up)
            {
                HeldFinisher.Spawn<Heartbeat>(Owner, Projectile, target.Center,
                    (int)(Projectile.damage / ReveniteCleaver.BeatDamage(ReveniteCleaver.TopTier) * ReveniteCleaver.PulseShare / Heartbeat.Beats + 0.5f));
            }
        }

        protected override void DrawMove(Color light)
        {
            if (OnBeat && Cuts)
            {
                DrawGhosts(Gallop ? Blood : Pulse, 4, 0.17f, 0.45f);
            }

            DrawSword(light);

            if (OnBeat)
            {
                DrawSword(new Color(Blood.R, Blood.G, Blood.B, 0), opacity: 0.5f * (1f - T));     // it flushes
            }
        }
    }
}
