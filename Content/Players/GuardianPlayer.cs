using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.DamageClasses;
using Eternia.Content.Items;
using Eternia.Content.Progression;
using Eternia.Content.Souls;

namespace Eternia.Content.Players
{
    // THE ESCUDERO (Guardian): the shield is the weapon, the defense is the damage.
    //
    //   * Any Warrior who raises a shield projects its Defensive Aura (DefensiveAuraProjectile),
    //     and the Defense branch of the tree and the shield accessories shape that aura for
    //     any Warrior -- the branch works before the promotion, like the Combo and Bleed ones.
    //   * The promoted Guardian gets the most out of it: the aura a quarter stronger and scaling
    //     with Defense (+1% per 4), the REFLECT (every blow taken is returned to everything
    //     around you, harder as the world hardens), and GUARD -- the resource the shield builds
    //     while it is up, which the skill key spends on the BASTION (GuardianSkillPlayer,
    //     numbers in GuardianBastion).
    //
    // The +8 defense and +8% damage reduction of the promotion live in SubclassEffectsPlayer
    // with the other subclasses' flat bonuses (a second +8 used to hide here, in ResetEffects,
    // and the character sheet never knew about it).
    public class GuardianPlayer : ModPlayer
    {
        // How far the reflect reaches, in pixels (11 tiles).
        public const float ReflectRadius = 180f;

        // --- Equipment hooks (reset every frame; accessories and armour re-apply them) -------
        //   * AccAuraDamage / AccAuraRadius / AccAuraPulseMult -- the aura itself;
        //   * AccGuardGainMult       -- Guard builds faster;
        //   * AccBastionDurationMult -- the stance lasts longer;
        //   * AccRetaliationMult     -- the burst hits harder;
        //   * AccRetaliationRadiusMult -- the burst reaches further;
        //   * AccReturnMultBonus     -- the count returns that many times more (the Eternal Aegis).
        public float AccAuraDamage;
        public float AccAuraRadius;
        public float AccAuraPulseMult = 1f;
        public float AccGuardGainMult = 1f;
        public float AccBastionDurationMult = 1f;
        public float AccRetaliationMult = 1f;
        public float AccRetaliationRadiusMult = 1f;
        public float AccReturnMultBonus;

        // --- Guard: the resource ------------------------------------------------------------
        public int Guard;

        // Ticks since the shield came down (the grace before Guard bleeds).
        private int guardDownTicks;

        public bool GuardFull => Guard >= GuardianBastion.GuardMax;

        // The shield is up: the aura projectile only exists while its owner channels a shield.
        public bool AuraUp => Eternia.Content.Projectiles.Guardian.DefensiveAuraProjectile.Stands(Player);

        // A blow the shield turned instead of taking (the Training Shield's parry, ShieldMovePlayer):
        // it builds the Guard the blow would have built, and planted it is counted for the Retaliation.
        public void TurnBlow(int sourceDamage)
        {
            if (!IsActiveGuardian())
            {
                return;
            }

            AddGuard(GuardianBastion.GuardPerHit);

            var bastion = Player.GetModPlayer<GuardianSkillPlayer>();

            if (bastion.Planted)
            {
                bastion.Absorb(sourceDamage);
            }
        }

        public override void ResetEffects()
        {
            AccAuraDamage = 0f;
            AccAuraRadius = 0f;
            AccAuraPulseMult = 1f;
            AccGuardGainMult = 1f;
            AccBastionDurationMult = 1f;
            AccRetaliationMult = 1f;
            AccRetaliationRadiusMult = 1f;
            AccReturnMultBonus = 0f;

            // Guard is the promoted Guardian's: lose the Soul or the subclass and it is gone.
            if (!IsActiveGuardian())
            {
                Guard = 0;
                guardDownTicks = 0;
                return;
            }
        }

        // =================================================
        // GUARD
        // =================================================

        // The aura landed a pulse on `foes` enemies (called by the aura, owner's client only).
        public void OnAuraPulseLanded(int foes)
        {
            if (!IsActiveGuardian())
            {
                return;
            }

            AddGuard(GuardianBastion.GuardForPulse(foes));
        }

        private void AddGuard(int amount)
        {
            if (amount <= 0 || GuardFull)
            {
                return;
            }

            // Shield Wall (deep Defense node): Guard builds a quarter faster, on top of whatever
            // the equipment adds through the hook.
            float gain = AccGuardGainMult * (HasDefensePassive("Shield Wall") ? 1.25f : 1f);

            int before = Guard;
            Guard = System.Math.Min(GuardianBastion.GuardMax, Guard + (int)System.Math.Ceiling(amount * gain));

            // Full: a chime once, so the bar filling is heard as well as seen.
            if (before < GuardianBastion.GuardMax && GuardFull)
            {
                SoundEngine.PlaySound(SoundID.DD2_DefenseTowerSpawn with { Volume = 0.55f, Pitch = 0.3f }, Player.position);
            }
        }

