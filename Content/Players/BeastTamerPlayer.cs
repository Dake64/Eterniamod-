using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

using ETERNIA;
using Eternia.Content.NPCs;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Souls;
using Eternia.Content.Taming;

namespace Eternia.Content.Players
{
    // Beast Tamer signature (D-053 step 4): FEROCITY and the PRIMAL FORM.
    //
    // Ferocity is BLOOD. Your creatures' bites (TamedCreatureMinion.CreatureStruck) and the tamer
    // whips open a beast wound (BleedGlobalNPC); while foes bleed from YOUR wound the bar fills,
    // and a prey that dies bleeding feeds it in one gulp (BleedGlobalNPC.OnKill -> PreyFell).
    // Without blood it waits, then drains. Full, the Class Skill key turns your leader (or the
    // strongest creature out) PRIMAL: bigger, stronger, faster, tougher, with its family's own
    // attack (POUNCE, SWOOP, VOLLEY, FRENZY). Two creatures turn after Plantera, all of them after
    // the Moon Lord. The numbers are PrimalFormRules'.
    //
    // Until 2026-12-08 Ferocity came from any summon hit, gave summon damage just for holding it,
    // and was spent on PRIMAL ROAR: six seconds of +30% summon damage for every minion. The pack
    // you tamed now does the fighting, so the payoff is THEIR transformation.
    //
    // Ferocity lives on its owner's client (the bar is local; the form travels on the creature).
    public class BeastTamerPlayer : ModPlayer
    {
        public float Ferocity;

        public const float MaxFerocity = PrimalFormRules.MaxFerocity;

        // Ticks left of the PRIMAL FORM (0 = none) and how long it was, for the bar. It ends early
        // when no transformed creature is out any more (they fainted or were sent home).
        public int FormTimer;
        public int FormDuration;

        // Ticks since a foe last bled from your wound.
        private int calmTimer;

        // --- Accessory hooks (reset every frame; accessories re-apply them) -------------
        // Gain: Ferocity fills faster. Decay: it drains slower (a multiplier under 1). Frenzy
        // damage: the PRIMAL FORM hits harder (added to its damage multiplier).
        public float AccFerocityGainMult = 1f;
        public float AccFerocityDecayMult = 1f;
        public float AccFrenzyDamage;

        public bool InForm => FormTimer > 0;

        public override void ResetEffects()
        {
            AccFerocityGainMult = 1f;
            AccFerocityDecayMult = 1f;
            AccFrenzyDamage = 0f;
        }

        // Wild Bond: the blood fills it half again as fast.
        private float GainMult => AccFerocityGainMult * (HasBeast("Wild Bond") ? 1.5f : 1f);

        // Feral Roar: it drains 40% slower.
        private float DrainMult => AccFerocityDecayMult * (HasBeast("Feral Roar") ? 0.6f : 1f);

        // What a transformed creature's blows are multiplied by: the form's own, times its bonuses --
        // Primal Instinct, the Apex Alpha keystone, the gear and the world's tier (AccFrenzyDamage) --
        // so "the form hits 25% harder" on a card is 25% of the form's blow.
        public float FormDamage =>
            PrimalFormRules.DamageMult * (1f +
            AccFrenzyDamage +
            (HasBeast("Primal Instinct") ? 0.20f : 0f) +
            (HasKeystone("Apex Alpha") ? 0.20f : 0f));

        // Knockback a transformed creature adds to its blows; Alpha Beast doubles it.
        public float FormKnockback => HasBeast("Alpha Beast") ? 3f : 1.5f;

        public override void PostUpdate()
        {
            // Cleared here (late), not in ResetEffects, which runs before the Soul re-activates each
            // frame and would wipe Ferocity the instant it was earned.
            if (!IsActiveBeastTamer())
            {
                Ferocity = 0f;
                FormTimer = 0;
                calmTimer = 0;
                return;
            }

            if (Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            // The form burns; it does not fill.
            if (FormTimer > 0)
            {
                FormTimer--;

                if (!AnyPrimalOut())
                {
                    FormTimer = 0;
                }

                return;
            }

            int bleeding = CountBleeding();

            if (bleeding > 0)
            {
                calmTimer = 0;
                Ferocity += PrimalFormRules.FillPerBleeding * bleeding / 60f * GainMult;
            }
            else if (++calmTimer > PrimalFormRules.CalmTicks)
            {
                Ferocity -= MaxFerocity / (PrimalFormRules.DrainSeconds * 60f) * DrainMult;
            }

            Ferocity = MathHelper.Clamp(Ferocity, 0f, MaxFerocity);
        }

        // Foes bleeding from YOUR beast wound, up to the ones that count. A worm counts once.
        private int CountBleeding()
        {
            int count = 0;

            for (int i = 0; i < Main.maxNPCs && count < PrimalFormRules.BleedingCounted; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || (npc.realLife >= 0 && npc.realLife != npc.whoAmI))
                {
                    continue;
                }

                var bleed = npc.GetGlobalNPC<BleedGlobalNPC>();

                if (bleed.BleedTimer > 0 && bleed.BeastWound && bleed.BleedOwner == Player.whoAmI)
                {
                    count++;
                }
            }

            return count;
        }

