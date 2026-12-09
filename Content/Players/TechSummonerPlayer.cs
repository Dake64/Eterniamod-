using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Souls;
using Eternia.Content.Tech;

namespace Eternia.Content.Players
{
    // Tech Summoner signature (D-054, docs/tech-summoner-assemble.md): SCRAP and ASSEMBLE.
    //
    // Your drones' shots knock SCRAP off what they hit; walk over it and it fills the bar
    // (ScrapSystem, on your own client). Full, the Class Skill key ASSEMBLES: your drones fly to you
    // and stick to your body -- a suit, the one of the drone you have most of out. While it holds,
    // its PLATES take the blows before you (thicker with every drone stuck to you) and your click
    // fires its weapon at the cursor (SuitWeapon: each suit fires its own way, with the whole
    // fleet's power); what you held waits. Each suit's armour has a gift of its own: the Scout's is
    // light and quick, the Repeater's still gathers scrap, the Tesla's shocks and the Plasma's burns
    // whoever strikes you, the Rail's is heavy, the Missile's bursts and throws back all around you,
    // the Omega's thick and quick. From Plantera your second kind of drone rides the suit as a turret
    // that fires on its own; from the Moon Lord every kind does, each with its armour's gift (the
    // tiers, AssembleRules). It ends when its time runs out, when the
    // plates break (the drones fall, sparking, and reboot) or on the key again. Then the key rests.
    //
    // Until 2026-12-09 the bar was a POWER CORE that charged by itself and, full, gave damage and
    // defense for doing nothing; the key was the OVERDRIVE PROTOCOL, five seconds of +25% summon
    // damage and +15 defense -- "a while of more damage", and the Advanced Summoner's Ascension
    // already makes summons hit harder. The idea of the suit is the owner's.
    //
    // The bar, the suit's clock and the plates live on their owner's client; the drones carry the
    // suit to every other client (DroneMinion's ExtraAI), and the weapon's shots are projectiles.
    public class TechSummonerPlayer : ModPlayer
    {
        public float Scrap;

        public const float MaxScrap = AssembleRules.MaxScrap;

        // Ticks left of the suit (0 = none) and how long it was, for the bar.
        public int SuitTimer;
        public int SuitDuration;

        // The plates left and what they started at.
        public int Plates;
        public int MaxPlates;

        // The suit you wear: the kind of drone you had most of out.
        public SuitKind Suit;

        // The suit's weapon (SuitWeapon): ticks to the next shot, the Repeater's spin, the Rail's
        // charge, the Omega's burst, and the rest of the plates' answer to a blow.
        public int WeaponTimer;
        public int Spin;
        public int Charge;
        public int BurstLeft;
        public int BurstGap;
        public int RetortCooldown;

        // The tiers: the kinds riding the suit as turrets (a bit for each SuitKind), whether they bring
        // their armour's gift too (the Moon Lord), how many there are, and each turret's ticks to its
        // next shot (SuitWeapon).
        public int TurretMask;
        public bool TurretGiftsOn;
        public int TurretCount;
        public readonly int[] TurretTimer = new int[8];

        public bool HasTurret(SuitKind kind) => (TurretMask & (1 << (int)kind)) != 0;

        // A kind whose armour you wear: the suit's, and from the Moon Lord every turret's.
        public bool Wears(SuitKind kind) => kind == Suit || (TurretGiftsOn && HasTurret(kind));

        // The foe whose body is striking you this hit (ModifyHitByNPC), for the plates' answer.
        private int lastAttacker = -1;

        // Your click this tick, while suited: the docked drones fire at the cursor (DroneMinion).
        public bool SuitFiring;

        public bool Suited => SuitTimer > 0;

        // Scrap is picked up by an active Tech Summoner who is not wearing the suit -- or who wears
        // the Repeater's, which reloads on the move.
        public bool CanCollectScrap => IsActiveTechSummoner() && (!Suited || Wears(SuitKind.Repeater));

