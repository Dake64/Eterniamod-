using ETERNIA;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Buffs;
using Eternia.Content.Players;
using Microsoft.Xna.Framework;

namespace Eternia.Content.NPCs
{
    // Single-level, fixed-damage bleed DoT. The applying Warrior is tracked so the wound stops
    // the instant they stop being an active Warrior, and so only THEIR Crimson Trail is fed by
    // it. Kept independent of any subclass so future Warrior subclasses can reuse bleed without
    // touching this file.
    //
    // MULTIPLAYER (2026-09-13). The wound's timer, owner and damage are instance fields on the
    // NPC, and every hit hook that opens a wound runs on the CLIENT that struck. The server --
    // the only side that applies damage-over-time -- never saw a timer, so online a Warrior's
    // bleed showed its icon and did nothing. The wound is now applied through ONE entry point,
    // Apply(), which the striking client calls locally (for instant feedback) and also sends to
    // the server as an EterniaMessageType.ApplyBleed packet; the server applies it as the
    // authority (buff, immunity bypass, timer, owner, damage) and relays it to every other
    // client so their copies match. The DAMAGE PER TICK travels in the packet, computed by the
    // striking client from its own Bleed affinity: the server does not know a remote player's
    // passive tree, and must not need to.
    public class BleedGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        // Fixed base bleed damage per tick (before Bleed affinity).
        private const int BaseBleedDamage = 6;

        // Bleed used to flatline at 20 Bleed affinity, which a Warrior reaches after
        // only ~5 nodes -- the entire back half of the Bleed branch then did nothing
        // for bleed. It now keeps scaling across the WHOLE branch: full value up to
        // 20, then a third of a point per affinity up to 90 (a fully invested Bleed
        // branch grants ~86 affinity, so no invested point is wasted).
        private const int SoftCapAffinity = 20;
        private const int HardCapAffinity = 90;

        public static int GetBleedDamage(int bleedAffinity)
        {
            int full =
                System.Math.Min(bleedAffinity, SoftCapAffinity);

            int extra =
                System.Math.Max(
                    0,
                    System.Math.Min(bleedAffinity, HardCapAffinity) - SoftCapAffinity);

            return BaseBleedDamage + full + extra / 3;
        }

        public int BleedTimer;

        // whoAmI of the Warrior who applied the bleed (-1 = none / fall back).
        public int BleedOwner = -1;

        // Damage per tick of THIS wound, fixed when it was opened (the applier's affinity and
        // Rupture, see WarriorBleedPlayer.BleedDamageFor). Stored rather than recomputed so the
        // server can tick a remote player's wound without knowing their passive tree.
        public int BleedDamage;

        // A BEAST wound (2026-12-06): opened by the Beast Tamer's beasts and whips, not by a
        // Warrior, so it ticks whatever the owner's class (TryGetActiveWarriorOwner) at a fixed
        // BeastBleedDamage -- a Warrior's wound with no Bleed affinity. Until then they put
        // vanilla's Bleeding on the foe: a PLAYER debuff, so the icon showed and nothing bled.
        public bool BeastWound;
        public static readonly int BeastBleedDamage = GetBleedDamage(0);

        // Crimson Requiem's mark stacks and how long since the last one was laid. When the stacks
        // reach the threshold the blade detonates them (SwordIdentityGlobalItem); if the Swordsman
        // stops pressing, the marks fade so the requiem has to be actively "sung".
        public int RequiemMarks;
        public int RequiemMarkTimer;

        // Deathmark (deep Bleed node): a foe that survived a Crimson Execution takes more from the
        // Swordsman who cut it, for five seconds. Client-local, like the Requiem marks: the hit
        // modifiers that read it run on the striking client, which is the one that set it.
        public int DeathmarkTimer;

        // The wound closes: a creature that lies subdued does not bleed to death (D-093).
        public void Close()
        {
            BleedTimer = 0;
            BleedOwner = -1;
            BleedDamage = 0;
            BeastWound = false;
        }

