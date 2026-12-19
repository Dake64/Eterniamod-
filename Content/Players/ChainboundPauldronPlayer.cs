using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.DamageClasses;
using Eternia.Content.Particles;

namespace Eternia.Content.Players
{
    // The Chainbound Pauldron's answer (D-070, 2026-12-18): when you are hit, the chains answer, and
    // your next melee or shield strike within 3 seconds deals 50% more damage. Another blow while it
    // waits only winds the 3 seconds back up; it never stacks. Taking off the pauldron drops it.
    // The player's own client decides (OnHurt and the hit hooks run there); a remote copy never
    // charges, so a strike is never answered twice.
    public class ChainboundPauldronPlayer : ModPlayer
    {
        public const int AnswerTicks = 180;
        public const float AnswerBonus = 0.5f;

        private static readonly Color Violet = new Color(155, 67, 239);

        public bool Worn;
        private int answer;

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

            // While it waits, violet motes rise off the shoulder (one every 6 ticks).
            if (!Main.dedServ && answer % 6 == 0)
            {
                ParticleBursts.Motes(Player.Top + new Vector2(-Player.direction * 6f, 12f), Violet, 1, 8f, 24);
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
                ParticleBursts.Ring(Player.Center, Violet, 10f, 34f, 16, 2);
                SoundEngine.PlaySound(SoundID.Item37 with { Volume = 0.5f, Pitch = -0.4f }, Player.Center);
            }
        }

        public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (answer > 0 && Strikes(item.DamageType))
            {
                Answer(target, ref modifiers);
            }
        }

        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (answer > 0 && Strikes(proj.DamageType))
            {
                Answer(target, ref modifiers);
            }
        }

        // The Warriors' blows: melee (swords and fists) and the Guardian's shields.
        private static bool Strikes(DamageClass type) =>
            type.CountsAsClass(DamageClass.Melee) || type.CountsAsClass<ShieldDamage>();

        private void Answer(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= 1f + AnswerBonus;
            answer = 0;

            if (!Main.dedServ)
            {
                ParticleBursts.Sparks(target.Center, Violet, 10, 5f, 20);
                SoundEngine.PlaySound(SoundID.NPCHit4 with { Volume = 0.6f, Pitch = -0.3f }, target.Center);
            }
        }
    }
}