        // What the key rests once the suit comes off (set when it goes on).
        private int restTicks;

        // A hit the plates take whole: the dodge that follows spends them (ConsumableDodge).
        private bool platesTakeWhole;

        // A blow bigger than the plates is going through them: they break once it lands (OnHurt), not
        // if a free dodge (a Black Belt) still saves you from it.
        private bool platesGiveWay;

        // The plates broke during a hit: the suit comes off after it (not inside the hurt).
        private bool platesBroke;

        private int hintCooldown;

        // --- Gear hooks (reset every frame; the gear re-applies them) ----------------------------
        // Scrap: each piece fills more. Plates: thicker (+share). Suit: holds longer (ticks). Rest:
        // the key rests less (ticks, never under AssembleRules.MinRestTicks). Weapon: the suit's
        // weapon hits harder (+share).
        public float AccScrapGainMult = 1f;
        public float AccPlateBonus;
        public int AccSuitBonusTicks;
        public int AccRestCutTicks;
        public float AccSuitDamage;

        public override void ResetEffects()
        {
            AccScrapGainMult = 1f;
            AccPlateBonus = 0f;
            AccSuitBonusTicks = 0;
            AccRestCutTicks = 0;
            AccSuitDamage = 0f;
        }

        // What the suit's weapon is multiplied by: the gear and the world's tier, and two old nodes
        // until the branch is written (step 5): War Machine and Nanoswarm.
        public float SuitDamageMult =>
            1f + AccSuitDamage +
            (HasTech("War Machine") ? 0.20f : 0f) +
            (HasTech("Nanoswarm") ? 0.25f : 0f);

        // Each suit's armour moves you its own way: the Scout's light (faster, higher jumps), the Rail's
        // heavy (slower), the Omega's quick. Every armour you wear adds its own.
        public override void PostUpdateEquips()
        {
            if (!Suited)
            {
                return;
            }

            for (int k = (int)SuitKind.Scout; k <= (int)SuitKind.Omega; k++)
            {
                if (Wears((SuitKind)k))
                {
                    Player.moveSpeed += AssembleRules.MoveBonus((SuitKind)k);
                }
            }

            if (Wears(SuitKind.Scout))
            {
                Player.jumpSpeedBoost += AssembleRules.ScoutJumpBoost;
            }
        }

        // The plates' share from every armour you wear (never under a fifth of the base).
        private float WornPlateMult()
        {
            float bonus = AccPlateBonus;

            for (int k = (int)SuitKind.Scout; k <= (int)SuitKind.Omega; k++)
            {
                if (Wears((SuitKind)k))
                {
                    bonus += AssembleRules.PlateBonus((SuitKind)k);
                }
            }

            return Math.Max(0.2f, 1f + bonus);
        }

        public override void PostUpdate()
        {
            if (hintCooldown > 0)
            {
                hintCooldown--;
            }

            if (Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            // Cleared here (late), not in ResetEffects, which runs before the Soul re-activates.
            if (!IsActiveTechSummoner())
            {
                if (Suited)
                {
                    EndSuit(broken: false);
                }

                Scrap = 0f;
                return;
            }

            if (!Suited)
            {
                SuitFiring = false;
                return;
            }

            if (platesBroke)
            {
                platesBroke = false;
                EndSuit(broken: true);
                return;
            }

            SuitTimer--;

            // Your click fires the suit's weapon (the item in hand waits: CanUseItem).
            SuitFiring = Player.controlUseItem && !Player.mouseInterface;

            if (SuitFiring)
            {
                Player.ChangeDir(Main.MouseWorld.X >= Player.Center.X ? 1 : -1);
            }

            SuitWeapon.Update(Player, this);

            if (SuitTimer <= 0 || !AnyDocked())
            {
                EndSuit(broken: false);
                return;
            }

            if (Main.rand.NextBool(4))
            {
                Dust spark = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.Electric, 0f, 0f, 100, default, 0.7f);
                spark.noGravity = true;
            }
        }