        // The frame's FINAL defense, for the aura's base damage next frame. statDefense is still
        // being built in PostUpdateEquips (Temper, the promotion's +8 and every other ModPlayer
        // land after this one), and tML's own advice is "if the final value is needed, PostUpdate
        // or later": one frame behind is invisible; a plate's worth of defense missing is not.
        private int finalDefense;

        public override void PostUpdate()
        {
            finalDefense = Player.statDefense;

            if (!IsActiveGuardian())
            {
                return;
            }

            // The shield up keeps Guard where it is; down, it holds for the grace and then
            // bleeds a point every few ticks. (The stance itself keeps the shield up.)
            if (AuraUp)
            {
                guardDownTicks = 0;
                return;
            }

            guardDownTicks++;

            // Steadfast (deep Defense node): Guard never bleeds while the shield is down.
            if (HasDefensePassive("Steadfast"))
            {
                return;
            }

            if (Guard > 0
                && guardDownTicks > GuardianBastion.GuardGraceTicks
                && guardDownTicks % GuardianBastion.GuardDecayEvery == 0)
            {
                Guard--;
            }
        }

        // =================================================
        // THE SHIELD UP: what the tree gives while it is raised
        // =================================================

        // Set here, before the frame's movement and item use, like every stat.
        public override void PostUpdateEquips()
        {
            // The aura's damage, as the shield's own stat (see ShieldDamageBonus): whenever a
            // shield is held, so the weapon's number is live. The defense's share is BASE
            // damage (a point per three), the rest a percentage on top of it.
            Player.GetDamage<ShieldDamage>().Base += ShieldBaseDamageFromDefense();
            Player.GetDamage<ShieldDamage>() += ShieldDamageBonus();

            if (!IsActiveWarrior() || !AuraUp)
            {
                return;
            }

            // Immovable Object (the Defense keystone): with the shield up, a further 15% less
            // taken and nothing knocks you back. It used to be flat +15% for -25% move speed
            // -- a price paid by a class that has to hug its enemy to hit it at all. Any
            // Warrior with the keystone and a shield gets this half; the tripled Retaliation
            // is the promoted Guardian's (GuardianSkillPlayer).
            if (HasDefensePassive(Passives.PassiveRegistry.KeystoneName("Defense")))
            {
                Player.endurance += 0.15f;
                Player.noKnockback = true;
            }

            if (!IsActiveGuardian())
            {
                return;
            }

            // Phalanx (deep Defense node): with the shield up you take a further 10% less.
            if (HasDefensePassive("Phalanx"))
            {
                Player.endurance += 0.10f;
            }
        }

        // =================================================
        // ON HURT: Guard, the Bastion's count, the reflect
        // =================================================

        public override void OnHurt(Player.HurtInfo info)
        {
            if (!IsActiveGuardian())
            {
                return;
            }

            var bastion = Player.GetModPlayer<GuardianSkillPlayer>();

            // A blow the raised shield takes builds Guard; planted, it is counted for the
            // Retaliation at its full weight -- before your defense took its share.
            if (AuraUp)
            {
                AddGuard(GuardianBastion.GuardPerHit);
            }

            if (bastion.Planted)
            {
                bastion.Absorb(info.SourceDamage);
            }

            // =============================================
            // REFLECT DAMAGE
            // =============================================
            //
            // The wall learns to answer harder as the world hardens:
            //   AWAKENED  (Muro)      it returns half of what struck you.
            //   DEEPENED  (Plantera)  it returns the blow in FULL, and the answer staggers
            //                         whatever it touches -- attackers bounce off you.
            //   PERFECTED (Moon Lord) the answer exceeds the wound and reaches much further.

            int tier = MechanicTier.Current();

            int reflectDamage =
                (tier >= MechanicTier.Deepened ? info.Damage : info.Damage / 2)
                + Player.statDefense;

            if (tier >= MechanicTier.Perfected)
            {
                reflectDamage = (int)(reflectDamage * 1.5f);
            }

            float reflectRange =
                ReflectRadius * (tier >= MechanicTier.Perfected ? 1.6f : 1f);

            // Riposte (deep Defense node): the reflect reaches half again as far.
            if (HasDefensePassive("Riposte"))
            {
                reflectRange *= 1.5f;
            }

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly || npc.dontTakeDamage)
                {
                    continue;
                }

