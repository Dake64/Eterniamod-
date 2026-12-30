using System.IO;
using Eternia.Content.Globals;
using Eternia.Content.NPCs;
using Eternia.Content.Players;
using Eternia.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ETERNIA
{
    // Network message identifiers for this mod's ModPackets.
    public enum EterniaMessageType : byte
    {
        AddExperience,

        // A Warrior opened a wound (client -> server), or the server relays one it accepted
        // (server -> every other client). See BleedGlobalNPC for why the wound has to travel.
        ApplyBleed,

        // A boss fell: the server hands the Boss Codex entry to every player who fought it.
        BossLogRecord,

        // A Grimoire creature fell: the server credits the kill to the player who landed it.
        GrimoireKill,

        // The running damage totals of the current boss fight (server -> every client).
        DamageMeter,

        // A Warrior's fist put a debuff on an NPC (client -> server): the server lifts the
        // immunity and applies it, as the bleed does. See FistEffects.
        InflictDebuff,

        // --- 0.4: what the other clients must SEE ----------------------------------------
        // A player's locked promotions (client -> server -> every other client), on join and
        // on change: without them a remote copy of a Guardian is a plain Warrior. SubclassPlayer.
        SubclassSync,

        // The Peleador opened a gate (client -> server -> every other client): tier, the Combo
        // spent, the timer -- so the flame, the rings and the pillar show on every screen.
        GateOpened,

        // The Escudero planted the shield or the Bastion returned (client -> server -> every
        // other client): the stance's gold ring and outline, the shockwave and the word.
        Bastion,

        // The Infinity Mage opened an Arcane Overload (client -> server -> every other client):
        // the outline, the blue fire and the word, for the timer's length. InfinityMagePlayer.
        Overload,

        // The Cursed Mage detonated a Cursed Burst (client -> server -> every other client): the
        // load and the reach, so the ring, the shadowflame and the word show on every screen.
        // The strikes are the owner's, already synced. CursedMagePlayer.
        CursedBurst,

        // The Elementalist began an INFUSION (client -> server -> every other client): the element,
        // AVATAR, the seconds and the power, so the ceremony and the aura show on every screen; the
        // missiles carry their own mark. It was the Ultimate's until 2026-10-01 and keeps the name.
        // ElementalistPlayer.
        ElementalUltimate,

        // The Archer marked a prey or opened the Hawk's Eye (client -> server -> every other
        // client): the prey's slot, or the eye's seconds, so the reticle, the ceremony and the aura
        // show on every screen. The arrows carry their Perfect Shot themselves. ArcherPlayer.
        ArcherHunt,

        // A Gunslinger's bullet did a WEAK POINT's verb (client -> server -> every other client): the
        // foe, the point, the verb, its ticks and strength, the scar and the flags, so the server runs
        // the freeze and the cut shots and every client deals the shattered and exposed damage.
        // WeakPointGlobalNPC.
        WeakPoint,

        // The Advanced Summoner opened an ASCENSION (client -> server -> every other client): its
        // ticks, so the summons glow and the light shows on every screen; the echoes are the
        // owner's projectiles, already synced. AdvancedSummonerPlayer (D-052).
        Ascension,

        // Taming (D-053, TamingGlobalNPC). A Summoner's whip subdued a weakened creature (client ->
        // server): the server checks it and writes the SUBDUED state, which rides SendExtraAI.
        TameSubdue,

        // The tamer fed its subdued creature (client -> server): the npc and the item. The client
        // already spent the item; the server checks the creature eats it and fills the bar.
        TameFeed,

        // The bar filled (server -> the tamer only): the species, its look, the quality and where it
        // stood. The tamer's client adds it to its Stable (BeastTamingPlayer.ReceiveTame).
        TameResult,

        // A prey died bleeding from a Beast Tamer's wound (server -> that tamer only): where it
        // fell. The tamer's client feeds its Ferocity (BeastTamerPlayer.PreyFell, D-053 step 4).
        BeastPrey,

        // The creatures a player has learned to tame (client -> server -> every other client), on join and when one is
        // learned: the server drops a lesson's part only to who still needs it (D-104, LessonDropCondition).
        BeastLessons
    }

    public class ETERNIA : Mod
    {
        public override void HandlePacket(BinaryReader reader, int whoAmI)
        {
            EterniaMessageType message =
                (EterniaMessageType)reader.ReadByte();

            switch (message)
            {
                case EterniaMessageType.AddExperience:
                    int exp = reader.ReadInt32();

                    // Only the owning client applies the XP it earned.
                    if (Main.netMode == NetmodeID.MultiplayerClient)
                    {
                        var levelPlayer =
                            Main.LocalPlayer
                                .GetModPlayer<EterniaLevelPlayer>();

                        if (levelPlayer.AddExperience(exp))
                        {
                            CombatText.NewText(
                                Main.LocalPlayer.getRect(),
                                Color.Gold,
                                $"+{exp} EXP");
                        }
                    }

                    break;

                case EterniaMessageType.TameSubdue:
                {
                    int npcIndex = reader.ReadInt16();

                    // The tamer's Beast branch: 1 = Gentle Hand (the line is 30%, not 20%), 2 = Patient Hunter.
                    int branch = reader.ReadByte();
                    bool gentleHand = (branch & 1) != 0;

                    // Only the server writes an NPC's state; the sender is the tamer, whatever it
                    // claims. The whip's damage arrived first (same connection, in order), so a
                    // creature still above the line was not weakened enough: refused.
                    if (Main.netMode == NetmodeID.Server && npcIndex >= 0 && npcIndex < Main.maxNPCs)
                    {
                        NPC npc = Main.npc[npcIndex];

                        if (npc.active && npc.life > 0 &&
                            npc.life <= npc.lifeMax * Eternia.Content.Taming.TamingRules.SubdueLifeFor(gentleHand) + 1)
                        {
                            TamingGlobalNPC.StartSubdue(npc, whoAmI, (branch & 2) != 0);
                        }
                        else if (npc.active && npc.life > 0)
                        {
                            // not yet: if its wounds take it there, it falls for this player (D-093)
                            TamingGlobalNPC.Claim(npc, whoAmI, gentleHand, (branch & 2) != 0);
                        }
                    }

                    break;
                }

                case EterniaMessageType.TameFeed:
                {
                    int npcIndex = reader.ReadInt16();
                    int itemType = reader.ReadInt32();

                    if (Main.netMode == NetmodeID.Server && npcIndex >= 0 && npcIndex < Main.maxNPCs)
                    {
                        TamingGlobalNPC.Feed(Main.npc[npcIndex], whoAmI, itemType);
                    }

                    break;
                }

                case EterniaMessageType.TameResult:
                {
                    int species = reader.ReadByte();
                    int look = reader.ReadInt32();
                    int quality = reader.ReadByte();
                    Vector2 where = reader.ReadVector2();

                    if (Main.netMode == NetmodeID.MultiplayerClient)
                    {
                        Main.LocalPlayer.GetModPlayer<BeastTamingPlayer>()
                            .ReceiveTame(species, look, quality, where);
                    }

                    break;
                }

                case EterniaMessageType.BeastPrey:
                {
                    Vector2 fell = reader.ReadVector2();

                    if (Main.netMode == NetmodeID.MultiplayerClient)
                    {
                        Main.LocalPlayer.GetModPlayer<BeastTamerPlayer>().FeedOnPrey(fell);
                    }

                    break;
                }

                case EterniaMessageType.ApplyBleed:
                {
                    int target = reader.ReadInt16();
                    int owner = reader.ReadByte();
                    int duration = reader.ReadInt32();
                    int damagePerTick = reader.ReadInt32();
                    bool beast = reader.ReadBoolean(); // a beast wound (BleedGlobalNPC.BeastWound)

                    if (target < 0 || target >= Main.maxNPCs || !Main.npc[target].active)
                    {
                        break;
                    }

                    // The server never trusts the owner a client claims: the sender IS the
                    // owner (whoAmI is the sending client's player index on the server).
                    if (Main.netMode == NetmodeID.Server)
                    {
                        owner = whoAmI;
                    }

                    if (owner < 0 || owner >= Main.maxPlayers || !Main.player[owner].active)
                    {
                        break;
                    }

                    duration = System.Math.Clamp(duration, 1, 60 * 60);
                    damagePerTick = System.Math.Clamp(damagePerTick, 1, 500);

                    // A beast wound's damage is fixed: the server sets it, a client cannot claim more.
                    if (beast)
                    {
                        damagePerTick = BleedGlobalNPC.BeastBleedDamage;
                    }

                    BleedGlobalNPC.Apply(Main.npc[target], owner, duration, damagePerTick, beast);

                    // Relay to everyone else so their copies of the wound (owner, timer) match
                    // -- "only YOUR wounds pay you" is decided on each client from these.
                    if (Main.netMode == NetmodeID.Server)
                    {
                        BleedGlobalNPC.SendApply(
                            this, Main.npc[target], owner, duration, damagePerTick,
                            ignoreClient: whoAmI, beast: beast);
                    }

                    break;
                }

                case EterniaMessageType.GrimoireKill:
                {
                    int npcType = reader.ReadInt32();

                    if (Main.netMode == NetmodeID.MultiplayerClient)
                    {
                        Main.LocalPlayer
                            .GetModPlayer<NecromancerCollectionPlayer>()
                            .AddKill(npcType);
                    }

                    break;
                }

                case EterniaMessageType.DamageMeter:
                    if (Main.netMode == NetmodeID.MultiplayerClient)
                    {
                        BossDamageMeter.Read(reader);
                    }

                    break;

                case EterniaMessageType.InflictDebuff:
                {
                    int target = reader.ReadInt16();
                    int buff = reader.ReadInt16();
                    int ticks = reader.ReadInt32();

                    if (Main.netMode == NetmodeID.Server)
                    {
                        Eternia.Content.Items.Weapons.Fighter.FistEffects.Receive(target, buff, ticks);
                    }

                    break;
                }

                case EterniaMessageType.BeastLessons:
                {
                    int who = reader.ReadByte();
                    long known = reader.ReadInt64();

                    // The sender IS the player.
                    if (Main.netMode == NetmodeID.Server)
                    {
                        who = whoAmI;
                    }

                    if (who < 0 || who >= Main.maxPlayers)
                    {
                        break;
                    }

                    var taming = Main.player[who].GetModPlayer<BeastTamingPlayer>();
                    taming.ReceiveLessons(known);

                    if (Main.netMode == NetmodeID.Server)
                    {
                        taming.SyncPlayer(toWho: -1, fromWho: whoAmI, newPlayer: false);
                    }

                    break;
                }

                case EterniaMessageType.SubclassSync:
                {
                    int who = reader.ReadByte();
                    string warrior = reader.ReadString();
                    string mage = reader.ReadString();
                    string ranger = reader.ReadString();
                    string summoner = reader.ReadString();

                    // The server never trusts the index a client claims: the sender IS the player.
                    if (Main.netMode == NetmodeID.Server)
                    {
                        who = whoAmI;
                    }

                    if (who < 0 || who >= Main.maxPlayers)
                    {
                        break;
                    }

                    var subclass = Main.player[who].GetModPlayer<SubclassPlayer>();
                    subclass.ReceiveLocks(warrior, mage, ranger, summoner);

                    if (Main.netMode == NetmodeID.Server)
                    {
                        subclass.SyncPlayer(toWho: -1, fromWho: whoAmI, newPlayer: false);
                    }

                    break;
                }

                case EterniaMessageType.GateOpened:
                {
                    int who = reader.ReadByte();
                    int gate = reader.ReadByte();
                    int spent = reader.ReadInt16();
                    int ticksLeft = reader.ReadInt16();

                    if (Main.netMode == NetmodeID.Server)
                    {
                        who = whoAmI;
                    }

                    if (who < 0 || who >= Main.maxPlayers || !Main.player[who].active)
                    {
                        break;
                    }

                    Main.player[who].GetModPlayer<FighterSkillPlayer>().ReceiveGate(gate, spent, ticksLeft);

                    if (Main.netMode == NetmodeID.Server)
                    {
                        FighterSkillPlayer.SendGate(this, who, gate, spent, ticksLeft, ignoreClient: whoAmI);
                    }

                    break;
                }

                case EterniaMessageType.Bastion:
                {
                    int who = reader.ReadByte();
                    byte mode = reader.ReadByte();
                    int value = reader.ReadInt32();
                    int radius = reader.ReadInt16();

                    if (Main.netMode == NetmodeID.Server)
                    {
                        who = whoAmI;
                    }

                    if (who < 0 || who >= Main.maxPlayers || !Main.player[who].active)
                    {
                        break;
                    }

                    Main.player[who].GetModPlayer<GuardianSkillPlayer>().ReceiveBastion(mode, value, radius);

                    if (Main.netMode == NetmodeID.Server)
                    {
                        GuardianSkillPlayer.SendBastion(this, who, mode, value, radius, ignoreClient: whoAmI);
                    }

                    break;
                }

                case EterniaMessageType.Overload:
                {
                    int who = reader.ReadByte();
                    int duration = reader.ReadInt32();

                    if (Main.netMode == NetmodeID.Server)
                    {
                        who = whoAmI;
                    }

                    if (who < 0 || who >= Main.maxPlayers || !Main.player[who].active)
                    {
                        break;
                    }

                    Main.player[who].GetModPlayer<InfinityMagePlayer>().ReceiveOverload(duration);

                    if (Main.netMode == NetmodeID.Server)
                    {
                        InfinityMagePlayer.SendOverload(this, who, duration, ignoreClient: whoAmI);
                    }

                    break;
                }

                case EterniaMessageType.Ascension:
                {
                    int who = reader.ReadByte();
                    int ticks = reader.ReadInt32();

                    if (Main.netMode == NetmodeID.Server)
                    {
                        who = whoAmI;
                    }

                    if (who < 0 || who >= Main.maxPlayers || !Main.player[who].active)
                    {
                        break;
                    }

                    Main.player[who].GetModPlayer<AdvancedSummonerPlayer>().ReceiveAscension(ticks);

                    if (Main.netMode == NetmodeID.Server)
                    {
                        AdvancedSummonerPlayer.SendAscension(this, who, ticks, ignoreClient: whoAmI);
                    }

                    break;
                }

                case EterniaMessageType.CursedBurst:
                {
                    int who = reader.ReadByte();
                    int corruption = reader.ReadInt16();
                    float power = reader.ReadSingle();
                    int ticks = reader.ReadInt16();

                    if (Main.netMode == NetmodeID.Server)
                    {
                        who = whoAmI;
                    }

                    if (who < 0 || who >= Main.maxPlayers || !Main.player[who].active)
                    {
                        break;
                    }

                    Main.player[who].GetModPlayer<CursedMagePlayer>().ReceiveBurst(corruption, power, ticks);

                    if (Main.netMode == NetmodeID.Server)
                    {
                        CursedMagePlayer.SendBurst(this, who, corruption, power, ticks, ignoreClient: whoAmI);
                    }

                    break;
                }

                case EterniaMessageType.ElementalUltimate:
                {
                    // The Elementalist's INFUSION (the message keeps the Ultimate's name: the
                    // infusion took the Ultimate's place on 2026-10-01).
                    int who = reader.ReadByte();
                    int element = reader.ReadByte();
                    bool avatar = reader.ReadBoolean();
                    int ticks = reader.ReadInt32();
                    float power = reader.ReadSingle();

                    if (Main.netMode == NetmodeID.Server)
                    {
                        who = whoAmI;
                    }

                    if (who < 0 || who >= Main.maxPlayers || !Main.player[who].active)
                    {
                        break;
                    }

                    Main.player[who].GetModPlayer<ElementalistPlayer>().ReceiveInfusion(element, avatar, ticks, power);

                    if (Main.netMode == NetmodeID.Server)
                    {
                        ElementalistPlayer.SendInfusion(this, who, element, avatar, ticks, power, ignoreClient: whoAmI);
                    }

                    break;
                }

                case EterniaMessageType.ArcherHunt:
                {
                    int who = reader.ReadByte();
                    byte kind = reader.ReadByte();
                    int value = reader.ReadInt32();

                    if (Main.netMode == NetmodeID.Server)
                    {
                        who = whoAmI;
                    }

                    if (who < 0 || who >= Main.maxPlayers || !Main.player[who].active)
                    {
                        break;
                    }

                    Main.player[who].GetModPlayer<ArcherPlayer>().ReceiveHunt(kind, value);

                    if (Main.netMode == NetmodeID.Server)
                    {
                        ArcherPlayer.SendHunt(this, who, kind, value, ignoreClient: whoAmI);
                    }

                    break;
                }

                case EterniaMessageType.WeakPoint:
                    Eternia.Content.Globals.WeakPointGlobalNPC.Receive(this, reader, whoAmI);
                    break;

                case EterniaMessageType.BossLogRecord:
                {
                    int bossId = reader.ReadInt32();
                    byte rarity = reader.ReadByte();
                    int durationTicks = reader.ReadInt32();

                    if (Main.netMode == NetmodeID.MultiplayerClient)
                    {
                        Main.LocalPlayer
                            .GetModPlayer<BossLogPlayer>()
                            .Record(bossId, rarity, durationTicks);
                    }

                    break;
                }
            }
        }
    }
}
