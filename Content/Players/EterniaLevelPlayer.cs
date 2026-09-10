using Eternia.Content.UI;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Graphics.CameraModifiers;

namespace Eternia.Content.Players
{
    public class EterniaLevelPlayer : ModPlayer
    {
        private const int BaseExpRequirement = 100;
        private const int StatPointsPerLevel = 3;
        private const int PassivePointsPerLevel = 1;

        public int level = 1;
        public int currentExp;
        public int expToNextLevel = BaseExpRequirement;

        // Legacy field kept for save compatibility; spendable stat points live
        // in EterniaStatsPlayer.StatPoints.
        public int statPoints;
        public int passivePoints;

        public bool AddExperience(int amount)
        {
            if (amount <= 0)
            {
                return false;
            }

            var soul =
                Player.GetModPlayer<EterniaPlayer>();

            if (!soul.HasClassSoulNow)
            {
                return false;
            }

            currentExp += amount;

            while (currentExp >= expToNextLevel)
            {
                LevelUp();
            }

            return true;
        }

        private void LevelUp()
        {
            currentExp -= expToNextLevel;
            level++;
            expToNextLevel = GetExpRequirement(level);

            passivePoints += PassivePointsPerLevel;

            var statsPlayer =
                Player.GetModPlayer<EterniaStatsPlayer>();

            statsPlayer.StatPoints += StatPointsPerLevel;

            LevelUpBannerUI.Show(
                level,
                StatPointsPerLevel,
                PassivePointsPerLevel);

            Player.statLife = Player.statLifeMax2;
            Player.HealEffect(Player.statLifeMax2);

            Color soulColor =
                EterniaUI.SoulColor(
                    Player.GetModPlayer<EterniaPlayer>().ActiveSoul);

            CombatText.NewText(
                Player.getRect(),
                soulColor,
                $"LEVEL {level}");

            PlayLevelUpEffect(soulColor);
        }

        // Everything that happens ON THE PLAYER, which is where you are actually looking when
        // you level up -- the banner is at the top of the screen and you are not.
        //
        // Three layers, because one burst of dust reads as a hit effect rather than as an
        // event: a ring that leaves the ground outward, a column that rises off you, and a
        // short camera punch so the moment has weight. All of it is client-side; a dedicated
        // server has nothing to draw and no camera to shake.
        private void PlayLevelUpEffect(Color soulColor)
        {
            SoundEngine.PlaySound(SoundID.Item4, Player.Center);
            SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.35f }, Player.Center);

            if (Main.dedServ)
            {
                return;
            }

            // 1. The ring, thrown outward along the ground plane and slightly flattened, so it
            //    reads as a shockwave under you rather than a sphere around you.
            for (int i = 0; i < 44; i++)
            {
                float angle = MathHelper.TwoPi * i / 44f;

                Vector2 velocity =
                    new Vector2(
                        (float)System.Math.Cos(angle) * 6.5f,
                        (float)System.Math.Sin(angle) * 2.4f);

                Dust ring =
                    Dust.NewDustPerfect(
                        Player.Center + velocity * 2f,
                        DustID.RainbowMk2,
                        velocity,
                        120,
                        soulColor,
                        1.5f);

                ring.noGravity = true;
                ring.fadeIn = 0.8f;
            }

            // 2. The column: motes drifting up off the player, faster near the middle so it
            //    reads as a draught rather than a fountain.
            for (int i = 0; i < 34; i++)
            {
                float spread = Main.rand.NextFloat(-1f, 1f);

                Dust rising =
                    Dust.NewDustPerfect(
                        Player.Center + new Vector2(spread * 22f, Main.rand.NextFloat(0f, 26f)),
                        DustID.RainbowMk2,
                        new Vector2(spread * 0.6f, -Main.rand.NextFloat(2.5f, 6f) * (1.1f - System.Math.Abs(spread) * 0.5f)),
                        100,
                        soulColor,
                        Main.rand.NextFloat(1.0f, 1.9f));

                rising.noGravity = true;
            }

            // 3. A few bright sparks that DO fall, so the effect has something with weight in
            //    it and does not all float away at the same speed.
            for (int i = 0; i < 10; i++)
            {
                Dust spark =
                    Dust.NewDustPerfect(
                        Player.Center,
                        DustID.RainbowMk2,
                        new Vector2(Main.rand.NextFloat(-4f, 4f), Main.rand.NextFloat(-7f, -3f)),
                        0,
                        Color.Lerp(soulColor, Color.White, 0.6f),
                        1.2f);

                spark.fadeIn = 1.1f;
            }

            Main.instance.CameraModifiers.Add(
                new PunchCameraModifier(
                    Player.Center,
                    -Vector2.UnitY,
                    5.5f,
                    5.2f,
                    14,
                    1200f,
                    "EterniaLevelUp"));
        }

        public override void SaveData(TagCompound tag)
        {
            tag["level"] = level;
            tag["currentExp"] = currentExp;
            tag["expToNextLevel"] = expToNextLevel;
            tag["statPoints"] = statPoints;
            tag["passivePoints"] = passivePoints;
        }

        public override void LoadData(TagCompound tag)
        {
            level =
                tag.ContainsKey("level")
                ? tag.GetInt("level")
                : 1;

            currentExp =
                tag.ContainsKey("currentExp")
                ? tag.GetInt("currentExp")
                : 0;

            expToNextLevel =
                tag.ContainsKey("expToNextLevel")
                ? tag.GetInt("expToNextLevel")
                : GetExpRequirement(level);

            if (level <= 0)
            {
                level = 1;
            }

            if (expToNextLevel <= 0)
            {
                expToNextLevel = GetExpRequirement(level);
            }

            statPoints =
                tag.ContainsKey("statPoints")
                ? tag.GetInt("statPoints")
                : 0;

            passivePoints =
                tag.ContainsKey("passivePoints")
                ? tag.GetInt("passivePoints")
                : 0;
        }

        private static int GetExpRequirement(int targetLevel)
        {
            return (int)(
                BaseExpRequirement *
                System.Math.Pow(targetLevel, 1.5)
            );
        }
    }
}
