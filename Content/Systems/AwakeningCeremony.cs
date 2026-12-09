using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Progression;
using Eternia.Content.Taming;
using Eternia.Content.Tech;
using Eternia.Content.UI;

namespace Eternia.Content.Systems
{
    // THE AWAKENING. Killing the Wall of Flesh is the single most important moment in Eternia --
    // it is when your Soul finally chooses who you are. It always granted a reward and a banner,
    // but it happened in one silent instant, with no build-up, and it never told you the one
    // thing you most needed to know: the brand-new gameplay mechanic you were just handed.
    //
    // Now the promotion is a ceremony, in two beats, and hands off to the banner for the third:
    //   1. GATHER  -- soul-light spirals inward and the world dims around you
    //   2. BURST   -- a flash, a roar, a shockwave, and the camera kicks
    //   3. BANNER  -- PromotionBannerUI names your subclass AND the mechanic you now carry,
    //                 because nothing else in the game explains the system you just inherited.
    public class AwakeningCeremony : ModSystem
    {
        private const int GatherTicks = 90;
        private const int BurstTicks = 12;
        private const int TotalTicks = GatherTicks + BurstTicks;

        private static int elapsed;
        private static Color accent = Color.Gold;

        private static bool Running => elapsed > 0 && elapsed <= TotalTicks;
        private static bool InGather => elapsed <= GatherTicks;

        // A second ceremony (the deepening at Plantera / the Moon Lord) must queue behind this one.
        public static bool IsRunning => Running;

        public static void Begin(string promotedSubclass)
        {
            (string mechanic, string creed, string how, Color color) = Identity(promotedSubclass);

            how = how.Replace("{KEY}", SkillKeyLabel());

            // The banner is raised at the BURST, not now -- it slides in as the flash clears.
            // We stash what to say via PromotionBannerUI so the moment it fires it already knows.
            PromotionBannerUI.Prepare(promotedSubclass, mechanic, creed, how, color);

            // The banner fades, and the Wall of Flesh dies in the middle of chaos -- it is very
            // easy to miss the one explanation the game ever gives. Repeat it in chat, where it
            // can be scrolled back to at any time.
            Main.NewText($"You are now a {promotedSubclass}. Your mechanic: {mechanic}.", color);
            Main.NewText(how, Color.Lerp(color, Color.White, 0.55f));

            Start(color);
        }

        // THE DEEPENING. Plantera and the Moon Lord each move every subclass mechanic up a tier
        // (MechanicTier), and for the Swordsman that is a whole new behaviour of the execution --
        // but until 2026-09-12 it happened in silence: the owner killed Plantera and "no me dice
        // nada de la hemorragia que desbloquie". Same ceremony, same banner, a different eyebrow,
        // and a lesson written for THIS subclass at THIS tier.
        // Returns false (and stays silent) for a subclass the tier does nothing for.
        public static bool BeginDeepening(string subclass, int tier)
        {
            if (!TryDeepening(subclass, tier, out var words))
            {
                return false;
            }

            (string title, string mechanic, string creed, string how, Color color) = words;

            how = how.Replace("{KEY}", SkillKeyLabel());

            PromotionBannerUI.Prepare(
                title, mechanic, creed, how, color, eyebrow: "YOUR MECHANIC DEEPENS");

            // A boss just died: the screen is loot and dust. Chat keeps the lesson.
            Main.NewText($"Your mechanic deepens: {title}. {mechanic}.", color);
            Main.NewText(how, Color.Lerp(color, Color.White, 0.55f));

            Start(color);
            return true;
        }

        private static void Start(Color color)
        {
            accent = color;
            elapsed = 1;

            SoundEngine.PlaySound(SoundID.Item29, Main.LocalPlayer.position);
        }

        // Instructions name the real bound key, resolved at the moment of promotion. If it is
        // unbound the line says so outright -- that is exactly when the player needs to know,
        // since an unbound skill key makes the whole mechanic look broken.
        private static string SkillKeyLabel()
        {
            var keys = EterniaKeybinds.SkillKey?.GetAssignedKeys();

            return keys != null && keys.Count > 0
                ? keys[0]
                : "the Class Skill key (UNBOUND - set it in Controls)";
        }

        public override void Unload() => elapsed = 0;

        // The name of the mechanic a subclass carries. Exposed so the Eternal can talk about
        // your mechanic by name without a second copy of this table drifting out of sync.
        public static string MechanicOf(string subclass) => Identity(subclass).mechanic;

