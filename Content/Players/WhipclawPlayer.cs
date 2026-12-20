using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Players
{
    // The Whipclaw's answer (D-070, 2026-12-19): when you are hit, the hook spurs your pack, as the
    // Vessel of the Whip spurs its hounds with a crack -- for 3 seconds every summon of yours (minions,
    // sentries and whips: anything that deals summon damage) deals 50% more. Another blow while it
    // runs only winds the 3 seconds back up; it never stacks. Taking off the hook drops it.
    // The player's own client decides (OnHurt and the projectile hit hook run there, and summons'
    // hits are computed by their owner); a remote copy never charges.
    public class WhipclawPlayer : ModPlayer
    {
        public const int AnswerTicks = 180;
        public const float AnswerBonus = 0.5f;

        public static readonly Color Violet = new Color(155, 67, 239);

        public bool Worn;
        private int answer;

        public bool Spurred => Worn && answer > 0 && Player.whoAmI == Main.myPlayer;

        public override void ResetEffects()
        {
            Worn = false;
        }

        public override void PostUpdate()
        {
            if (answer <= 0)
            {
                return;
            }

            if (!Worn)
            {
                answer = 0;
                return;
            }

            answer--;

            // While it runs, violet motes rise off your summons (one each every 6 ticks), so you see
            // which of them it spurs.
            if (Main.dedServ || answer % 6 != 0 || Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == Player.whoAmI && (p.minion || p.sentry))
                {
                    ParticleBursts.Motes(p.Center, Violet, 1, 8f, 22);
                }
            }
        }

        public override void OnHurt(Player.HurtInfo info)
        {
            if (!Worn || Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            bool fresh = answer <= 0;
            answer = AnswerTicks;

            if (fresh)
            {
                // The crack of the spur.
                ParticleBursts.Ring(Player.Center, Violet, 10f, 34f, 16, 2);
                SoundEngine.PlaySound(SoundID.Item152 with { Volume = 0.6f, Pitch = -0.3f }, Player.Center);
            }
        }

        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (!Spurred || !proj.DamageType.CountsAsClass(DamageClass.Summon))
            {
                return;
            }

            modifiers.SourceDamage *= 1f + AnswerBonus;

            if (!Main.dedServ)
            {
                ParticleBursts.Sparks(target.Center, Violet, 4, 4f, 16);
            }
        }
    }
}
