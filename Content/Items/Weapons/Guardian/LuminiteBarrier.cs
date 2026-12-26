using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.Players;
using Eternia.Content.Projectiles.Guardian.Moves;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // Luminite tier (post-Moon Lord). Aura inflicts Ichor and lightly regens the wielder and
    // nearby allies. Not subclass-locked.
    //
    // Signature -- LUNAR TIDE: the aura breathes, from 85% to 135% of its reach and back over
    // four seconds; at the crest (120% and up) every pulse hits a fifth harder. The ring you
    // see IS the tide -- time the hug to it.
    //
    // Gesture -- HIGH TIDE (D-077): the wave its aura is, let go of when it stands highest: a full moon,
    // rolling. The shield fills and empties with the tide, and full it is time.
    public class LuminiteBarrier : ShieldWeapon
    {
        public override int AuraPulseInterval => 14;
        public override float AuraRadius => 180f;   // 11.25 tiles: the post-Moon Lord shields carry the jump to the 40-tile endgame
        public override Color AuraColor => new Color(180, 235, 230);

        public override string SignatureName => "LUNAR TIDE";
        public override string SignatureText => "Ichor; the aura breathes between 85% and 135% of its reach every four seconds, and at the crest pulses hit 20% harder";

        public const float TideLow = 0.85f;
        public const float TideHigh = 1.35f;
        public const float CrestFrom = 1.2f;
        public const float CrestDamageMult = 1.2f;
        public const int TideTicks = 240;

        public override void SetDefaults()
        {
            Item.damage = 70;
            SetShieldDefaults(size: 44, knockback: 4f, value: Item.sellPrice(gold: 20), rarity: ItemRarityID.Red);
        }

        // Where the tide is right now, from the world clock so every client sees the same ring.
        public static float Tide()
        {
            float phase = (float)(Main.GameUpdateCount % TideTicks) / TideTicks;
            float wave = 0.5f + 0.5f * (float)Math.Sin(phase * MathHelper.TwoPi);

            return MathHelper.Lerp(TideLow, TideHigh, wave);
        }

        public override float AuraRadiusMult(Player owner) => Tide();
        public override float PulseDamageMult(Player owner) => Tide() >= CrestFrom ? CrestDamageMult : 1f;

        public override void OnAuraHit(Player owner, NPC target)
        {
            target.AddBuff(BuffID.Ichor, 300);
        }

        // Light ally regen (like the Holy Shield), scaled for endgame.
        public override void OnAuraPulse(Player owner)
        {
            if (!Main.rand.NextBool(2))
            {
                return;
            }

            const float healRange = 240f;

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player ally = Main.player[i];

                if (!ally.active || ally.dead || ally.statLife >= ally.statLifeMax2)
                {
                    continue;
                }

                if (i != owner.whoAmI && (ally.team == 0 || ally.team != owner.team))
                {
                    continue;
                }

                if (Vector2.Distance(owner.Center, ally.Center) > healRange)
                {
                    continue;
                }

                ally.statLife += 3;
                ally.HealEffect(3);
            }
        }

        // ---- its gesture ------------------------------------------------------------------------

        public override string GestureName => "HIGH TIDE";
        public override string GestureKey => "LET IT GO AT THE CREST";
        public override string GestureText => $"lowered while the tide stands at its highest, the shield throws a full moon toward the cursor for {MoonDamage:0.#}x damage; once a tide";

        public const float MoonDamage = 5f;
        public const int MoonTicks = 24;
        public const int RaisedAtLeast = 60;

        public override int GestureRest => 200;
        public override bool RightClicks => false;

        public override void OnLowered(Player player, ShieldMovePlayer state, int raisedFor)
        {
            if (raisedFor < RaisedAtLeast || !state.Ready || Tide() < CrestFrom)
            {
                return;
            }

            state.Rest(GestureRest);
            ShieldMove.Spawn<TideBreak>(player, Item, Main.MouseWorld - player.MountedCenter, MoonDamage, MoonTicks);
        }

        // The water in it stands where the tide does; the last one, brimming, is the crest.
        public override int HeldFrame(Player player)
        {
            float tide = Tide();
            return tide >= CrestFrom ? 3 : tide >= 1.08f ? 2 : tide >= 0.95f ? 1 : 0;
        }

        // (a moon on the water)
        public override string[] AuraMark => mark;

        private static readonly string[] mark =
        {
            "..##..",
            ".####.",
            ".####.",
            "..##..",
            "+.++.+",
            ".+..+.",
        };

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<NightfallBarrier>(1)
                .AddIngredient(ItemID.LunarBar, 10)
                .AddIngredient(ItemID.FragmentSolar, 6)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