        // What you just became, the mechanic you were handed, and -- crucially -- HOW TO USE IT.
        // The creed is flavour; the third line is the only instruction the game ever gives, so
        // it must be concrete: what builds the resource, and what spends it. "{KEY}" is replaced
        // with the player's actual Class Skill binding.
        private static (string mechanic, string creed, string how, Color accent) Identity(string name)
        {
            return name switch
            {
                // WARRIOR
                "Fighter" => ("COMBO",
                    "Every blow feeds the chain. Never let it break.",
                    "Land fist hits without pausing to build Combo. At MAX Combo press {KEY} to SACRIFICE the whole chain and OPEN A GATE: every punch inside it rebuilds the chain, and when you reach max again the NEXT gate opens on top of the first, which stays. The Gancho flies at your cursor with every sacrifice.",
                    new Color(255, 160, 60)),
                "Swordsman" => ("CRIMSON TRAIL",
                    "Open the wound, then bank the blood.",
                    "Bleed foes with edge weapons to bank Crimson Trail, then press {KEY} to execute everything bleeding nearby.",
                    new Color(220, 60, 70)),
                "Guardian" => ("THE AURA",
                    "Your shield is the weapon. Your defense is the damage.",
                    "Raise a shield: your Defence radiates as an aura that wounds whatever closes in, and every blow you take is returned. Hold the line to build GUARD, then press {KEY} to plant a BASTION that returns everything it absorbs.",
                    new Color(150, 200, 255)),
                "Berserker" => ("RAGE",
                    "Pay in blood. Swing harder.",
                    "Trade life for Rage as you fight, then spend it with {KEY} for a brutal swing.",
                    new Color(210, 50, 50)),
                "Stunner" => ("IMPACT",
                    "Every hit staggers. Keep them reeling.",
                    "Hold a melee weapon to build Charge; a full charge staggers and breaks armour.",
                    new Color(255, 215, 90)),
                "Yoyo Master" => ("THE STRING",
                    "The reach is yours to command.",
                    "Keep a yoyo on target to stack Precision; at five stacks a True Strike fires by itself.",
                    new Color(120, 220, 200)),

                // MAGE
                "Elementalist" => ("AFFINITY",
                    "One element answers you, and it answers whole.",
                    "Your element is the chain of the Elemental branch you fed most -- Fire, Water, Wind or Earth -- and it reshapes every spell you cast. Every spell fills your ELEMENTAL LINK: full, press {KEY} and for eight seconds every missile you cast is your element's -- bigger, harder, its own way -- and your elemental staves awaken. Casting raises your mastery.",
                    new Color(180, 140, 255)),
                "Cursed Mage" => ("CORRUPTION",
                    "Your power and your poison are the same thing.",
                    "Every cursed thing you wear carries Corruption: more magic damage and Energy, less defense and life. From 25, press {KEY} for a CURSED BURST: spend all of it for power -- your magic hits harder by what you spent -- while the curse eats your life; it comes back in ten seconds. Past 175 the curse drains your life until you do.",
                    new Color(170, 90, 210)),
                "Necromancer" => ("RESERVED LIFE",
                    "The dead serve. Your own blood pays them.",
                    "Every minion reserves part of your maximum life -- a bigger army leaves you frailer.",
                    new Color(150, 220, 170)),
                "Infinity Mage" => ("THE WELL",
                    "The Mage, perfected. Cast without end.",
                    "Your spells fill the well -- never another subclass's weapon -- and the well weighs on them; full, press {KEY} for the Arcane Overload: they cast free and harder, drops of mana fire with them, and your mana shields you.",
                    new Color(120, 200, 255)),
                "Arcane Bard" => ("THE REFRAIN",
                    "Keep the song alive and it repays you.",
                    "Keep casting without pause to raise the Crescendo; it peaks on its own.",
                    new Color(255, 170, 220)),

                // RANGER
                "Energy Gunner" => ("THE DISCHARGE",
                    "The heat is your ammunition. Spend it.",
                    "Energy weapons build HEAT, and the heat keeps the damage of every shot. From 30%, press {KEY} to DISCHARGE: all of it leaves as a ray that pierces everything in its line. Holding the heat only quickens your fire -- and at 100% the weapon overheats, burns you and locks.",
                    new Color(120, 230, 255)),
                "Archer" => ("THE HUNT",
                    "Mark the prey. Then let the hawk see.",
                    "Press {KEY} to MARK YOUR PREY: every arrow that strikes it builds Concentration, and holding your fire builds it too. Full, {KEY} opens the HAWK'S EYE: for five seconds every arrow is a Perfect Shot that bends toward your prey.",
                    new Color(255, 200, 90)),
                "Gunslinger" => ("WEAK POINTS",
                    "Don't hit harder. Hit where it matters.",
                    "Some foes show WEAK POINTS only you can see: shoot one and it does its verb -- shatter its armour, interrupt it, cripple it, disarm it. Press {KEY} for DEAD EYE: your next shot flies to the point nearest your cursor.",
                    new Color(255, 205, 60)),
                "Virtuoso" => ("THE VOLLEY",
                    "One draw, many arrows. Fill the sky.",
                    "Build your draw, then press {KEY} to loose a full volley instead of one arrow.",
                    new Color(150, 230, 170)),

                // SUMMONER
                "Beast Tamer" => ("FEROCITY",
                    "Blood wakes the beast. Let it out.",
                    "Your creatures' bites and your combat whips make foes bleed, and their blood fills Ferocity; full, press {KEY} and your leader takes its PRIMAL FORM: " +
                        PrimalFormRules.AwakenedDamageMult.ToString("0.#") + " times its damage.",
                    new Color(255, 150, 40)),
                "Advanced Summoner" => ("THE ASCENSION",
                    "The Summoner, perfected. Raise them higher.",
                    "You command one more summon, and your branch adds four more. While your summons fight they build COMMAND -- faster the more slots you fill, twice as fast on the foe you mark. Full, press {KEY} and for six seconds every summon ASCENDS: it glows, hits 20% harder, and every hit throws an ECHO at another foe. Then the key rests fifteen seconds.",
                    new Color(200, 140, 255)),
                "Tech Summoner" => ("ASSEMBLE",
                    "Build the fleet. Then wear it.",
                    "Your drones' shots knock SCRAP off what they hit: walk over it to fill the bar. Full, press {KEY} and your drones fly to you and ASSEMBLE into a suit -- the suit of the drone you have most of, each kind its own weapon and armour. Its PLATES take the blows before you, and your click fires its weapon. If the plates break, the drones fall and reboot.",
                    new Color(120, 220, 255)),

                _ => ("YOUR PATH", "The Soul has chosen.",
                    "Open your class panel to see what your Soul now grants.",
                    Color.Gold)
            };
        }

