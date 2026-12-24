using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Moves;

namespace Eternia.Content.Items.Weapons.Promotion
{
    // The Swordsman's signature -- IT DRINKS FROM ITS OWNER (D-077, 2026-12-24;
    // Projectiles.Warrior.Moves.BloodCut): the right click gives it a share of the swordsman's life and
    // for BloodTicks the blade is BloodReach times its length, in blood, and throws no slash: it IS the
    // slash. Without it, two cuts and the Iaido dash of D-069.
    // The price is taken from statLife directly, never through Player.Hurt (D-042: Hurt gives
    // invincibility), and never the last of it. tests/SwordDpsSourceSmokeTest.ps1 counts both blades.
    public class BloodletterBlade : SubclassLockedItem, IBleedWeapon, IHeldMoves
    {
        public const int Strokes = 3;

        // The third stroke is a drawing cut and the dash's own (Finishers.IaidoDash): shares of the
        // damage and the use time.
        public const float DrawDamage = 0.7f;
        public const float DrawTime = 1.4f;
        public const float DashShare = 0.6f;

        // The blood: what it costs (of the life they can have), how long it stays, how it cuts.
        public const float BloodPrice = 0.05f;
        public const int BloodTicks = 480;
        public const float BloodReach = 1.75f;
        public const float BloodDamage = 2.2f;
        public const float OfferTime = 1.2f;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs((int)(BloodPrice * 100f + 0.5f), BloodTicks / 60);

        public Color SwingColor => new Color(240, 45, 65);

        private MoveCombo round;
        private float pace = 1f;
        private bool up;
        private uint bloodUntil;

        private bool Bloody => Main.GameUpdateCount < bloodUntil;

        public override bool AltFunctionUse(Player player) => true;

        // It asks for blood they can spare, and not while there is still some on the blade.
        public override bool CanUseItem(Player player) => base.CanUseItem(player) &&
            (player.altFunctionUse != 2 || player.whoAmI != Main.myPlayer || (!Bloody && player.statLife > Price(player) + 1));

        private static int Price(Player player) => System.Math.Max(1, (int)(player.statLifeMax2 * BloodPrice));

        public override bool CanShoot(Player player) => player.altFunctionUse != 2 && !Bloody;

        // The pace is taken as the use begins.
        public override float UseSpeedMultiplier(Player player)
        {
            if (player.whoAmI == Main.myPlayer && player.itemAnimation <= 0)
            {
                pace = player.altFunctionUse == 2 ? OfferTime : !Bloody && round.Peek(Strokes) == BloodCut.Dash ? DrawTime : 1f;
            }

            return 1f / pace;
        }

        public void StartMove(Player player, Item item, Vector2 aim, int damage, float knockback, bool right)
        {
            if (right)
            {
                int price = Price(player);
                player.statLife -= price;
                CombatText.NewText(player.Hitbox, CombatText.DamagedFriendly, price);

                if (Main.netMode == NetmodeID.MultiplayerClient)
                {
                    NetMessage.SendData(MessageID.PlayerLifeMana, -1, -1, null, player.whoAmI);
                }

                bloodUntil = Main.GameUpdateCount + BloodTicks + (uint)player.itemAnimationMax;
                round.Reset();
                HeldMove.Spawn<BloodCut>(player, item, aim, damage, knockback, BloodCut.Offer);
                return;
            }

            if (Bloody)
            {
                HeldMove.Spawn<BloodCut>(player, item, aim, (int)(damage * BloodDamage + 0.5f), knockback, 10f + (up ? 1f : 0f));
                up = !up;
                return;
            }

            int step = round.Take(Strokes, player.itemAnimationMax);
            HeldMove.Spawn<BloodCut>(player, item, aim, (int)(damage * (step == BloodCut.Dash ? DrawDamage : 1f) + 0.5f), knockback, step);
        }

        protected override string RequiredSubclass => "Swordsman";

        // Hidden bleed chance; higher than a plain Warrior blade since this is the
        // Swordsman's signature weapon (a Swordsman applies bleed on every hit).
        public int BleedChance => 22;

        public Color SlashColor => new Color(185, 30, 45);

        public float SlashScale => 1.1f;

        public SlashStyle Style => SlashStyle.Echo;

        protected override string TexturePath =>
            "ETERNIA/Content/Items/Weapons/Promotion/BloodletterBlade";

        public override void SetDefaults()
        {
            // the sprite's own frame: the hand (HeldMove) is placed on it
            Item.width = 68;
            Item.height = 68;
            Item.damage = 30;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4f;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void ModifyTooltips(
            List<TooltipLine> tooltips)
        {
            base.ModifyTooltips(tooltips);

            tooltips.Add(
                new TooltipLine(
                    Mod,
                    "EterniaBloodletterBleed",
                    "Its edge always draws blood: Swordsman strikes inflict Bleed.")
                {
                    OverrideColor = Color.IndianRed
                });
        }
    }
}
