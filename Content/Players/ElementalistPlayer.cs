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
using Eternia.Content.Projectiles;
using Eternia.Content.Souls;
using Eternia.Content.Systems;
using Eternia.Content.UI;

namespace Eternia.Content.Players
{
    // THE ELEMENTALIST: ONE element (2026-10-01) -- the chain of the Elemental branch you fed most
    // (ElementFromTree). It reshapes every magic weapon (stats here; on-hit and projectile tweaks
    // in ElementalAffinityGlobalProjectile / ElementalAffinityGlobalItem); every spell that costs
    // mana fills the ELEMENTAL LINK and raises your MASTERY; full, the skill key spends it on an
    // INFUSION: for a while every missile you cast is your element's, bigger and harder and its own
    // way, and the elemental staves awaken. Numbers and words live in ElementalAttunement.
    //
    // It cycled five elements with the mode key until the owner chose to specialise it, and the
    // skill was an ULTIMATE -- a blast around you -- until the owner asked the same day for "que
    // mejore los proyectiles de cada arma ... que se sienta como una mejora para el arma
    // significativa". The surge comes when the infusion fades (Elemental Surge); the keystone
    // AVATAR makes the infusion longer and its element's effect double.
    //
    // Both keys were read in PostUpdate until 2026-09-24 -- for every copy of every Elementalist
    // on the client, so your key ran the others' skills on your screen. The skill key is read in
    // ProcessTriggers, where only the owner reads it.
    //
    // A failed press SAYS why (a silent key reads as "the key is broken"): on cooldown, already
    // infused, not enough Link.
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
        // THE ELEMENTAL LINK (the infusion's fuel)
        // =================================================

        public float Link;

        public const int MaxLink = 100;

        public bool LinkFull => Link >= MaxLink;

        // =================================================
        // THE INFUSION, and the surge it leaves
        // =================================================

        public int InfusionTimer;
        public int InfusionTicksTotal;

        // The running infusion's element (yours when it began), whether AVATAR came with it, and
        // how much harder its missiles hit.
        public int InfusedElement;
        public bool InfusedAvatar;
        public float InfusionPowerNow;

        public bool Infused => InfusionTimer > 0;

        // AVATAR doubles the element's effect.
        public int EffectMult => InfusedAvatar ? ElementalAttunement.AvatarEffect : 1;

        public int SurgeTimer;

        private int tideHealCooldown;

        // The Spark Rod's FLASHPOINT: its sparks that struck since the last flare -- any caster's,
        // Elementalist or not (ElementalArsenalBolt.ModifyHitNPC, on the owner's client).
        public int FlashpointHits;

        // --- Equipment hooks (reset every frame; the tree, sets and accessories re-apply them) --
        //   * AccMasteryGain      -- every cast counts this much more toward your mastery;
        //   * AccSurgeBonusTicks  -- ticks on the surge the infusion leaves;
        //   * AccLinkGain         -- every cast fills the Link this much more (0.2 = a fifth);
        //   * AccLinkRegen        -- Link a second, filling on its own;
        //   * AccLinkKeep         -- Link an infusion leaves behind (never more than half);
        //   * AccInfusionPower    -- the infused missiles hit this much harder (added to the share);
        //   * AccInfusionDuration -- the infusion lasts this much longer.
        // The skill key is read in ProcessTriggers, BEFORE this tick's ResetEffects: an infusion
        // begun there still sees the hooks the equipment set on the tick before.
        public float AccMasteryGain;
        public int AccSurgeBonusTicks;
        public float AccLinkGain;
        public float AccLinkRegen;
        public float AccLinkKeep;
        public float AccInfusionPower;
        public float AccInfusionDuration;