        // What the deepening means for THIS subclass at THIS tier. The Swordsman's execution
        // changes BEHAVIOUR at each rung (SwordsmanSkillPlayer: Finisher -> Hemorrhage ->
        // Annihilation), so it gets its own words; every other mechanic grows through the
        // Acc* hooks in MechanicTierPlayer, and each lesson below quotes THAT file's numbers for
        // that subclass (per step: +20% build, x0.85 decay, +10% payoff, +1 s windows...).
        //
        // Returns false for a subclass the tier does nothing for (there is nothing to announce;
        // a banner that promised growth that never comes would be worse than silence).
        public static bool TryDeepening(
            string subclass, int tier,
            out (string title, string mechanic, string creed, string how, Color accent) words)
        {
            (string mechanic, _, _, Color color) = Identity(subclass);
            int steps = tier - Progression.MechanicTier.Awakened;
            bool final = tier >= Progression.MechanicTier.Perfected;

            string title = final ? "PERFECTED" : "DEEPENED";
            string headline = final ? $"{mechanic} - FINAL FORM" : $"{mechanic} - DEEPENED";
            string creed = final ? "The world's last blood is yours." : "Plantera's blood deepens your own.";

            int gain = 20 * steps;
            int slower = 15 * steps;
            int power = 10 * steps;
            string window = steps == 1 ? "1 second" : $"{steps} seconds";

            string how = subclass switch
            {
                // WARRIOR
                "Swordsman" => final
                    ? $"Crimson Execution now reaches 50 tiles and outright KILLS anything under 25% life (more with Soul Ascension). Bosses are exempt. Trail builds {gain}% faster."
                    : $"Crimson Execution now bleeds everything within 32 tiles BY ITSELF: what already bled takes the cut, the rest is OPENED for your next press, and every wound pays you. Trail builds {gain}% faster.",
                "Fighter" => final
                    ? $"The FIFTH GATE opens: a fifth sacrifice in the chain opens the Gate of Dusk, which closes with a Gancho of its own at the nearest foe. Your gates burn 75% stronger than when you awoke, Combo caps {3 * steps} higher and the chain holds {window} longer."
                    : $"The FOURTH GATE opens: a fourth sacrifice in the chain opens the Gate of Bone -- no knockback and no debuff can touch you while it is open. Your gates burn 25% stronger, Combo caps {3 * steps} higher and the chain holds {window} longer.",
                "Guardian" => final
                    ? $"The RETALIATION HEALS: a tenth of what the Bastion returns comes back as life, and the reflect exceeds the wound (x1.5) and reaches 18 tiles. Your aura hits {power}% harder and reaches {12 * steps}% further."
                    : $"The RETALIATION STUNS what it hits, and the reflect returns every blow in FULL and staggers whatever it touches. Your aura hits {power}% harder and reaches {12 * steps}% further.",

                // MAGE
                "Elementalist" => final
                    ? $"Your INFUSION's power doubles and it lasts twelve seconds, and every Surge lasts {window} longer."
                    : $"Your INFUSION's power grows by half and it lasts ten seconds, and every Surge lasts {window} longer.",
                // The Cursed Mage had no line here until 2026-09-24 -- no banner at Plantera or the Moon
                // Lord -- while its Burst grew at both (CursedCorruption.BurstDamageMult / CooldownFor).
                "Cursed Mage" => final
                    ? "The CURSED BURST unleashes double the power, and the key rests only five seconds once it fades: the curse is yours to wield."
                    : "The CURSED BURST unleashes half again the power, and the key rests seven seconds instead of ten once it fades.",
                "Infinity Mage" => final
                    ? "The WELL NEVER EMPTIES: the Arcane Overload leaves the whole well where it was and runs half again as long -- the mana truly loops."
                    : "HALF THE WELL SURVIVES the Arcane Overload, and the key rests five seconds instead of ten: the Overload stops being a once-a-fight button.",
                "Necromancer" => $"Your undead reserve {slower}% less of your life.",

                // RANGER
                "Energy Gunner" => final
                    ? $"THE REACTOR NEVER SEIZES: an overheat no longer locks your weapon -- it vents to 40% and you keep firing (it still burns). The Discharge lasts half again as long -- half again the strikes -- and FOLLOWS YOUR CURSOR, and it pays {power}% more."
                    : $"THE RED LINE: a Discharge at 90% heat or more is an OVERLOAD -- half again as strong, and its line keeps burning. An overheat now frees your weapon at 60%, and the Discharge pays {power}% more.",
                "Archer" => $"Your HAWK'S EYE lasts {window} longer and its Perfect Shots hit {power}% harder; Concentration charges {gain}% faster and drops {slower}% slower.",
                "Gunslinger" => final
                    ? $"WEAK POINT III: a foe's attack points become WINDOWS that open when it shoots -- hit one as its ring touches it for a COUNTERSHOT. Dead Eye rests six seconds, your verbs last {window} longer and your points scar {slower}% shorter."
                    : $"WEAK POINT II: foes show more points -- heads that EXPOSE them, points hidden under others -- and a rifle's bullet does every point it lines up. Dead Eye rests eight seconds, your verbs last {window} longer and your points scar {slower}% shorter.",

                // SUMMONER
                "Beast Tamer" => final
                    ? $"THE WHOLE PACK TURNS: every creature you have out takes the PRIMAL FORM -- {PrimalFormRules.PerfectedDamageMult:0.#} times its damage -- for 16 seconds, and it rests only 10. Ferocity fills {gain}% faster, drains {slower}% slower, and the form hits {power}% harder."
                    : $"TWO BEASTS TURN: your two strongest creatures out take the PRIMAL FORM together -- {PrimalFormRules.DeepenedDamageMult:0.#} times their damage -- for 14 seconds, and it rests 12, not 15. Ferocity fills {gain}% faster, drains {slower}% slower, and the form hits {power}% harder.",
                "Advanced Summoner" => final
                    ? "THE LAST LIGHT: the Ascension lasts eight seconds, your summons hit 30% harder in it and its echoes carry twice as much, and as it ends every summon bursts upon the foe nearest it -- a full hit of its own. The key rests ten seconds."
                    : "THE ECHO SPLITS: every hit's echo leaps to two foes instead of one, the Ascension lasts seven seconds, and the key rests twelve seconds, not fifteen.",
                "Tech Summoner" => final
                    ? $"THE FULL ARSENAL: every kind of drone you have out joins the suit, each a turret that fires on its own and each with its armour's gift. It holds {AssembleRules.DurationTicks(MechanicTier.Perfected) / 60} seconds and the key rests only {AssembleRules.RestTicks(MechanicTier.Perfected) / 60}. Scrap fills {gain}% faster, the plates are {power}% thicker and the suit's weapon hits {power}% harder."
                    : $"THE SHOULDER TURRET: your second kind of drone rides the suit as a turret that fires on its own at the nearest foe. It holds {AssembleRules.DurationTicks(MechanicTier.Deepened) / 60} seconds and the key rests {AssembleRules.RestTicks(MechanicTier.Deepened) / 60}, not {AssembleRules.RestTicks(0) / 60}. Scrap fills {gain}% faster, the plates are {power}% thicker and the suit's weapon hits {power}% harder.",

                _ => null,
            };

            if (subclass == "Swordsman")
            {
                title = final ? "ANNIHILATION" : "HEMORRHAGE";
                creed = final
                    ? "What is left under a quarter of its life simply dies."
                    : "The execution draws its own blood.";
            }

            words = (title, headline, creed, how, color);
            return how != null;
        }

