using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

using ETERNIA;
using Eternia.Content.NPCs;
using Eternia.Content.Passives;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Projectiles;
using Eternia.Content.Souls;
using Eternia.Content.Taming;

namespace Eternia.Content.Players
{
    // Beast Tamer signature (D-053 step 4): FEROCITY and the PRIMAL FORM.
    //
    // Ferocity is BLOOD. Your creatures' bites (TamedCreatureMinion.CreatureStruck) and the combat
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

        // How many times THE WILD HUNT has turned the pack again since the key did (step 9: once).
        private int huntChains;

        // --- Accessory hooks (reset every frame; accessories re-apply them) -------------
        // Gain: Ferocity fills faster. Decay: it drains slower (a multiplier under 1). Frenzy
        // damage: the PRIMAL FORM hits harder (added to its damage multiplier).
        public float AccFerocityGainMult = 1f;
        public float AccFerocityDecayMult = 1f;
        public float AccFrenzyDamage;

        // --- Armour and accessory hooks of the Beast Tamer's gear (step 7; reset every frame). They
        // count only for an active Beast Tamer: the pieces are Summoner gear, the turn is the subclass's.
        public float AccPreyFill;        // a prey that dies bleeding gives this much more Ferocity (Wildstalker)
        public float AccCreatureLife;    // added to your creatures' life multiplier (Alphahide, the Collar)
        public float AccWhipHeal;        // added to the tamer whips' heal multiplier (Alphahide)
        public int AccFormBonusTicks;    // the PRIMAL FORM lasts this much longer (Primeval, the Covenant)
        public int AccRestCutTicks;      // the key rests this much less after it (the Wildheart Mantle)

        public bool InForm => FormTimer > 0;

        // THE WILD HUNT can still turn the pack again when this form ends (the bar shows the hunt).
        public bool HuntMayGoOn => wildHunt && huntChains < PrimalFormRules.WildHuntChains;

        // --- The Beast branch, read every frame (ApplyBranch; the numbers are PrimalFormRules' and
        // TamingRules') ---
        private bool scentOfBlood;
        private bool gentleHand;
        private int branchSlots;      // the four Pack nodes
        private bool mendingLash;
        private bool thickHide;
        private bool primalMight;
        private bool patientHunter;
        private bool lingeringRage;
        private bool feastOfPrey;
        private bool longHunt;
        private bool deepWounds;
        private bool willToLive;
        private bool ironhideForm;
        private bool seasonedPack;
        private bool swiftReturn;
        private bool alphasCall;
        private bool wildHunt;
        private bool active;          // an active Beast Tamer this frame (the gear's gate)

        // The Beast keystone's name, from the registry (so the tree and the effect never disagree).
        private static readonly string WildHuntNode = PassiveRegistry.KeystoneName("Beast");

        public override void ResetEffects()
        {
            AccFerocityGainMult = 1f;
            AccFerocityDecayMult = 1f;
            AccFrenzyDamage = 0f;
            AccPreyFill = 0f;
            AccCreatureLife = 0f;
            AccWhipHeal = 0f;
            AccFormBonusTicks = 0;
            AccRestCutTicks = 0;
        }

        // THE BEAST BRANCH: each node's turn of taming, life, healing, the bar or the form (their
        // plain Summoner share is in EterniaStatsPlayer; their numbers in PrimalFormRules and
        // TamingRules). Read on every client, but only the owner's holds the passives: a remote copy
        // reads them all off, and it decides nothing.
        private void ApplyBranch()
        {
            bool on = IsActiveBeastTamer();

            active = on;
            scentOfBlood = on && HasBeast("Scent of Blood");
            gentleHand = on && HasBeast("Gentle Hand");
            branchSlots = !on ? 0 : PrimalFormRules.BranchSlot *
                ((HasBeast("Growing Pack") ? 1 : 0) + (HasBeast("Den of Many") ? 1 : 0) +
                 (HasBeast("Great Pack") ? 1 : 0) + (HasBeast("Boundless Pack") ? 1 : 0));
            mendingLash = on && HasBeast("Mending Lash");
            thickHide = on && HasBeast("Thick Hide");
            primalMight = on && HasBeast("Primal Might");
            patientHunter = on && HasBeast("Patient Hunter");
            lingeringRage = on && HasBeast("Lingering Rage");
            feastOfPrey = on && HasBeast("Feast of Prey");
            longHunt = on && HasBeast("Long Hunt");
            deepWounds = on && HasBeast("Deep Wounds");
            willToLive = on && HasBeast("Will to Live");
            ironhideForm = on && HasBeast("Ironhide Form");
            seasonedPack = on && HasBeast("Seasoned Pack");
            swiftReturn = on && HasBeast("Swift Return");
            alphasCall = on && HasBeast("Alpha's Call");
            wildHunt = on && HasBeast(WildHuntNode);
        }

