using Microsoft.Xna.Framework;

using ETERNIA;
using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

using Eternia.Content.Globals;
using Eternia.Content.Particles;
using Eternia.Content.Passives;
using Eternia.Content.Progression;
using Eternia.Content.Souls;
using Eternia.Content.Systems;
using Eternia.Content.UI;

namespace Eternia.Content.Players
{
    // THE ELEMENTALIST: ONE element (2026-10-01) -- the chain of the Elemental branch you fed most
    // (ElementFromTree). It reshapes every magic weapon (stats here; on-hit and projectile tweaks
    // in ElementalAffinityGlobalProjectile / ElementalAffinityGlobalItem); every spell that costs
    // mana fills the CHARGE and raises your MASTERY; full, the skill key unleashes your element's
    // ULTIMATE. Numbers and words live in ElementalAttunement.
    //
    // It cycled five elements with the mode key until the owner chose to specialise it; the
    // switch, its rest and the surge each switch gave are gone. The surge is the Ultimate's now
    // (Elemental Surge), and the keystone AVATAR makes you your element for a few seconds.
    //
    // Both keys were read in PostUpdate until 2026-09-24 -- for every copy of every Elementalist
    // on the client, so your key ran the others' Ultimates on your screen -- and the Ultimate had
    // a key of its own (Z). The skill key is read in ProcessTriggers, where only the owner reads
    // it, and the Ultimate is the Class Skill.
    //
    // A failed press SAYS why (a silent key reads as "the key is broken"): on cooldown, not
    // enough charge.
    public class ElementalistPlayer : ModPlayer
    {
        // =================================================
        // YOUR ELEMENT AND ITS MASTERY
        // =================================================

        // Casts made in each element: its MASTERY. Only your element's grows; the others keep what
        // a save carried in, so a Soul Reforge into another chain finds it where it was.
        public int FireAffinity;
        public int WaterAffinity;
        public int WindAffinity;
        public int EarthAffinity;

        // Your element, read from the tree every tick (ResetEffects).
        public int Element { get; private set; }

        public string ElementName => ElementalAttunement.Names[Element];

        public int MasteryLevel => LevelOf(Element);

        // The fraction of a cast the mastery bonuses leave over, carried to the next cast.
        private float masteryRemainder;

        // =================================================
        // THE SURGE AND THE AVATAR (both start at an Ultimate)
        // =================================================

        public int SurgeTimer;
        public int AvatarTimer;

        public bool Avatar => AvatarTimer > 0;

        private int avatarHealCooldown;

        // =================================================
        // CHARGE (the Ultimate's fuel)
        // =================================================

        public float ElementCharge;

        public const int MaxElementCharge = 100;

        public bool ChargeFull => ElementCharge >= MaxElementCharge;

        // --- Equipment hooks (reset every frame; the tree, sets and accessories re-apply them) --
        //   * AccMasteryGain     -- every cast counts this much more toward your mastery (0.5 =
        //                           half again);
        //   * AccSurgeBonusTicks -- ticks on the surge after an Ultimate;
        //   * AccChargeGain      -- every cast charges this much more (0.2 = a fifth);
        //   * AccChargeRegen     -- charge a second, filling on its own;
        //   * AccUltimateDamage  -- the Ultimate hits this much harder;
        //   * AccUltimateRadius  -- the Ultimate reaches this much further;
        //   * AccChargeKeep      -- charge an Ultimate leaves behind (never more than half).
        // The skill key is read in ProcessTriggers, BEFORE this tick's ResetEffects: an Ultimate
        // fired there still sees the hooks the equipment set on the tick before.
        public float AccMasteryGain;
        public int AccSurgeBonusTicks;
        public float AccChargeGain;
        public float AccChargeRegen;
        public float AccUltimateDamage;
        public float AccUltimateRadius;
        public float AccChargeKeep;

        public override void ResetEffects()
        {
            AccMasteryGain = 0f;
            AccSurgeBonusTicks = 0;
            AccChargeGain = 0f;
            AccChargeRegen = 0f;
            AccUltimateDamage = 0f;
            AccUltimateRadius = 0f;
            AccChargeKeep = 0f;

            Element = ElementFromTree();
        }

