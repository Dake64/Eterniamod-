using Microsoft.Xna.Framework;

using ETERNIA;
using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles;
using Eternia.Content.Souls;
using Eternia.Content.Systems;

namespace Eternia.Content.Players
{
    // The Archer runs on CONCENTRATION (0-100) and hunts with the CLASS SKILL (2026-10-02, the
    // owner: "me gusta la idea de marca de presa y ojo de halcón" -> "Las dos en la Q"):
    //   * the skill key MARKS your PREY -- the foe nearest your cursor. Your arrows hit it harder,
    //     and every arrow that strikes it fills Concentration; when it falls, the mark jumps.
    //   * at a full bar the skill key opens the HAWK'S EYE: for a few seconds every arrow is a
    //     PERFECT SHOT that bends toward the prey. The bar is spent; the key rests after it closes.
    // Patience fills the bar too: hold your fire and it charges, faster standing still, unless a
    // foe is too close. A blow rattles it. Numbers: ArcherHunt.
    //
    // Until 2026-10-02 the Perfect Shot went off by itself on the first arrow at a full bar, the
    // bar filled only while you held your fire, and every arrow spent 16 of it: you stopped
    // shooting to be able to shoot well, and there was no skill. A full bar now waits for the key.
    //
    // A base Ranger already learns Concentration (the bar's bonus, spent shot by shot); the prey,
    // the Hawk's Eye and the Perfect Shot are the promoted Archer's.
    //
    // THE BOW BRANCH shapes the hunt node by node (the same day): four ride the equipment hooks
    // (ApplyBranch), the rest are read by name where they act -- here and in ArcherGlobalProjectile.
    // Its keystone, LEGEND OF THE HUNT, makes every eighth Perfect Shot Legendary and keeps the
    // Hawk's Eye open a second longer for every prey felled inside it.
    public class ArcherPlayer : ModPlayer
    {
        public float Focus;
        public const float MaxFocus = ArcherHunt.MaxFocus;

        // Decided in CanUseItem, read by ModifyWeapon* and by ArcherGlobalProjectile at spawn.
        public bool ShotIsPerfect;
        public bool ShotIsLegendary;

        // THE PREY: the NPC slot marked and the foe's type (a slot is reused when a foe dies).
        public int Prey = -1;
        private int preyType;
        private int markRest;

        // THE HAWK'S EYE: its clock and its full length (the readout's bar).
        public int EyeTimer;
        public int EyeTicksTotal;

        private int ticksSinceFire;
        private int perfectShotCount;

        // LEGEND OF THE HUNT: the ticks this Hawk's Eye has already been kept open.
        private int eyeLengthened;

        public float FocusPercent => Focus / MaxFocus * 100f;

        public bool FocusFull => Focus >= MaxFocus;

        public bool Eye => EyeTimer > 0;

        // A full bar, the key ready and no Hawk's Eye running: the skill key opens it.
        public bool EyeReady => IsActiveArcher() && FocusFull && !Eye && Player.GetModPlayer<SkillPlayer>().CanUseSkill();

        // The prey, while it still hunts: alive, hostile, the same foe.
        public NPC PreyNpc
        {
            get
            {
                if (Prey < 0 || Prey >= Main.maxNPCs)
                {
                    return null;
                }

                NPC npc = Main.npc[Prey];
                return npc.active && npc.life > 0 && !npc.friendly && npc.type == preyType ? npc : null;
            }
        }

        // --- Equipment hooks (reset every frame; the gear, the tree and the tiers re-apply them) --
        //   * AccFocusRegenMult -- Concentration fills this much faster (patience and the prey);
        //   * AccFocusLossMult  -- a blow rattles it this much;
        //   * AccPerfectDamage  -- added to a Perfect Shot's multiplier;
        //   * AccEyeBonusTicks  -- ticks on the Hawk's Eye;
        //   * AccPreyBonus      -- added to the prey's share of every arrow;
        //   * AccPreyFocusMult  -- an arrow that strikes the prey fills this much more;
        //   * AccEyeRestCut     -- ticks off the key's rest after the Hawk's Eye;
        //   * AccEyeKeep        -- Concentration the Hawk's Eye leaves behind when it closes.
        // (The last three are the armour ladder's, 2026-10-02: Stalker the prey, Hawkeye Garb the
        // rhythm, Sunhawk the eye.)
        public float AccFocusRegenMult = 1f;
        public float AccPerfectDamage;
        public float AccFocusLossMult = 1f;
        public int AccEyeBonusTicks;
        public float AccPreyBonus;
        public float AccPreyFocusMult = 1f;
        public int AccEyeRestCut;
        public float AccEyeKeep;

