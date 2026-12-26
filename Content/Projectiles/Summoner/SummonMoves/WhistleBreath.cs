using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Summoner.SummonMoves
{
    // A BREATH IN THE WHISTLE (Tamer's Whistle; D-077, 2026-12-25): let go soon and it was the short one; held to the end,
    // the long one (TamerWhistle.Blow). What is seen is the sound: arcs that open out of it, one close after another.
    public class WhistleBreath : HeldSpell
    {
        private const int Fades = 26;

        public static readonly Color Note = new Color(206, 244, 150);

        protected override bool HasElement => false;
        protected override bool Costs => false;
        protected override int Lasts => 120;
        protected override int AtMost => TamerWhistle.LongTicks;

        protected override bool Holds(Item item) => item.ModItem is TamerWhistle;
        protected override bool Down(Player owner) => owner.controlUseItem;

        private bool Long => HeldTicks >= TamerWhistle.LongTicks;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        protected override void Goes()
        {
            Projectile.Center = Owner.MountedCenter + new Vector2(Owner.direction * 14f, -10f);

            if (Held && HeldTicks == 1)
            {
                SoundEngine.PlaySound(SoundID.Item44 with { Pitch = 0.7f, Volume = 0.6f }, Projectile.Center);
            }
        }

        protected override void LetGo()
        {
            Projectile.timeLeft = Fades;

            if (Long)
            {
                SoundEngine.PlaySound(SoundID.Item44 with { Pitch = 1f }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item35 with { Pitch = 0.4f, Volume = 0.5f }, Projectile.Center);
            }

            if (Mine)
            {
                TamerWhistle.Blow(Owner, Projectile.GetSource_FromThis(), Long);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float fade = Held ? 1f : Projectile.timeLeft / (float)Fades;
            int way = Owner.direction;
            ArtCells.Begin();

            for (int i = 0; i < (Long ? 5 : 3); i++)
            {
                float out_ = (Age * 1.6f - i * 11f) % 60f;

                if (out_ <= 2f)
                {
                    continue;
                }

                float middle = way > 0 ? -0.35f : MathHelper.Pi + 0.35f;
                ArtCells.Band(Projectile.Center, out_, out_ + 2.4f, middle - 0.5f, middle + 0.5f, (k, d) => Glow(i % 2 == 0 ? Note : Color.White, fade * (1f - out_ / 64f)));
            }

            ArtCells.End(Color.White, Color.Transparent);
            return false;
        }
    }
}