        // ==============================================================================
        // WORLD -- particles, shockwave, camera kick
        // ==============================================================================

        public override void PostUpdateEverything()
        {
            if (!Running || Main.dedServ)
            {
                return;
            }

            Player player = Main.LocalPlayer;

            if (player == null || !player.active)
            {
                elapsed = 0;
                return;
            }

            if (InGather)
            {
                GatherLight(player);
            }
            else if (elapsed == GatherTicks + 1)
            {
                Detonate(player);
            }

            elapsed++;
        }

        // Soul-light spirals INWARD -- the world giving itself to you.
        private static void GatherLight(Player player)
        {
            float progress = elapsed / (float)GatherTicks;
            float radius = MathHelper.Lerp(320f, 40f, progress);

            int perTick = 3 + (int)(progress * 6f);

            for (int i = 0; i < perTick; i++)
            {
                float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                Vector2 offset = angle.ToRotationVector2() * radius;

                Dust d = Dust.NewDustPerfect(
                    player.Center + offset,
                    DustID.PurpleTorch,
                    -offset.SafeNormalize(Vector2.Zero) * Main.rand.NextFloat(4f, 9f),
                    100,
                    accent,
                    Main.rand.NextFloat(1.2f, 2.2f));

                d.noGravity = true;
            }

            Lighting.AddLight(player.Center, accent.ToVector3() * progress * 1.2f);
        }