        public override void ResetEffects()
        {
            AccFocusRegenMult = 1f;
            AccPerfectDamage = 0f;
            AccFocusLossMult = 1f;
            AccEyeBonusTicks = 0;
            AccPreyBonus = 0f;
            AccPreyFocusMult = 1f;
            AccEyeRestCut = 0;
            AccEyeKeep = 0f;
        }

        public override void PostUpdateEquips()
        {
            if (!IsActiveArcher())
            {
                return;
            }

            ApplyBranch();

            // The Hawk's Eye shows on the body: a golden outline, and the light.
            if (Eye)
            {
                Player.armorEffectDrawOutlines = true;
                Lighting.AddLight(Player.Center, ArcherHunt.EyeColor.ToVector3() * 0.5f);
            }
        }

        // The Bow branch's nodes that ride the equipment hooks (read before the next shot, the
        // next key press and the next hit; the hooks are reset every frame).
        private void ApplyBranch()
        {
            // Hunter's Mark: your arrows hit your prey 20% harder, not 10%.
            if (HasPassive("Hunter's Mark"))
            {
                AccPreyBonus += ArcherHunt.HuntersMarkPreyBonus;
            }

            // Steady Hands: a blow rattles the bar half as much.
            if (HasPassive("Steady Hands"))
            {
                AccFocusLossMult *= ArcherHunt.SteadyHandsLoss;
            }

            // Long Watch: the Hawk's Eye lasts a second longer.
            if (HasPassive("Long Watch"))
            {
                AccEyeBonusTicks += ArcherHunt.LongWatchTicks;
            }

            // Sky Sovereign: another +15% on every Perfect Shot, and on a Legendary.
            if (HasPassive("Sky Sovereign"))
            {
                AccPerfectDamage += ArcherHunt.SkySovereignPerfect;
            }
        }

        public override void PostUpdate()
        {
            // Cleared here (late), not in ResetEffects, which runs before the Soul re-activates.
            if (!IsActiveArcher() && !IsRangerLearning())
            {
                Focus = 0f;
                ShotIsPerfect = false;
                ShotIsLegendary = false;
                Prey = -1;
                EyeTimer = 0;
                return;
            }

            ticksSinceFire++;

            // The Legendary tag only belongs to the arrows spawned on the firing tick. The Perfect
            // one holds the whole Hawk's Eye: a drawn bow -- the Phantasm, whose held projectile
            // looses its arrows long after the use began -- shoots Perfect Shots inside the eye too
            // (until 2026-10-02 they were plain arrows past the first tick).
            if (ticksSinceFire > 1)
            {
                ShotIsPerfect = IsActiveArcher() && Eye;
                ShotIsLegendary = false;
            }

            if (markRest > 0)
            {
                markRest--;
            }

            if (EyeTimer > 0)
            {
                EyeAura();

                if (--EyeTimer <= 0)
                {
                    EndEye();
                }
            }

            // A prey that left without falling to your arrows (it despawned, someone else felled
            // it) lets go of the mark.
            if (Prey >= 0 && PreyNpc == null && Player.whoAmI == Main.myPlayer)
            {
                SetPrey(null);
            }

            // PATIENCE: hold your fire and the bar fills, faster standing still -- never while the
            // Hawk's Eye runs, and a promoted Archer cannot concentrate with a foe at their throat.
            // A bow still in motion is not holding fire: a bow slower than PatienceDelay used to fill
            // the bar between its own shots, and a drawn Phantasm all the while it was held.
            bool blocked = IsActiveArcher() && EnemyTooClose();
            bool drawing = Player.itemAnimation > 0 && IsBow(Player.HeldItem);

            if (!Eye && !drawing && ticksSinceFire > ArcherHunt.PatienceDelay && !blocked)
            {
                bool still = Player.velocity.Length() < 0.5f;
                float regen = still ? ArcherHunt.StillRegen : ArcherHunt.MovingRegen;

                // Eagle Eye: the promoted Archer's patience fills it half again as fast.
                if (IsActiveArcher() && HasPassive("Eagle Eye"))
                {
                    regen *= ArcherHunt.EagleEyeRegen;
                }

                AddFocus(regen * AccFocusRegenMult);
            }
        }

