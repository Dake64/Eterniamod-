using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Progression;
using Eternia.Content.UI;

namespace Eternia.Content.Players
{
    // The Escudero's BASTION: at FULL Guard, with the shield up, the skill key PLANTS the
    // shield. Planted, you do not move and nothing moves you, the aura reaches twice as far
    // and pulses twice as fast, you take a fifth less, and everything that hits you is
    // COUNTED. The stance ends when its time runs out, when you lower the shield, or when you
    // press the key again -- and it ends with the RETALIATION: the count returned, doubled,
    // to everything within the reflect's reach and a half, with your defense as the floor.
    // Plantera teaches the burst to stun; the Moon Lord, to heal you a tenth of it. Numbers
    // and words live in GuardianBastion.
    //
    // Why a stance and a burst (owner, 2026-09-17, "si hazlo" to the review): the Guardian's
    // whole identity is "your defense is your damage", and until now its damage was only the
    // aura's pulses -- the reflect that answered every blow was invisible and automatic. The
    // Bastion puts the reflect in the player's hands: choose WHEN to stand and take it, and
    // the wall pays it all back at once. It is not the Peleador's ladder of gates nor the
    // Swordsman's harvest of wounds: it is a stance you choose to leave.
    //
    // A failed press SAYS why (a silent key reads as "the key is broken"): on cooldown, no
    // shield up, Guard not full.
    public class GuardianSkillPlayer : ModPlayer
    {
        // --- The stance ---------------------------------------------------------------------
        //   BastionTicksLeft  how long it still holds; BastionDuration what it was set to;
        //   Absorbed          every point of damage that reached you while planted.
        public int BastionTicksLeft;
        public int BastionDuration;
        public int Absorbed;

        public bool Planted => BastionTicksLeft > 0;

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            var guardian = Player.GetModPlayer<GuardianPlayer>();

            if (!guardian.IsActiveGuardian())
            {
                return;
            }

            if (!EterniaKeybinds.SkillKey.JustPressed)
            {
                return;
            }

            // Planted: the key again is the release -- the burst comes early, with what was
            // counted so far.
            if (Planted)
            {
                Retaliate("RELEASED");
                return;
            }

            var skill = Player.GetModPlayer<SkillPlayer>();

            // --- Failed presses: big text + a distinct sound, so you always learn WHY ---

            if (!skill.CanUseSkill())
            {
                Announce("ON COOLDOWN", new Color(170, 170, 175));
                SoundEngine.PlaySound(SoundID.MenuTick, Player.position);
                return;
            }

            // The Bastion is a shield planted: nothing to plant with the shield down.
            if (!guardian.AuraUp || Player.HeldItem?.ModItem is not IShieldWeapon)
            {
                Announce("RAISE A SHIELD", new Color(255, 170, 60));
                SoundEngine.PlaySound(SoundID.MenuClose, Player.position);
                return;
            }

            if (!guardian.GuardFull)
            {
                Announce($"GUARD {guardian.Guard}/{GuardianBastion.GuardMax}", GuardianBastion.GuardColor);
                SoundEngine.PlaySound(SoundID.MenuClose, Player.position);
                return;
            }

            Plant();
        }

