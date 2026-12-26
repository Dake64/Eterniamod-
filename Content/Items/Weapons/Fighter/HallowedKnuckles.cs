using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Fighter.Moves;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // Hardmode biome tier (Hallow, post-mech).
    //
    // Signature -- RADIANCE: +12 % crit, and a critical punch bursts into light that hits
    // everything around the target (60 % damage). The only fist whose crits explode.
    //
    // Around it, not on it (2026-10-03, the Fighter's balance): the burst used to strike the
    // foe the punch had just hit as well, so every crit hit a boss twice -- on one foe it
    // out-punched the Nightfall Gauntlets, the fist after it. Like the Gate of Pulse and the
    // Nightfall's shadow, it now leaves that foe out.
    //
    // THE EXACT FLASH (D-077, 2026-12-24): GlintAfter ticks after a punch lands, the fist glints for
    // GlintTicks. A CLICK in that instant (a button held down does not count) is a flash: FlashDamage,
    // more for each one in a row, up to MostChain. A click at any other moment, or a glint let go by,
    // and the row starts again (Projectiles.Fighter.Moves.ExactFlash). Only the fighter's own client
    // knows the glint: it is theirs to time.
    public class HallowedKnuckles : ModItem, IFistWeapon
    {
        public const int GlintAfter = 14;
        public const int GlintTicks = 10;
        public const int MostChain = 5;
        public const float FlashReach = 124f;

        public static float FlashDamage(int chain) => 1.6f + 0.09f * chain;

        private uint glintAt;           // when the fist glints (0: it does not)
        private uint pressedAt;         // when the button last went down
        private bool pressed;
        private int chain;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs((int)(FlashDamage(MostChain) * 100f + 0.5f));

        // The frame of the worn fist (tools/weapons/Fists.js): the row it is on.
        public int WornFrame(Player player) => (chain + 1) / 2;

        public override void HoldItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
            {
                return;
            }

            if (player.controlUseItem && !pressed)
            {
                pressedAt = Main.GameUpdateCount;
            }

            pressed = player.controlUseItem;

            if (glintAt == 0)
            {
                return;
            }

            if (Main.GameUpdateCount == glintAt)
            {
                Vector2 hand = player.MountedCenter + (Main.MouseWorld - player.MountedCenter).SafeNormalize(Vector2.UnitX * player.direction) * 24f;
                ShotFx.Twinkle(hand, new Color(255, 244, 190), 9, GlintTicks);
                ShotFx.Twinkle(hand, new Color(255, 170, 214), 5, GlintTicks, diagonal: true);
                SoundEngine.PlaySound(SoundID.MaxMana with { Volume = 0.35f, Pitch = 0.2f + 0.12f * chain });
            }
            else if (Main.GameUpdateCount > glintAt + GlintTicks + 1)
            {
                glintAt = 0;
                chain = 0;
            }
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            uint now = Main.GameUpdateCount;
            bool exact = glintAt != 0 && now >= glintAt && now <= glintAt + GlintTicks && pressedAt >= glintAt;
            glintAt = 0;

            if (!exact)
            {
                chain = 0;
                return true;
            }

            int blow = (int)(damage * FlashDamage(chain) + 0.5f);

            if (FistEffects.Within(player, velocity, FlashReach) != null)
            {
                FistMove.Spawn<ExactFlash>(player, Item, velocity, blow, knockback * 1.4f, chain);
            }
            else
            {
                Projectile.NewProjectile(source, position, velocity * 1.5f, type, blow, knockback, player.whoAmI);
            }

            chain = System.Math.Min(chain + 1, MostChain);
            return false;
        }

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 36;
            Item.damage = 54;
            Item.crit = 12;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 13;
            Item.useAnimation = 13;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = false;
            Item.knockBack = 2.5f;
            Item.value = Item.sellPrice(gold: 6);
            Item.rare = ItemRarityID.Lime;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot =
                ModContent.ProjectileType
                    <Eternia.Content.Projectiles.FighterPunchProjectile>();
            Item.shootSpeed = 14f;
        }

        // The punch trails light.
        public int PunchDust => DustID.Enchanted_Gold;

        public void OnPunchHit(Player owner, NPC target, Projectile punch, NPC.HitInfo hit)
        {
            if (owner.whoAmI == Main.myPlayer && glintAt == 0)
            {
                glintAt = Main.GameUpdateCount + GlintAfter;
            }

            if (hit.Crit)
            {
                FistEffects.Burst(owner, target.Center, 100, punch.damage * 3 / 5, 0, DustID.Enchanted_Gold, target);
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<MythrilBrawlers>(1)
                .AddIngredient(ItemID.HallowedBar, 10)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
