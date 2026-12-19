using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Players
{
    // The Crown Shard's answer (D-070, 2026-12-18): when you are hit, for 3 seconds your spells cost
    // half the mana. Another blow while it lasts only winds the 3 seconds back up; it never stacks.
    // Taking off the shard ends it. The player's own client decides (OnHurt runs there, and mana is
    // spent there); a remote copy never starts it.
    public class CrownShardPlayer : ModPlayer
    {
        public const int AnswerTicks = 180;
        public const float ManaCostScale = 0.5f;

        private static readonly Color Violet = new Color(155, 67, 239);

        public bool Worn;
        private int answer;

        public bool Answering => Worn && answer > 0;

        public override void ResetEffects()
        {
            Worn = false;
        }

        // After every accessory and buff has had its say, the answer halves what is left.
        public override void PostUpdateEquips()
        {
            if (Answering)
            {
                Player.manaCost *= ManaCostScale;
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
                return;
            }

            answer--;

            // While it lasts, violet motes drift up round the head, as off the boss's floating crown
            // (one every 6 ticks).
            if (!Main.dedServ && answer % 6 == 0)
            {
                ParticleBursts.Motes(Player.Top + new Vector2(0f, -6f), Violet, 1, 12f, 24);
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
                ParticleBursts.Ring(Player.Top, Violet, 6f, 28f, 16, 2);
                SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.5f, Pitch = 0.3f }, Player.Center);
            }
        }
    }
}