        // THE PLANTING: Guard is spent, the stance begins. The world side is here -- the thud,
        // the ring of iron dust thrown outward, the ground struck; the screen side (the wash,
        // the camera punch, the word over the player) is GuardianBastionUI.
        private void Plant()
        {
            var guardian = Player.GetModPlayer<GuardianPlayer>();

            guardian.Guard = 0;
            Absorbed = 0;

            BastionDuration = (int)(GuardianBastion.BastionTicks * guardian.AccBastionDurationMult);

            // Held Ground (deep Defense node): the stance holds a second longer.
            if (guardian.HasDefensePassive("Held Ground"))
            {
                BastionDuration += 60;
            }

            BastionTicksLeft = BastionDuration;

            // Planted feet: whatever you were doing sideways stops here.
            Player.velocity.X = 0f;

            // Tremor (deep Defense node): the planting itself is a blow -- everything in the
            // reflect's reach takes three times your defense and is thrown back.
            if (guardian.HasDefensePassive("Tremor") && Player.whoAmI == Main.myPlayer)
            {
                Burst(
                    System.Math.Max(1, (int)(Player.statDefense * GuardianBastion.TremorDefenseToDamage * guardian.AuraDamageMultiplier())),
                    GuardianPlayer.ReflectRadius,
                    GuardianBastion.TremorKnockback,
                    false,
                    out _,
                    out _);
            }

            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Volume = 0.9f, Pitch = -0.3f }, Player.position);
            SoundEngine.PlaySound(SoundID.DD2_DefenseTowerSpawn with { Volume = 0.7f, Pitch = -0.2f }, Player.position);

            Color color = GuardianBastion.BastionColor;

            for (int i = 0; i < 36; i++)
            {
                Vector2 direction = (MathHelper.TwoPi * i / 36f).ToRotationVector2();

                Dust d = Dust.NewDustPerfect(
                    Player.Center + direction * 12f,
                    DustID.Iron,
                    direction * 6f,
                    0,
                    color,
                    1.6f);

                d.noGravity = true;
            }

            // The ground struck: a spray of stone off the feet.
            for (int i = 0; i < 14; i++)
            {
                Dust d = Dust.NewDustDirect(Player.BottomLeft - new Vector2(4f, 6f), Player.width + 8, 6, DustID.Stone);
                d.velocity = new Vector2(Main.rand.NextFloat(-3f, 3f), Main.rand.NextFloat(-4f, -1f));
                d.scale = 1.3f;
            }

            Announce("BASTION", color);

            if (Player.whoAmI == Main.myPlayer)
            {
                GuardianBastionUI.FirePlant(Player.Center);
            }
        }

        // A blow counted while planted, at its full weight (before your defense took its share).
        public void Absorb(int sourceDamage)
        {
            if (!Planted || sourceDamage <= 0)
            {
                return;
            }

            // Anvil (deep Defense node): every blow counted weighs half again.
            if (Player.GetModPlayer<GuardianPlayer>().HasDefensePassive("Anvil"))
            {
                sourceDamage = (int)(sourceDamage * 1.5f);
            }

            Absorbed += sourceDamage;
        }

        // The stance's body: planted feet, nothing moves you, a fifth less taken, and the
        // shield itself doubles (through GuardianPlayer's aura multipliers). Set here, before
        // the frame's movement and item use.
        public override void PostUpdateEquips()
        {
            if (!Planted)
            {
                return;
            }

            Player.noKnockback = true;
            Player.endurance += GuardianBastion.BastionEndurance;

            // Iron Resolve (deep Defense node): planted, a further tenth less taken.
            if (Player.GetModPlayer<GuardianPlayer>().HasDefensePassive("Iron Resolve"))
            {
                Player.endurance += 0.10f;
            }

            // No run: the feet are in the ground.
            Player.maxRunSpeed = 0f;
            Player.accRunSpeed = 0f;
            Player.runAcceleration = 0f;

            // The body shows the stance: the pulsing outline vanilla gives a shield set.
            Player.armorEffectDrawShadow = true;
            Player.armorEffectDrawOutlines = true;
        }

        // Planted, the controls that would carry you off are swallowed before movement runs.
        public override void PreUpdateMovement()
        {
            if (!Planted)
            {
                return;
            }

            Player.velocity.X = 0f;
            Player.controlLeft = false;
            Player.controlRight = false;
            Player.controlJump = false;
            Player.controlMount = false;
        }

        public override void PostUpdate()
        {
            UpdateAftershock();

            if (!Planted)
            {
                return;
            }

            var guardian = Player.GetModPlayer<GuardianPlayer>();

            // Only the promoted Escudero holds a Bastion; lose the Soul and it simply ends.
            if (!guardian.IsActiveGuardian())
            {
                BastionTicksLeft = 0;
                Absorbed = 0;
                return;
            }

            // The shield lowered: the stance ends and the burst comes with what was counted.
            if (!guardian.AuraUp)
            {
                Retaliate("SHIELD DOWN");
                return;
            }

            BastionTicksLeft--;

            // Light off the planted shield, gold, steady.
            Lighting.AddLight(Player.Center, GuardianBastion.BastionColor.ToVector3() * 0.6f);

            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.GoldFlame);
                d.noGravity = true;
                d.velocity = new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), Main.rand.NextFloat(-2f, -0.5f));
                d.scale = 1.1f;
            }

            if (BastionTicksLeft == 0)
            {
                Retaliate("BASTION FALLS");
            }
        }

        // THE RETALIATION: the count returned. Everything within the reflect's reach and a half
        // takes twice what was absorbed (three times with the keystone) plus three per point of
        // defense, times every aura multiplier; Deepened it stuns, Perfected a tenth of it heals
        // you. Then the rest.
        private void Retaliate(string reason)
        {
            var guardian = Player.GetModPlayer<GuardianPlayer>();
            int tier = MechanicTier.Current();

            int absorbed = Absorbed;
            BastionTicksLeft = 0;
            Absorbed = 0;

            Player.GetModPlayer<SkillPlayer>().SetCooldown(GuardianBastion.Cooldown);

            // Doubled; tripled with Immovable Object (the Defense keystone); one time more with
            // the Eternal Aegis (GuardianPlayer.ReturnMult, which the readout reads too).
            float returnMult = guardian.ReturnMult();

            // Unyielding (deep Defense node): the burst hits a fifth harder, on top of the hook.
            float damageMult =
                guardian.AccRetaliationMult * (guardian.HasDefensePassive("Unyielding") ? 1.2f : 1f);

            int damage =
                (int)(GuardianBastion.RetaliationDamage(absorbed, Player.statDefense, guardian.AuraDamageMultiplier(), returnMult)
                      * damageMult);

            // Counterweight (deep Defense node): a quarter further, twice the throw.
            bool counterweight = guardian.HasDefensePassive("Counterweight");

            float radius =
                GuardianPlayer.ReflectRadius * GuardianBastion.RetaliationRadiusMult * guardian.AccRetaliationRadiusMult
                * (counterweight ? 1.25f : 1f);

            float knockback = GuardianBastion.RetaliationKnockback * (counterweight ? 2f : 1f);

            SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode with { Volume = 0.9f, Pitch = -0.2f }, Player.position);
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f, Pitch = -0.4f }, Player.position);

            Shockwave(radius, 48);

            int struck = 0;
            int dealt = 0;

            // Only the owner strikes (the strikes are synced; two clients would strike twice).
            if (Player.whoAmI == Main.myPlayer)
            {
                Burst(damage, radius, knockback, tier >= MechanicTier.Deepened, out struck, out dealt);

                // PERFECTED (Moon Lord): a tenth of what it returned heals you, a quarter of
                // your life at most.
                if (tier >= MechanicTier.Perfected && dealt > 0)
                {
                    int heal = System.Math.Min(
                        (int)(dealt * GuardianBastion.HealFraction),
                        (int)(Player.statLifeMax2 * GuardianBastion.HealCapOfMaxLife));

                    heal = System.Math.Min(heal, Player.statLifeMax2 - Player.statLife);

                    if (heal > 0)
                    {
                        Player.statLife += heal;
                        Player.HealEffect(heal);
                    }
                }

                // Aftershock (deep Defense node): a second burst, half as strong, a second later.
                if (guardian.HasDefensePassive("Aftershock"))
                {
                    aftershockTicks = GuardianBastion.AftershockDelay;
                    aftershockDamage = System.Math.Max(1, (int)(damage * GuardianBastion.AftershockFraction));
                    aftershockRadius = radius;
                    aftershockKnockback = knockback;
                }

                GuardianBastionUI.FireRetaliation(damage, struck, Player.Center);

                // YOUR FIGHT (the card under the damage meter): what was absorbed, what came back.
                Player.GetModPlayer<FightReportPlayer>().RecordRetaliation(absorbed, dealt);
            }

            Announce($"RETALIATION - {damage}!", GuardianBastion.BastionColor);

            if (reason != "BASTION FALLS")
            {
                Announce(reason, EterniaUI.MutedText);
            }
        }

        // --- The aftershock: scheduled by Retaliate, fired a second later --------------------
        private int aftershockTicks;
        private int aftershockDamage;
        private float aftershockRadius;
        private float aftershockKnockback;

        private void UpdateAftershock()
        {
            if (aftershockTicks <= 0)
            {
                return;
            }

            aftershockTicks--;

            if (aftershockTicks > 0)
            {
                return;
            }

            if (Player.whoAmI != Main.myPlayer || !Player.GetModPlayer<GuardianPlayer>().IsActiveGuardian())
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode with { Volume = 0.6f, Pitch = 0.1f }, Player.position);
            Shockwave(aftershockRadius, 24);

            Burst(aftershockDamage, aftershockRadius, aftershockKnockback, MechanicTier.Current() >= MechanicTier.Deepened, out int struck, out int dealt);

            // The aftershock is the Retaliation's echo: its damage counts as returned too.
            Player.GetModPlayer<FightReportPlayer>().RecordReturned(dealt);

            Announce($"AFTERSHOCK - {aftershockDamage}!", GuardianBastion.BastionColor);
            GuardianBastionUI.FireRetaliation(aftershockDamage, struck, Player.Center);
        }

        // The shockwave: a ring thrown out to the burst's edge, and sparks off the body.
        private void Shockwave(float radius, int count)
        {
            Color color = GuardianBastion.BastionColor;

            for (int i = 0; i < count; i++)
            {
                Vector2 direction = (MathHelper.TwoPi * i / count).ToRotationVector2();

                Dust d = Dust.NewDustPerfect(Player.Center + direction * 16f, DustID.GoldFlame, direction * (radius / 18f), 0, color, 1.8f);
                d.noGravity = true;
            }

            for (int i = 0; i < count / 2; i++)
            {
                Dust d = Dust.NewDustPerfect(Player.Center, DustID.Iron, Main.rand.NextVector2Circular(7f, 7f), 0, color, 1.5f);
                d.noGravity = true;
            }
        }

        // One burst on everything within `radius`: the Retaliation, its aftershock, the Tremor.
        // Owner's client only (the caller checks); `stuns` is the Deepened lesson -- a boss for a
        // third of it.
        private void Burst(int damage, float radius, float knockback, bool stuns, out int struck, out int dealt)
        {
            struck = 0;
            dealt = 0;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly || npc.dontTakeDamage || npc.immortal || npc.life <= 0)
                {
                    continue;
                }

                if (Vector2.Distance(Player.Center, npc.Center) > radius + npc.width * 0.5f)
                {
                    continue;
                }

                int hitDir = System.Math.Sign(npc.Center.X - Player.Center.X);

                if (hitDir == 0)
                {
                    hitDir = Player.direction;
                }

                int before = npc.life;

                npc.SimpleStrikeNPC(
                    damage,
                    hitDir,
                    false,
                    knockback,
                    ModContent.GetInstance<DamageClasses.ShieldDamage>(),
                    true,
                    0f,
                    false);

                struck++;
                dealt += System.Math.Max(0, before - System.Math.Max(0, npc.life));

                // DEEPENED (Plantera): what the burst hits is stunned -- a boss for a third.
                if (stuns)
                {
                    npc.GetGlobalNPC<Eternia.Content.NPCs.StunnedNPC>().stunTimer =
                        npc.boss ? GuardianBastion.BossStunTicks : GuardianBastion.StunTicks;
                }

                for (int d = 0; d < 12; d++)
                {
                    Dust.NewDust(npc.position, npc.width, npc.height, DustID.GoldFlame);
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
