using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

using Eternia.Content.Progression;
using Eternia.Content.Systems;
using Eternia.Content.UI;

namespace Eternia.Content.Players
{
    // Tells you when your mechanic DEEPENS. MechanicTier reads the world (Plantera, the Moon
    // Lord) and every subclass quietly grew the moment those bosses died -- the Swordsman's
    // execution even changed behaviour -- but nothing ever said so. Owner, 2026-09-12: "cuando
    // derroto a Plantera no me dice nada de la hemorragia que desbloquie".
    //
    // The tier is world state; what THIS character has been told is character state, saved
    // here, so each rung is announced exactly once: on the kill if you were there, on your next
    // login if the world moved on without you, and only once you actually hold a promoted
    // subclass (a fresh character joining a post-Plantera world hears about the Awakening
    // first, then the deepening, in that order).
    public class MechanicDeepeningPlayer : ModPlayer
    {
        // A boss just died: give the loot, the roar and the dust a moment before the ceremony.
        private const int SettleTicks = 120;

        private int announcedTier = MechanicTier.Awakened;
        private int settle;

        public override void PostUpdate()
        {
            if (Main.dedServ || Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            int tier = MechanicTier.Current();

            if (tier <= announcedTier)
            {
                settle = 0;
                return;
            }

            if (!HoldsPromotedSubclass(out string subclass))
            {
                settle = 0;
                return;
            }

            // One ceremony at a time: the Awakening that just promoted you goes first.
            if (AwakeningCeremony.IsRunning || PromotionBannerUI.IsShowing)
            {
                settle = 0;
                return;
            }

            if (++settle < SettleTicks)
            {
                return;
            }

            settle = 0;
            announcedTier = tier;

            AwakeningCeremony.BeginDeepening(subclass, tier);
        }

        // The same test PromotionRewardPlayer uses to decide you were promoted: a class Soul, and
        // a subclass that is a real promotion of it (not "None", not the bare base class).
        private bool HoldsPromotedSubclass(out string subclass)
        {
            subclass = Player.GetModPlayer<SubclassPlayer>().CurrentSubclass;

            var soul = Player.GetModPlayer<EterniaPlayer>();

            if (!soul.HasClassSoulNow)
            {
                return false;
            }

            string baseClass =
                ClassPromotionRules.GetBaseClassName(soul.ActiveSoul);

            return subclass != ClassPromotionRules.None
                && subclass != baseClass
                && ClassPromotionRules.IsPromotionForSoul(soul.ActiveSoul, subclass);
        }

        public override void SaveData(TagCompound tag)
        {
            tag["AnnouncedMechanicTier"] = announcedTier;
        }

        // A character saved before this existed has been told nothing: it starts at Awakened, so
        // a world already past Plantera announces the rung it stands on at the next login.
        public override void LoadData(TagCompound tag)
        {
            announcedTier = tag.ContainsKey("AnnouncedMechanicTier")
                ? tag.GetInt("AnnouncedMechanicTier")
                : MechanicTier.Awakened;
        }
    }
}
