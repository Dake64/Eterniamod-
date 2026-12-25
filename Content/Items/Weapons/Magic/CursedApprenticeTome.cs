using System.Collections.Generic;
using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Curses;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Magic
{
    // A curse weapon of its own (not a CurseWeapon: it is subclass-locked, the promotion's reward),
    // so it says so -- ICurseWeapon keeps the flask up while it is held and counts it among the curse
    // spells that may draw on Cursed Energy (CurseArsenal).
    //
    // CURSED SPEECH (D-077, 2026-12-24): each cast speaks a word that flies and does what it says -- STOP, FALL, BREAK, in
    // that order; the right click keeps the next one in your throat and goes on to the one after
    // (Projectiles.Curses.SpokenWord). 28 -> 40: it sat at 0.38x the Cursed Flames of its stage.
    public class CursedApprenticeTome : ModItem, ICurseWeapon, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): drawn in the hand by Projectiles.Held.HeldWeapon, it
        // thrusts as it casts and opens a rune circle at its head (tools/weapons/CurseArsenal.js draws it).
        // (a tome: held level, like the Water Bolt)
        public Vector2 HeldGrip => HeldStaff.Grip(Item, false);
        public Vector2 HeldMuzzle => HeldStaff.Head(Item, false);
        public float HeldKickback => -4f;
        public bool HeldFlash => false;
        public Color HeldCircle(Player player) => new Color(192, 96, 255);

        public int EnergyCost => CursedMagePlayer.MinimumCastEnergy;

        // What each word is worth, a share of the hit; a BREAK on a foe that was told to STOP; how long it stops.
        public const float StopShare = 0.8f;
        public const float FallShare = 1f;
        public const float BreakShare = 1.2f;
        public const float ShatterShare = 1.9f;
        public const int StopTicks = 75;

        private const int Refund = 2;

        // The word it says next (its caster's own).
        private int word;

        // (its mouth has the next word in it)
        public int HeldFrame(Player player) => word;

        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override float UseSpeedMultiplier(Player player) => player.altFunctionUse == 2 ? 2f : 1f;

        public override void SetDefaults()
        {
            Item.damage = 40;
            Item.DamageType = DamageClass.Magic;
            Item.width = 48;
            Item.height = 42;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<SpokenWord>();
            Item.shootSpeed = 11f;
        }

        public override bool CanUseItem(Player player)
        {
            if (!SubclassLockHelper.PlayerHasSubclass(
                player,
                "Cursed Mage"))
            {
                return false;
            }

            if (player.altFunctionUse == 2)
            {
                return true;
            }

            var cursed =
                player.GetModPlayer<CursedMagePlayer>();

            return cursed.CursedEnergy >=
                cursed.EnergyCostOf(CursedMagePlayer.MinimumCastEnergy);
        }

        // The price, as every curse weapon prints it (CurseWeapon.ModifyTooltips): Item.mana is
        // 0, so nothing else would show what a cast costs.
        public override void ModifyTooltips(
            List<TooltipLine> tooltips)
        {
            var cursed = Main.LocalPlayer.GetModPlayer<CursedMagePlayer>();

            int at = tooltips.FindLastIndex(t => t.Mod == "Terraria" && (t.Name == "Knockback" || t.Name == "Speed" || t.Name == "CritChance" || t.Name == "Damage"));

            tooltips.InsertRange(at >= 0 ? at + 1 : tooltips.Count, new List<TooltipLine>
            {
                new TooltipLine(Mod, "CurseCost", $"Costs {cursed.EnergyCostOf(CursedMagePlayer.MinimumCastEnergy)} Cursed Energy, {Refund} back on a hit") { OverrideColor = CurseWeapon.CurseCostColor },
                new TooltipLine(Mod, "CurseSignature", $"SIGNATURE - Cursed Speech: each cast says a word and it happens: STOP holds a foe, FALL throws down all it passes, BREAK shatters (hardest on a foe told to stop)") { OverrideColor = CurseWeapon.CurseCostColor },
                new TooltipLine(Mod, "CurseSecond", "RIGHT CLICK - swallows the next word, and says the one after it") { OverrideColor = CurseWeapon.CurseCostColor },
            });

            SubclassLockHelper.AddTooltip(
                Mod,
                tooltips,
                "Cursed Mage");
        }

        public override bool Shoot(
            Player player,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int type,
            int damage,
            float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                word = (word + 1) % SpokenWord.Words;
                SoundEngine.PlaySound(SoundID.Item3 with { Volume = 0.5f, Pitch = -0.4f }, player.Center);
                return false;
            }

            var cursed =
                player.GetModPlayer<CursedMagePlayer>();

            // A cast spends Energy and nothing else: what you wear carries the Corruption
            // (2026-09-30; it built a point a cast).
            if (!cursed.ConsumeEnergy(
                cursed.EnergyCostOf(CursedMagePlayer.MinimumCastEnergy)))
            {
                return false;
            }

            new StaffCast(player, source, position, velocity, damage, knockback).Cast<SpokenWord>(position, velocity, 1f, Refund, 0f, word);
            word = (word + 1) % SpokenWord.Words;

            return false;
        }

        // No recipe on purpose: this is the Cursed Mage's PROMOTION reward, and
        // promotion only happens in hardmode. It used to be craftable from a Book +
        // Fallen Star, which handed you a hardmode-tier weapon in the first minutes.
    }
}