        private void AddFocus(float amount)
        {
            Focus = System.Math.Min(MaxFocus, Focus + amount);
        }

        // A foe within ~12 tiles -- the Archer wants distance. Critters and friends never count.
        private bool EnemyTooClose()
        {
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.friendly || npc.dontTakeDamage || npc.CountsAsACritter || npc.lifeMax <= 5)
                {
                    continue;
                }

                if (Vector2.Distance(Player.Center, npc.Center) < ArcherHunt.BlockRange)
                {
                    return true;
                }
            }

            return false;
        }

        // =================================================
        // THE KEY: mark the prey; at a full bar, open the Hawk's Eye
        // =================================================

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (!IsActiveArcher())
            {
                return;
            }

            if (EterniaKeybinds.SkillKey.JustPressed)
            {
                TryHunt();
            }
        }

        private void TryHunt()
        {
            var skill = Player.GetModPlayer<SkillPlayer>();
            NPC aimed = FindPrey();

            // The Hawk's Eye: a full bar and the key ready. It marks the foe at your cursor first
            // (or keeps the prey you have).
            if (FocusFull && !Eye && skill.CanUseSkill())
            {
                if (aimed != null && aimed.whoAmI != Prey)
                {
                    SetPrey(aimed);
                }

                OpenEye();
                return;
            }

            // Otherwise the key marks -- inside the Hawk's Eye too, to turn it on another foe.
            if (markRest > 0)
            {
                return;
            }

            if (aimed == null)
            {
                Announce("NO PREY", new Color(170, 170, 175));
                SoundEngine.PlaySound(SoundID.MenuTick, Player.position);
                return;
            }

            SetPrey(aimed);

            // A full bar resting: say how long.
            if (FocusFull && !Eye && !skill.CanUseSkill())
            {
                Announce($"HAWK'S EYE {skill.SkillCooldown / 60f:0.0} s", new Color(170, 170, 175));
            }
        }

        // The foe nearest your cursor within reach of it; or, with none there, the nearest to you.
        private NPC FindPrey()
        {
            NPC best = null;
            float bestDistance = ArcherHunt.MarkPickRadius;

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy() || Vector2.Distance(Player.Center, npc.Center) > ArcherHunt.MarkRange)
                {
                    continue;
                }

                float d = Vector2.Distance(Main.MouseWorld, npc.Center);

                if (d < bestDistance)
                {
                    bestDistance = d;
                    best = npc;
                }
            }

            if (best != null)
            {
                return best;
            }

            bestDistance = ArcherHunt.MarkRange;

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy())
                {
                    continue;
                }

                float d = Vector2.Distance(Player.Center, npc.Center);

                if (d < bestDistance)
                {
                    bestDistance = d;
                    best = npc;
                }
            }

            return best;
        }

        // The owner marks (or lets go, with null) and tells the other clients.
        private void SetPrey(NPC npc)
        {
            Prey = npc?.whoAmI ?? -1;
            preyType = npc?.type ?? 0;

            if (npc != null)
            {
                markRest = ArcherHunt.MarkRest;
                CombatText.NewText(npc.Hitbox, ArcherHunt.HuntColor, "MARKED");
                SoundEngine.PlaySound(SoundID.Item25 with { Volume = 0.45f, Pitch = 0.4f }, npc.Center);
            }

            if (Player.whoAmI == Main.myPlayer && Main.netMode == NetmodeID.MultiplayerClient)
            {
                SendHunt(Mod, Player.whoAmI, HuntMark, Prey, ignoreClient: -1);
            }
        }

        // The prey fell to your arrows: the mark jumps to the nearest foe around it (Tireless
        // Pursuit: farther, and the jump fills the bar).
        private void Jump(NPC from)
        {
            bool pursuit = HasPassive("Tireless Pursuit");
            NPC next = null;
            float best = pursuit ? ArcherHunt.PursuitJumpRange : ArcherHunt.JumpRange;

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy() || npc.whoAmI == from.whoAmI)
                {
                    continue;
                }

                float d = Vector2.Distance(from.Center, npc.Center);

                if (d < best)
                {
                    best = d;
                    next = npc;
                }
            }

            SetPrey(next);

            if (next != null)
            {
                ParticleBursts.Sparks(from.Center, ArcherHunt.HuntColor, 8, 6f, 16);

                if (pursuit && !Eye)
                {
                    AddFocus(ArcherHunt.PursuitFocus * AccFocusRegenMult);
                }
            }
        }

        // The Hawk's Eye opens: its seconds, the bar spent, the key resting until a while after.
        private void OpenEye()
        {
            int ticks = ArcherHunt.EyeTicksFor(AccEyeBonusTicks);

            // Unblinking: the key rests seven seconds after the eye, not ten; the gear takes more
            // off (never under a second).
            int rest = HasPassive("Unblinking") ? ArcherHunt.UnblinkingRest : ArcherHunt.EyeRest;
            rest = System.Math.Max(ArcherHunt.MinEyeRest, rest - AccEyeRestCut);

            Focus = 0f;
            perfectShotCount = 0;
            eyeLengthened = 0;
            Player.GetModPlayer<SkillPlayer>().SetCooldown(ticks + rest);
            BeginEye(ticks);
            SkillRite.Perform(Player, RiteKind.HawkEye);

            if (Player.whoAmI == Main.myPlayer && Main.netMode == NetmodeID.MultiplayerClient)
            {
                SendHunt(Mod, Player.whoAmI, HuntEye, ticks, ignoreClient: -1);
            }
        }

        private void BeginEye(int ticks)
        {
            EyeTimer = ticks;
            EyeTicksTotal = ticks;

            SoundEngine.PlaySound(SoundID.Item4 with { Volume = 0.7f, Pitch = -0.2f }, Player.Center);
            ParticleBursts.Flash(Player.Center, ArcherHunt.EyeColor, 1, 4, 16);
            ParticleBursts.Ring(Player.Center, ArcherHunt.EyeColor, 12f, 120f, 24, 2);
            Announce("HAWK'S EYE", ArcherHunt.EyeColor);
        }

        // LEGEND OF THE HUNT: a prey felled inside the Hawk's Eye keeps it open a second longer --
        // three at most an eye -- and the key's rest waits for it.
        private void LengthenEye()
        {
            int add = System.Math.Min(ArcherHunt.LegendFallTicks, ArcherHunt.LegendMaxTicks - eyeLengthened);

            if (add <= 0)
            {
                return;
            }

            eyeLengthened += add;
            EyeTimer += add;
            EyeTicksTotal += add;

            var skill = Player.GetModPlayer<SkillPlayer>();
            skill.SetCooldown(skill.SkillCooldown + add);

            CombatText.NewText(Player.Hitbox, ArcherHunt.EyeColor, $"+{add / 60f:0.#} s");

            if (Player.whoAmI == Main.myPlayer && Main.netMode == NetmodeID.MultiplayerClient)
            {
                SendHunt(Mod, Player.whoAmI, HuntEyeLonger, add, ignoreClient: -1);
            }
        }

        private void EndEye()
        {
            EyeTimer = 0;

            // Sunhawk: the eye leaves some Concentration behind, so the next one comes sooner.
            AddFocus(AccEyeKeep);

            if (Player.whoAmI == Main.myPlayer)
            {
                CombatText.NewText(Player.Hitbox, ArcherHunt.EyeColor * 0.8f, "THE EYE CLOSES");
            }
        }

        // The Hawk's Eye pours gold off you, on every client.
        private void EyeAura()
        {
            if (Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.GoldFlame);
                d.noGravity = true;
                d.velocity = new Vector2(Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-2f, -0.5f));
                d.scale = 1.2f;
            }
        }

        // =================================================
        // THE SHOT
        // =================================================

        public override bool CanUseItem(Item item)
        {
            if ((!IsActiveArcher() && !IsRangerLearning()) || !IsBow(item))
            {
                return true;
            }

            ticksSinceFire = 0;

            // Inside the Hawk's Eye every arrow is a Perfect Shot -- decided up front so the
            // damage and crit hooks (which run before the arrow spawns) empower this exact shot.
            ShotIsPerfect = IsActiveArcher() && Eye;
            ShotIsLegendary = false;

            if (ShotIsPerfect)
            {
                perfectShotCount++;

                // The keystone: every eighth Perfect Shot is a Legendary Shot.
                if (HasKeystone(PassiveRegistry_KeystoneBow) && perfectShotCount % ArcherHunt.LegendaryEvery == 0)
                {
                    ShotIsLegendary = true;
                    CombatText.NewText(Player.Hitbox, Color.Orange, "LEGENDARY SHOT!");
                }
            }

            return true;
        }

        public override void ModifyWeaponDamage(Item item, ref StatModifier damage)
        {
            if ((!IsActiveArcher() && !IsRangerLearning()) || !IsBow(item))
            {
                return;
            }

            // The bar's own bonus (a base Ranger's and a promoted Archer's).
            damage += BarBonus();

            if (ShotIsLegendary)
            {
                damage *= ArcherHunt.LegendaryDamage + AccPerfectDamage;
            }
            else if (ShotIsPerfect)
            {
                // Storm of Arrows: Perfect Shots hit harder.
                damage *= (HasPassive("Storm of Arrows") ? ArcherHunt.StormPerfectDamage : ArcherHunt.PerfectDamage) + AccPerfectDamage;
            }
        }

        public override void ModifyWeaponCrit(Item item, ref float crit)
        {
            if ((!IsActiveArcher() && !IsRangerLearning()) || !IsBow(item))
            {
                return;
            }

            if (Focus >= ArcherHunt.HighBar)
            {
                crit += ArcherHunt.HighCrit * FullDraw();
            }

            if (ShotIsLegendary)
            {
                crit += ArcherHunt.LegendaryCrit;
            }
            else if (ShotIsPerfect)
            {
                crit += ArcherHunt.PerfectCrit;
            }
        }

        public override void ModifyShootStats(
            Item item,
            ref Vector2 position,
            ref Vector2 velocity,
            ref int type,
            ref int damage,
            ref float knockback)
        {
            if ((!IsActiveArcher() && !IsRangerLearning()) || !IsBow(item))
            {
                return;
            }

            velocity *= 1f + BarBonus();

            // Bow Precision: the promoted Archer's arrows fly faster.
            if (IsActiveArcher() && HasPassive("Bow Precision"))
            {
                velocity *= ArcherHunt.BowPrecisionVelocity;
            }

            if (ShotIsLegendary)
            {
                velocity *= ArcherHunt.LegendaryVelocity;
                knockback += 6f;
            }
            else if (ShotIsPerfect)
            {
                velocity *= ArcherHunt.PerfectVelocity;
                knockback += 4f;
            }

            // A base Ranger learning it spends the bar shot by shot; the promoted Archer spends it
            // only on the Hawk's Eye.
            if (!IsActiveArcher())
            {
                Focus = System.Math.Max(0f, Focus - ArcherHunt.LearningShotCost);
            }
        }

        // Flurry: after the Hawk's Eye closes, the promoted Archer's bows shoot faster until the key
        // is ready again. (Inside the eye, on top of every Perfect Shot, it took the hunt to +146% at
        // the Moon Lord fight -- the balance pass, 2026-10-02.)
        public override float UseSpeedMultiplier(Item item)
        {
            return IsActiveArcher() && !Eye && !Player.GetModPlayer<SkillPlayer>().CanUseSkill() && IsBow(item) && HasPassive("Flurry")
                ? ArcherHunt.FlurrySpeed
                : 1f;
        }

        public override void OnHitNPCWithProj(
            Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!IsActiveArcher() || !IsBow(Player.HeldItem))
            {
                return;
            }

            // THE HUNT: every arrow that strikes the prey fills the bar (Tracker: more) -- not
            // while the Hawk's Eye runs (it spent it).
            if (target.whoAmI == Prey && !Eye)
            {
                AddFocus((HasPassive("Tracker") ? ArcherHunt.TrackerPreyFocus : ArcherHunt.PreyFocus) * AccFocusRegenMult * AccPreyFocusMult);
            }

            if (target.life <= 0)
            {
                // Hunter Instinct: a foe your arrows fell fills the bar.
                if (HasPassive("Hunter Instinct") && !Eye)
                {
                    AddFocus(ArcherHunt.HunterInstinctFocus);
                }

                // The prey fell: the keystone keeps the Hawk's Eye open longer, and the mark jumps.
                if (target.whoAmI == Prey)
                {
                    if (Eye && HasKeystone(PassiveRegistry_KeystoneBow))
                    {
                        LengthenEye();
                    }

                    Jump(target);
                }
            }
        }

        public override void OnHurt(Player.HurtInfo info)
        {
            if (!IsActiveArcher() && !IsRangerLearning())
            {
                return;
            }

            // A blow rattles it (Steady Nerve and the tiers soften it).
            Focus = System.Math.Max(0f, Focus - ArcherHunt.HurtLoss * AccFocusLossMult);
        }

        // Death empties the bar, closes the eye and lets go of the prey.
        public override void Kill(double damage, int hitDirection, bool pvp, Terraria.DataStructures.PlayerDeathReason damageSource)
        {
            Focus = 0f;
            EyeTimer = 0;
            Prey = -1;
        }

        // 31-60 -> +5%, 61-100 -> +10% (damage and arrow speed); Full Draw doubles it.
        private float BarBonus()
        {
            if (Focus >= ArcherHunt.HighBar)
            {
                return ArcherHunt.HighBonus * FullDraw();
            }

            return Focus >= ArcherHunt.MidBar ? ArcherHunt.MidBonus * FullDraw() : 0f;
        }

        // Full Draw: the promoted Archer's bar gives twice its bonus.
        private float FullDraw()
        {
            return IsActiveArcher() && HasPassive("Full Draw") ? ArcherHunt.FullDrawMult : 1f;
        }

        private static bool IsBow(Item item) => item.useAmmo == AmmoID.Arrow;

        // The Bow branch's keystone, by its registry name.
        private static string PassiveRegistry_KeystoneBow => Eternia.Content.Passives.PassiveRegistry.KeystoneName("Bow");

        // A Bow node owned on the active Soul (ArcherGlobalProjectile asks too).
        public bool HasPassive(string node)
        {
            var soul = Player.GetModPlayer<EterniaPlayer>();
            var stats = Player.GetModPlayer<EterniaStatsPlayer>();

            return stats.HasActivePassive(soul.ActiveSoul, node);
        }

        private bool HasKeystone(string keystone)
        {
            return HasPassive(keystone);
        }

        // Base Ranger, pre-promotion: learns the mechanic with the bar's bonus only.
        public bool IsRangerLearning()
        {
            var soul = Player.GetModPlayer<EterniaPlayer>();

            return soul.HasClassSoulNow &&
                soul.EffectiveSoul == SoulId.Ranger &&
                Player.GetModPlayer<SubclassPlayer>().CurrentSubclass == "Ranger";
        }

        public bool IsActiveArcher()
        {
            var soul = Player.GetModPlayer<EterniaPlayer>();

            return soul.HasClassSoulNow &&
                soul.EffectiveSoul == SoulId.Ranger &&
                Player.GetModPlayer<SubclassPlayer>().CurrentSubclass == "Archer";
        }

        private void Announce(string text, Color color)
        {
            CombatText.NewText(Player.Hitbox, color, text, true);
        }

        // --- Multiplayer: the hunt on every screen ------------------------------------------------
        // The owner marks and opens the eye and tells the server, which relays: every other copy
        // knows the prey (its reticle) and wears the Hawk's Eye (the ceremony and the aura). The
        // arrows carry their Perfect Shot themselves (ArcherGlobalProjectile), and the hits are the
        // owner's.
        public const byte HuntMark = 0;
        public const byte HuntEye = 1;
        public const byte HuntEyeLonger = 2;

        public static void SendHunt(Mod mod, int who, byte kind, int value, int ignoreClient)
        {
            ModPacket packet = mod.GetPacket();
            packet.Write((byte)EterniaMessageType.ArcherHunt);
            packet.Write((byte)who);
            packet.Write(kind);
            packet.Write(value);
            packet.Send(-1, ignoreClient);
        }

        public void ReceiveHunt(byte kind, int value)
        {
            if (Player.whoAmI == Main.myPlayer)
            {
                return;
            }

            if (kind == HuntMark)
            {
                Prey = value >= 0 && value < Main.maxNPCs ? value : -1;
                preyType = Prey >= 0 ? Main.npc[Prey].type : 0;
            }
            else if (kind == HuntEye && value > 0)
            {
                BeginEye(value);
            }
            else if (kind == HuntEyeLonger && Eye && value > 0)
            {
                EyeTimer += value;
                EyeTicksTotal += value;
            }
        }
    }
}