        public override void UpdateDead()
        {
            if (Player.whoAmI == Main.myPlayer && Suited)
            {
                EndSuit(broken: false);
            }
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (!IsActiveTechSummoner() || !EterniaKeybinds.SkillKey.JustPressed)
            {
                return;
            }

            // The key again: the drones come off and fight on.
            if (Suited)
            {
                EndSuit(broken: false);
                return;
            }

            if (Scrap < MaxScrap)
            {
                return;
            }

            var skill = Player.GetModPlayer<SkillPlayer>();

            if (!skill.CanUseSkill())
            {
                return;
            }

            if (!Assemble(skill))
            {
                Hint("No drone is out: deploy one first");
            }
        }

        // Your drones stick to you. False (and nothing spent) when none is out.
        private bool Assemble(SkillPlayer skill)
        {
            List<DroneMinion> drones = DronesOut();

            if (drones.Count == 0)
            {
                return false;
            }

            int tier = MechanicTier.Current();

            // The suit is the drone you have most of; a tie goes to the more advanced. From Plantera the
            // next kinds ride it as turrets (the tier says how many). The suit's drones go on first, so
            // the arm (body slot 0) is one of them; the turrets' next, at the shoulders.
            List<SuitKind> kinds = RankKinds(drones);
            Suit = kinds[0];
            TurretMask = 0;
            TurretCount = Math.Min(AssembleRules.TurretKinds(tier), kinds.Count - 1);
            TurretGiftsOn = AssembleRules.TurretGifts(tier);

            for (int i = 1; i <= TurretCount; i++)
            {
                TurretMask |= 1 << (int)kinds[i];
            }

            Array.Clear(TurretTimer, 0, TurretTimer.Length);
            drones.Sort((a, b) => BodyOrder(a).CompareTo(BodyOrder(b)));

            // Overclocked Core (an old node, until step 5): the suit holds three seconds longer.
            int duration = AssembleRules.DurationTicks(tier) + (HasTech("Overclocked Core") ? 180 : 0) + AccSuitBonusTicks;
            restTicks = Math.Max(AssembleRules.MinRestTicks, AssembleRules.RestTicks(tier) - AccRestCutTicks);

            SuitTimer = duration;
            SuitDuration = duration;
            MaxPlates = AssembleRules.Plates(drones.Count, Player.statLifeMax2, WornPlateMult());
            Plates = MaxPlates;
            Scrap = 0f;
            platesBroke = false;
            platesTakeWhole = false;
            WeaponTimer = 0;
            Spin = 0;
            Charge = 0;
            BurstLeft = 0;
            RetortCooldown = 0;
            skill.SetCooldown(duration + restTicks);

            for (int i = 0; i < drones.Count; i++)
            {
                drones[i].BeginDock(duration, i);
            }

            string turrets = TurretCount > 0 ? $" +{TurretCount}" : "";
            CombatText.NewText(Player.Hitbox, AssembleRules.SuitColor(Suit), $"ASSEMBLE: {Suit.ToString().ToUpperInvariant()}{turrets}!", true);
            SoundEngine.PlaySound(SoundID.Item92, Player.Center);
            SoundEngine.PlaySound(SoundID.Item37 with { Pitch = -0.3f }, Player.Center);

            for (int i = 0; i < 26; i++)
            {
                Dust dust = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.Electric, 0f, 0f, 100, default, 1.1f);
                dust.velocity *= 2f;
                dust.noGravity = true;
            }

            return true;
        }