        public override void PostUpdateEquips()
        {
            ApplyBranch();

            // Growing Pack, Den of Many, Great Pack and Boundless Pack: the subclass's own four
            // slots (its promotion gives the fifth, SubclassEffectsPlayer).
            Player.maxMinions += branchSlots;
        }

        // --- What the branch turns, for the classes that need it -------------------------------

        // Gentle Hand: the life line under which your whip subdues.
        public float SubdueLife => TamingRules.SubdueLifeFor(gentleHand);

        // Patient Hunter: what you subdue stays down longer and eats faster (the server is told).
        public bool PatientHunter => patientHunter;

        // Mending Lash (and the Alphahide set): the tamer whips' heal is multiplied by this.
        public float WhipHealMult => (mendingLash ? TamingRules.MendingLashMult : 1f) + (active ? AccWhipHeal : 0f);

        // Thick Hide (and the Alphahide set, the Beastlord's Collar): your creatures' life is
        // multiplied by this.
        public float CreatureLifeMult => (thickHide ? 1f + TamingRules.ThickHideLife : 1f) + (active ? AccCreatureLife : 0f);

        // Will to Live: once each call, the blow that would make a creature faint leaves it at 1 life.
        public bool WillToLive => willToLive;

        // Ironhide Form: the blows a transformed creature takes are divided by this.
        public float FormLifeMult => ironhideForm ? PrimalFormRules.IronhideLifeMult : PrimalFormRules.LifeMult;

        // Seasoned Pack: the experience your creatures earn is multiplied by this.
        public float ExperienceMult => seasonedPack ? TamingRules.SeasonedPackExperience : 1f;

        // Scent of Blood: the blood fills it a quarter faster.
        private float GainMult => AccFerocityGainMult * (scentOfBlood ? PrimalFormRules.ScentOfBloodFill : 1f);

        // Lingering Rage: it drains 40% slower...
        private float DrainMult => AccFerocityDecayMult * (lingeringRage ? PrimalFormRules.LingeringDrainMult : 1f);

        // ...and waits twice as long before it does.
        private int CalmTicks => lingeringRage ? PrimalFormRules.LingeringCalmTicks : PrimalFormRules.CalmTicks;

        // Deep Wounds: four bleeding foes count, not three.
        private int BleedingCounted => deepWounds ? PrimalFormRules.DeepWoundsCounted : PrimalFormRules.BleedingCounted;

        // Feast of Prey: a prey that dies bleeding gives 15, not 10.
        private float FillPerPrey => (feastOfPrey ? PrimalFormRules.FeastFillPerPrey : PrimalFormRules.FillPerPrey) + (active ? AccPreyFill : 0f);

        // What a transformed creature's blows are multiplied by: the form's own -- by the world's tier,
        // the fewer turn the stronger (step 9) -- times its bonuses: Primal Might, the gear and the
        // world's tier (AccFrenzyDamage), so "the form hits 25% harder" on a card is 25% of the form's blow.
        public float FormDamage =>
            PrimalFormRules.DamageMult(MechanicTier.Current()) * (1f +
            AccFrenzyDamage +
            (primalMight ? PrimalFormRules.PrimalMightDamage : 0f));

        // Knockback a transformed creature adds to its blows; Primal Might doubles it.
        public float FormKnockback => primalMight ? PrimalFormRules.PrimalMightKnockback : PrimalFormRules.FormKnockback;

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