        // The one way a wound is opened, on every side. Sets the timer, the owner and the
        // damage, lifts the buff immunity (nothing is immune to a Warrior's wound -- worm
        // bosses and buff-immune NPCs alike), and applies the vanilla debuff so the icon shows:
        //   * singleplayer: AddBuff applies directly;
        //   * server: AddBuff applies and syncs the buff to every client on its own;
        //   * multiplayer client: AddBuff is QUIET -- applied locally for instant feedback,
        //     never sent, because the ApplyBleed packet is what asks the server to apply it
        //     (a vanilla AddNPCBuff request would be refused by the server's immunity table).
        public static void Apply(NPC target, int owner, int durationTicks, int damagePerTick, bool beast = false)
        {
            if (target == null || !target.active)
            {
                return;
            }

            var bleed =
                target.GetGlobalNPC<BleedGlobalNPC>();

            // nor does a beast open one on what lies subdued
            if (beast && Globals.TamingGlobalNPC.Of(target)?.Subdued == true)
            {
                return;
            }

            // A beast wound never takes over a Warrior's wound that is still open: it would swap
            // a class-gated, affinity-grown wound for the beasts' fixed one (online, a Warrior
            // and a Beast Tamer on the same foe). A Warrior's wound does replace a beast one.
            if (beast && bleed.BleedTimer > 0 && !bleed.BeastWound)
            {
                return;
            }

            int bleedType =
                ModContent.BuffType<BleedDebuff>();

            if (bleedType < target.buffImmune.Length)
            {
                target.buffImmune[bleedType] = false;
            }

            target.AddBuff(
                bleedType,
                durationTicks,
                quiet: Main.netMode == NetmodeID.MultiplayerClient);

            bleed.BleedTimer = durationTicks;
            bleed.BleedOwner = owner;
            bleed.BleedDamage = damagePerTick;
            bleed.BeastWound = beast;
        }

        // The striking client tells the server (or the server tells the other clients) about a
        // wound. toClient / ignoreClient follow ModPacket.Send's contract.
        public static void SendApply(
            Mod mod, NPC target, int owner, int durationTicks, int damagePerTick,
            int toClient = -1, int ignoreClient = -1, bool beast = false)
        {
            ModPacket packet = mod.GetPacket();
            packet.Write((byte)EterniaMessageType.ApplyBleed);
            packet.Write((short)target.whoAmI);
            packet.Write((byte)owner);
            packet.Write(durationTicks);
            packet.Write(damagePerTick);
            packet.Write(beast);
            packet.Send(toClient, ignoreClient);
        }

        // The beasts' one entry point (the Beast Tamer's beasts and whips): opens a beast wound
        // on the foe -- and on the segment that owns a worm's health, as a Warrior's wound does --
        // locally for instant feedback and, online, on the server. Call it from the striking
        // client's hit hook only; a remote copy of a beast never decides.
        public static void OpenBeastWound(Mod mod, NPC target, int owner, int durationTicks)
        {
            OpenBeastWoundOn(mod, target, owner, durationTicks);

            if (target.realLife >= 0 &&
                target.realLife < Main.maxNPCs &&
                target.realLife != target.whoAmI &&
                Main.npc[target.realLife].active)
            {
                OpenBeastWoundOn(mod, Main.npc[target.realLife], owner, durationTicks);
            }
        }