        // The suit comes off: on the clock, on the key, or broken -- then the drones fall and reboot.
        private void EndSuit(bool broken)
        {
            if (!Suited && !broken)
            {
                return;
            }

            SuitTimer = 0;
            Plates = 0;
            SuitFiring = false;
            BurstLeft = 0;
            Charge = 0;
            TurretMask = 0;
            TurretCount = 0;
            TurretGiftsOn = false;
            Player.GetModPlayer<SkillPlayer>().SetCooldown(restTicks);

            foreach (DroneMinion drone in DockedDrones())
            {
                drone.EndDock(broken ? AssembleRules.RebootTicks : 0);
            }

            if (broken)
            {
                CombatText.NewText(Player.Hitbox, new Color(255, 120, 60), "PLATES BROKEN!", true);
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.7f }, Player.Center);
            }
            else
            {
                SoundEngine.PlaySound(SoundID.Item37 with { Pitch = 0.3f, Volume = 0.7f }, Player.Center);
            }
        }

        // --- The plates ---------------------------------------------------------------------------

        // A blow the plates cannot take whole goes partly through them, and they break; a blow they
        // can take whole is dodged (ConsumableDodge), so you lose nothing (the game always takes at
        // least 1 from a hit that lands).
        public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
        {
            lastAttacker = npc.whoAmI;
        }

        public override void ModifyHitByProjectile(Projectile proj, ref Player.HurtModifiers modifiers)
        {
            lastAttacker = -1;
        }

        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            // A free dodge (a Black Belt) after the last hit left these set: start clean.
            platesTakeWhole = false;
            platesGiveWay = false;

            if (Player.whoAmI != Main.myPlayer || !Suited || Plates <= 0)
            {
                return;
            }

            modifiers.ModifyHurtInfo += ThroughThePlates;
        }

        private void ThroughThePlates(ref Player.HurtInfo info)
        {
            if (Plates >= info.Damage)
            {
                platesTakeWhole = true;
                return;
            }

            platesTakeWhole = false;
            platesGiveWay = true;
            info.Damage = Math.Max(1, info.Damage - Plates);
        }

        // The blow that went through the plates landed: they are gone. (And the Tesla's or the Plasma's
        // plates answer whoever struck.)
        public override void OnHurt(Player.HurtInfo info)
        {
            if (Player.whoAmI == Main.myPlayer && Suited)
            {
                SuitWeapon.Retort(Player, this, lastAttacker);
            }

            lastAttacker = -1;

            if (!platesGiveWay)
            {
                return;
            }

            platesGiveWay = false;
            Plates = 0;
            platesBroke = true;
        }

        public override bool ConsumableDodge(Player.HurtInfo info)
        {
            if (!platesTakeWhole)
            {
                return false;
            }

            platesTakeWhole = false;
            Plates -= info.Damage;

            SuitWeapon.Retort(Player, this, lastAttacker);
            lastAttacker = -1;

            Player.AddImmuneTime(info.CooldownCounter, Player.longInvince ? 80 : 40);

            if (info.CooldownCounter == ImmunityCooldownID.General)
            {
                Player.immune = true;
            }

            SoundEngine.PlaySound(SoundID.NPCHit4 with { Volume = 0.6f }, Player.Center);
            CombatText.NewText(Player.Hitbox, new Color(160, 200, 220), info.Damage.ToString());

            for (int i = 0; i < 6; i++)
            {
                Dust.NewDust(Player.position, Player.width, Player.height, DustID.Iron);
            }

            if (Plates <= 0)
            {
                platesBroke = true;
            }

            return true;
        }

        // What you held waits while you wear the suit: your click is the suit's weapon.
        public override bool CanUseItem(Item item)
        {
            if (Player.whoAmI != Main.myPlayer || !Suited)
            {
                return true;
            }

            return item.damage <= 0 && !(item.createTile > -1) && !(item.createWall > -1);
        }

        // --- Scrap --------------------------------------------------------------------------------

        // A drone's shot knocks scrap off what it hits (more when the foe dies). Not while suited:
        // the drones on you are your weapon, not your scavengers.
        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            bool scrapShot = proj.type == ModContent.ProjectileType<DroneLaser>() ||
                (proj.type == ModContent.ProjectileType<DroneMissile>() && proj.ai[0] == 0f) ||
                (Suited && Wears(SuitKind.Repeater) && proj.type == ModContent.ProjectileType<SuitBolt>());

            if (Player.whoAmI != Main.myPlayer || !CanCollectScrap || !scrapShot ||
                target.friendly || target.lifeMax <= 5 || target.SpawnedFromStatue || target.type == NPCID.TargetDummy)
            {
                return;
            }

            int pieces = target.life <= 0 ? AssembleRules.PiecesOnKill :
                Main.rand.NextFloat() < AssembleRules.PieceChance ? 1 : 0;

            if (pieces > 0)
            {
                ScrapSystem.Drop(target.Center, pieces);
            }
        }

        // A piece picked up (ScrapSystem). Tech Protocol (an old node, until step 5): half again as
        // much.
        public void CollectScrap()
        {
            float gain = AssembleRules.ScrapPerPiece * AccScrapGainMult * (HasTech("Tech Protocol") ? 1.5f : 1f) *
                (Suited && Wears(SuitKind.Repeater) ? AssembleRules.RepeaterScrapMult : 1f);
            bool wasFull = Scrap >= MaxScrap;

            Scrap = Math.Min(MaxScrap, Scrap + gain);

            if (!wasFull && Scrap >= MaxScrap)
            {
                SoundEngine.PlaySound(SoundID.MaxMana with { Pitch = -0.2f }, Player.Center);
            }
        }

        // --- The fleet ----------------------------------------------------------------------------

        private List<DroneMinion> DronesOut()
        {
            var drones = new List<DroneMinion>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];

                if (projectile.active && projectile.owner == Player.whoAmI &&
                    projectile.ModProjectile is DroneMinion drone && drone.RebootTicks <= 0)
                {
                    drones.Add(drone);
                }
            }

            return drones;
        }

        private List<DroneMinion> DockedDrones()
        {
            List<DroneMinion> drones = DronesOut();
            drones.RemoveAll(drone => drone.DockTicks <= 0);
            return drones;
        }

        // Every tick while suited: is any drone still on you? (No list: this runs 60 times a second.)
        private bool AnyDocked()
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];

                if (projectile.active && projectile.owner == Player.whoAmI &&
                    projectile.ModProjectile is DroneMinion drone && drone.DockTicks > 0 && drone.RebootTicks <= 0)
                {
                    return true;
                }
            }

            return false;
        }

        // The kinds of drone out, most first; a tie goes to the more advanced. Called once, on the key.
        private static List<SuitKind> RankKinds(List<DroneMinion> drones)
        {
            var counts = new Dictionary<SuitKind, int>();

            foreach (DroneMinion drone in drones)
            {
                counts[drone.Suit] = counts.TryGetValue(drone.Suit, out int n) ? n + 1 : 1;
            }

            var kinds = new List<SuitKind>(counts.Keys);
            kinds.Sort((a, b) => counts[a] != counts[b] ? counts[b].CompareTo(counts[a]) : b.CompareTo(a));
            return kinds;
        }

        // Where a drone goes on the body: the suit's first, then the turrets', then the rest.
        private int BodyOrder(DroneMinion drone) =>
            drone.Suit == Suit ? 0 : HasTurret(drone.Suit) ? 1 : 2;

        private void Hint(string text)
        {
            if (hintCooldown > 0)
            {
                return;
            }

            CombatText.NewText(Player.Hitbox, new Color(220, 210, 140), text);
            hintCooldown = 120;
        }

        private bool HasTech(string node)
        {
            var soul = Player.GetModPlayer<EterniaPlayer>();
            var stats = Player.GetModPlayer<EterniaStatsPlayer>();

            return stats.HasActivePassive(soul.ActiveSoul, node);
        }

        public bool IsActiveTechSummoner()
        {
            var soul =
                Player.GetModPlayer<EterniaPlayer>();

            return soul.HasClassSoulNow &&
                soul.EffectiveSoul == SoulId.Summoner &&
                Player.GetModPlayer<SubclassPlayer>().CurrentSubclass ==
                    "Tech Summoner";
        }
    }
}
