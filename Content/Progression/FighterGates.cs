using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Buffs;

namespace Eternia.Content.Progression
{
    // THE GATES: what the Peleador's Combo buys. Owner, 2026-09-16: spending the chain on one
    // blow was a wash -- the chain IS the Peleador's damage, so a finisher that empties it
    // takes as much as it gives. His idea: "que dependa de cuanto combo gastes te den
    // beneficios momentaneos... algo tipo Rock Lee", each gate with a name of its own, and the
    // ladder growing at Plantera and the Moon Lord. And on 2026-09-17, the shape of it: "cuando
    // llegaras a tope de tu combo lo sacrifiques no importa cuanto sea y te de un buffo,
    // entonces cuando sea la segunda vez el primer buffo se te conserva y se te agrega otro".
    //
    // At MAX Combo -- whatever the cap is -- the skill key SACRIFICES the whole chain to OPEN A
    // GATE: a state whose power grows with everything sacrificed into it, in which every punch
    // rebuilds the chain faster. Reach max again, sacrifice again, and the NEXT gate opens on
    // top of the first, which stays: the gates open one after another, like Rock Lee's. The
    // Gancho (FighterRemateProjectile) is thrown with every sacrifice as the opening blow. How
    // far the world has turned decides how many gates exist; at the last one a sacrifice
    // stokes it instead (timer reset, more power).
    //
    //   1  Gate of Breath   1st sacrifice  the state itself; every punch builds +1 Combo more
    //   2  Gate of Pulse    2nd            every punch PULSES: all within 3 tiles of the foe take
    //                                      half the blow
    //   3  Gate of Blood    3rd            punches heal 1.5% of their damage
    //   4  Gate of Bone     4th            DEEPENED (Plantera): no knockback and no debuff can
    //                                      touch you (the ones you had are shaken off)
    //   5  Gate of Dusk     5th            PERFECTED (Moon Lord): the gates close with a Gancho of
    //                                      their own at the nearest foe, worth the chain rebuilt
    //
    // Every gate carries the effects of the gates below it. No gate repeats what the passive
    // tree gives (owner, 2026-09-17: "checa que los buffos que dan las puertas no tengan en
    // comun con el arbol"): Pulse was "a hit taken does not break the chain" -- Thousand Cuts,
    // a node every deep Peleador has -- and Bone gave damage reduction, which Rope-a-Dope and
    // the keystone already do. The Gancho nodes, the window nodes and the Combo-per-hit nodes
    // stay the tree's; what a gate gives is of another kind. The tree extends the gates through
    // FighterSkillPlayer.AccGateDurationMult / AccGatePowerMult (Titanfist, Open Stance, Inner
    // Gate).
    public static class FighterGates
    {
        public const int Count = 5;

        public static readonly string[] Names =
        {
            "",
            "Gate of Breath",
            "Gate of Pulse",
            "Gate of Blood",
            "Gate of Bone",
            "Gate of Dusk"
        };

        // Beyond this the Combo sacrificed stops adding power: two full base chains (20 + 20)
        // reach it, and a third sacrifice adds its gate, its time and nothing more.
        public const int SpentCap = 40;

        // Length set by ONE sacrifice: 3 s, plus a tenth of a second per Combo (5 s at 20, 6 s
        // at 30, 7 s at 40). The next sacrifice resets the timer to its own length, never
        // shorter than what was left.
        public const int BaseDurationTicks = 180;
        public const int DurationPerCombo = 6;

        // Power per Combo sacrificed while the gates are open.
        public const float DamagePerCombo = 0.015f;
        public const float AttackSpeedPerCombo = 0.01f;
        public const float MoveSpeedPerCombo = 0.01f;

        // And a STEP per open gate on top (owner, 2026-09-17: "no siento que sea un verdadero
        // powerup"): the first gate alone is a felt jump -- a base chain of 20 opens it at +40%
        // damage, +28% attack speed, +28% move speed -- and every gate after it another step:
        // the third at a full 40 sacrificed is +90 / +64 / +64, the fifth +110 / +80 / +80.
        public const float DamagePerGate = 0.10f;
        public const float AttackSpeedPerGate = 0.08f;
        public const float MoveSpeedPerGate = 0.08f;

        // The punch itself grows with the gate: bigger, faster, trailing the gate's colour, and
        // from the third gate every hit rocks the camera. (FighterPunchProjectile.)
        public const float PunchScalePerGate = 0.12f;
        public const float PunchSpeedPerGate = 0.06f;
        public const int PunchShakeFromGate = 3;