        // The chain of the Elemental branch with the most nodes bought; a tie goes to the chain
        // you bought into first (UnlockedPassives keeps the order). With none bought, Fire.
        public int ElementFromTree()
        {
            var stats = Player.GetModPlayer<EterniaStatsPlayer>();
            SoulId soul = Player.GetModPlayer<EterniaPlayer>().ActiveSoul;

            int best = ElementalAttunement.Fire;
            int bestCount = 0;
            int bestFirst = int.MaxValue;

            for (int e = 0; e < ElementalAttunement.Count; e++)
            {
                int count = 0;
                int first = int.MaxValue;

                foreach (string node in ElementalAttunement.Chains[e])
                {
                    int at = stats.UnlockedPassives.IndexOf(node);

                    if (at >= 0 && PassiveRegistry.IsPassiveAllowedForSoul(soul, node))
                    {
                        count++;
                        first = System.Math.Min(first, at);
                    }
                }

                if (count > bestCount || (count > 0 && count == bestCount && first < bestFirst))
                {
                    best = e;
                    bestCount = count;
                    bestFirst = first;
                }
            }

            return best;
        }

        // =================================================
        // YOUR ELEMENT ON YOU (on-hit and projectile tweaks live in the affinity globals)
        // =================================================

        public override void PostUpdateEquips()
        {
            if (!IsActiveElementalist())
            {
                return;
            }

            bool holdingMagic =
                Player.HeldItem != null &&
                Player.HeldItem.DamageType.CountsAsClass(DamageClass.Magic);

            switch (Element)
            {
                case ElementalAttunement.Fire:
                    Player.GetDamage(DamageClass.Magic) += ElementalAttunement.FireDamage;
                    break;

                case ElementalAttunement.Water:
                    // Staying alive: a life a second with magic in hand, two more with Tidecaller.
                    if (holdingMagic)
                    {
                        Player.lifeRegen += ElementalAttunement.WaterRegen
                            + (HasElementNode("Tidecaller") ? ElementalAttunement.TidecallerRegen : 0);
                    }
                    break;

                case ElementalAttunement.Wind:
                    float haste = Avatar ? ElementalAttunement.AvatarWindHaste : 0f;
                    Player.manaCost -= ElementalAttunement.WindManaCost;
                    Player.GetAttackSpeed(DamageClass.Magic) += ElementalAttunement.WindCastSpeed + haste
                        + (HasElementNode("Eye of the Storm") ? ElementalAttunement.EyeCastSpeed : 0f);
                    Player.moveSpeed += ElementalAttunement.WindMoveSpeed + haste;
                    break;

                case ElementalAttunement.Earth:
                    if (holdingMagic)
                    {
                        Player.statDefense += ElementalAttunement.EarthDefense + (Avatar ? ElementalAttunement.AvatarEarthDefense : 0);
                        Player.noKnockback = true;

                        if (HasElementNode("Mountain Heart"))
                        {
                            Player.endurance += ElementalAttunement.MountainEndurance;
                        }
                    }
                    break;
            }

            // Elemental Surge: the Ultimate's afterglow, and the body shows it.
            if (SurgeTimer > 0)
            {
                Player.GetDamage(DamageClass.Magic) += ElementalAttunement.SurgeDamage;
                Player.armorEffectDrawShadowSubtle = true;
            }

            // AVATAR: you are your element, and it shows.
            if (Avatar)
            {
                Player.armorEffectDrawShadow = true;
                Player.armorEffectDrawOutlines = true;
            }
        }

        // =================================================
        // POST UPDATE (the clocks, the body)
        // =================================================