            // The form burns; it does not fill (only the WILD HUNT's prey feed it, FeedOnPrey).
            if (FormTimer > 0)
            {
                FormTimer--;

                if (!AnyPrimalOut())
                {
                    FormTimer = 0;
                }
                else if (FormTimer == 0 && wildHunt && Ferocity >= MaxFerocity && huntChains < PrimalFormRules.WildHuntChains)
                {
                    // THE WILD HUNT: a bar filled by the prey of this form turns the pack again at
                    // once, without the rest -- once (step 9): the second form ends with the rest.
                    HuntGoesOn();
                }

                return;
            }

            int bleeding = CountBleeding();

            if (bleeding > 0)
            {
                calmTimer = 0;
                Ferocity += PrimalFormRules.FillPerBleeding * bleeding / 60f * GainMult;
            }
            else if (++calmTimer > CalmTicks)
            {
                Ferocity -= MaxFerocity / (PrimalFormRules.DrainSeconds * 60f) * DrainMult;
            }

            Ferocity = MathHelper.Clamp(Ferocity, 0f, MaxFerocity);
        }

        // Foes bleeding from YOUR beast wound, up to the ones that count. A worm counts once.
        private int CountBleeding()
        {
            int count = 0;
            int counted = BleedingCounted;

            for (int i = 0; i < Main.maxNPCs && count < counted; i++)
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
            // During the form the bar waits -- unless the WILD HUNT is yours: then its prey feed it.
            if (!IsActiveBeastTamer() || (InForm && !wildHunt))
            {
                return;
            }

            Ferocity = System.Math.Min(MaxFerocity, Ferocity + FillPerPrey * GainMult);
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

            // Nothing to turn: the Ferocity is kept. A form the key begins may go on once more (THE
            // WILD HUNT counts from here).
            huntChains = 0;

            if (!BeginForm(skill))
            {
                Player.GetModPlayer<BeastTamingPlayer>().Hint(Player.Hitbox,
                    "No creature is out: call your pack (Tamer's Whistle) first");
            }
        }

        // Turns the chosen creatures and spends the bar. False (and nothing spent) when none is out.
        private bool BeginForm(SkillPlayer skill)
        {
            int tier = MechanicTier.Current();

            // Alpha's Call: one more creature turns.
            List<TamedCreatureMinion> chosen = ChooseForm(PrimalFormRules.TransformedFor(tier, alphasCall));

            if (chosen.Count == 0)
            {
                return false;
            }

            // Long Hunt: the form lasts three seconds longer. Swift Return: the key rests four less.
            // The gear: Primeval and the Covenant lengthen the form; the Wildheart Mantle shortens the
            // rest (never under PrimalFormRules.MinRestTicks).
            int duration = PrimalFormRules.DurationTicks(tier) + (longHunt ? PrimalFormRules.LongHuntTicks : 0) + AccFormBonusTicks;
            int rest = PrimalFormRules.RestTicks(tier) - (swiftReturn ? PrimalFormRules.SwiftReturnCutTicks : 0) - AccRestCutTicks;
            rest = System.Math.Max(PrimalFormRules.MinRestTicks, rest);

            FormTimer = duration;
            FormDuration = duration;
            Ferocity = 0f;
            calmTimer = 0;
            skill.SetCooldown(duration + rest);

            foreach (TamedCreatureMinion creature in chosen)
            {
                creature.BeginPrimal(duration);
            }

            SkillRite.Perform(Player, RiteKind.PrimalForm);

            return true;
        }

        // THE WILD HUNT (the Beast keystone): the form ended with a bar its prey filled, so it
        // begins again at once -- the key's rest starts over after the new form.
        private void HuntGoesOn()
        {
            if (!BeginForm(Player.GetModPlayer<SkillPlayer>()))
            {
                return;
            }

            huntChains++;
            CombatText.NewText(Player.Hitbox, new Color(255, 90, 70), "THE HUNT GOES ON!", true);
            SoundEngine.PlaySound(SoundID.Roar with { Volume = 0.6f, Pitch = 0.3f }, Player.Center);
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