        public override void ResetEffects()
        {
            AccMasteryGain = 0f;
            AccSurgeBonusTicks = 0;
            AccLinkGain = 0f;
            AccLinkRegen = 0f;
            AccLinkKeep = 0f;
            AccInfusionPower = 0f;
            AccInfusionDuration = 0f;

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
                    Player.manaCost -= ElementalAttunement.WindManaCost;
                    Player.GetAttackSpeed(DamageClass.Magic) += ElementalAttunement.WindCastSpeed
                        + (HasElementNode("Eye of the Storm") ? ElementalAttunement.EyeCastSpeed : 0f);
                    Player.moveSpeed += ElementalAttunement.WindMoveSpeed;
                    break;

                case ElementalAttunement.Earth:
                    if (holdingMagic)
                    {
                        Player.statDefense += ElementalAttunement.EarthDefense;
                        Player.noKnockback = true;

                        if (HasElementNode("Mountain Heart"))
                        {
                            Player.endurance += ElementalAttunement.MountainEndurance;
                        }
                    }
                    break;
            }

            // The infusion on you: the CYCLONE's haste (AVATAR never doubles it: a Wind Elementalist
            // cast 70% faster), the EARTHQUAKE's stance. And it shows.
            if (Infused)
            {
                if (InfusedElement == ElementalAttunement.Wind)
                {
                    Player.GetAttackSpeed(DamageClass.Magic) += ElementalAttunement.CycloneCastSpeed
                        + (HasElementNode("Eye of the Storm") ? ElementalAttunement.EyeCycloneCastSpeed : 0f);
                }
                else if (InfusedElement == ElementalAttunement.Earth)
                {
                    Player.statDefense += EffectMult * (ElementalAttunement.QuakeDefense
                        + (HasElementNode("Mountain Heart") ? ElementalAttunement.MountainQuakeDefense : 0));
                }

                Player.armorEffectDrawShadow = true;

                if (InfusedAvatar)
                {
                    Player.armorEffectDrawOutlines = true;
                }
            }

            // Elemental Surge: the infusion's afterglow, and the body shows it.
            if (SurgeTimer > 0)
            {
                Player.GetDamage(DamageClass.Magic) += ElementalAttunement.SurgeDamage;
                Player.armorEffectDrawShadowSubtle = true;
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
                InfusionTimer = 0;
                return;
            }

            if (SurgeTimer > 0)
            {
                SurgeTimer--;
            }

            if (tideHealCooldown > 0)
            {
                tideHealCooldown--;
            }

            if (InfusionTimer > 0)
            {
                InfusionAura();

                if (--InfusionTimer <= 0)
                {
                    EndInfusion();
                }
            }

            // The Link that fills on its own (the equipment's AccLinkRegen): the owner's, a sixtieth
            // of it a tick -- never while an infusion runs.
            if (Player.whoAmI == Main.myPlayer && AccLinkRegen > 0f && !Infused)
            {
                GainLink(AccLinkRegen / 60f);
            }