        // The whole bonus this frame, for the stats and the readout.
        public static float DamageBonus(int gate, int spent, float powerMult) =>
            (DamagePerCombo * spent + DamagePerGate * gate) * powerMult;

        public static float AttackSpeedBonus(int gate, int spent, float powerMult) =>
            (AttackSpeedPerCombo * spent + AttackSpeedPerGate * gate) * powerMult;

        public static float MoveSpeedBonus(int gate, int spent, float powerMult) =>
            (MoveSpeedPerCombo * spent + MoveSpeedPerGate * gate) * powerMult;

        // The named effects.
        public const int BreathExtraCombo = 1;
        public const int PulseRadius = 48;          // three tiles around the foe
        public const float PulseFraction = 0.5f;    // half the blow to everything in it
        // 3% until 2026-09-17; the owner felt the third gate healed too much ("que el porcentaje
        // de curarse sea menor"): half of it, with the one-life floor of OnPunchLanded kept.
        public const float BloodLifesteal = 0.015f;

        // Gate of Bone: the body no longer gives -- no debuff can touch it. Except the ones that
        // are not the body's to refuse: the Soul penalties (never removed, by rule), the
        // sicknesses that pace potions, mana and the Rod of Discord, and the bosses' own
        // mechanics (the Wall's pull, the Moon Lord's bite, the pillars' building ban).
        public static bool BoneCanRefuse(int buffType)
        {
            if (buffType <= 0 || buffType >= BuffLoader.BuffCount || !Main.debuff[buffType])
            {
                return false;
            }

            return buffType != BuffID.PotionSickness
                && buffType != BuffID.ManaSickness
                && buffType != BuffID.ChaosState
                && buffType != BuffID.Horrified
                && buffType != BuffID.TheTongue
                && buffType != BuffID.MoonLeech
                && buffType != BuffID.NoBuilding
                && buffType != ModContent.BuffType<SoulLessDebuff>()
                && buffType != ModContent.BuffType<SoulViolationDebuff>();
        }

        // Every frame the gate is open (buffImmune is reset each frame, like an accessory's).
        public static void BoneImmunity(Player player)
        {
            for (int type = 1; type < BuffLoader.BuffCount && type < player.buffImmune.Length; type++)
            {
                if (BoneCanRefuse(type))
                {
                    player.buffImmune[type] = true;
                }
            }
        }

        // At the opening: the debuffs already on the body are shaken off.
        public static void BoneShakeOff(Player player)
        {
            for (int slot = Player.MaxBuffs - 1; slot >= 0; slot--)
            {
                if (BoneCanRefuse(player.buffType[slot]))
                {
                    player.DelBuff(slot);
                }
            }
        }

        // The highest gate the world allows: three at the Awakening, the fourth at Plantera,
        // the fifth at the Moon Lord.
        public static int HighestFor(int tier)
        {
            if (tier >= MechanicTier.Perfected)
            {
                return 5;
            }

            if (tier >= MechanicTier.Deepened)
            {
                return 4;
            }

            return 3;
        }

        public static int DurationTicks(int spent, float durationMult)
        {
            int capped = Math.Min(spent, SpentCap);

            return (int)((BaseDurationTicks + DurationPerCombo * capped) * durationMult);
        }

        public static string NameOf(int gate)
        {
            return gate >= 1 && gate <= Count ? Names[gate] : string.Empty;
        }

        // The gate's colour: the aura, the count, the tag. Breath to Dusk: orange, ember,
        // crimson, bone, gold.
        public static Color ColorOf(int gate)
        {
            return gate switch
            {
                1 => new Color(255, 160, 60),
                2 => new Color(255, 110, 50),
                3 => new Color(225, 45, 70),
                4 => new Color(240, 230, 200),
                5 => new Color(255, 215, 80),
                _ => Color.White,
            };
        }

        // What a gate adds, for the guides and the Awakening's lessons.
        public static string EffectOf(int gate)
        {
            return gate switch
            {
                1 => "every punch builds +1 Combo more",
                2 => "every punch pulses: all within three tiles of the foe take half the blow",
                3 => "punches heal 1.5% of their damage",
                4 => "no knockback, and no debuff can touch you",
                5 => "it closes with a Gancho of its own at the nearest foe",
                _ => string.Empty,
            };
        }
    }
}