        private static void OpenBeastWoundOn(Mod mod, NPC target, int owner, int durationTicks)
        {
            Apply(target, owner, durationTicks, BeastBleedDamage, beast: true);

            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                SendApply(mod, target, owner, durationTicks, BeastBleedDamage, beast: true);
            }
        }

        public override void ResetEffects(NPC npc)
        {
            if (BleedTimer > 0)
            {
                BleedTimer--;
            }
            else
            {
                BleedOwner = -1;
                BleedDamage = 0;
                BeastWound = false;
            }

            if (DeathmarkTimer > 0)
            {
                DeathmarkTimer--;
            }

            if (RequiemMarkTimer > 0)
            {
                RequiemMarkTimer--;

                // A faint crimson sigil hovering on a marked foe -- the visible tell that the
                // requiem is building toward its detonation.
                if (!Main.dedServ && RequiemMarks > 0 && Main.rand.NextBool(14))
                {
                    Dust d = Dust.NewDustPerfect(
                        npc.Center + Main.rand.NextVector2Circular(npc.width * 0.5f, npc.height * 0.5f),
                        DustID.Blood, new Vector2(0f, -1.2f), 80, default, 1.1f);
                    d.noGravity = true;
                }
            }
            else
            {
                RequiemMarks = 0;
            }
        }

        // A prey that dies bleeding from a beast wound feeds its tamer's Ferocity (D-053 step 4).
        // OnKill runs where NPCs die: singleplayer or the server, which tells the tamer's client.
        // A critter, a statue's spawn or a town NPC is no prey.
        public override void OnKill(NPC npc)
        {
            if (BleedTimer > 0 && BeastWound && BleedOwner >= 0 &&
                !npc.friendly && npc.lifeMax > 5 && !npc.SpawnedFromStatue)
            {
                BeastTamerPlayer.PreyFell(npc, BleedOwner);
            }
        }

        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (BleedTimer <= 0)
            {
                return;
            }

            if (!TryGetActiveWarriorOwner(npc, out Player owner))
            {
                BleedTimer = 0;
                BleedOwner = -1;
                BleedDamage = 0;
                BeastWound = false;
                return;
            }

            int bleedDamage =
                System.Math.Max(1, BleedDamage);

            // The wound's damage is the owner's damage: it counts toward their share of the
            // EXP (EterniaGlobalNPC.RecordDamage; a no-op on multiplayer clients). lifeRegen is
            // per second, so a tick is a sixtieth.
            npc.GetGlobalNPC<Globals.EterniaGlobalNPC>().RecordDamage(npc, owner.whoAmI, bleedDamage / 60f);

            if (npc.lifeRegen > 0)
            {
                npc.lifeRegen = 0;
            }

            npc.lifeRegen -= bleedDamage * 2;

            if (damage < bleedDamage)
            {
                damage = bleedDamage;
            }

            // =============================================
            // BLEED DUST
            // =============================================

            if (!Main.dedServ && Main.rand.NextBool(3))
            {
                Dust.NewDust(
                    npc.position,
                    npc.width,
                    npc.height,
                    DustID.Blood);
            }
        }

        private bool TryGetActiveWarriorOwner(NPC npc, out Player owner)
        {
            owner = null;

            int index = BleedOwner;

            if (index < 0 || index >= Main.maxPlayers)
            {
                // Fall back to the last player who interacted with the NPC.
                if (npc.lastInteraction < 0 ||
                    npc.lastInteraction >= Main.maxPlayers)
                {
                    return false;
                }

                index = npc.lastInteraction;
            }

            owner = Main.player[index];

            if (owner == null || !owner.active)
            {
                return false;
            }

            // A beast wound is the beasts', not a Warrior's: it bleeds whatever its owner's class.
            if (BeastWound)
            {
                return true;
            }

            // The server only ever receives a wound from the ApplyBleed packet, which a client
            // can only send from hit code that is itself gated on being an active Warrior. The
            // server does not re-check the Soul: that state is driven by the player's equipment
            // and a wound is finite, so trusting the gate that opened it is enough -- and a
            // false negative here is exactly the "bleed does nothing online" bug this fixes.
            if (Main.netMode == NetmodeID.Server)
            {
                return true;
            }

            return owner.GetModPlayer<WarriorBleedPlayer>().IsActiveWarrior();
        }
    }
}