        // A prey died bleeding from this player's wound. The kill happens where NPCs die (the
        // server online): it tells the owner's client, which keeps the bar.
        public static void PreyFell(NPC prey, int owner)
        {
            if (owner < 0 || owner >= Main.maxPlayers || !Main.player[owner].active)
            {
                return;
            }

            if (Main.netMode == NetmodeID.Server)
            {
                ModPacket packet = ModContent.GetInstance<ETERNIA.ETERNIA>().GetPacket();
                packet.Write((byte)EterniaMessageType.BeastPrey);
                packet.WriteVector2(prey.Center);
                packet.Send(owner);
                return;
            }

            if (owner == Main.myPlayer)
            {
                Main.player[owner].GetModPlayer<BeastTamerPlayer>().FeedOnPrey(prey.Center);
            }
        }

        public void FeedOnPrey(Vector2 where)
        {
            if (!IsActiveBeastTamer() || InForm)
            {
                return;
            }

            Ferocity = System.Math.Min(MaxFerocity, Ferocity + PrimalFormRules.FillPerPrey * GainMult);
            calmTimer = 0;

            for (int i = 0; i < 8; i++)
            {
                Dust dust = Dust.NewDustPerfect(where, DustID.Blood, Main.rand.NextVector2Circular(3f, 3f), 0, default, 1.3f);
                dust.noGravity = true;
            }
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (!IsActiveBeastTamer() || !EterniaKeybinds.SkillKey.JustPressed || Ferocity < MaxFerocity)
            {
                return;
            }

            var skill = Player.GetModPlayer<SkillPlayer>();

            if (!skill.CanUseSkill())
            {
                return;
            }

            int tier = MechanicTier.Current();
            List<TamedCreatureMinion> chosen = ChooseForm(PrimalFormRules.Transformed(tier));

            // Nothing to turn: the Ferocity is kept.
            if (chosen.Count == 0)
            {
                Player.GetModPlayer<BeastTamingPlayer>().Hint(Player.Hitbox,
                    "No creature is out: call your pack (Tamer's Whistle) first");
                return;
            }

            // Savage Alpha: the form lasts three seconds longer.
            int duration = PrimalFormRules.DurationTicks(tier) + (HasBeast("Savage Alpha") ? 180 : 0);

            FormTimer = duration;
            FormDuration = duration;
            Ferocity = 0f;
            calmTimer = 0;
            skill.SetCooldown(duration + PrimalFormRules.RestTicks(tier));

            foreach (TamedCreatureMinion creature in chosen)
            {
                creature.BeginPrimal(duration);
            }
        }

        // Who turns: the leader first if it is out, then the highest level out.
        private List<TamedCreatureMinion> ChooseForm(int count)
        {
            var taming = Player.GetModPlayer<BeastTamingPlayer>();
            var outNow = new List<TamedCreatureMinion>();
            int type = ModContent.ProjectileType<TamedCreatureMinion>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];

                if (projectile.active && projectile.owner == Player.whoAmI && projectile.type == type &&
                    projectile.ModProjectile is TamedCreatureMinion creature &&
                    taming.FindCreature(creature.CreatureId) != null)
                {
                    outNow.Add(creature);
                }
            }

            outNow.Sort((a, b) => Rank(taming, b).CompareTo(Rank(taming, a)));

            if (outNow.Count > count)
            {
                outNow.RemoveRange(count, outNow.Count - count);
            }

            return outNow;
        }

        private static int Rank(BeastTamingPlayer taming, TamedCreatureMinion creature) =>
            (creature.CreatureId == taming.LeaderId ? 1000 : 0) + taming.FindCreature(creature.CreatureId).Level;

        private bool AnyPrimalOut()
        {
            int type = ModContent.ProjectileType<TamedCreatureMinion>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];

                if (projectile.active && projectile.owner == Player.whoAmI && projectile.type == type &&
                    projectile.ModProjectile is TamedCreatureMinion creature && creature.Primal)
                {
                    return true;
                }
            }

            return false;
        }

        private bool HasBeast(string node)
        {
            var soul = Player.GetModPlayer<EterniaPlayer>();
            var stats = Player.GetModPlayer<EterniaStatsPlayer>();

            return stats.HasActivePassive(soul.ActiveSoul, node);
        }

        private bool HasKeystone(string keystone)
        {
            return Player.GetModPlayer<EterniaStatsPlayer>()
                .UnlockedPassives.Contains(keystone);
        }

        public bool IsActiveBeastTamer()
        {
            var soul =
                Player.GetModPlayer<EterniaPlayer>();

            return soul.HasClassSoulNow &&
                soul.EffectiveSoul == SoulId.Summoner &&
                Player.GetModPlayer<SubclassPlayer>().CurrentSubclass ==
                    "Beast Tamer";
        }
    }
}
