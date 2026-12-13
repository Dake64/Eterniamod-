using ETERNIA;
using Eternia.Content.Progression;
using Microsoft.Xna.Framework;
using Eternia.Content.Souls;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Eternia.Content.Players
{
    public class SubclassPlayer : ModPlayer
    {
        public string CurrentSubclass = "None";

        private string lockedWarriorPromotion = ClassPromotionRules.None;
        private string lockedMagePromotion = ClassPromotionRules.None;
        private string lockedRangerPromotion = ClassPromotionRules.None;
        private string lockedSummonerPromotion = ClassPromotionRules.None;

        public override void PostUpdateEquips()
        {
            DetectSubclass();
        }

        // --- Foresight (used by the Eternal, who reads souls) ---------------------------
        // Which subclass you WOULD awaken as if the Wall of Flesh fell right now. Promotion is
        // decided by whichever affinity you fed most, and nothing else in the game tells you
        // where you are heading -- so the Eternal can.

        public string PredictedSubclass()
        {
            var stats = Player.GetModPlayer<EterniaStatsPlayer>();
            var soulPlayer = Player.GetModPlayer<EterniaPlayer>();

            return ClassPromotionRules.ResolveSubclass(
                soulPlayer.ActiveSoul,
                true, // pretend Hardmode
                CreateAffinitySnapshot(stats),
                GetLockedPromotion(soulPlayer.ActiveSoul));
        }

        public string DominantAffinityName()
        {
            var stats = Player.GetModPlayer<EterniaStatsPlayer>();
            var soulPlayer = Player.GetModPlayer<EterniaPlayer>();

            return ClassPromotionRules.GetDominantAffinityName(
                soulPlayer.ActiveSoul,
                CreateAffinitySnapshot(stats));
        }

        public int DominantAffinityValue()
        {
            var stats = Player.GetModPlayer<EterniaStatsPlayer>();
            var soulPlayer = Player.GetModPlayer<EterniaPlayer>();

            return ClassPromotionRules.GetDominantAffinityValue(
                soulPlayer.ActiveSoul,
                CreateAffinitySnapshot(stats));
        }

        private void DetectSubclass()
        {
            var stats =
                Player.GetModPlayer<EterniaStatsPlayer>();

            var soulPlayer =
                Player.GetModPlayer<EterniaPlayer>();

            string locked =
                GetLockedPromotion(soulPlayer.ActiveSoul);

            // THE AWAKENING WAITS FOR LEVEL 20 as well as the Wall (LevelCapRules.PromotionLevel,
            // 2026-10-06): the soul must be grown enough to take its path -- 19 passive points,
            // the head of a branch. A promotion already locked stays as it is (saves from before
            // the rule, a reforged soul): the gate only stops a NEW one. Remote copies never see
            // the level (nothing syncs it) and take the lock from the owner's packet, as always.
            bool awakened =
                Main.hardMode &&
                (ClassPromotionRules.IsPromotionForSoul(soulPlayer.ActiveSoul, locked) ||
                 Player.GetModPlayer<EterniaLevelPlayer>().level >= LevelCapRules.PromotionLevel);

            CurrentSubclass =
                ClassPromotionRules.ResolveSubclass(
                    soulPlayer.ActiveSoul,
                    awakened,
                    CreateAffinitySnapshot(stats),
                    locked);

            string baseClass =
                ClassPromotionRules.GetBaseClassName(
                    soulPlayer.ActiveSoul);

            if (CurrentSubclass != baseClass &&
                ClassPromotionRules.IsPromotionForSoul(
                    soulPlayer.ActiveSoul,
                    CurrentSubclass))
            {
                SetLockedPromotion(
                    soulPlayer.ActiveSoul,
                    CurrentSubclass);
            }
        }

        private static ClassAffinitySnapshot CreateAffinitySnapshot(
            EterniaStatsPlayer stats)
        {
            return new ClassAffinitySnapshot(
                stats.BleedAffinity,
                stats.ComboAffinity,
                stats.DefenseAffinity,
                stats.PrecisionAffinity,
                stats.RageAffinity,
                stats.ControlAffinity,
                stats.EnergyAffinity,
                stats.BowAffinity,
                stats.GunAffinity,
                stats.MusicAffinity,
                stats.ElementalAffinity,
                stats.CurseAffinity,
                stats.InfinityAffinity,
                stats.ArcaneAffinity,
                stats.BeastAffinity,
                stats.FusionAffinity,
                stats.TechAffinity,
                stats.ShadowAffinity);
        }

        public string GetLockedPromotion(SoulId soul)
        {
            return soul switch
            {
                SoulId.Warrior => lockedWarriorPromotion,
                SoulId.Mage => lockedMagePromotion,
                SoulId.Ranger => lockedRangerPromotion,
                SoulId.Summoner => lockedSummonerPromotion,
                _ => ClassPromotionRules.None
            };
        }

        private void SetLockedPromotion(
            SoulId soul,
            string promotion)
        {
            switch (soul)
            {
                case SoulId.Warrior:
                    lockedWarriorPromotion = promotion;
                    break;
                case SoulId.Mage:
                    lockedMagePromotion = promotion;
                    break;
                case SoulId.Ranger:
                    lockedRangerPromotion = promotion;
                    break;
                case SoulId.Summoner:
                    lockedSummonerPromotion = promotion;
                    break;
            }
        }

        // --- Multiplayer: the locked promotion travels (0.4) --------------------------------
        // CurrentSubclass is derived every frame from the Soul (the accessory, which vanilla
        // syncs), hardmode, and the affinities (which nothing syncs) -- and from the LOCKED
        // promotion, which decides alone once you are promoted. Every client holds a copy of
        // every player and derives the same way, and without the lock its copy of a Guardian
        // resolved to a plain Warrior: IsActiveGuardian() / IsActiveFighter() said no on remote
        // copies, so nothing of the Bastion or the gates could ever show for anyone else. The
        // four locks go out on join (SyncPlayer, both ways) and whenever one changes
        // (SendClientChanges), tML's own pattern; ETERNIA.HandlePacket lands them.
        public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
        {
            ModPacket packet = Mod.GetPacket();
            packet.Write((byte)EterniaMessageType.SubclassSync);
            packet.Write((byte)Player.whoAmI);
            packet.Write(lockedWarriorPromotion ?? ClassPromotionRules.None);
            packet.Write(lockedMagePromotion ?? ClassPromotionRules.None);
            packet.Write(lockedRangerPromotion ?? ClassPromotionRules.None);
            packet.Write(lockedSummonerPromotion ?? ClassPromotionRules.None);
            packet.Send(toWho, fromWho);
        }

        public override void CopyClientState(ModPlayer targetCopy)
        {
            var clone = (SubclassPlayer)targetCopy;
            clone.lockedWarriorPromotion = lockedWarriorPromotion;
            clone.lockedMagePromotion = lockedMagePromotion;
            clone.lockedRangerPromotion = lockedRangerPromotion;
            clone.lockedSummonerPromotion = lockedSummonerPromotion;
        }

        public override void SendClientChanges(ModPlayer clientPlayer)
        {
            var clone = (SubclassPlayer)clientPlayer;

            if (clone.lockedWarriorPromotion != lockedWarriorPromotion ||
                clone.lockedMagePromotion != lockedMagePromotion ||
                clone.lockedRangerPromotion != lockedRangerPromotion ||
                clone.lockedSummonerPromotion != lockedSummonerPromotion)
            {
                SyncPlayer(toWho: -1, fromWho: Main.myPlayer, newPlayer: false);
            }
        }

        // The packet's other end: the four locks as the owner holds them, run through the same
        // sanitiser as a save (a name no rule knows drops to None instead of jamming a copy).
        public void ReceiveLocks(string warrior, string mage, string ranger, string summoner)
        {
            lockedWarriorPromotion = ClassPromotionRules.SanitizeLockedPromotion(SoulId.Warrior, warrior);
            lockedMagePromotion = ClassPromotionRules.SanitizeLockedPromotion(SoulId.Mage, mage);
            lockedRangerPromotion = ClassPromotionRules.SanitizeLockedPromotion(SoulId.Ranger, ranger);
            lockedSummonerPromotion = ClassPromotionRules.SanitizeLockedPromotion(SoulId.Summoner, summoner);
        }

        // Saves carry raw promotion NAMES. If a promotion is renamed or folded into another
        // (as "Infinity Mage" was into "Necromancer" from 2026-07-10 to 2026-09-19; the map is
        // empty since the Infinity Mage returned), a save written before the change holds
        // a name no rule recognises, and the character sits in a state the game cannot
        // reproduce. So the save is versioned, and every locked name is run through
        // ClassPromotionRules.SanitizeLockedPromotion on load: legacy names move to their
        // successor, unknown ones drop to None. Version 0 = saves written before this existed.
        public const int SaveVersion = 1;

        public override void SaveData(TagCompound tag)
        {
            tag["SaveVersion"] = SaveVersion;
            tag["LockedWarriorPromotion"] = lockedWarriorPromotion;
            tag["LockedMagePromotion"] = lockedMagePromotion;
            tag["LockedRangerPromotion"] = lockedRangerPromotion;
            tag["LockedSummonerPromotion"] = lockedSummonerPromotion;
        }

        public override void LoadData(TagCompound tag)
        {
            int savedVersion = tag.ContainsKey("SaveVersion") ? tag.GetInt("SaveVersion") : 0;

            lockedWarriorPromotion =
                GetSavedPromotion(tag, "LockedWarriorPromotion", SoulId.Warrior, savedVersion);

            lockedMagePromotion =
                GetSavedPromotion(tag, "LockedMagePromotion", SoulId.Mage, savedVersion);

            lockedRangerPromotion =
                GetSavedPromotion(tag, "LockedRangerPromotion", SoulId.Ranger, savedVersion);

            lockedSummonerPromotion =
                GetSavedPromotion(tag, "LockedSummonerPromotion", SoulId.Summoner, savedVersion);
        }

        private string GetSavedPromotion(
            TagCompound tag,
            string key,
            SoulId soul,
            int savedVersion)
        {
            if (!tag.ContainsKey(key))
            {
                return ClassPromotionRules.None;
            }

            string saved = tag.GetString(key);
            string sanitized = ClassPromotionRules.SanitizeLockedPromotion(soul, saved);

            if (sanitized != saved)
            {
                Mod.Logger.Info(
                    $"[save] {Player.name}: {key} '{saved}' (save v{savedVersion}) -> '{sanitized}'");
            }

            // A subclass still being built (D-061): the player hears why on entering the world.
            if (ClassPromotionRules.IsPromotionForSoul(soul, saved) &&
                !ClassPromotionRules.IsPromotionOpen(saved))
            {
                closedPromotion = saved;
            }

            return sanitized;
        }

        // The promotion this save was locked into that is closed in this version, if any.
        private string closedPromotion;

        public override void OnEnterWorld()
        {
            if (string.IsNullOrEmpty(closedPromotion))
            {
                return;
            }

            Main.NewText(
                $"Eternia: the {closedPromotion} is still being built and is closed in this version. " +
                "Your soul is free to take one of the finished paths -- the points in its branch are returned.",
                new Color(255, 215, 80));

            closedPromotion = null;
        }
    }
}