            // The owner's body carries a full Link: the element swirls around you.
            if (Player.whoAmI == Main.myPlayer && LinkFull && !Infused && Main.rand.NextBool(5))
            {
                Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, ElementDust(Element));
                d.noGravity = true;
                d.velocity = Main.rand.NextVector2Circular(1.5f, 1.5f);
                d.scale = 1.1f;
            }
        }

        // The infusion's body: the element pours off you, on every client.
        private void InfusionAura()
        {
            Color color = ElementColor(InfusedElement);
            Lighting.AddLight(Player.Center, color.ToVector3() * (InfusedAvatar ? 0.7f : 0.45f));

            if (Main.rand.NextBool(InfusedAvatar ? 1 : 2))
            {
                Dust d = Dust.NewDustDirect(Player.position - new Vector2(4f, 4f), Player.width + 8, Player.height + 8, ElementDust(InfusedElement));
                d.noGravity = true;
                d.velocity = new Vector2(Main.rand.NextFloat(-1.2f, 1.2f), Main.rand.NextFloat(-2.4f, -0.6f));
                d.scale = InfusedAvatar ? 1.5f : 1.25f;
            }
        }

        // =================================================
        // THE KEY: the skill key infuses
        // =================================================

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (!IsActiveElementalist())
            {
                return;
            }

            if (EterniaKeybinds.SkillKey.JustPressed)
            {
                TryInfuse();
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

        // Whether an Elemental node is invested. The affinity globals and the infusion read the
        // element nodes by name.
        public bool HasElementNode(string node)
        {
            var soul = Player.GetModPlayer<EterniaPlayer>();
            var stats = Player.GetModPlayer<EterniaStatsPlayer>();

            return stats.HasActivePassive(soul.ActiveSoul, node);
        }

        // =================================================
        // THE LINK AND THE MASTERY: every paid spell, any magic weapon
        // =================================================

        // Read when the mana is actually paid, not when the key is pressed -- a cast refused for
        // want of mana fills nothing. Until 2026-09-24 only the mod's own elemental bolts charged
        // (on hit), so a vanilla staff never reached the skill, and the mastery grew only from them
        // too. The Link does not fill while an infusion runs: the next one is earned after it.
        public override void OnConsumeMana(Item item, int manaConsumed)
        {
            if (!IsActiveElementalist() || item == null || item.mana <= 0
                || !item.DamageType.CountsAsClass(DamageClass.Magic))
            {
                return;
            }

            GainMastery();

            if (!Infused)
            {
                GainLink(ElementalAttunement.LinkForCast(item.useTime) * LinkGain());
            }
        }

        // How much more every cast fills the Link: the equipment's share, and Primordial Tide's
        // quarter.
        private float LinkGain()
        {
            return 1f + AccLinkGain
                + (HasElementNode("Primordial Tide") ? ElementalAttunement.PrimordialTideCharge : 0f);
        }

        public bool GainLink(float amount)
        {
            if (!IsActiveElementalist() || amount <= 0f)
            {
                return false;
            }

            bool wasFull = LinkFull;

            Link = System.Math.Min(MaxLink, Link + amount);

            // Full: a chime once, so the Link filling is heard as well as seen.
            if (!wasFull && LinkFull && Player.whoAmI == Main.myPlayer)
            {
                SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.5f, Pitch = 0.1f }, Player.position);
            }

            return true;
        }

        // An infusion spends the Link; the equipment's AccLinkKeep leaves some behind, never more
        // than half (the next infusion is always earned by casting).
        public void ConsumeLink()
        {
            Link = System.Math.Clamp(AccLinkKeep, 0f, MaxLink / 2f);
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

        // The TIDAL WAVE's heal: an infused hit heals you, three times a second at most. The owner's.
        public void TryTideHeal()
        {
            if (!Infused || InfusedElement != ElementalAttunement.Water || tideHealCooldown > 0 || Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            tideHealCooldown = ElementalAttunement.TideHealEvery;

            float share = ElementalAttunement.TideHeal * EffectMult
                * (HasElementNode("Tidecaller") ? ElementalAttunement.TidecallerHealMult : 1);

            Player.Heal(System.Math.Max(1, (int)(Player.statLifeMax2 * share)));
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

        // Death empties the Link and ends the infusion and the surge: no infusion waiting at the
        // spawn point.
        public override void Kill(double damage, int hitDirection, bool pvp, Terraria.DataStructures.PlayerDeathReason damageSource)
        {
            Link = 0f;
            InfusionTimer = 0;
            SurgeTimer = 0;
        }

        // =================================================
        // THE INFUSION (the skill key, at a full Link)
        // =================================================

        private void TryInfuse()
        {
            var skill = Player.GetModPlayer<SkillPlayer>();

            if (Infused)
            {
                Announce($"{ElementalAttunement.InfusionNames[InfusedElement]} {InfusionTimer / 60f:0.0} s", ElementColor(InfusedElement));
                SoundEngine.PlaySound(SoundID.MenuTick, Player.position);
                return;
            }

            if (!skill.CanUseSkill())
            {
                Announce("ON COOLDOWN", new Color(170, 170, 175));
                SoundEngine.PlaySound(SoundID.MenuTick, Player.position);
                return;
            }

            if (!LinkFull)
            {
                Announce($"LINK {(int)Link}/{MaxLink}", ElementColor(Element));
                SoundEngine.PlaySound(SoundID.MenuClose, Player.position);
                return;
            }

            Infuse();
        }

        // Your element infuses every missile you cast: for the tier's seconds (longer with the
        // equipment and AVATAR), at your element's share of damage grown by your mastery and the
        // tier. The owner decides; every client sees it.
        public void Infuse()
        {
            int element = Element;
            int tier = MechanicTier.Current();
            bool avatar = HasElementNode(PassiveRegistry.KeystoneName("Elemental"));

            int ticks = (int)(ElementalAttunement.InfusionTicksFor(tier) * (1f + AccInfusionDuration)
                * (avatar ? ElementalAttunement.AvatarDuration : 1f));
            float power = ElementalAttunement.InfusionPower(element, LevelOf(element), tier, AccInfusionPower);

            Player.GetModPlayer<SkillPlayer>().SetCooldown(ElementalAttunement.InfusionRest);
            ConsumeLink();
            BeginInfusion(element, avatar, ticks, power);

            if (Player.whoAmI == Main.myPlayer)
            {
                ElementalAttunementUI.FireInfusion(element, tier, LevelOf(element), avatar, Player.Center);
                SkillRite.Perform(Player, RiteKind.Infusion, element);

                // The other clients see the same infusion on their copy of you (MP sync).
                if (Main.netMode == NetmodeID.MultiplayerClient)
                {
                    SendInfusion(Mod, Player.whoAmI, element, avatar, ticks, power, ignoreClient: -1);
                }
            }
        }

        private void BeginInfusion(int element, bool avatar, int ticks, float power)
        {
            InfusedElement = element;
            InfusedAvatar = avatar;
            InfusionPowerNow = power;
            InfusionTimer = ticks;
            InfusionTicksTotal = ticks;

            InfusionCeremony(element, avatar);
        }

        // The infusion fades: Elemental Surge leaves its afterglow.
        private void EndInfusion()
        {
            InfusionTimer = 0;

            if (HasElementNode("Elemental Surge"))
            {
                SurgeTimer = ElementalAttunement.SurgeTicks + AccSurgeBonusTicks;
            }

            if (Player.whoAmI == Main.myPlayer)
            {
                CombatText.NewText(Player.Hitbox, ElementColor(InfusedElement) * 0.8f, "INFUSION FADES");
            }
        }

        // The world side of the infusion, on every client: the element's sound, a ring and its
        // particles, the word. AVATAR adds a white flash and its own word.
        private void InfusionCeremony(int element, bool avatar)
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
            ElementBurst(element, 140f, 28, 24);

            Announce(ElementalAttunement.InfusionNames[element], color);

            if (avatar)
            {
                SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.6f, Pitch = -0.3f }, Player.Center);
                ParticleBursts.Flash(Player.Center, Color.White, 1, 6, 22);
                Announce(PassiveRegistry.KeystoneName("Elemental").ToUpperInvariant(), Color.Lerp(color, Color.White, 0.5f));
            }
        }

        // Your element's burst around you: its ring, its sparks, its particles and its dust.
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

        // --- Multiplayer: the infusion on every screen -------------------------------------------
        // The owner decides and sends the element, whether AVATAR came with it, how long it lasts
        // and how hard it hits; the server relays; every other copy plays the same ceremony and
        // wears the same aura. The missiles carry their own infusion (ElementalAffinityGlobalProjectile
        // syncs it), and the hits are the owner's.
        public static void SendInfusion(Mod mod, int who, int element, bool avatar, int ticks, float power, int ignoreClient)
        {
            ModPacket packet = mod.GetPacket();
            packet.Write((byte)EterniaMessageType.ElementalUltimate);
            packet.Write((byte)who);
            packet.Write((byte)element);
            packet.Write(avatar);
            packet.Write(ticks);
            packet.Write(power);
            packet.Send(-1, ignoreClient);
        }

        public void ReceiveInfusion(int element, bool avatar, int ticks, float power)
        {
            if (Player.whoAmI == Main.myPlayer || element < 0 || element >= ElementalAttunement.Count)
            {
                return;
            }

            BeginInfusion(element, avatar, ticks, power);
        }

        // Dramatic = bigger, bolder combat text that flies up over the player -- impossible
        // to miss mid-fight, unlike the tiny default combat text.
        private void Announce(string text, Color color)
        {
            CombatText.NewText(Player.Hitbox, color, text, true);
        }
    }
}
