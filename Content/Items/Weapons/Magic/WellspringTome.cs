using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Infinity;

namespace Eternia.Content.Items.Weapons.Magic
{
    // THE INFINITY ARSENAL, 3/8 -- the underworld's bars (no Book: books sit on the Dungeon's
    // shelves, after Skeletron, and this tome belongs before him). A tome that rewards a full cup.
    // OVERFILL (D-077, 2026-12-24): the cup on its page fills while you do not cast, and the next cast pours all of
    // it out: a droplet if it is empty, a breaking wave if it brims (Projectiles.Infinity.WellWave). At full
    // mana -- or, as an Infinity Mage, with the well brimming -- it fills twice as fast.
    public class WellspringTome : InfinityWeapon
    {
        public override string Texture => "ETERNIA/Content/Items/Weapons/Magic/WellspringTome";

        public override string SignatureName => "Overfill";
        public override string SignatureText => $"its cup fills while you do not cast, and the next cast pours all of it: brimming, a wave worth {Brimful} casts for the price of one. At full mana (Infinity Mage: or brimming) it fills twice as fast";

        protected override int Signature => ManaBolt.Well;

        // The cup is full after this many uses' time of quiet (half of it at full mana); what it pours, in casts.
        public const float FullUses = 4f;
        public const int Brimful = 6;

        public static float Pour(float cup) => cup < 0.25f ? 1f : 1f + (Brimful - 1) * cup;

        // How full it is, 0 to 1. Counted on every client: the drawing shows it.
        private float cup;
        private bool brimmed;

        public float Cup => cup;

        public override int HeldFrame(Player player) => (int)(cup * 4f + 0.01f);

        public override void HoldItem(Player player)
        {
            if (player.itemAnimation > 0)
            {
                return;
            }

            bool quick = player.statMana >= player.statManaMax2 || Brimming(player);
            cup = System.Math.Min(1f, cup + (quick ? 2f : 1f) / (FullUses * Item.useTime));

            if (cup >= 1f && !brimmed)
            {
                brimmed = true;

                if (player.whoAmI == Main.myPlayer)
                {
                    SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.45f, Pitch = -0.3f }, player.Center);
                }

                ShotFx.Shards(player.MountedCenter + new Vector2(player.direction * 24f, -8f), PureMana.Blue[1], 10, 2.6f, 0.16f, 28);
            }
        }

        // It is poured as the use begins, on every client.
        public override bool? UseItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
            {
                Empty();
            }

            return base.UseItem(player);
        }

        private void Empty()
        {
            cup = 0f;
            brimmed = false;
        }

        protected override bool Gesture(in StaffCast cast)
        {
            float full = cup;
            Empty();

            if (full < 0.25f)
            {
                return false;     // a droplet: the arsenal's bolt
            }

            cast.Cast<WellWave>(cast.Head(20f), cast.Aim * (9f + 4f * full), Pour(full), full);
            SoundEngine.PlaySound(SoundID.Item21 with { Volume = 0.6f + 0.4f * full, Pitch = 0.2f - 0.6f * full }, cast.From);
            return true;
        }

        public override void SetDefaults()
        {
            Item.damage = 35;
            SetInfinityDefaults(useTime: 24, mana: 16, rare: ItemRarityID.Orange, shootSpeed: 11f, staff: false);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 48;
            Item.height = 44;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaFineStaff", 1)
                .AddIngredient(ItemID.HellstoneBar, 8)
                .AddIngredient(ItemID.FallenStar, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