                if (Vector2.Distance(Player.Center, npc.Center) > reflectRange)
                {
                    continue;
                }

                npc.SimpleStrikeNPC(reflectDamage, 0);

                // Deepened onward the answer also staggers, so a crowd that piles onto the
                // Guardian keeps getting knocked out of its own rhythm. A boss is staggered
                // for a third of it: it hits you every second, and a full stagger per hit
                // would hold it still for good.
                if (tier >= MechanicTier.Deepened)
                {
                    int stun = tier >= MechanicTier.Perfected ? 120 : 60;

                    npc.GetGlobalNPC<Eternia.Content.NPCs.StunnedNPC>()
                        .stunTimer = npc.boss ? stun / 3 : stun;
                }

                for (int d = 0; d < 15; d++)
                {
                    Dust.NewDust(npc.position, npc.width, npc.height, DustID.Iron);
                }
            }

            for (int i = 0; i < 20; i++)
            {
                Dust.NewDust(Player.position, Player.width, Player.height, DustID.Iron);
            }
        }

        // How many times over the Bastion's count returns: doubled; tripled with Immovable
        // Object (the Defense keystone); and the Eternal Aegis adds one time more through the
        // hook. The Retaliation and the readout both read this, so they never disagree.
        public float ReturnMult()
        {
            float mult =
                HasDefensePassive(Passives.PassiveRegistry.KeystoneName("Defense"))
                    ? GuardianBastion.KeystoneReturnMult
                    : GuardianBastion.ReturnMult;

            return mult + AccReturnMultBonus;
        }

        // =================================================
        // THE AURA'S PAYOFF
        // =================================================

        // THE AURA'S DAMAGE IS A STAT (2026-09-18; owner: "me pongo armadura pero no veo que el
        // numero del dano cambie"). Any Warrior's aura is shaped by the Defense branch, the
        // shield accessories AND the Warrior's own defense; the promoted Guardian adds a flat
        // quarter on top. All of it goes into Player.GetDamage<ShieldDamage>() in
        // PostUpdateEquips, so the number on the weapon climbs the moment armour goes on -- the
        // way the Combo's damage became a melee stat for the fists.
        //
        // The defense enters as BASE damage, +1 per 6 points, not as a percentage: at 1% per 4
        // defense a Wooden Shield with 25 defense gained ONE point and a new plate none --
        // "sigue estando igual" (owner, with the screenshot). A point of base damage per six of
        // defense is visible on every plate at every tier (25 defense: +4 on 9; 93: +15 on 86),
        // and the percentages (tree, accessories, sets, the Guardian's quarter) multiply it. It
        // was a point per THREE, and with the shields' old bases an Iron Shield in Soulstone
        // read 46 -- "muy alto para ser un arma inicial" (owner): the bases came down to ~55%
        // (they were born at twice a sword's damage, when the aura made you hug) and the
        // conversion to a point per six. (The scaling was the promoted Guardian's alone at
        // first, and a Fighter or an unpromoted Warrior testing a shield saw the number never
        // move.)
        public const float DefenseToBaseDamage = 1f / 6f;

        // The percentage share: accessories, the Defense branch, and the promoted Guardian's
        // quarter.
        public float ShieldDamageBonus()
        {
            if (!IsActiveWarrior())
            {
                return 0f;
            }

            float bonus = AccAuraDamage;

            if (HasDefensePassive("Iron Wall")) bonus += 0.10f;
            if (HasDefensePassive("Fortress Body")) bonus += 0.15f;
            if (HasDefensePassive("Aegis")) bonus += 0.20f;

            if (!IsActiveGuardian())
            {
                return bonus;
            }

            return bonus + 0.25f;
        }

        // The base share: a point of aura damage per six of defense, for any active Warrior.
        public float ShieldBaseDamageFromDefense()
        {
            return IsActiveWarrior() ? finalDefense * DefenseToBaseDamage : 0f;
        }

        // The wall fell: Guard is gone with it (a chain of blows taken should not survive the
        // grave, and neither should a Bastion half-armed).
        public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
        {
            Guard = 0;
            guardDownTicks = 0;
        }

        // What the aura's PERCENTAGES come to, over the shield's base plus the defense's share:
        // the stat's additive and multiplicative parts, the Generic bonuses (Power) included.
        // The Retaliation, the Tremor and the readout scale by this (their defense term is their
        // own, so the base share is left out).
        public float AuraDamageMultiplier()
        {
            StatModifier stat = Player.GetTotalDamage<ShieldDamage>();

            return stat.Additive * stat.Multiplicative;
        }

        // The Guardian projects a larger aura; the Defense tree widens it further; the Bastion
        // doubles it.
        public float AuraRadiusMultiplier()
        {
            if (!IsActiveWarrior())
            {
                return 1f;
            }

            float mult = 1f + AccAuraRadius;

            // EVERY node of the branch widens the aura (owner, 2026-09-18: "solo al principio
            // tienes y ya despues no", then "la mayoria de nodos te den aumento de porcentaje
            // de tamano del radio"): +230% with the whole branch, no ceiling at the end.
            if (HasDefensePassive("Shield Training")) mult += 0.20f;
            if (HasDefensePassive("Iron Wall")) mult += 0.30f;
            if (HasDefensePassive("Fortress Body")) mult += 0.10f;
            if (HasDefensePassive("Bulwark")) mult += 0.10f;
            if (HasDefensePassive("Unbreakable")) mult += 0.10f;
            if (HasDefensePassive("Aegis")) mult += 0.15f;
            if (HasDefensePassive("Stonewall")) mult += 0.10f;
            if (HasDefensePassive("Last Bastion")) mult += 0.10f;
            if (HasDefensePassive("Shield Wall")) mult += 0.10f;
            if (HasDefensePassive("Held Ground")) mult += 0.10f;
            if (HasDefensePassive("Riposte")) mult += 0.10f;
            if (HasDefensePassive("Steadfast")) mult += 0.10f;
            if (HasDefensePassive("Counterweight")) mult += 0.10f;
            if (HasDefensePassive("Iron Resolve")) mult += 0.10f;
            if (HasDefensePassive("Unyielding")) mult += 0.10f;
            if (HasDefensePassive("Aftershock")) mult += 0.10f;
            if (HasDefensePassive("Phalanx")) mult += 0.10f;
            if (HasDefensePassive("Tremor")) mult += 0.10f;
            if (HasDefensePassive("Anvil")) mult += 0.15f;

            if (!IsActiveGuardian())
            {
                return mult;
            }

            mult += 0.15f;

            if (Player.GetModPlayer<GuardianSkillPlayer>().Planted)
            {
                mult *= GuardianBastion.BastionRadiusMult;
            }

            return mult;
        }

        // The Defense tree makes the aura pulse faster (<1 = shorter gap); the Bastion halves
        // the gap.
        public float AuraPulseMultiplier()
        {
            if (!IsActiveWarrior())
            {
                return 1f;
            }

            float mult = AccAuraPulseMult;

            if (HasDefensePassive("Unbreakable")) mult *= 0.85f;
            if (HasDefensePassive("Stonewall")) mult *= 0.85f;

            if (IsActiveGuardian() && Player.GetModPlayer<GuardianSkillPlayer>().Planted)
            {
                mult *= GuardianBastion.BastionPulseMult;
            }

            return mult;
        }

        // Per-pulse Guardian passive effects: Last Bastion sustains the wielder while
        // guarding. Called by the aura on the owner's client only.
        public void ApplyGuardianAuraPulse(Player owner)
        {
            if (!IsActiveGuardian())
            {
                return;
            }

            if (HasDefensePassive("Last Bastion") &&
                owner.statLife < owner.statLifeMax2 &&
                Main.rand.NextBool(2))
            {
                owner.statLife += 2;
                owner.HealEffect(2);
            }
        }

        public bool HasDefensePassive(string node)
        {
            var stats = Player.GetModPlayer<EterniaStatsPlayer>();
            var soul = Player.GetModPlayer<EterniaPlayer>();

            return stats.HasActivePassive(soul.ActiveSoul, node);
        }

        // Any active Warrior (base class or a Warrior subclass) projects a shaped aura.
        public bool IsActiveWarrior()
        {
            var soul = Player.GetModPlayer<EterniaPlayer>();

            return soul.HasClassSoulNow &&
                soul.EffectiveSoul == SoulId.Warrior;
        }

        // The promoted Escudero: the reflect, Guard and the Bastion are his alone.
        public bool IsActiveGuardian()
        {
            var soul =
                Player.GetModPlayer<EterniaPlayer>();

            return soul.HasClassSoulNow &&
                soul.EffectiveSoul == SoulId.Warrior &&
                Player.GetModPlayer<SubclassPlayer>().CurrentSubclass ==
                    "Guardian";
        }
    }
}
