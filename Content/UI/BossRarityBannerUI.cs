using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Rarities;

namespace Eternia.Content.UI
{
    // A RARE BOSS ARRIVES (D-081). A boss rolling a rarity is the most interesting thing that can
    // happen when one spawns, and the plate over its head is easy to miss at that very moment:
    //
    //   1. OMEN   the scene of that rarity gathers (BossRarityScenes: each has its own);
    //   2. NAME   the rarity's name lands, large, moving its own way (RarityText), and under it who
    //             came, its level and how seldom that happens;
    //   3. FADE   it goes, and the fight has the screen again.
    //
    // It used to be one title card in six colours, over a screen that stayed dark for four seconds
    // while the boss was already hitting. This class keeps the time, the words and the sounds; what
    // is painted is the scene's. Local to each client: the rarity travels with the boss, not this.
    public class BossRarityBannerUI : ModSystem
    {
        // Farther than this, it is someone else's boss.
        private const float Reach = 5000f;

        private static bool playing;
        private static int tick;
        private static int tier;
        private static int boss = -1;
        private static string word = string.Empty;
        private static string bossName = string.Empty;
        private static string epithet = string.Empty;
        private static string fact = string.Empty;

        // Ticks until the name lands: the rarer, the longer it is felt coming.
        private static readonly int[] Omens = { 16, 16, 16, 28, 40, 56, 58, 86 };

        // Ticks from the name to the end.
        private static readonly int[] Stays = { 100, 100, 110, 126, 150, 160, 168, 178 };

        public static int OmenTicks(int rarity) => Omens[System.Math.Clamp(rarity, 0, Omens.Length - 1)];

        // True while this boss has the screen: whoever else would write its name leaves it to this.
        public static bool Announces(NPC npc) => playing && npc != null && npc.whoAmI == boss;

        // oneIn: one boss in how many is this rare. nameAt: for a boss with an entrance of its own,
        // the tick (from now) at which the name must land; 0 for one that is simply there.
        public static void Show(NPC npc, int rarity, string rarityWord, int level, int oneIn, int nameAt = 0)
        {
            if (Main.dedServ || Main.LocalPlayer == null || Vector2.Distance(Main.LocalPlayer.Center, npc.Center) > Reach)
            {
                return;
            }

            // Two at once (the Twins, the parts of the Moon Lord): the rarer has the screen.
            if (playing && rarity <= tier)
            {
                return;
            }

            tier = rarity;
            boss = npc.whoAmI;
            word = (rarityWord ?? string.Empty).ToUpperInvariant();
            tick = nameAt > 0 ? OmenTicks(rarity) - nameAt : 0;
            playing = true;

            // "Prototype-01, Vessel of the Blade": the name, then what it became.
            string full = npc.FullName ?? string.Empty;
            int comma = full.IndexOf(", ", System.StringComparison.Ordinal);
            bossName = comma > 0 ? full.Substring(0, comma) : full;
            epithet = comma > 0 ? full.Substring(comma + 2) : string.Empty;
            fact = Language.GetTextValue("Mods.ETERNIA.BossRarity.Fact", level, oneIn);
        }

        private static void Stop()
        {
            playing = false;
            boss = -1;
        }

        public override void Unload() => Stop();

        public override void OnWorldUnload() => Stop();

        public override void UpdateUI(GameTime gameTime)
        {
            if (!playing)
            {
                return;
            }

            // A boss gone before its entrance ended has nothing to announce.
            if (tick < 0 && !Main.npc[boss].active)
            {
                Stop();
                return;
            }

            tick++;

            if (tick > OmenTicks(tier) + Stays[tier])
            {
                Stop();
                return;
            }

            Sounds();
        }

        // The sound goes with what is seen: the thing coming, then the blow.
        private static void Sounds()
        {
            int after = tick - OmenTicks(tier);

            if (tick == 1)
            {
                switch (tier)
                {
                    case RarityLook.SuperRare:
                        Play(SoundID.Item9, -0.3f, 0.8f);
                        break;
                    case RarityLook.Legendary:
                        Play(SoundID.Item34, -0.5f, 0.9f);
                        break;
                    case RarityLook.Mythic:
                        Play(SoundID.Item8, -0.4f, 0.9f);
                        break;
                    case RarityLook.Ancient:
                        Play(SoundID.Item15, -0.8f, 0.8f);
                        break;
                }
            }

            if (tier == RarityLook.Nightmare && System.Array.IndexOf(BossRarityScenes.Heartbeats, tick) >= 0)
            {
                Play(SoundID.Item14, -0.95f, 0.5f);
            }

            if (after != 0)
            {
                return;
            }

            switch (tier)
            {
                case RarityLook.SuperRare:
                    Play(SoundID.Item4, 0.1f, 0.8f);
                    break;
                case RarityLook.Legendary:
                    Play(SoundID.Item74, -0.2f, 0.9f);
                    Play(SoundID.Roar, 0f, 0.6f);
                    break;
                case RarityLook.Mythic:
                    Play(SoundID.Item29, -0.4f, 0.9f);
                    Play(SoundID.Item122, 0.2f, 0.6f);
                    break;
                case RarityLook.Ancient:
                    Play(SoundID.Item70, -0.5f, 1f);
                    Play(SoundID.Item14, -0.6f, 0.7f);
                    break;
                case RarityLook.Nightmare:
                    Play(SoundID.ForceRoarPitched, -0.4f, 1f);
                    Play(SoundID.NPCDeath10, -0.6f, 0.7f);
                    break;
                default:
                    Play(SoundID.Item29, 0.3f, 0.7f);
                    break;
            }

            if (tier >= RarityLook.Legendary)
            {
                Main.instance.CameraModifiers.Add(new PunchCameraModifier(
                    Main.LocalPlayer.Center, new Vector2(0f, 1f), 3f + (tier - RarityLook.Legendary) * 2.5f, 7f, 20, 1000f, "EterniaBossRarity"));
            }

            // And the boss itself bursts in what it is made of.
            NPC npc = boss >= 0 && boss < Main.maxNPCs ? Main.npc[boss] : null;

            if (npc != null && npc.active && npc.boss)
            {
                RarityAura.Burst(npc.Center, tier, System.Math.Max(npc.width, npc.height) / 2f);
            }
        }