        public override void PostUpdate()
        {
            if (!IsActiveElementalist())
            {
                SurgeTimer = 0;
                AvatarTimer = 0;
                return;
            }

            if (SurgeTimer > 0)
            {
                SurgeTimer--;
            }

            if (avatarHealCooldown > 0)
            {
                avatarHealCooldown--;
            }

            if (AvatarTimer > 0)
            {
                AvatarTimer--;
                AvatarAura();
            }

            // The charge that fills on its own (the equipment's AccChargeRegen): the owner's, a
            // sixtieth of it a tick.
            if (Player.whoAmI == Main.myPlayer && AccChargeRegen > 0f)
            {
                GainCharge(AccChargeRegen / 60f);
            }

            // The owner's body carries a ready Ultimate: the element swirls around you.
            if (Player.whoAmI == Main.myPlayer && ChargeFull && Main.rand.NextBool(5))
            {
                Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, ElementDust(Element));
                d.noGravity = true;
                d.velocity = Main.rand.NextVector2Circular(1.5f, 1.5f);
                d.scale = 1.1f;
            }
        }

        // The AVATAR's body: the element pours off you, on every client.
        private void AvatarAura()
        {
            Color color = ElementColor(Element);
            Lighting.AddLight(Player.Center, color.ToVector3() * 0.6f);

            if (Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustDirect(Player.position - new Vector2(4f, 4f), Player.width + 8, Player.height + 8, ElementDust(Element));
                d.noGravity = true;
                d.velocity = new Vector2(Main.rand.NextFloat(-1.2f, 1.2f), Main.rand.NextFloat(-2.4f, -0.6f));
                d.scale = 1.35f;
            }
        }

        // =================================================
        // THE KEY: the skill key unleashes
        // =================================================

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (!IsActiveElementalist())
            {
                return;
            }

