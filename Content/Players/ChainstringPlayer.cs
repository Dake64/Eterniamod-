using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Players
{
    // The Chainstring's answer (D-070, 2026-12-18): when you are hit, the string pulls taut, and your
    // next shot within 3 seconds is the boss's marked shot -- 50% more damage, and an arrow or a
    // bullet pierces every foe (ChainstringGlobalProjectile marks it as it is loosed). Every shot one
    // use looses in that tick is the one shot (a shotgun's whole spread); the next tick the answer is
    // spent. Another blow while it waits only winds the 3 seconds back up; it never stacks. Taking
    // off the Chainstring drops it. The player's own client decides (OnHurt runs there, and the shots
    // are spawned there); a remote copy never charges, so a shot is never answered twice.
    public class ChainstringPlayer : ModPlayer
    {
        public const int AnswerTicks = 180;
        public const float AnswerBonus = 0.5f;

        public static readonly Color Violet = new Color(155, 67, 239);

        public bool Worn;
        private int answer;
        private uint loosedAt;

        // Whether the next shot is answered.
        public bool Armed => Worn && answer > 0 && Player.whoAmI == Main.myPlayer;

        public override void ResetEffects()
        {
            Worn = false;
        }

        // A shot was answered in an earlier tick: the answer is spent.
        public override void PreUpdate()
        {
            if (loosedAt != 0 && loosedAt != Main.GameUpdateCount)
            {
                answer = 0;
                loosedAt = 0;
            }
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
                loosedAt = 0;
                return;
            }

            answer--;

            // While it waits, violet motes rise off the bow hand (one every 6 ticks).
            if (!Main.dedServ && answer % 6 == 0)
            {
                ParticleBursts.Motes(Player.Center + new Vector2(Player.direction * 10f, -2f), Violet, 1, 8f, 24);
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
            loosedAt = 0;

            if (fresh)
            {
                ParticleBursts.Ring(Player.Center, Violet, 10f, 34f, 16, 2);
                SoundEngine.PlaySound(SoundID.Item5 with { Volume = 0.5f, Pitch = -0.5f }, Player.Center);
            }
        }

        // Called as each answered shot is loosed: the first one this tick sounds, and the answer is
        // spent once the tick is over (PreUpdate).
        public void Loose(Vector2 at)
        {
            if (loosedAt == Main.GameUpdateCount)
            {
                return;
            }

            loosedAt = Main.GameUpdateCount;

            if (!Main.dedServ)
            {
                ParticleBursts.Flash(at, Violet, 1, 3, 10);
                SoundEngine.PlaySound(SoundID.Item7 with { Volume = 0.5f, Pitch = 0.3f }, at);
            }
        }
    }
}