        private static void Play(SoundStyle sound, float pitch, float volume)
        {
            SoundEngine.PlaySound(sound with { Pitch = pitch, Volume = volume });
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name.Equals("Vanilla: Mouse Text"));

            if (index != -1)
            {
                layers.Insert(
                    index,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Boss Rarity Banner",
                        () => EterniaUI.GuardedDraw("rare boss's arrival", Draw),
                        InterfaceScaleType.UI));
            }
        }

        private static bool Draw()
        {
            if (!playing || tick < 0 || Main.mapFullscreen)
            {
                return true;
            }

            SpriteBatch spriteBatch = Main.spriteBatch;
            DynamicSpriteFont big = FontAssets.DeathText.Value;

            // High on the screen, over the fight; the Nightmare's eye stands over its name.
            float scale = 1f + tier * 0.035f;
            float width = RarityText.Width(big, word, scale);
            float y = System.Math.Max(120f, Main.screenHeight * 0.2f) + (tier == RarityLook.Nightmare ? 92f : tier == RarityLook.Mythic ? 34f : 0f);

            var shot = new BossRarityScenes.Shot
            {
                Tick = tick,
                Omen = OmenTicks(tier),
                Total = OmenTicks(tier) + Stays[tier],
                Time = Main.GlobalTimeWrappedHourly,
                Width = Main.screenWidth,
                Height = Main.screenHeight,
                Name = new Vector2(Main.screenWidth / 2, (int)y),
                NameWidth = width,
            };

            BossRarityScenes.Draw(spriteBatch, shot, tier);

            if (shot.After >= 0)
            {
                Words(spriteBatch, shot, big, scale);
            }

            return true;
        }

        private static void Words(SpriteBatch spriteBatch, in BossRarityScenes.Shot shot, DynamicSpriteFont big, float scale)
        {
            RarityLook look = RarityLook.Of(tier);
            float arrive = shot.Since(0, 26f);

            // Inside the Mythic's circle the three lines stand around its middle, clear of the ring.
            float middle = shot.Name.Y - (tier == RarityLook.Mythic ? 20f : 0f);

            // It lands a little larger than it stays.
            float landing = 1f + 0.45f * (1f - shot.Since(0, 9f)) * (1f - shot.Since(0, 9f));
            float size = scale * landing;
            var at = new Vector2(shot.Name.X - RarityText.Width(big, word, size) / 2f, middle - 30f * size);
            RarityText.Draw(spriteBatch, big, word, at, size, tier, shot.Out, shot.Time, arrive, 3f);

            // Who it is; the Ancient's name fills its stone, so the rest is written under it.
            float under = middle + (tier == RarityLook.Ancient ? BossRarityScenes.TabletHalf + 26f : 58f);
            float shown = shot.Since(14, 16f) * shot.Out;

            if (shown <= 0f)
            {
                return;
            }

            float rise = (1f - shot.Since(14, 16f)) * 10f;
            Plain(spriteBatch, big, bossName, new Vector2(shot.Name.X, under + rise), 0.56f, Color.White * shown, look.Deep * shown);
            under += 27f;

            if (epithet.Length > 0)
            {
                Plain(spriteBatch, big, epithet, new Vector2(shot.Name.X, under + rise), 0.36f, Color.Lerp(look.Main, Color.White, 0.55f) * shown, look.Deep * shown);
                under += 22f;
            }

            Plain(spriteBatch, FontAssets.MouseText.Value, fact, new Vector2(shot.Name.X, under + rise), 0.86f, Color.Lerp(look.Main, Color.White, 0.35f) * shown, look.Deep * shown);
        }

        // One centred line with a border, its middle at `at`.
        private static void Plain(SpriteBatch spriteBatch, DynamicSpriteFont font, string text, Vector2 at, float scale, Color color, Color border)
        {
            Vector2 size = font.MeasureString(text) * scale;
            var corner = new Vector2((int)(at.X - size.X / 2f), (int)(at.Y - size.Y * 0.46f));

            for (int i = 0; i < 4; i++)
            {
                Vector2 off = i == 0 ? new Vector2(-2f, 0f) : i == 1 ? new Vector2(2f, 0f) : i == 2 ? new Vector2(0f, -2f) : new Vector2(0f, 2f);
                spriteBatch.DrawString(font, text, corner + off, border, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            }

            spriteBatch.DrawString(font, text, corner, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }
    }
}