            if (EterniaKeybinds.SkillKey.JustPressed)
            {
                TryUltimate();
            }
        }

        public static Color ElementColor(int element)
        {
            return ElementalAttunement.ColorOf(element);
        }

        public static int ElementDust(int element)
        {
            return element switch
            {
                ElementalAttunement.Fire => DustID.Torch,
                ElementalAttunement.Water => DustID.Water,
                ElementalAttunement.Wind => DustID.Cloud,
                ElementalAttunement.Earth => DustID.Dirt,
                _ => DustID.Torch
            };
        }

        public bool IsActiveElementalist()
        {
            var soul =
                Player.GetModPlayer<EterniaPlayer>();

            return soul.HasClassSoulNow &&
                soul.EffectiveSoul == SoulId.Mage &&
                Player.GetModPlayer<SubclassPlayer>().CurrentSubclass ==
                "Elementalist";
        }

        // Whether an Elemental node is invested. The affinity globals and the Ultimate read the
        // element nodes by name.
        public bool HasElementNode(string node)
        {
            var soul = Player.GetModPlayer<EterniaPlayer>();
            var stats = Player.GetModPlayer<EterniaStatsPlayer>();

            return stats.HasActivePassive(soul.ActiveSoul, node);
        }

        private int SurgeDuration()
        {
            return ElementalAttunement.SurgeTicks + AccSurgeBonusTicks;
        }

        // =================================================
        // THE CHARGE AND THE MASTERY: every paid spell, any magic weapon
        // =================================================

        // Read when the mana is actually paid, not when the key is pressed -- a cast refused for
        // want of mana charges nothing. Until 2026-09-24 only the mod's own elemental bolts
        // charged (on hit), so a vanilla staff never reached an Ultimate, and the mastery grew
        // only from them too.
        public override void OnConsumeMana(Item item, int manaConsumed)
        {
            if (!IsActiveElementalist() || item == null || item.mana <= 0
                || !item.DamageType.CountsAsClass(DamageClass.Magic))
            {
                return;
            }

            GainMastery();
            GainCharge(ElementalAttunement.ChargeForCast(item.mana) * ChargeGain());
        }

        // How much more every cast charges: the equipment's share, and Primordial Tide's quarter.
        private float ChargeGain()
        {
            return 1f + AccChargeGain
                + (HasElementNode("Primordial Tide") ? ElementalAttunement.PrimordialTideCharge : 0f);
        }

        public bool GainCharge(float amount)
        {
            if (!IsActiveElementalist() || amount <= 0f)
            {
                return false;
            }

            bool wasFull = ChargeFull;

            ElementCharge = System.Math.Min(MaxElementCharge, ElementCharge + amount);

            // Full: a chime once, so the charge filling is heard as well as seen.
            if (!wasFull && ChargeFull && Player.whoAmI == Main.myPlayer)
            {
                SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.5f, Pitch = 0.1f }, Player.position);
            }

            return true;
        }

        // An Ultimate spends the charge; the equipment's AccChargeKeep leaves some behind, never
        // more than half (the next Ultimate is always earned by casting).
        public void ConsumeCharge()
        {
            ElementCharge = System.Math.Clamp(AccChargeKeep, 0f, MaxElementCharge / 2f);
        }

        // A cast counts toward your element's mastery: one, and more with Elemental Flux and the
        // equipment (AccMasteryGain); a fraction carries to the next cast.
        public bool GainMastery()
        {
            if (!IsActiveElementalist())
            {
                return false;
            }

            masteryRemainder += 1f + AccMasteryGain
                + (HasElementNode("Elemental Flux") ? ElementalAttunement.FluxMasteryGain : 0f);

            int whole = (int)masteryRemainder;
            masteryRemainder -= whole;
            AddCasts(Element, whole);

            return true;
        }

        private void AddCasts(int element, int casts)
        {
            switch (element)
            {
                case ElementalAttunement.Fire:
                    FireAffinity += casts;
                    break;
                case ElementalAttunement.Water:
                    WaterAffinity += casts;
                    break;
                case ElementalAttunement.Wind:
                    WindAffinity += casts;
                    break;
                case ElementalAttunement.Earth:
                    EarthAffinity += casts;
                    break;
            }
        }

        public int CastsOf(int element)
        {
            return element switch
            {
                ElementalAttunement.Fire => FireAffinity,
                ElementalAttunement.Water => WaterAffinity,
                ElementalAttunement.Wind => WindAffinity,
                ElementalAttunement.Earth => EarthAffinity,
                _ => 0,
            };
        }

        public int LevelOf(int element)
        {
            return ElementalAttunement.LevelOf(CastsOf(element));
        }

        // AVATAR in Water: a hit heals you, three times a second at most. The owner's.
        public void TryAvatarHeal()
        {
            if (!Avatar || avatarHealCooldown > 0 || Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            avatarHealCooldown = ElementalAttunement.AvatarHealEvery;
            Player.Heal(System.Math.Max(1, (int)(Player.statLifeMax2 * ElementalAttunement.AvatarHeal)));
        }

        // =================================================
        // SAVE / LOAD
        // =================================================

        public override void SaveData(TagCompound tag)
        {
            tag["FireAffinity"] = FireAffinity;
            tag["WaterAffinity"] = WaterAffinity;
            tag["WindAffinity"] = WindAffinity;
            tag["EarthAffinity"] = EarthAffinity;
        }

        // The element is the tree's now: the saved CurrentElement and Lightning's mastery are left
        // behind. Ice's mastery is Water's (a save from before 2026-10-01 carries IceAffinity).
        public override void LoadData(TagCompound tag)
        {
            FireAffinity = tag.ContainsKey("FireAffinity") ? tag.GetInt("FireAffinity") : 0;
            WaterAffinity = tag.ContainsKey("WaterAffinity") ? tag.GetInt("WaterAffinity")
                : tag.ContainsKey("IceAffinity") ? tag.GetInt("IceAffinity") : 0;
            WindAffinity = tag.ContainsKey("WindAffinity") ? tag.GetInt("WindAffinity") : 0;
            EarthAffinity = tag.ContainsKey("EarthAffinity") ? tag.GetInt("EarthAffinity") : 0;
        }

        // Death empties the charge and ends the surge and the avatar: no Ultimate waiting at the
        // spawn point.
        public override void Kill(double damage, int hitDirection, bool pvp, Terraria.DataStructures.PlayerDeathReason damageSource)
        {
            ElementCharge = 0f;
            SurgeTimer = 0;
            AvatarTimer = 0;
        }

        // =================================================
        // THE ULTIMATE (the skill key, at a full charge)
        // =================================================

        private void TryUltimate()
        {
            var skill = Player.GetModPlayer<SkillPlayer>();

            if (!skill.CanUseSkill())
            {
                Announce("ON COOLDOWN", new Color(170, 170, 175));
                SoundEngine.PlaySound(SoundID.MenuTick, Player.position);
                return;
            }

            if (!ChargeFull)
            {
                Announce($"CHARGE {(int)ElementCharge}/{MaxElementCharge}", ElementColor(Element));
                SoundEngine.PlaySound(SoundID.MenuClose, Player.position);
                return;
            }

            Ultimate();
        }

        // Your element's Ultimate: real damage to everything around you, grown by your mastery and
        // the tier, plus the element's own effect. The owner strikes (the strikes sync themselves)
        // and heals; every client plays the ceremony; every ally a Tidal Wave reaches heals itself.
        public void Ultimate()
        {
            int element = Element;
            int tier = MechanicTier.Current();
            bool avatar = HasElementNode(PassiveRegistry.KeystoneName("Elemental"));

            float reach = ReachOf(element, ElementalAttunement.UltimateRadius * ElementalAttunement.RadiusMult(tier) * (1f + AccUltimateRadius));
            float heal = element == ElementalAttunement.Water ? TideHealShare() : 0f;

            Player.GetModPlayer<SkillPlayer>().SetCooldown(ElementalAttunement.UltimateRest);
            ConsumeCharge();

            if (Player.whoAmI == Main.myPlayer)
            {
                Unleash(element, UltimateDamageOf(element, tier), reach);

                if (heal > 0f)
                {
                    Player.Heal(System.Math.Max(1, (int)(Player.statLifeMax2 * heal)));
                }
            }

            // Elemental Surge: the Ultimate's afterglow. AVATAR: your element, for a while.
            if (HasElementNode("Elemental Surge"))
            {
                SurgeTimer = SurgeDuration();
            }

            if (avatar)
            {
                AvatarTimer = ElementalAttunement.AvatarTicks;
            }

            UltimateCeremony(element, avatar, reach);

            if (Player.whoAmI == Main.myPlayer)
            {
                ElementalAttunementUI.FireUltimate(element, tier, LevelOf(element), avatar, Player.Center);

                // The other clients see the same Ultimate on their copy of you (MP sync).
                if (Main.netMode == NetmodeID.MultiplayerClient)
                {
                    SendUltimate(Mod, Player.whoAmI, element, avatar, reach, heal, ignoreClient: -1);
                }
            }
        }

        // The Ultimate's damage: your mastery and the tier, and the equipment.
        private int UltimateDamageOf(int element, int tier)
        {
            return (int)(ElementalAttunement.UltimateDamage(LevelOf(element), tier) * (1f + AccUltimateDamage));
        }

        // The Ultimate's reach: the tier's and the equipment's; Tempest Winds carries the Cyclone
        // further.
        private float ReachOf(int element, float reach)
        {
            return element == ElementalAttunement.Wind && HasElementNode("Tempest Winds")
                ? reach * ElementalAttunement.TempestWindsReach
                : reach;
        }

        // The share of their max life a Tidal Wave gives back: a tenth, a fifth with Tidecaller.
        private float TideHealShare()
        {
            return ElementalAttunement.TideHeal * (HasElementNode("Tidecaller") ? ElementalAttunement.TidecallerHealMult : 1);
        }

        private void Unleash(int element, int damage, float radius)
        {
            switch (element)
            {
                case ElementalAttunement.Fire:
                    Inferno(damage, radius);
                    break;
                case ElementalAttunement.Water:
                    TidalWave(damage, radius);
                    break;
                case ElementalAttunement.Wind:
                    Cyclone(damage, radius);
                    break;
                default:
                    Earthquake(damage, radius);
                    break;
            }
        }

        // Everything the Ultimate can reach: hostile, hittable, not a critter.
        private bool InReach(NPC npc, float radius)
        {
            return npc.active && !npc.friendly && !npc.dontTakeDamage && !npc.CountsAsACritter
                && Vector2.Distance(Player.Center, npc.Center) <= radius;
        }

        private void Strike(NPC npc, int damage)
        {
            npc.SimpleStrikeNPC(damage, npc.Center.X < Player.Center.X ? -1 : 1, false, 0f, DamageClass.Magic);
        }

        // INFERNO: everything in reach struck and set ablaze with Hellfire; a boss takes half again
        // as much (the boss Ultimate, since the Thunderstorm went with Lightning). Pyromancer: 30%
        // harder.
        private void Inferno(int damage, float radius)
        {
            if (HasElementNode("Pyromancer"))
            {
                damage = (int)(damage * ElementalAttunement.PyromancerInfernoMult);
            }

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!InReach(npc, radius))
                {
                    continue;
                }

                Strike(npc, npc.boss ? (int)(damage * ElementalAttunement.InfernoBossMult) : damage);
                npc.AddBuff(BuffID.OnFire3, ElementalAttunement.InfernoBurnTicks);
            }
        }

        // TIDAL WAVE: everything in reach struck, soaked and frostbitten; lesser foes frozen solid,
        // bosses chilled deep. Frozen Tide: the freeze and the chill hold twice as long. (The heal
        // is the Ultimate's: yours here, every ally's on its own client.)
        private void TidalWave(int damage, float radius)
        {
            int hold = HasElementNode("Frozen Tide") ? ElementalAttunement.FrozenTideHoldMult : 1;

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!InReach(npc, radius))
                {
                    continue;
                }

                Strike(npc, damage);
                npc.AddBuff(BuffID.Wet, ElementalAttunement.TideSoakTicks);
                npc.AddBuff(BuffID.Frostburn2, ElementalAttunement.TideFrostbiteTicks);

                if (npc.boss)
                {
                    ElementalStatusGlobalNPC.Chill(npc, deep: true, ElementalAttunement.TideChillTicks * hold);
                }
                else
                {
                    ElementalStatusGlobalNPC.Freeze(npc, ElementalAttunement.TideFreezeTicks * hold);
                }
            }
        }

        // CYCLONE: everything in reach struck; lesser foes blasted away and confused; you run
        // faster for a while. Tempest Winds: it reaches 25% further (ReachOf). Eye of the Storm:
        // half again as hard.
        private void Cyclone(int damage, float radius)
        {
            int struck = (int)(damage * ElementalAttunement.CycloneMult
                * (HasElementNode("Eye of the Storm") ? ElementalAttunement.EyeCycloneMult : 1f));

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!InReach(npc, radius))
                {
                    continue;
                }

                Strike(npc, struck);

                if (!npc.boss)
                {
                    Vector2 away = npc.Center - Player.Center;
                    npc.velocity = (away == Vector2.Zero ? Vector2.UnitX : Vector2.Normalize(away)) * ElementalAttunement.CycloneKnockback
                        + new Vector2(0f, -4f);
                    npc.netUpdate = true;
                    npc.AddBuff(BuffID.Confused, ElementalAttunement.CycloneConfuseTicks);
                }
            }

            Player.AddBuff(BuffID.Swiftness, ElementalAttunement.CycloneHasteTicks);
        }

        // EARTHQUAKE: everything in reach struck harder, its armour shattered. Tectonic: 30% harder.
        private void Earthquake(int damage, float radius)
        {
            float mult = ElementalAttunement.QuakeMult
                * (HasElementNode("Tectonic") ? ElementalAttunement.TectonicQuakeMult : 1f);

            int struck = (int)(damage * mult);

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!InReach(npc, radius))
                {
                    continue;
                }

                Strike(npc, struck);
                npc.AddBuff(BuffID.Ichor, ElementalAttunement.QuakeIchorTicks);
            }
        }

        // The world side of the Ultimate, on every client: the element's sound, the ring thrown
        // out to the Ultimate's own edge (you SEE the reach), the element's particles, the word.
        // AVATAR adds a white flash and its own word.
        private void UltimateCeremony(int element, bool avatar, float reach)
        {
            Color color = ElementColor(element);

            SoundStyle sound = element switch
            {
                ElementalAttunement.Fire => SoundID.Item74,
                ElementalAttunement.Water => SoundID.Item21,
                ElementalAttunement.Wind => SoundID.Item43,
                _ => SoundID.Item14,
            };

            SoundEngine.PlaySound(sound with { Volume = 0.9f, Pitch = -0.2f }, Player.Center);

            ParticleBursts.Flash(Player.Center, color, 1, 5, 18);
            ElementBurst(element, reach, 30, 24);

            Announce(ElementalAttunement.UltimateNames[element], color);

            if (avatar)
            {
                SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.6f, Pitch = -0.3f }, Player.Center);
                ParticleBursts.Flash(Player.Center, Color.White, 1, 6, 22);
                Announce(PassiveRegistry.KeystoneName("Elemental").ToUpperInvariant(), Color.Lerp(color, Color.White, 0.5f));
            }
        }

        // Your element's burst around you: its ring out to its reach, its sparks, its particles and
        // its dust.
        private void ElementBurst(int element, float radius, int ringLife, int amount)
        {
            Color color = ElementColor(element);

            ParticleBursts.Ring(Player.Center, color, 16f, radius, ringLife, 2);
            ParticleBursts.Sparks(Player.Center, color, amount, 12f, 30);

            if (element == ElementalAttunement.Earth)
            {
                ParticleBursts.Puff(Player.Center, new Color(120, 90, 60), 10, 50);
            }
            else if (element == ElementalAttunement.Wind || element == ElementalAttunement.Water)
            {
                ParticleBursts.Motes(Player.Center, color, 18, 40f, 40);
            }

            for (int i = 0; i < amount; i++)
            {
                Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, ElementDust(element));
                d.noGravity = true;
                d.velocity = Main.rand.NextVector2Circular(6f, 6f);
                d.scale = 1.3f;
            }
        }

        // --- Multiplayer: the Ultimate on every screen -----------------------------------------
        // The owner strikes (the strikes sync themselves) and sends the element, whether AVATAR
        // came with it, the reach and the share of life a Tidal Wave gives back; the server
        // relays; every other copy plays the same ceremony, and every client whose player the
        // wave reaches heals it. A remote copy never strikes.
        public static void SendUltimate(Mod mod, int who, int element, bool avatar, float reach, float heal, int ignoreClient)
        {
            ModPacket packet = mod.GetPacket();
            packet.Write((byte)EterniaMessageType.ElementalUltimate);
            packet.Write((byte)who);
            packet.Write((byte)element);
            packet.Write(avatar);
            packet.Write(reach);
            packet.Write(heal);
            packet.Send(-1, ignoreClient);
        }

        public void ReceiveUltimate(int element, bool avatar, float reach, float heal)
        {
            if (Player.whoAmI == Main.myPlayer || element < 0 || element >= ElementalAttunement.Count)
            {
                return;
            }

            if (avatar)
            {
                AvatarTimer = ElementalAttunement.AvatarTicks;
            }

            UltimateCeremony(element, avatar, reach);

            // A Tidal Wave heals every ally it reaches: each client its own player.
            if (heal > 0f && Main.netMode == NetmodeID.MultiplayerClient)
            {
                Player me = Main.LocalPlayer;

                if (me.active && !me.dead && Vector2.Distance(me.Center, Player.Center) <= reach)
                {
                    me.Heal(System.Math.Max(1, (int)(me.statLifeMax2 * heal)));
                }
            }
        }

        // Dramatic = bigger, bolder combat text that flies up over the player -- impossible
        // to miss mid-fight, unlike the tiny default combat text.
        private void Announce(string text, Color color)
        {
            CombatText.NewText(Player.Hitbox, color, text, true);
        }
    }
}