        // The moment itself: the flash, the roar, the shockwave, and the banner.
        private static void Detonate(Player player)
        {
            SoundEngine.PlaySound(SoundID.Roar, player.position);
            SoundEngine.PlaySound(SoundID.Item122, player.position);

            for (int i = 0; i < 140; i++)
            {
                Vector2 dir = Main.rand.NextFloat(MathHelper.TwoPi).ToRotationVector2();

                Dust d = Dust.NewDustPerfect(
                    player.Center,
                    Main.rand.NextBool() ? DustID.PurpleTorch : DustID.GoldFlame,
                    dir * Main.rand.NextFloat(6f, 20f),
                    100,
                    accent,
                    Main.rand.NextFloat(1.5f, 3f));

                d.noGravity = true;
            }

            Main.instance.CameraModifiers.Add(
                new PunchCameraModifier(
                    player.Center,
                    Main.rand.NextFloat(MathHelper.TwoPi).ToRotationVector2(),
                    14f,   // strength
                    5f,    // vibration cycles / second
                    24,    // vibration frames (ticks)
                    2400f, // max distance
                    "EterniaAwakening"));

            // Raise the banner now, so it fades in as the flash clears.
            PromotionBannerUI.Fire();
        }

        // ==============================================================================
        // SCREEN -- the world dims as the light gathers, then a white flash
        // ==============================================================================

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name.Equals("Vanilla: Mouse Text"));

            if (index != -1)
            {
                layers.Insert(
                    index,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Awakening",
                        Draw,
                        InterfaceScaleType.UI));
            }
        }

        private bool Draw()
        {
            if (!Running)
            {
                return true;
            }

            SpriteBatch spriteBatch = Main.spriteBatch;
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Rectangle screen = new Rectangle(0, 0, Main.screenWidth, Main.screenHeight);

            if (InGather)
            {
                // The world dims as the light gathers into you.
                float dim = elapsed / (float)GatherTicks * 0.5f;
                spriteBatch.Draw(pixel, screen, Color.Black * dim);
            }
            else
            {
                // The flash, clearing to reveal the banner underneath.
                float t = (elapsed - GatherTicks) / (float)BurstTicks;
                spriteBatch.Draw(pixel, screen, Color.White * (1f - t));
            }

            return true;
        }
    }
}
